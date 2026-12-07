using System.Collections;
using UnityEngine;

public class Vehicle :MonoBehaviour
{
    public Camera camera;
    public Camera mapCamera;

    public int ID { get; private set; } = -1;

    [SerializeField]
    private bool parked = false;
    public bool isParked { get { return parked; } }

    [SerializeField]
    private bool NPCControlled = true;
    public bool isNPCControlled { get { return NPCControlled; } }

    public string driver { get; private set; } = "";

    [SerializeField]
    private float speed;
    [SerializeField]
    private float steerSpeed;

    public float Speed { get { return speed; } }
    public float SteerSpeed { get { return steerSpeed; } }

    private Vector3 lastPosition;
    private Quaternion lastRotation;
    private Vector3 lastLinearVelocity;
    private Vector3 lastAngularVelocity;

    public Rigidbody rigidbody;

    private bool shouldUpdate = false;

    IEnumerator Start()
    {
        lastPosition = transform.position;
        lastRotation = transform.rotation;
        lastLinearVelocity = rigidbody.linearVelocity;
        lastAngularVelocity = rigidbody.angularVelocity;

        yield return new WaitForSeconds(5f);
        shouldUpdate = true;
    }

    public void Initialize(int newID)
    {
        ID = newID;
    }

    private void Update()
    {
        if (ID == -1 || !shouldUpdate) { return; }

        if ((GameManager.instance.currentVehicle == this) || (NPCControlled && NetworkManager.instance.isServer))
        {
            //if ((transform.position != lastPosition) || (transform.rotation != lastRotation))// || (rigidbody.linearVelocity != lastLinearVelocity) || (rigidbody.angularVelocity != lastAngularVelocity))
            if ((transform.position - lastPosition).magnitude > 0.01f || (transform.rotation.eulerAngles - lastRotation.eulerAngles).magnitude > 0.01f)
            {
                //Debug.Log("Vehicle Update " + ID);
                NetworkManager.instance.Broadcast($"VEHICLE_UPDATE {JsonUtility.ToJson(new VehicleState(ID, transform.position, transform.rotation, rigidbody.linearVelocity, rigidbody.angularVelocity))}");
            }
        }

        lastPosition = transform.position;
        lastRotation = transform.rotation;
        lastLinearVelocity = rigidbody.linearVelocity;
        lastAngularVelocity = rigidbody.angularVelocity;
    }

    public void PlayStartAnim()
    {

    }

    public void PlayerControlled(string playerNickname)
    {
        driver = playerNickname;
        NPCControlled = false;
        parked = false;
    }
}
