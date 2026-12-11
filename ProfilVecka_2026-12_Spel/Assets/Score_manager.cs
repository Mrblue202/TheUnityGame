using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Kill Points & Fast Streak")]
    public int basePointsPerKill = 100;
    public float fastKillWindow = 2.5f;
    public float bonusPerFastKill = 0.5f;
    public float maxStreakMultiplier = 5.0f;

    [Header("Fast Win Speed Bonus (1s = HUGE Bonus!)")]
    public int fastClearBonus = 5000;
    public float fastClearWindowSeconds = 5f;
    public float zeroBonusTimeSeconds = 60f;

    [Header("Gameplay UI (Optional)")]
    public TMP_Text scoreText;
    public TMP_Text resultText;

    [Header("Save Key")]
    public string savePrefix = "Top10Score_";

    public int CurrentScore { get; private set; }
    public int LastSpeedBonus { get; private set; }
    public int Streak { get; private set; }
    public float Multiplier { get; private set; } = 1f;

    private float lastKillTime = -999f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ResetScore();
    }

    public void BindSceneUI(TMP_Text newScoreText, TMP_Text newResultText)
    {
        scoreText = newScoreText;
        resultText = newResultText;

        if (resultText != null)
        {
            resultText.text = "";
        }

        UpdateScoreUI();
    }

    public void ResetScore()
    {
        CurrentScore = 0;
        LastSpeedBonus = 0;
        Streak = 0;
        Multiplier = 1f;
        lastKillTime = -999f;

        if (resultText != null)
        {
            resultText.text = "";
        }

        UpdateScoreUI();
    }

    public void AddEnemyKill(int customPoints = -1)
    {
        float now = Time.time;

        if (Streak > 0 && (now - lastKillTime) <= fastKillWindow)
        {
            Streak++;
        }
        else
        {
            Streak = 1;
        }

        lastKillTime = now;
        Multiplier = Mathf.Min(maxStreakMultiplier, 1f + (Streak - 1) * bonusPerFastKill);

        int points = customPoints > 0 ? customPoints : basePointsPerKill;
        int gained = Mathf.Max(1, Mathf.RoundToInt(points * Multiplier));

        CurrentScore += gained;
        UpdateScoreUI();
    }

    public int ApplySpeedBonus(float clearTimeSeconds)
    {
        if (clearTimeSeconds <= fastClearWindowSeconds)
        {
            LastSpeedBonus = fastClearBonus;
        }
        else if (clearTimeSeconds >= zeroBonusTimeSeconds || zeroBonusTimeSeconds <= fastClearWindowSeconds)
        {
            LastSpeedBonus = 0;
        }
        else
        {
            float t = Mathf.Clamp01(
                (clearTimeSeconds - fastClearWindowSeconds) /
                (zeroBonusTimeSeconds - fastClearWindowSeconds)
            );
            LastSpeedBonus = Mathf.RoundToInt(Mathf.Lerp(fastClearBonus, 0f, t));
        }

        CurrentScore += LastSpeedBonus;
        UpdateScoreUI();
        return LastSpeedBonus;
    }

    public void SaveAndShowRank()
    {
        List<int> scores = LoadTop10();
        if (CurrentScore > 0)
        {
            scores.Add(CurrentScore);
        }
        scores.Sort((a, b) => b.CompareTo(a));

        int rank = CurrentScore > 0 ? scores.IndexOf(CurrentScore) + 1 : -1;
        bool inTopTen = rank >= 1 && rank <= 10;

        if (scores.Count > 10)
        {
            scores.RemoveRange(10, scores.Count - 10);
        }

        SaveTop10(scores);

        string msg = inTopTen
            ? $"#{rank} - Score: {CurrentScore} (+{LastSpeedBonus} Speed)"
            : $"No rank - Score: {CurrentScore} (+{LastSpeedBonus} Speed)";

        Debug.Log(msg);

        if (resultText != null)
        {
            resultText.text = msg;
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {CurrentScore}";
        }
    }

    public List<int> LoadTop10()
    {
        List<int> list = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            int val = PlayerPrefs.GetInt(savePrefix + i, 0);
            if (val > 0)
            {
                list.Add(val);
            }
        }
        list.Sort((a, b) => b.CompareTo(a));
        if (list.Count > 10)
        {
            list.RemoveRange(10, list.Count - 10);
        }
        return list;
    }

    public void SaveTop10(List<int> scores)
    {
        for (int i = 0; i < 10; i++)
        {
            int v = (i < scores.Count) ? scores[i] : 0;
            PlayerPrefs.SetInt(savePrefix + i, v);
        }
        PlayerPrefs.Save();
    }

    [ContextMenu("Clear Top 10")]
    public void ClearTop10()
    {
        for (int i = 0; i < 10; i++)
        {
            PlayerPrefs.DeleteKey(savePrefix + i);
        }
        PlayerPrefs.Save();
    }
}