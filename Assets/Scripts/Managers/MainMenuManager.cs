using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField]
    private SessionParameters sessionParameters;

    [SerializeField]
    private TMP_InputField serverAddressInputField;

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
}
