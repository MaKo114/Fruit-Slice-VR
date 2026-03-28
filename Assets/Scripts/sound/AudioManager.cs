using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;


    [Header("Background Music")]
    public AudioClip menuBGM;              // เพลงตอนอยู่ Menu
    public AudioClip gameBGM;              // เพลงตอนเล่นเกม
    [Range(0f, 1f)] public float bgmVolume = 0.5f;

    [Header("Countdown Sounds")]
    public AudioClip countdownTickSound;
    public AudioClip countdownGoSound;

    [Header("Spawn Sounds")]
    public AudioClip[] fruitLaunchSounds;

    [Header("Slice Sounds")]
    public AudioClip[] fruitSliceSounds;
    public AudioClip bombExplodeSound;
    public AudioClip iceSliceSound;

    [Header("Sword Sounds")]
    public AudioClip[] swipeSounds;

    [Header("Game Sounds")]
    public AudioClip gameStartSound;
    public AudioClip gameOverSound;

    [Header("UI Sounds")]
    public AudioClip buttonSliceSound;

    private AudioSource audioSource;
    private AudioSource bgmSource;

    private void Awake()
    {
        Instance = this;
        AudioSource[] sources = GetComponents<AudioSource>();
        audioSource = sources[0];

        // สร้าง AudioSource ที่สองสำหรับ BGM ถ้ายังไม่มี
        bgmSource = sources.Length > 1 ? sources[1] : gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;
        bgmSource.playOnAwake = false;
    }

    private void Start()
    {
        PlayMenuBGM();
    }

    // ──────────────── BGM ────────────────

    /// <summary>Plays the menu background music on loop.</summary>
    public void PlayMenuBGM()
    {
        PlayBGM(menuBGM);
    }

    /// <summary>Plays the in-game background music on loop.</summary>
    public void PlayGameBGM()
    {
        PlayBGM(gameBGM);
    }

    /// <summary>Stops background music immediately.</summary>
    public void StopBGM()
    {
        bgmSource.Stop();
    }

    /// <summary>Sets BGM volume at runtime.</summary>
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        bgmSource.volume = bgmVolume;
    }

    private void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource.clip == clip) return;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    // ──────────────── SFX ────────────────

    /// <summary>Plays a random fruit slice sound.</summary>
    public void PlayFruitSlice() => PlayRandom(fruitSliceSounds);

    public void PlayBombExplode() { if (bombExplodeSound != null) audioSource.PlayOneShot(bombExplodeSound); }

    public void PlayIceSlice() { if (iceSliceSound != null) audioSource.PlayOneShot(iceSliceSound); }

    /// <summary>Plays a random sword swipe sound.</summary>
    public void PlaySwipe() => PlayRandom(swipeSounds);

    public void PlayGameStart() { if (gameStartSound != null) audioSource.PlayOneShot(gameStartSound); }

    public void PlayGameOver() { if (gameOverSound != null) audioSource.PlayOneShot(gameOverSound); }

    /// <summary>Plays the tick sound for countdown numbers (3, 2, 1).</summary>
    public void PlayCountdownTick()
    {
        if (countdownTickSound != null)
            audioSource.PlayOneShot(countdownTickSound);
    }

    /// <summary>Plays the GO sound at the end of countdown.</summary>
    public void PlayCountdownGo()
    {
        if (countdownGoSound != null)
            audioSource.PlayOneShot(countdownGoSound);
    }

    /// <summary>Plays a random fruit launch sound.</summary>
    public void PlayFruitLaunch() => PlayRandom(fruitLaunchSounds);

    /// <summary>Plays sound when a UI button is slashed.</summary>
    public void PlayButtonSlice()
    {
        if (buttonSliceSound != null)
            audioSource.PlayOneShot(buttonSliceSound);
    }

    private void PlayRandom(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        audioSource.PlayOneShot(clips[Random.Range(0, clips.Length)]);
    }
}
