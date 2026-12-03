using System;
using UnityEngine;

public class ChatStructs {}

[System.Serializable]
public struct ChatMessage
{
    public string Sender;
    public DateTime Time;
    public string Message;
}
