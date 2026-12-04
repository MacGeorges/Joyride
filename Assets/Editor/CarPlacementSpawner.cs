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

        CarSpawnRoot carSpawnRoot = FindAnyObjectByType<CarSpawnRoot>();

        //Remove all existing Cars

        foreach (Transform child in carSpawnRoot.transform)
        {
            DestroyImmediate(child.gameObject);
        }

        foreach (CarSpawnLocation spawnLocation in spawnLocations)
        {
            if (Random.Range(0f, 1f) > 0.25f) { continue; }

            if (carPrefab != null)
            {
                Car carInstance = PrefabUtility.InstantiatePrefab(carPrefab) as Car;
                carInstance.transform.position = spawnLocation.transform.position;
                carInstance.transform.rotation = spawnLocation.transform.rotation;

                carInstance.transform.parent = carSpawnRoot.transform;

                carInstance.Initialize(!spawnLocation.name.StartsWith("Road_"));
            }
            else
            {
                Debug.LogError("Car prefab not found in Resources folder.");
            }
        }
    }
}
