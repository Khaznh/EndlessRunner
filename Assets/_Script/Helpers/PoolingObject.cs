using System.Collections.Generic;
using UnityEngine;

public class PoolingObject : Singleton<PoolingObject>
{
    public List<ObjectPool> pools = new();

    public GameObject GetObjectInPool(GameObject go)
    {
        var pool = pools.Find(objectPool => objectPool.model == go);

        if (pool == null)
        {
            pool = new ObjectPool(go);
            pools.Add(pool);
        }

        return pool.Get();
    }

    public void ReturnToPool(GameObject go)
    {
        go.SetActive(false);
        go.transform.SetParent(null);
    }
}

public class ObjectPool
{
    public GameObject model;
    public List<GameObject> pool;

    public ObjectPool(GameObject model)
    {
        this.model = model;
        pool = new List<GameObject>();
    }

    public GameObject Get()
    {
        var itemInPool = pool.Find(go => !go.activeInHierarchy);

        if (itemInPool == null)
        {
            itemInPool = GameObject.Instantiate(model, Vector3.zero, Quaternion.identity);
            itemInPool.SetActive(false);
            pool.Add(itemInPool);
        }

        itemInPool.SetActive(true);
        return itemInPool;
    }
}
