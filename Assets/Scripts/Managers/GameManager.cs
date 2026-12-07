using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private SessionParameters sessionParameters;

    public SessionParameters SessionParameters
    {
        get
        {
            return sessionParameters;
        }
    }

    [SerializeField]
    private InputActionAsset actionMap;

    public Vehicle currentVehicle { get; private set; }

    public static GameManager instance { get; private set; }

    private float forwardBackward;
    private float leftRight;

    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        NetworkManager.instance.Initialize(sessionParameters);
    }

    public void SetCurrentVehicle(VehicleDriver newVehicle)
    {
        Vehicle vehicle = VehicleManager.instance.cars[newVehicle.vehicleID];

        if (newVehicle.nickname == GameManager.instance.sessionParameters.PlayerNickname)
        {
            if (currentVehicle)
            {
                currentVehicle.camera.gameObject.SetActive(false);
                currentVehicle.mapCamera.gameObject.SetActive(false);
            }

            currentVehicle = vehicle;

            currentVehicle.camera.gameObject.SetActive(true);
            currentVehicle.mapCamera.gameObject.SetActive(true);
        }

        vehicle.PlayerControlled(newVehicle.nickname);

        Debug.Log("Vehicle set! ", currentVehicle.gameObject);
    }

    public void Input(InputAction.CallbackContext context)
    {
        forwardBackward = context.action.ReadValue<Vector2>().y;
        leftRight = context.action.ReadValue<Vector2>().x;
    }

    private void FixedUpdate()
    {
        if(currentVehicle)
        {
            Vector3 forward = currentVehicle.rigidbody.rotation * Vector3.right;
            Vector3 velocity = forward * (forwardBackward * currentVehicle.Speed);
            velocity.y = currentVehicle.rigidbody.linearVelocity.y;
            currentVehicle.rigidbody.linearVelocity = velocity;

            float goingForward = forwardBackward > 0? 1 : -1;

            currentVehicle.GetComponent<Car>()?.TurnWheels(leftRight);

            if (forwardBackward != 0)
            {
                Quaternion turn = Quaternion.Euler(0, leftRight * currentVehicle.SteerSpeed * goingForward, 0);
                currentVehicle.rigidbody.MoveRotation(currentVehicle.rigidbody.rotation * turn);
            }
        }
    }
}
