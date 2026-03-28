using UnityEngine;
using System.Collections;

public class SpawnObj : MonoBehaviour
{

    private enum SpawnPattern { Single, Double, Wave, BombRush, Triple, Fan, Surge }
    private const int PatternCount = 7;

    [Header("Difficulty Scaling")]
    [Tooltip("Minimum spawn interval at max difficulty.")]
    public float minSpawnInterval = 0.8f;

    [Tooltip("Seconds until reaching minimum spawn interval.")]
    public float difficultyRampTime = 60f;

    private float elapsedTime = 0f;

    [Header("Fruit & Bomb Prefabs")]
    public GameObject[] normalFruits;
    public GameObject[] iceFruits;
    public GameObject bombPrefab;

    [Range(0f, 1f), Tooltip("Probability of spawning an ice fruit instead of a normal one.")]
    public float iceFruitChance = 0.1f;

    [Tooltip("Gravity scale applied to each fruit Rigidbody. Lower = falls slower.")]
    public float fruitGravityScale = 0.5f;

    [Tooltip("Linear drag on each fruit. Slows arc movement.")]
    public float fruitLinearDrag = 0.5f;

    [Header("Spawn Settings")]
    [Tooltip("Seconds between each pattern.")]
    public float spawnInterval = 2f;

    [Tooltip("Horizontal spread for multi-fruit patterns.")]
    public float horizontalSpread = 0.4f;

    [Tooltip("Upward launch force applied to each fruit.")]
    public float launchForceY = 5f;

    [Tooltip("Max random horizontal force on each fruit.")]
    public float launchForceXRange = 0.5f;


    void Start()
    {
        StartCoroutine(PatternLoop());
    }

    IEnumerator PatternLoop()
    {
        while (true)
        {
            if (GameManager.Instance.isGameStarted)
            {
                elapsedTime += spawnInterval;
                float t = Mathf.Clamp01(elapsedTime / difficultyRampTime);
                float currentInterval = Mathf.Lerp(spawnInterval, minSpawnInterval, t);

                SpawnPattern pattern = (SpawnPattern)Random.Range(0, PatternCount);
                yield return StartCoroutine(ExecutePattern(pattern));
                yield return new WaitForSeconds(currentInterval);
            }
            else
            {
                elapsedTime = 0f;
                yield return new WaitForSeconds(spawnInterval);
            }
        }
    }

    IEnumerator ExecutePattern(SpawnPattern pattern)
    {
        switch (pattern)
        {
            case SpawnPattern.Single:
                yield return StartCoroutine(PatternSingle());
                break;
            case SpawnPattern.Double:
                yield return StartCoroutine(PatternDouble());
                break;
            case SpawnPattern.Wave:
                yield return StartCoroutine(PatternWave());
                break;
            case SpawnPattern.BombRush:
                yield return StartCoroutine(PatternBombRush());
                break;
            case SpawnPattern.Triple:
                yield return StartCoroutine(PatternTriple());
                break;
            case SpawnPattern.Fan:
                yield return StartCoroutine(PatternFan());
                break;
            case SpawnPattern.Surge:
                yield return StartCoroutine(PatternSurge());
                break;

        }
    }

    /// <summary>Spawns one random fruit straight up.</summary>
    IEnumerator PatternSingle()
    {
        LaunchFruit(transform.position);
        yield return null;
    }

    /// <summary>Spawns two fruits simultaneously to the left and right.</summary>
    IEnumerator PatternDouble()
    {
        Vector3 left = transform.position + Vector3.left * horizontalSpread;
        Vector3 right = transform.position + Vector3.right * horizontalSpread;
        LaunchFruit(left);
        LaunchFruit(right);
        yield return null;
    }

    /// <summary>Spawns three fruits simultaneously spread horizontally.</summary>
    IEnumerator PatternTriple()
    {
        LaunchFruit(transform.position + Vector3.left * horizontalSpread);
        LaunchFruit(transform.position);
        LaunchFruit(transform.position + Vector3.right * horizontalSpread);
        yield return null;
    }

    /// <summary>Spawns five fruits in a fan arc simultaneously.</summary>
    IEnumerator PatternFan()
    {
        int count = 5;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            Vector3 pos = transform.position + Vector3.right * Mathf.Lerp(-horizontalSpread * 2f, horizontalSpread * 2f, t);
            LaunchFruit(pos);
        }
        yield return null;
    }

    /// <summary>Spawns four fruits in rapid succession.</summary>
    IEnumerator PatternSurge()
    {
        for (int i = 0; i < 4; i++)
        {
            Vector3 pos = transform.position + Vector3.right * Random.Range(-horizontalSpread, horizontalSpread);
            LaunchFruit(pos);
            yield return new WaitForSeconds(0.15f);
        }
    }


    /// <summary>Spawns three fruits one after another in quick succession.</summary>
    IEnumerator PatternWave()
    {
        for (int i = 0; i < 3; i++)
        {
            Vector3 offset = transform.position + Vector3.right * Mathf.Lerp(-horizontalSpread, horizontalSpread, i / 2f);
            LaunchFruit(offset);
            yield return new WaitForSeconds(0.25f);
        }
    }

    IEnumerator PatternBombRush()
    {
        LaunchFruit(transform.position + Vector3.left * horizontalSpread);
        LaunchFruit(transform.position + Vector3.right * horizontalSpread);
        yield return new WaitForSeconds(0.4f);

        if (bombPrefab != null)
        {
            // ✅ random ซ้าย/กลาง/ขวา แทนที่จะกลางตลอด
            float randomX = Random.Range(-horizontalSpread, horizontalSpread);
            LaunchObject(bombPrefab, transform.position + Vector3.right * randomX);
        }
    }


    /// <summary>Instantiates a fruit at the given position, respecting ice fruit spawn chance.</summary>
    private void LaunchFruit(Vector3 position)
    {
        bool spawnIce = iceFruits != null && iceFruits.Length > 0
                        && Random.value < iceFruitChance;

        GameObject[] pool = spawnIce ? iceFruits : normalFruits;
        if (pool == null || pool.Length == 0) return;

        int index = Random.Range(0, pool.Length);
        LaunchObject(pool[index], position);
    }



    private void LaunchObject(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;

        GameObject obj = FruitPool.Instance.Get(prefab, position, Quaternion.identity);

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.linearDamping = fruitLinearDrag;

            // ตั้งค่า gravity scale ผ่าน FruitGravity component
            FruitGravity fg = obj.GetComponent<FruitGravity>();
            if (fg == null) fg = obj.AddComponent<FruitGravity>();
            fg.gravityScale = fruitGravityScale;

            Vector3 force = new Vector3(
                Random.Range(-launchForceXRange, launchForceXRange),
                launchForceY,
                0f
            );
            rb.AddForce(force, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 3f, ForceMode.Impulse);
        }



        SliceableObject sliceable = obj.GetComponent<SliceableObject>();
        if (sliceable != null) sliceable.hasBeenSliced = false;

        PooledFruit pooled = obj.GetComponent<PooledFruit>();
        if (pooled != null) pooled.sourcePrefab = prefab;

        AudioManager.Instance.PlayFruitLaunch();
    }



}
