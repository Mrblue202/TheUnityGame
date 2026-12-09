using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Win Condition")]
    public string enemyTag = "Enemy";
    private bool hasWon = false;

    [Header("Win Popup UI")]
    public GameObject winScreen;
    public TMP_Text winTitleText;
    public TMP_Text yourTimeText;
    public TMP_Text yourScoreText;
    public TMP_Text top10ListText;

    void Start()
    {
        if (winScreen != null)
        {
            winScreen.SetActive(false);
        }
    }

    void Update()
    {
        if (hasWon) return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        if (enemies.Length == 0)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        hasWon = true;
        Debug.Log("You Win!");

        float clearTime = 0f;
        int finalScore = 0;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.FinalizeScore(true);
            clearTime = ScoreManager.Instance.ElapsedTime;
            finalScore = ScoreManager.Instance.CurrentScore;
        }

        PopulateWinUI(clearTime, finalScore);

        if (winScreen != null)
        {
            winScreen.SetActive(true);
        }
    }

    private void PopulateWinUI(float clearTime, int finalScore)
    {
        if (winTitleText != null)
        {
            winTitleText.text = "YOU WIN!";
        }

        if (yourTimeText != null)
        {
            yourTimeText.text = $"Time: {FormatTime(clearTime)}";
        }

        if (yourScoreText != null)
        {
            yourScoreText.text = $"Score: {finalScore}";
        }

        if (top10ListText != null)
        {
            top10ListText.text = BuildTop10String();
        }
    }

    private string BuildTop10String()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("TOP 10");

        if (ScoreHolder.Instance == null || ScoreHolder.Instance.Top10.Count == 0)
        {
            sb.AppendLine("No runs recorded yet.");
            return sb.ToString();
        }

        List<ScoreHolder.ScoreEntry> entries = ScoreHolder.Instance.Top10;
        int count = Mathf.Min(10, entries.Count);

        for (int i = 0; i < count; i++)
        {
            ScoreHolder.ScoreEntry entry = entries[i];
            sb.AppendLine($"{i + 1}. {entry.score} pts  -  {FormatTime(entry.clearTime)}");
        }

        return sb.ToString();
    }

    private string FormatTime(float seconds)
    {
        int mins = Mathf.FloorToInt(seconds / 60f);
        float secs = seconds % 60f;
        return $"{mins:00}:{secs:00.00}";
    }
    public static GameManager Instance { get; private set; }
    private int aliveEnemies = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RegisterEnemy()
    {
        aliveEnemies++;
    }

    public void UnregisterEnemy()
    {
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
        if (!hasWon && aliveEnemies == 0)
        {
            WinGame();
        }
    }
}