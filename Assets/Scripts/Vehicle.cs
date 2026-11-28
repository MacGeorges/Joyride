using UnityEngine;

public class Vehicle :MonoBehaviour
{
    public Camera camera;

    [SerializeField]
    private float speed;
    [SerializeField]
    private float steerSpeed;

    public float Speed { get { return speed; } }
    public float SteerSpeed { get { return steerSpeed; } }

    public Rigidbody rigidbody;

    public void PlayStartAnim()
    {

    }
}
