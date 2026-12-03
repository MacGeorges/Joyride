using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ChatManager : MonoBehaviour
{
    [SerializeField]
    private List<ChatMessage> chatMessages = new List<ChatMessage>();
}
