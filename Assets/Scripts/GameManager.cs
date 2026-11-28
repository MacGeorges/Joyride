using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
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

    public void SetCurrentVehicle(Vehicle newVehicle)
    {
        if(currentVehicle)
        {
            currentVehicle.camera.enabled = false;
        }
        
        currentVehicle = newVehicle;

        currentVehicle.camera.enabled = true;
    }

    public void Input(InputAction.CallbackContext context)
    {
        forwardBackward = context.action.ReadValue<Vector2>().y;
        leftRight = context.action.ReadValue<Vector2>().x;
    }

    private void Update()
    {
        if(currentVehicle)
        {
            currentVehicle.transform.Translate(new Vector3(forwardBackward * currentVehicle.speed, 0, 0), Space.Self);
            currentVehicle.transform.Rotate(new Vector3(0, leftRight * currentVehicle.speed, 0), Space.Self);
        }
    }
}
