using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Kill & Spree Settings")]
    public int baseKillScore = 100;
    public int spreeBonusPerKill = 50;
    public float baseSpreeWindow = 3.0f;
    public float windowShrinkPerKill = 0.35f;
    public float minSpreeWindow = 0.8f;

    [Header("Secret Score Adder")]
    [Tooltip("Consecutive spree kills needed to trigger the secret bonus.")]
    public int secretSpreeThreshold = 5;
    public int secretBonusPoints = 1000;
    private bool secretAwardedThisSpree = false;

    [Header("Speed & Clear Bonus")]
    [Tooltip("Target time in seconds for maximum speed bonus.")]
    public float parTime = 45f;
    public float speedPointsPerSecondSaved = 40f;
    public int allEnemiesClearedBonus = 500;

    public int CurrentScore { get; private set; }
    public int CurrentSpree { get; private set; }
    public float SpreeTimeRemaining { get; private set; }
    public float ActiveSpreeWindow { get; private set; }
    public float ElapsedTime { get; private set; }
    public int TotalKills { get; private set; }

    private bool isRunning = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (ScoreHolder.Instance == null)
        {
            GameObject holderObj = new GameObject("ScoreHolder");
            holderObj.AddComponent<ScoreHolder>();
        }
    }

    void Update()
    {
        if (!isRunning) return;

        ElapsedTime += Time.deltaTime;

        if (CurrentSpree > 0)
        {
            SpreeTimeRemaining -= Time.deltaTime;
            if (SpreeTimeRemaining <= 0f)
            {
                ResetSpree();
            }
        }
    }

    public void RegisterEnemyKill(int enemyPointsOverride = -1)
    {
        if (!isRunning) return;

        TotalKills++;
        CurrentSpree++;

        // Shrink the allowed window the higher the spree gets
        ActiveSpreeWindow = Mathf.Max(
            minSpreeWindow,
            baseSpreeWindow - (CurrentSpree - 1) * windowShrinkPerKill
        );
        SpreeTimeRemaining = ActiveSpreeWindow;

        int killBase = enemyPointsOverride > 0 ? enemyPointsOverride : baseKillScore;
        int spreeBonus = (CurrentSpree - 1) * spreeBonusPerKill;
        int gained = killBase + spreeBonus;

        // Secret score adder for hitting the spree threshold
        if (!secretAwardedThisSpree && CurrentSpree >= secretSpreeThreshold)
        {
            secretAwardedThisSpree = true;
            gained += secretBonusPoints;
            Debug.Log($"Secret Spree Bonus! +{secretBonusPoints}");
        }

        CurrentScore += gained;
    }

    public void FinalizeScore(bool clearedAllEnemies)
    {
        if (!isRunning) return;
        isRunning = false;
        ResetSpree();

        if (clearedAllEnemies)
        {
            CurrentScore += allEnemiesClearedBonus;

            float timeSaved = Mathf.Max(0f, parTime - ElapsedTime);
            int speedBonus = Mathf.RoundToInt(timeSaved * speedPointsPerSecondSaved);
            CurrentScore += speedBonus;
        }

        if (ScoreHolder.Instance != null)
        {
            ScoreHolder.Instance.TrySaveRun(CurrentScore, ElapsedTime, clearedAllEnemies);
        }
    }

    private void ResetSpree()
    {
        CurrentSpree = 0;
        SpreeTimeRemaining = 0f;
        ActiveSpreeWindow = 0f;
        secretAwardedThisSpree = false;
    }
}