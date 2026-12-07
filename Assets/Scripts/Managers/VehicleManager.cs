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

        Debug.Log("VehicleManager Cars initialized " + cars.Count);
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
            car.rigidbody.position = state.position;
            car.rigidbody.rotation = state.rotation;
            car.rigidbody.linearVelocity = state.linearVelocity;
            car.rigidbody.angularVelocity = state.angularVelocity;
        }
    }

    public void AssignVehicle(Peer peer)
    {
        Debug.Log("[VehicleManager] Assigning vehicle to " + peer.nickname);
        Car car = cars.Find(c => c.isNPCControlled == true || c.isParked == true);

        if(!car)
        {
            Debug.LogWarning("[VehicleManager] No available vehicle to assign to " + peer.nickname);
            return;
        }

        Debug.Log("[VehicleManager] Assigning vehicle " + car.ID);

        //NetworkManager.instance.Send(p, "VEHICLE_ASSIGNED " + JsonUtility.ToJson(new VehicleDriver(car.ID, p.nickname)));
        NetworkManager.instance.Broadcast("VEHICLE_ASSIGNED " + JsonUtility.ToJson(new VehicleDriver(car.ID, peer.nickname)));
        GameManager.instance.SetCurrentVehicle(new VehicleDriver(car.ID, peer.nickname));
    }
}
