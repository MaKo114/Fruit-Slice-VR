using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    // ลบ private const string BestScoreKey = "BestScore"; ออกไปเลย 
    // เพราะเราจะแยก Key ตามโหมดในฟังก์ชันแทนครับ

    public TextMeshProUGUI scoreText;

    private const int MaxLives = 3;

    int score = 0;
    int lives = MaxLives;

    void Awake()
    {
        Instance = this;
    }

    // --- 🛠️ ส่วนที่แก้ไข: รับค่า GameMode เข้ามาเพื่อแยกเซฟ ---

    /// <summary>Returns best score based on game mode.</summary>
    public int GetBestScore(GameMode mode)
    {
        // ถ้าเป็น Timed ให้ใช้กล่องชื่อ "BestScore_Timed" ถ้าไม่ใช่ให้ใช้ "BestScore_Endless"
        string saveKey = mode == GameMode.Timed ? "BestScore_Timed" : "BestScore_Endless";
        return PlayerPrefs.GetInt(saveKey, 0);
    }

    public bool TrySaveBestScore(GameMode mode)
    {
        int best = GetBestScore(mode);
        if (score > best)
        {
            string saveKey = mode == GameMode.Timed ? "BestScore_Timed" : "BestScore_Endless";
            PlayerPrefs.SetInt(saveKey, score);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    // -----------------------------------------------------

    /// <summary>Adds score points and updates the UI.</summary>
    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score\n" + score;
    }

    /// <summary>Returns the current score.</summary>
    public int GetScore() => score;

    /// <summary>Deducts one life. Returns true if game should end.</summary>
    public bool LoseLife()
    {
        lives = Mathf.Max(0, lives - 1);
        UpdateLivesUI();
        return lives <= 0;
    }

    public void ResetAll()
    {
        score = 0;
        lives = MaxLives;
        scoreText.text = "Score\n0";
        UpdateLivesUI();
    }


    private void UpdateLivesUI()
    {
        LivesUI.Instance?.SetLives(lives);
    }

}