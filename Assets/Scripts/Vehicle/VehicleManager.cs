using UnityEngine;
using System.Collections.Generic;

public class VehicleManager : MonoBehaviour
{
    [SerializeField]
    private Transform VehicleRoot;
    [SerializeField]
    private List<Vehicle> vehicles = new List<Vehicle>();

    public static VehicleManager instance { get; private set; }

    void Awake()
    {
        instance = this;


        for (int i = 0; i < VehicleRoot.childCount; ++i)
        {
            Vehicle vehicle = VehicleRoot.GetChild(i).GetComponent<Vehicle>();
            if (vehicle != null)
            {
                vehicles.Add(vehicle);
                vehicle.Initialize(i);
            }
        }
    }

    public void UpdateVehicleState(VehicleState state)
    {
        if (state.ID < 0 || state.ID >= vehicles.Count)
        {
            Debug.LogWarning($"[VehiculeManager] Invalid vehicle ID: {state.ID}");
            return;
        }

        if(vehicles[state.ID] != GameManager.instance.currentVehicle)
        {
            Vehicle vehicle = vehicles[state.ID];
            vehicle.transform.position = state.position;
            vehicle.transform.rotation = state.rotation;
            vehicle.rigidbody.linearVelocity = state.linearVelocity;
            vehicle.rigidbody.angularVelocity = state.angularVelocity;
        }
    }
}
