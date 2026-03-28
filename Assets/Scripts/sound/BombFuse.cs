using UnityEngine;

public class BombFuse : MonoBehaviour
{
    [Tooltip("Looping fuse sound played while bomb is in the air.")]
    public AudioClip fuseSound;

    [Range(0f, 1f)]
    public float fuseVolume = 0.8f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = fuseSound;
        audioSource.loop = true;
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 0.5f;
        audioSource.maxDistance = 5f;
        audioSource.volume = fuseVolume;
        audioSource.Play();
    }


    /// <summary>Stops the fuse sound when bomb is destroyed.</summary>
    public void StopFuse()
    {
        audioSource.Stop();
    }
}
