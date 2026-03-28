using UnityEngine;
using TMPro;

public class LivesUI : MonoBehaviour
{
    public static LivesUI Instance;

    [Tooltip("X icons แต่ละตัว เรียงจากซ้ายไปขวา")]
    public TextMeshProUGUI[] heartIcons;

    private static readonly Color AliveColor = Color.white;
    private static readonly Color DeadColor = Color.red;

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>Updates X icons based on remaining lives.</summary>
    public void SetLives(int remainingLives)
    {
        for (int i = 0; i < heartIcons.Length; i++)
        {
            if (heartIcons[i] == null) continue;
            heartIcons[i].color = i < remainingLives ? AliveColor : DeadColor;
        }
    }
}
