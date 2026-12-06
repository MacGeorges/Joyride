using UnityEngine;
using System.Collections.Generic;

public class VehicleManager : MonoBehaviour
{
    [SerializeField]
    private Transform VehicleRoot;
    public List<Car> cars { get; private set; } = new List<Car>();

    public static VehicleManager instance { get; private set; }

    void Awake()
    {
        instance = this;


        for (int i = 0; i < VehicleRoot.childCount; ++i)
        {
            Car vehicle = VehicleRoot.GetChild(i).GetComponent<Car>();
            if (vehicle != null)
            {
                cars.Add(vehicle);
                vehicle.Initialize(i);
            }
        }
    }

    public void UpdateVehicleState(VehicleState state)
    {
        if (state.ID < 0 || state.ID >= cars.Count)
        {
            Debug.LogWarning($"[VehiculeManager] Invalid vehicle ID: {state.ID}");
            return;
        }

        if(cars[state.ID] != GameManager.instance.currentVehicle)
        {
            Car car = cars[state.ID];
            car.transform.position = state.position;
            car.transform.rotation = state.rotation;
            car.rigidbody.linearVelocity = state.linearVelocity;
            car.rigidbody.angularVelocity = state.angularVelocity;
        }
    }

    public void AssignVehicle(Peer p)
    {
        Car car = cars.Find(c => c.isPNJControlled == true || c.isParked == true);

        NetworkManager.instance.Send(p, "VEHICLE_ASSIGNED " + car.ID);
    }
}
