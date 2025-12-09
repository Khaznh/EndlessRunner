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

    private int currentRoadIndex = 0;
    private int spawnPowerUpCounter = 5;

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

            if (currentRoadIndex >= spawnPowerUpCounter)
            {
                var roadSpawnItem = road.GetComponent<RoadSpawnItem>();
                if (roadSpawnItem != null)
                {
                    roadSpawnItem.SpawnItemInSpawnPoints(true);
                }
                currentRoadIndex = 0;
            } else
            {
                var roadSpawnItem = road.GetComponent<RoadSpawnItem>();
                if (roadSpawnItem != null)
                {
                    roadSpawnItem.SpawnItemInSpawnPoints(false);
                }
            }

                roads.Add(road);
            currentZ += roadLength;
            currentRoadIndex++;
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
            SpawnRoad(1, randomIndex);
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
