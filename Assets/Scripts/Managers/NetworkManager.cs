using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{    public bool isServer { get; private set; } = true;
    [SerializeField]
    private string nickname;
    [SerializeField]
    private string serverAddress = "127.0.0.1";
    [SerializeField]
    private int hostTcpPort = 7777;
    [SerializeField]
    private int tcpPort = 7777;
    [SerializeField]
    private int udpPort = 7778;

    public Peer selfPeer { get; private set; }

    private readonly List<Peer> peers = new List<Peer>();
    private TcpListener tcp;
    private UdpClient udp;

    private volatile bool running;

    private List<NetworkMessage> messageQueue = new List<NetworkMessage>();

    public static NetworkManager instance { get; private set; }

    private void Awake()
    {
        instance = this;
    }

    public void Initialize(SessionParameters sessionParameters)
    {
        isServer = sessionParameters.isServer;
        serverAddress = sessionParameters.serverAddress;
        nickname = sessionParameters.PlayerNickname;

        running = true;

        tcp = new TcpListener(IPAddress.Any, tcpPort);
        tcp.Start();
        new Thread(AcceptLoop) { IsBackground = true }.Start();

        udp = new UdpClient(udpPort);
        new Thread(UdpLoop) { IsBackground = true }.Start();

        Debug.Log($"[Net] {(isServer ? "Host" : "Client")} listening TCP {tcpPort} / UDP {udpPort}");

        TcpClient tmpTCP = new TcpClient("127.0.0.1", tcpPort);
        selfPeer = new Peer {isServer = isServer, nickname = nickname, tcp = tmpTCP, writer = new StreamWriter(tmpTCP.GetStream()) { AutoFlush = true } };
        new Thread(() => PeerRxLoop(selfPeer)) { IsBackground = true }.Start();

        if (!isServer)
            Connect(serverAddress, hostTcpPort);
    }

    private void Update()
    {
        lock (messageQueue)
        {
            foreach (NetworkMessage message in messageQueue)
            {
                HandleMessage(message.p, message.line);
            }
            messageQueue.Clear();
        }
    }

    private void OnDestroy()
    {
        running = false;
        tcp?.Stop();
        udp?.Close();
        lock (peers)
        {
            foreach (Peer p in peers)
                p.tcp.Close();
            peers.Clear();
        }
    }

    private void Connect(string address, int port, string peerNickname = "")
    {
        AddPeer(new TcpClient(address, port), peerNickname);
    }

    private void AcceptLoop()
    {
        try
        {
            while (running)
                AddPeer(tcp.AcceptTcpClient());
        }
        catch (SocketException) { }
    }

    private void AddPeer(TcpClient tcp, string peerNickname = "")
    {
        Peer p = new Peer {isServer = false, nickname = peerNickname, tcp = tcp, writer = new StreamWriter(tcp.GetStream()) { AutoFlush = true } };
        lock (peers)
            peers.Add(p);
        Debug.Log($"[Net] TCP connected {tcp.Client.RemoteEndPoint}");
        Unicast(p, $"HELLO {tcpPort} {udpPort} {nickname}");
        new Thread(() => PeerRxLoop(p)) { IsBackground = true }.Start();
    }

    private void PeerRxLoop(Peer p)
    {
        string remote = p.tcp.Client.RemoteEndPoint.ToString();
        try
        {
            StreamReader reader = new StreamReader(p.tcp.GetStream());
            string line;
            while ((line = reader.ReadLine()) != null)
                Handle(p, line);
        }
        catch (Exception e)
        {
            if (running)
            {
                Debug.LogError($"TCP error " + e.Message);
            }
        }

        lock (peers)
            peers.Remove(p);
        p.tcp.Close();
        Debug.Log($"[Net] TCP disconnected {remote}");
    }

    private void Handle(Peer p, string line)
    {
        lock (messageQueue)
        {
            messageQueue.Add(new NetworkMessage(p, line));
        }
    }

    private void HandleMessage(Peer peer, string line)
    {
        string[] parts = line.Split(' ');
        switch (parts[0])
        {
            case "HELLO":
                IPAddress ip = ((IPEndPoint)peer.tcp.Client.RemoteEndPoint).Address;
                string others = "";
                lock (peers)
                {
                    peer.tcpPort = int.Parse(parts[1]);
                    peer.udpEndPoint = new IPEndPoint(ip, int.Parse(parts[2]));
                    peer.nickname = parts[3];
                    foreach (Peer other in peers)
                    {
                        if (other != peer && other.tcpPort != 0)
                        {
                            others += $" {((IPEndPoint)other.tcp.Client.RemoteEndPoint).Address}:{other.tcpPort}:{other.nickname}";
                        }
                    }
                }
                Debug.Log($"[Net] HELLO from {ip} tcp {parts[1]} udp {parts[2]}");
                if (isServer)
                {
                    Unicast(peer, "PEERS" + others);

                    VehicleManager.instance.AssignVehicle(peer);
                }
                break;

            case "PEERS":
                for (int i = 1; i < parts.Length; i++)
                {
                    string[] ep = parts[i].Split(':');
                    Connect(ep[0], int.Parse(ep[1]), ep[2]);
                }
                break;

            case "MSG":
                Debug.Log($"[TCP] {peer.tcp.Client.RemoteEndPoint}: {line.Substring(4)}");
                break;

            case "CHAT":
                Debug.Log($"[CHAT] received");
                ChatManager.instance.ReceiveMessage(line.Substring(5));
                break;

            case "VEHICLE_ASSIGNED":
                Debug.Log("VEHICLE assigned: " + line.Substring(17));
                GameManager.instance.SetCurrentVehicle(JsonUtility.FromJson<VehicleDriver>(line.Substring(17)));
                break;

            case "VEHICLE_UPDATE":
                VehicleState state = JsonUtility.FromJson<VehicleState>(line.Substring(15));
                VehicleManager.instance.UpdateVehicleState(state);
                break;
        }
    }

    private void UdpLoop()
    {
        while (running)
        {
            try
            {
                IPEndPoint from = null;
                byte[] data = udp.Receive(ref from);
                Debug.Log($"[UDP] {from}: {Encoding.UTF8.GetString(data)}");
            }
            catch (SocketException) { } // Windows raises ICMP "port unreachable" on the next Receive
            catch (ObjectDisposedException) { return; }
        }
    }

    public void Broadcast(string message)
    {
        lock (peers)
        {
            foreach (Peer peer in peers)
            {
                if (!peer.tcp.Client.RemoteEndPoint.Equals(selfPeer.tcp.Client.LocalEndPoint))
                {
                    Unicast(peer, message);
                }
            }
        }
    }

    public void Unicast(Peer p, string line)
    {
        try
        {
            lock (p.writer)
                p.writer.WriteLine(line);
        }
        catch (Exception) { }
    }
}
