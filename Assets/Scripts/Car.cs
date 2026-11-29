using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Car : Vehicle
{
    [SerializeField]
    private List<Transform> turningWheels;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnWheels(float leftRight)
    {
        float turnAngle = leftRight * 45;

        foreach(Transform wheel in turningWheels)
        {
            wheel.localRotation = Quaternion.Euler(0, turnAngle, 0);
        }
    }
}
