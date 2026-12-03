using UnityEngine;

public class ChatMessageController : MonoBehaviour
{
    [SerializeField]
    private TMPro.TextMeshProUGUI senderText;
    [SerializeField]
    private TMPro.TextMeshProUGUI timeText;
    [SerializeField]
    private TMPro.TextMeshProUGUI messageText;
    public void Init(ChatMessage message)
    {
        senderText.text = message.Sender;
        timeText.text = message.Time;
        messageText.text = message.Message;
    }
}
