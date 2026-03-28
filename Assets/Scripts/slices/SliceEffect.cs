using UnityEngine;

public class SliceEffect : MonoBehaviour
{
    [Header("Fruit Effect")]
    public GameObject fruitSliceEffectPrefab;

    [Header("Bomb Effect")]
    public GameObject bombFuseEffectPrefab;
    public GameObject bombExplosionEffectPrefab;

    private const float EffectLifetime = 2f;

    /// <summary>Spawns fruit slice effect at the given position.</summary>
    public void PlayFruitEffect(Vector3 position)
    {
        if (fruitSliceEffectPrefab == null) return;
        GameObject fx = Instantiate(fruitSliceEffectPrefab, position, Quaternion.identity);
        Destroy(fx, EffectLifetime);
    }

    /// <summary>Spawns bomb fuse spark then explosion effect at the given position.</summary>
    public void PlayBombEffect(Vector3 position)
    {
        if (bombFuseEffectPrefab != null)
        {
            GameObject fuse = Instantiate(bombFuseEffectPrefab, position, Quaternion.identity);
            Destroy(fuse, EffectLifetime);
        }

        if (bombExplosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(bombExplosionEffectPrefab, position, Quaternion.identity);
            Destroy(explosion, EffectLifetime);
        }
    }
}
