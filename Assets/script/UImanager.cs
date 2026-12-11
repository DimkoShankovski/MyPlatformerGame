using UnityEngine;
using TMPro;

public class UImanager : MonoBehaviour
{
    public stats playerStats;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text livesText;

    private void Start()
    {
        if (playerStats == null)
        {
            playerStats = FindFirstObjectByType<stats>();
        }

        UpdateUI();
    }

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (playerStats == null) return;

        if (scoreText != null)
        {
            scoreText.text = "Score: " + playerStats.score;
        }

        if (timerText != null)
        {
            timerText.text = "Timer: " + playerStats.timer.ToString("F1");
        }

        if (livesText != null)
        {
            livesText.text = "Lives: " + Mathf.Max(0, playerStats.health);
        }
    }
}
