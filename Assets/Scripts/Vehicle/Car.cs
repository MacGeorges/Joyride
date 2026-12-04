using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Car : Vehicle
{
    [SerializeField]
    private bool PNJControlled = false;

    [SerializeField]
    private List<Transform> turningWheels;

    public void TurnWheels(float leftRight)
    {
        float turnAngle = leftRight * 45;

        foreach(Transform wheel in turningWheels)
        {
            wheel.localRotation = Quaternion.Euler(0, turnAngle, 0);
        }
    }
}
