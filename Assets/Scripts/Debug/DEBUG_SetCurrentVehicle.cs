using UnityEngine;

[RequireComponent(typeof(Vehicle))]
public class DEBUG_SetCurrentVehicle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.instance.SetCurrentVehicle(GetComponent<Vehicle>());
    }
}
