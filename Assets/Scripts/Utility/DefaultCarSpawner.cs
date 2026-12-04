using UnityEngine;

public class DefaultCarSpawner : MonoBehaviour
{


    public static DefaultCarSpawner instance;

    private void Awake()
    {
        instance = this;
    }

}
