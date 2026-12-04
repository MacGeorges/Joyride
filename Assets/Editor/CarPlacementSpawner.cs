using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class CarPlacementSpawner : MonoBehaviour
{
    [MenuItem("Tools/Generate Cars")]
    static void Generate()
    {
        List<CarSpawnLocation> spawnLocations = new List<CarSpawnLocation>(FindObjectsByType<CarSpawnLocation>());

        Car carPrefab = AssetDatabase.LoadAssetAtPath<Car>("Assets/Prefabs/Car.prefab");

        foreach (CarSpawnLocation spawnLocation in spawnLocations)
        {
            if (carPrefab != null)
            {
                Car carInstance = PrefabUtility.InstantiatePrefab(carPrefab) as Car;
                carInstance.transform.position = spawnLocation.transform.position;
                carInstance.transform.rotation = spawnLocation.transform.rotation;
            }
            else
            {
                Debug.LogError("Car prefab not found in Resources folder.");
            }
        }
    }
}
