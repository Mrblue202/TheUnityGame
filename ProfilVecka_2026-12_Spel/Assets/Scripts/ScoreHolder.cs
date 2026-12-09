using System;
using System.Collections.Generic;
using UnityEngine;

public class ScoreHolder : MonoBehaviour
{
    public static ScoreHolder Instance { get; private set; }

    private const string BestScoreKey = "BestScore";
    private const string BestTimeKey = "BestClearTime";
    private const string Top10JsonKey = "Top10ScoresJson";
    private const int MaxTopEntries = 10;

    [Serializable]
    public struct ScoreEntry
    {
        public int score;
        public float clearTime;
    }

    [Serializable]
    private class ScoreEntryList
    {
        public List<ScoreEntry> entries = new List<ScoreEntry>();
    }

    public int BestScore { get; private set; }
    public float BestClearTime { get; private set; }
    public List<ScoreEntry> Top10 { get; private set; }

    void Awake()
    {
        if (Top10 == null)
        {
            Top10 = new List<ScoreEntry>();
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
        BestClearTime = PlayerPrefs.GetFloat(BestTimeKey, float.MaxValue);
        LoadTop10();
    }

    public bool TrySaveRun(int finalScore, float clearTime, bool clearedAllEnemies)
    {
        if (Top10 == null)
        {
            Top10 = new List<ScoreEntry>();
        }

        bool isNewBest = false;

        if (finalScore > BestScore)
        {
            BestScore = finalScore;
            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            isNewBest = true;
        }

        if (clearedAllEnemies && clearTime < BestClearTime)
        {
            BestClearTime = clearTime;
            PlayerPrefs.SetFloat(BestTimeKey, BestClearTime);
        }

        if (clearedAllEnemies)
        {
            Top10.Add(new ScoreEntry
            {
                score = finalScore,
                clearTime = clearTime
            });

            Top10.Sort((a, b) =>
            {
                int scoreCompare = b.score.CompareTo(a.score);
                if (scoreCompare != 0) return scoreCompare;
                return a.clearTime.CompareTo(b.clearTime);
            });

            if (Top10.Count > MaxTopEntries)
            {
                Top10.RemoveRange(MaxTopEntries, Top10.Count - MaxTopEntries);
            }

            SaveTop10();
        }

        PlayerPrefs.Save();
        return isNewBest;
    }

    private void SaveTop10()
    {
        ScoreEntryList wrapper = new ScoreEntryList { entries = Top10 };
        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(Top10JsonKey, json);
    }

    private void LoadTop10()
    {
        Top10.Clear();
        if (!PlayerPrefs.HasKey(Top10JsonKey)) return;

        string json = PlayerPrefs.GetString(Top10JsonKey, "");
        if (string.IsNullOrEmpty(json)) return;

        ScoreEntryList wrapper = JsonUtility.FromJson<ScoreEntryList>(json);
        if (wrapper != null && wrapper.entries != null)
        {
            Top10 = wrapper.entries;
        }
    }
}