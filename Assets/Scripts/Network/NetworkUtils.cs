using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class NetworkUtils {}

public class Peer
{
    public bool isServer;
    public string nickname;
    public TcpClient tcp;
    public StreamWriter writer;
    public int tcpPort;
    public IPEndPoint udpEndPoint;
}

[System.Serializable]
public struct VehicleState
{
    public int ID;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 angularVelocity;
    public Vector3 linearVelocity;

    public VehicleState(int ID, Vector3 position, Quaternion rotation, Vector3 linearVelocity, Vector3 angularVelocity) : this()
    {
        this.ID = ID;
        this.position = position;
        this.rotation = rotation;
        this.linearVelocity = linearVelocity;
        this.angularVelocity = angularVelocity;
    }
}

public struct NetworkMessage
{
    public Peer p;
    public string line;

    public NetworkMessage(Peer p, string line) : this()
    {
        this.p = p;
        this.line = line;
    }
}

public struct VehicleDriver
{
    public int vehicleID;
    public string nickname;

    public VehicleDriver(int vehicleID, string nickname) : this()
    {
        this.vehicleID = vehicleID;
        this.nickname = nickname;
    }
}
