using UnityEngine;
using TMPro;

public class SummaryUI : MonoBehaviour
{
    public static SummaryUI Instance;

    [Header("Text References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI modeText;

    private void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    // เพิ่ม string titleMessage มารับค่าสาเหตุการจบเกม
    public void Show(int finalScore, bool isNewBest, GameMode mode, string titleMessage)
    {
        gameObject.SetActive(true);

        titleText.text = titleMessage; // แสดงข้อความตามที่ GameManager ส่งมา
        finalScoreText.text = finalScore.ToString();
        modeText.text = mode == GameMode.Timed ? "Classic Mode" : "Arcade Mode";

        // เรียกดึงค่า Best Score โดยระบุ Mode ให้ ScoreManager รู้ด้วย
        bestScoreText.text = isNewBest
            ? "NEW BEST!"
            : "BEST " + ScoreManager.Instance.GetBestScore(mode);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}