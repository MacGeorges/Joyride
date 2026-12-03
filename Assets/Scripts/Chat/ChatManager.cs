using NUnit.Framework;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TMPro;
using UnityEngine;

public class ChatManager : MonoBehaviour
{
    [SerializeField]
    private List<ChatMessage> chatMessages = new List<ChatMessage>();

    [SerializeField]
    private Transform messagePrefab;

    [SerializeField]
    private Transform messagesRoot;

    [SerializeField]
    private TMP_InputField messageInput;

    public static ChatManager instance { get; private set; }

    private void Awake()
    {
        instance = this;
    }

    public void SendMessage()
    {
        if (!string.IsNullOrEmpty(messageInput.text))
        {
            ChatMessage newMessage = new ChatMessage
            {
                Sender = GameManager.instance.SessionParameters.PlayerNickname,
                Time = System.DateTime.Now,
                Message = messageInput.text
            };
            chatMessages.Add(newMessage);
            messageInput.text = string.Empty;

            NetworkManager.instance.Send($"CHAT" + JsonSerializer.Serialize(newMessage));
        }
    }

    public void ReceiveMessage(string jsonMessage)
    {
        ChatMessage receivedMessage = JsonSerializer.Deserialize<ChatMessage>(jsonMessage);
        chatMessages.Add(receivedMessage);
    }
}
