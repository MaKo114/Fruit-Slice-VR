using UnityEngine;

public class PooledFruit : MonoBehaviour
{
    public GameObject sourcePrefab;

    /// <summary>Returns this fruit to its pool.</summary>
    public void ReturnToPool()
    {
        FruitPool.Instance.Release(sourcePrefab, gameObject);
    }
}
