using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChatManager : MonoBehaviour
{
    [SerializeField]
    private List<ChatMessage> chatMessages = new List<ChatMessage>();

    private Queue<ChatMessage> queueMessages = new Queue<ChatMessage>();

    [SerializeField]
    private ChatMessageController messagePrefab;

    [SerializeField]
    private Transform messagesRoot;

    [SerializeField]
    private TMP_InputField messageInput;

    public static ChatManager instance { get; private set; }

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        lock (queueMessages)
        {
            while (queueMessages.Count > 0)
            {
                chatMessages.Add(queueMessages.Dequeue());
                ChatMessageController newMessage = Instantiate(messagePrefab, messagesRoot);
                newMessage.Init(chatMessages[chatMessages.Count - 1]);
            }
        }                
    }

    public void SendMessage()
    {
        if (!string.IsNullOrEmpty(messageInput.text))
        {
            ChatMessage newMessage = new ChatMessage
            {
                Sender = GameManager.instance.SessionParameters.PlayerNickname,
                Time = System.DateTime.Now.Hour + ":" + System.DateTime.Now.Minute,
                Message = messageInput.text
            };
            messageInput.text = string.Empty;

            NetworkManager.instance.Multicast($"CHAT " + JsonUtility.ToJson(newMessage));
        }
    }

    public void ReceiveMessage(string jsonMessage)
    {
        Debug.Log("Received message: " + jsonMessage);
        ChatMessage receivedMessage = JsonUtility.FromJson<ChatMessage>(jsonMessage);

        lock (queueMessages)
            queueMessages.Enqueue(receivedMessage);
    }
}
