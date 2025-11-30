using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RoadManager : MonoBehaviour
{
    //[SerializeField] private GameObject roadPrefaps;
    [SerializeField] private List<GameObject> roads = new();

    [SerializeField] private List<GameObject> roadCanBeSpawn = new();

    private float currentZ = 0;
    private float roadLength = 30f;
    private float zRoadOffSet = 30f;
    private float spawnDis = 90f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnAtBeginning();
    }

    // Update is called once per frame
    void Update()
    {
        SpawnRoadForPlayerDuringGP();
        DeleteRoadOutRange();
    }

    private void SpawnAtBeginning()
    {
        SpawnRoad(2,0);
    }

    private void SpawnRoad(int numberOfRoad, int roadIndex)
    {
        for (int i = 0; i < numberOfRoad; i++)
        {
            GameObject road = PoolingObject.Instance.GetObjectInPool(roadCanBeSpawn[roadIndex]);
            road.transform.position = new Vector3(0, 0, currentZ);
            road.transform.rotation = Quaternion.Euler(-90, 0, 0);
            roads.Add(road);
            currentZ += roadLength;
        }
    }

    private void SpawnRoadForPlayerDuringGP()
    {
        float playerZ = PlayerManager.Instance.player.transform.position.z;

        if (currentZ - playerZ < spawnDis)
        {
            int randomIndex = Random.Range(1, roadCanBeSpawn.Count);
            SpawnRoad(1, randomIndex);
            randomIndex = Random.Range(1, roadCanBeSpawn.Count);
        }
    }

    private void DeleteRoadOutRange()
    {
        float playerZ = PlayerManager.Instance.player.transform.position.z;

        roads.RemoveAll(road => road == null);

        for (int i = 0; i < roads.Count; i++)
        {
            if (playerZ - roads[i].transform.position.z >= zRoadOffSet)
            {
                PoolingObject.Instance.ReturnToPool(roads[i]);
                roads[i] = null;
            }
        }
    }
}
