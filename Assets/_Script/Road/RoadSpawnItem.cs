using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoadSpawnItem : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefap;
    [SerializeField] private List<GameObject> powerUpPrefapList;

    private Transform[] spawnPointList;

    private void OnEnable()
    {
        spawnPointList = transform.Find("SpawnTransform").GetComponentsInChildren<Transform>().Skip(1).ToArray();
    }

    private void OnDisable()
    {
        ReturnAllCoinUnCollected();
    }

    private void ReturnAllCoinUnCollected()
    {
        foreach (Transform spawnPoint in spawnPointList)
        {
            if (spawnPoint.childCount >= 1)
            {
                PoolingObject.Instance.ReturnToPool(spawnPoint.GetChild(0).gameObject);
            }
        }
    }

    public void SpawnItemInSpawnPoints(bool isHavePowerUp)
    {
        if (isHavePowerUp)
        {

            for (int i = 0; i < spawnPointList.Length; i++)
            {
                if (i == 0)
                {
                    int randomIndex = Random.Range(0, powerUpPrefapList.Count);
                    var powerUp = PoolingObject.Instance.GetObjectInPool(powerUpPrefapList[randomIndex]);
                    powerUp.transform.parent = spawnPointList[i].transform;
                    powerUp.transform.position = spawnPointList[i].position;
                    continue;
                }

                var coin = PoolingObject.Instance.GetObjectInPool(coinPrefap);
                coin.transform.parent = spawnPointList[i].transform;
                coin.transform.position = spawnPointList[i].position;
            }
        } else
        {
            for (int i = 0; i < spawnPointList.Length; i++)
            {
                var coin = PoolingObject.Instance.GetObjectInPool(coinPrefap);
                coin.transform.parent = spawnPointList[i].transform;
                coin.transform.position = spawnPointList[i].position;
            }
        }
    }
}
