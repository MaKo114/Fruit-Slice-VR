using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        GameObject root = other.transform.root.gameObject;
        if (root.CompareTag("fruit") || root.CompareTag("bomb") || root.CompareTag("icefruit"))
        {
            PooledFruit pooled = root.GetComponent<PooledFruit>();
            if (pooled != null)
                pooled.ReturnToPool();
            else
                Destroy(root);
        }
    }
}
