using UnityEngine;

[RequireComponent(typeof(Vehicle))]
public class DEBUG_SetCurrentVehicle : MonoBehaviour
{
    [SerializeField]
    private string playerReserved;

    void Start()
    {
        Debug.Log("Current Player: " + GameManager.instance.SessionParameters.PlayerNickname);
        Debug.Log("This vehicle is reserved for: " + playerReserved);

        if (GameManager.instance.SessionParameters.PlayerNickname == playerReserved)
        {
            GameManager.instance.SetCurrentVehicle(GetComponent<Vehicle>());

            foreach (Camera cam in GetComponentsInChildren<Camera>(true))
            {
                Debug.Log("Enabling camera: " + cam.name, this);
                cam.gameObject.SetActive(true);
            }

            Debug.Log("Cameras enabled", this);
        }
    }
}
