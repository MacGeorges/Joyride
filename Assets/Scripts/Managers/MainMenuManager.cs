using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField]
    private SessionParameters sessionParameters;

    [SerializeField]
    private TMP_InputField serverAddressInputField;

    [SerializeField]
    private TMP_InputField nicknameInputField;
    [SerializeField]
    private GameObject nicknamePanel;

    public void StartServer()
    {
        sessionParameters.isServer = true;
        SceneManager.LoadScene("City");
    }

    public void StartClient()
    {
        sessionParameters.isServer = false;
        sessionParameters.serverAddress = serverAddressInputField.text;
        SceneManager.LoadScene("City");
    }

    public void ValidateNickname()
    {
        if(!string.IsNullOrEmpty(nicknameInputField.text))
        {
            sessionParameters.PlayerNickname = nicknameInputField.text;
            nicknamePanel.SetActive(false);
        }
    }
}
