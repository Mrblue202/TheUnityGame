using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Kill Points")]
    [SerializeField] private int basePointsPerKill = 100;

    [Header("Speed Bonus (Overall Time)")]
    [Tooltip("Seconds of total elapsed time where the speed bonus reaches its minimum multiplier.")]
    [SerializeField] private float targetClearTime = 120f;
    [SerializeField] private float maxSpeedMultiplier = 2.0f;
    [SerializeField] private float minSpeedMultiplier = 1.0f;

    public int Score { get; private set; }
    public int Kills { get; private set; }
    public float ElapsedTime { get; private set; }
    public bool IsTimerRunning { get; private set; } = true;

    public event Action<int, int> OnScoreChanged; // (newScore, pointsAdded)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (IsTimerRunning)
        {
            ElapsedTime += Time.deltaTime;
        }
    }

    public float GetCurrentSpeedMultiplier()
    {
        if (targetClearTime <= 0f)
        {
            return minSpeedMultiplier;
        }

        float progress = Mathf.Clamp01(ElapsedTime / targetClearTime);
        return Mathf.Lerp(maxSpeedMultiplier, minSpeedMultiplier, progress);
    }

    public int AddEnemyKill(int customBasePoints = -1)
    {
        int basePoints = customBasePoints > 0 ? customBasePoints : basePointsPerKill;
        float multiplier = GetCurrentSpeedMultiplier();
        int earned = Mathf.Max(1, Mathf.RoundToInt(basePoints * multiplier));

        Kills++;
        Score += earned;
        OnScoreChanged?.Invoke(Score, earned);
        return earned;
    }

    public void StopTimer()
    {
        IsTimerRunning = false;
    }

    public void ResetRun()
    {
        Score = 0;
        Kills = 0;
        ElapsedTime = 0f;
        IsTimerRunning = true;
        OnScoreChanged?.Invoke(Score, 0);
    }
}