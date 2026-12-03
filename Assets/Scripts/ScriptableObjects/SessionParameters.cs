using UnityEngine;

[CreateAssetMenu(fileName = "SessionParameters", menuName = "ScriptableObjects/Create Session Parameters", order = 1)]
public class SessionParameters : ScriptableObject
{
    public bool isServer;
    public string serverAddress;
    public string PlayerNickname;
}
