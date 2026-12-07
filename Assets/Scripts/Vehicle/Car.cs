using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Car : Vehicle
{
    [SerializeField]
    private bool PNJControlled = false;

    public bool isPNJControlled { get { return PNJControlled; } }

    [SerializeField]
    private bool parked = false;
    public bool isParked { get { return parked; } }

    [SerializeField]
    private Transform bodiesRoot;

    [SerializeField]
    private List<Transform> parkedExcluded;

    [SerializeField]
    private List<Transform> turningWheels;

    public void Initialize(bool isParked = false)
    {
        parked = isParked;

        List<Transform> bodiesList = new List<Transform>();

        foreach (Transform body in bodiesRoot)
        {
            if(isParked && parkedExcluded.Contains(body))
            {
                continue;
            }

            bodiesList.Add(body);
        }

        bodiesList[Random.Range(0, bodiesList.Count)].gameObject.SetActive(true);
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
