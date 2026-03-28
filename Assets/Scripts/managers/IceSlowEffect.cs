using UnityEngine;
using System.Collections;

public class IceSlowEffect : MonoBehaviour
{
    public static IceSlowEffect Instance;

    public GameObject frostOverlay;        // assign FrostOverlay Quad ใน Inspector
    public GameObject iceBombEffectPrefab;

    private const float SlowTimeScale = 0.2f;
    private const float EffectDuration = 4f;

    private Coroutine activeCoroutine;

    private void Awake()
    {
        Instance = this;
        frostOverlay.SetActive(false);
    }

    /// <summary>Triggers slow motion and frost overlay when ice fruit is sliced.</summary>
    public void TriggerIceEffect(Vector3 position)
    {
        if (iceBombEffectPrefab != null)
        {
            GameObject fx = Instantiate(iceBombEffectPrefab, position, Quaternion.identity);
            Destroy(fx, 3f);
        }

        if (activeCoroutine != null) StopCoroutine(activeCoroutine);
        activeCoroutine = StartCoroutine(IceCameraEffect());
    }

    private IEnumerator IceCameraEffect()
    {
        frostOverlay.SetActive(true);
        Time.timeScale = SlowTimeScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        yield return new WaitForSecondsRealtime(EffectDuration);

        frostOverlay.SetActive(false);
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }
}
