using UnityEngine;
using System.Collections;
using TMPro;

public enum GameMode
{
    Timed,   // จำกัดเวลา — หมดเวลาจบเกม
    Endless  // เก็บคะแนน — หมดชีวิตจบเกม
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int lastDisplayedSecond = -1;

    [Header("Game Settings")]
    public float gameTime = 90f;
    public GameMode currentMode = GameMode.Timed;
    public GameObject livesUI; // assign Canvas/lives ใน Inspector
    public SummaryUI summaryUI;

    [Header("UI References")]
    public GameObject startUI;
    public GameObject scoreUI;
    public GameObject modeSelectUI;
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI gameModeLabel;

    public bool isGameStarted = false;

    private float currentTime;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        isGameStarted = false;
        scoreUI.SetActive(false);           // เพิ่ม
        if (livesUI != null) livesUI.SetActive(false);
        ShowStartUI();
    }

    /// <summary>Called by mode select buttons — sets mode then starts game.</summary>
    public void SelectModeAndStart(int modeIndex)
    {
        summaryUI.Hide(); // ซ่อน summary ถ้าเล่นใหม่จากหน้านั้น
        currentMode = (GameMode)modeIndex;
        ScoreManager.Instance.ResetAll();
        StartCoroutine(StartCountdown());
    }

    /// <summary>Legacy entry point — starts game using currently selected mode.</summary>
    public void StartGame()
    {
        ScoreManager.Instance.ResetAll();
        StartCoroutine(StartCountdown());
    }

    private IEnumerator StartCountdown()
    {
        startUI.SetActive(false);
        if (modeSelectUI != null) modeSelectUI.SetActive(false);

        AudioManager.Instance.StopBGM();          // หยุด menu BGM ทันทีที่ฟันปุ่ม

        countdownText.gameObject.SetActive(true);
        countdownText.text = string.Empty;
        yield return new WaitForSeconds(1f);


        for (int i = 3; i >= 1; i--)
        {
            countdownText.text = i.ToString();
            AudioManager.Instance.PlayCountdownTick();
            yield return new WaitForSeconds(1f);
        }

        countdownText.text = "GO!";
        AudioManager.Instance.PlayCountdownGo();
        yield return new WaitForSeconds(0.5f);
        countdownText.gameObject.SetActive(false);

        isGameStarted = true;
        AudioManager.Instance.PlayGameStart();
        AudioManager.Instance.PlayGameBGM();
        scoreUI.SetActive(true);

        if (gameModeLabel != null)
            gameModeLabel.text = currentMode == GameMode.Timed ? "Classic" : "Arcade";


        if (currentMode == GameMode.Timed)
        {
            timerText.gameObject.SetActive(true);
            timerText.color = Color.white;
            currentTime = gameTime;
            UpdateTimerUI();
            StartCoroutine(GameTimer());
        }
        else
        {
            // Endless mode — hide timer, lives จะเป็นตัวกำหนดจบ
            if (timerText != null) timerText.gameObject.SetActive(false);
        }
        // ใน StartCountdown() หลัง isGameStarted = true
        if (currentMode == GameMode.Endless)
        {
            // แสดง lives UI
            if (livesUI != null) livesUI.SetActive(true);
        }
        else
        {
            if (livesUI != null) livesUI.SetActive(false);
        }

    }

    private IEnumerator GameTimer()
    {
        while (currentTime > 0 && isGameStarted)
        {
            currentTime -= Time.deltaTime;

            int currentSecond = Mathf.FloorToInt(currentTime);
            if (currentSecond != lastDisplayedSecond)
            {
                lastDisplayedSecond = currentSecond;
                UpdateTimerUI();
                if (currentTime <= 10f)
                    timerText.color = Color.red;
            }

            yield return null;
        }

        if (isGameStarted) GameOver();
    }

    /// <summary>Called when a fruit is missed (fell without being sliced).</summary>
    public void OnFruitMissed()
    {
        if (!isGameStarted) return;

        // Endless mode เท่านั้นที่หักชีวิตจากผลไม้หล่น
        if (currentMode == GameMode.Endless)
        {
            bool isDead = ScoreManager.Instance.LoseLife();
            if (isDead) GameOver();
        }
    }

    public void GameOver(string endReason = "Game Over!")
    {
        isGameStarted = false;
        AudioManager.Instance.PlayGameOver();
        AudioManager.Instance.PlayMenuBGM();
        scoreUI.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (livesUI != null) livesUI.SetActive(false);

        int finalScore = ScoreManager.Instance.GetScore();
        // ส่งโหมดปัจจุบันไปให้ ScoreManager เพื่อแยกเซฟคะแนน
        bool isNewBest = ScoreManager.Instance.TrySaveBestScore(currentMode);

        // ส่ง endReason ไปที่ SummaryUI
        summaryUI.Show(finalScore, isNewBest, currentMode, endReason);

        // --- ส่วนที่เพิ่มเข้ามา: เรียกปุ่ม Start กลับมาให้ฟันใหม่ ---
        startUI.SetActive(true);
        foreach (Transform child in startUI.transform)
        {
            child.gameObject.SetActive(true); // เสกปุ่มลูกๆ ที่ถูกฟันทำลายไปกลับมา
        }
    }

    private void ShowStartUI()
    {
        // Enable ปุ่มลูกทุกอันก่อน แล้วค่อย show parent
        foreach (Transform child in startUI.transform)
        {
            child.gameObject.SetActive(true);
        }

        startUI.SetActive(true);
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    /// <summary>Called when player slices a bomb. Deducts a life in Endless mode, instant GameOver in Timed mode.</summary>
    public void OnBombHit()
    {
        if (!isGameStarted) return;

        if (currentMode == GameMode.Endless)
        {
            bool isDead = ScoreManager.Instance.LoseLife();
            if (isDead) GameOver();
        }
        else
        {
            AudioManager.Instance.PlayGameOver();
            GameOver();
        }
    }
    /// <summary>Hides the menu UI and re-enables all child buttons for next time.</summary>
    public void HideStartUI()
    {
        startUI.SetActive(false);
    }

    


}
