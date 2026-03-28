using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

public class FruitPool : MonoBehaviour
{
    public static FruitPool Instance;

    [Tooltip("ขนาด pool เริ่มต้นต่อ prefab หนึ่งชนิด")]
    public int defaultPoolSize = 5;

    private Dictionary<GameObject, ObjectPool<GameObject>> pools = new();

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>Returns a fruit from the pool at the given position.</summary>
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        var pool = GetOrCreatePool(prefab);
        GameObject obj = pool.Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    /// <summary>Returns a fruit back to its pool.</summary>
    public void Release(GameObject prefab, GameObject obj)
    {
        if (!pools.ContainsKey(prefab))
        {
            Destroy(obj);
            return;
        }
        obj.SetActive(false);
        pools[prefab].Release(obj);
    }

    private ObjectPool<GameObject> GetOrCreatePool(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = new ObjectPool<GameObject>(
                createFunc: () => Instantiate(prefab),
                actionOnGet: obj => obj.SetActive(true),
                actionOnRelease: obj => obj.SetActive(false),
                actionOnDestroy: obj => Destroy(obj),
                defaultCapacity: defaultPoolSize
            );
            pools[prefab] = pool;
        }
        return pool;
    }
}
