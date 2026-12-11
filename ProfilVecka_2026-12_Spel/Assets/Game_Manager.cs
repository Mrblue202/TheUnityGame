using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Count-Up Timer")]
    public TMP_Text timerText;

    [Header("Enemy Clear Win Condition")]
    public string enemyTag = "Enemy";
    public bool autoWinWhenAllEnemiesKilled = true;

    [Header("End Panel & HUD Hiding")]
    public GameObject endPanel;
    public bool makeEndPanelSolid = true;
    public Color solidPanelColor = Color.black;
    public TMP_Text resetCountdownText;
    public float resetDelay = 30f;
    public GameObject gameplayHudRoot;

    [Header("Start Screen Scene")]
#if UNITY_EDITOR
    public SceneAsset startScreenScene;
#endif
    public string startSceneName = "StartScreen";
    public bool forceStartOnStartScreen = true;

    public float ElapsedTime { get; private set; }

    private static bool hasBootedToStart = false;
    private bool ended = false;
    private bool sawEnemiesInScene = false;
    private Coroutine resetRoutine;
    private Coroutine sceneLoadRoutine;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (startScreenScene != null)
        {
            startSceneName = startScreenScene.name;
        }
    }
#endif

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (forceStartOnStartScreen && !hasBootedToStart && !IsOnStartScene())
        {
            hasBootedToStart = true;
            GoToStartScreen();
            return;
        }

        hasBootedToStart = true;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (sceneLoadRoutine != null)
        {
            StopCoroutine(sceneLoadRoutine);
        }
        sceneLoadRoutine = StartCoroutine(InitializeAfterSceneLoad());
    }

    private IEnumerator InitializeAfterSceneLoad()
    {
        yield return null;
        ReconnectSceneUI();
        StartRound();
        sceneLoadRoutine = null;
    }

    private void Start()
    {
        ReconnectSceneUI();
        if (sceneLoadRoutine == null)
        {
            StartRound();
        }
    }

    private void ReconnectSceneUI()
    {
        if (IsOnStartScene()) return;

        GameObject foundPanel = null;
        Canvas[] canvases = FindObjectsOfType<Canvas>(true);
        foreach (Canvas c in canvases)
        {
            if (c == null) continue;
            Transform panelTransform = c.transform.Find("Panel");
            if (panelTransform != null)
            {
                foundPanel = panelTransform.gameObject;
                break;
            }
        }
        if (foundPanel != null)
        {
            endPanel = foundPanel;
        }

        if (timerText == null)
        {
            foreach (TMP_Text t in FindObjectsOfType<TMP_Text>(true))
            {
                if (t == null) continue;
                if (endPanel != null && t.transform.IsChildOf(endPanel.transform)) continue;
                if (t.gameObject.name.ToLower().Contains("timer"))
                {
                    timerText = t;
                    break;
                }
            }
        }

        if (endPanel != null)
        {
            foreach (TMP_Text t in endPanel.GetComponentsInChildren<TMP_Text>(true))
            {
                if (t != null && t.gameObject.name.ToLower().Contains("count"))
                {
                    resetCountdownText = t;
                    break;
                }
            }
        }

        if (ScoreManager.Instance != null)
        {
            TMP_Text foundScore = null;
            TMP_Text foundResult = null;

            foreach (TMP_Text t in FindObjectsOfType<TMP_Text>(true))
            {
                if (t == null || t == timerText) continue;
                if (endPanel != null && t.transform.IsChildOf(endPanel.transform)) continue;

                string lower = t.gameObject.name.ToLower();
                if (lower.Contains("score") || t.text.StartsWith("Score"))
                {
                    foundScore = t;
                    break;
                }
            }

            if (foundScore == null)
            {
                foreach (TMP_Text t in FindObjectsOfType<TMP_Text>(true))
                {
                    if (t == null || t == timerText) continue;
                    if (endPanel != null && t.transform.IsChildOf(endPanel.transform)) continue;
                    foundScore = t;
                    break;
                }
            }

            if (endPanel != null)
            {
                foreach (TMP_Text t in endPanel.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (t != null && t.gameObject.name.ToLower().Contains("score"))
                    {
                        foundResult = t;
                        break;
                    }
                }
            }

            ScoreManager.Instance.BindSceneUI(foundScore, foundResult);
        }
    }

    public void PrepareFreshRound()
    {
        if (resetRoutine != null)
        {
            StopCoroutine(resetRoutine);
            resetRoutine = null;
        }

        ended = false;
        sawEnemiesInScene = false;
        ElapsedTime = 0f;
        Time.timeScale = 1f;
    }

    public void BindSceneUI(TMP_Text newTimerText, GameObject newEndPanel, TMP_Text newResetCountdownText, GameObject newHudRoot)
    {
        if (newTimerText != null) timerText = newTimerText;
        if (newEndPanel != null) endPanel = newEndPanel;
        if (newResetCountdownText != null) resetCountdownText = newResetCountdownText;
        if (newHudRoot != null) gameplayHudRoot = newHudRoot;

        if (endPanel != null && !ended)
        {
            endPanel.SetActive(false);
        }

        SetHudAndTimerVisible(!ended && !IsOnStartScene());
        UpdateTimerUI();
    }

    public void StartRound()
    {
        PrepareFreshRound();
        ReconnectSceneUI();

        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        bool showHud = !IsOnStartScene();
        SetHudAndTimerVisible(showHud);
        UpdateTimerUI();
    }

    private void Update()
    {
        if (ended || IsOnStartScene()) return;

        SetHudAndTimerVisible(true);

        ElapsedTime += Time.deltaTime;
        UpdateTimerUI();

        if (autoWinWhenAllEnemiesKilled)
        {
            int enemiesAlive = 0;
            try
            {
                enemiesAlive = GameObject.FindGameObjectsWithTag(enemyTag).Length;
            }
            catch (UnityException)
            {
                return;
            }

            if (enemiesAlive > 0)
            {
                sawEnemiesInScene = true;
            }
            else if (sawEnemiesInScene && enemiesAlive == 0)
            {
                WinRound();
            }
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        timerText.gameObject.SetActive(true);
        int totalSeconds = Mathf.FloorToInt(ElapsedTime);
        int mins = totalSeconds / 60;
        int secs = totalSeconds % 60;
        int tenths = Mathf.FloorToInt((ElapsedTime * 10f) % 10f);
        timerText.text = $"Time: {mins:00}:{secs:00}.{tenths}";
    }

    public void WinRound()
    {
        if (ended) return;
        ended = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ApplySpeedBonus(ElapsedTime);
        }

        ShowEndAndStartCountdown();
    }

    public void LoseRound()
    {
        if (ended) return;
        ended = true;

        ShowEndAndStartCountdown();
    }

    private void SetHudAndTimerVisible(bool visible)
    {
        if (gameplayHudRoot != null)
        {
            gameplayHudRoot.SetActive(visible);
        }

        if (timerText != null)
        {
            timerText.gameObject.SetActive(visible);
        }

        if (ScoreManager.Instance != null && ScoreManager.Instance.scoreText != null)
        {
            ScoreManager.Instance.scoreText.gameObject.SetActive(visible);
        }
    }

    private void ShowEndAndStartCountdown()
    {
        ReconnectSceneUI();
        SetHudAndTimerVisible(false);

        if (endPanel != null)
        {
            if (makeEndPanelSolid)
            {
                Image img = endPanel.GetComponent<Image>();
                if (img != null)
                {
                    Color c = solidPanelColor;
                    c.a = 1f;
                    img.color = c;
                }
            }

            CanvasGroup cg = endPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }

            endPanel.SetActive(true);

            TMP_Text[] panelTexts = endPanel.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text tmp in panelTexts)
            {
                if (tmp != null)
                {
                    tmp.gameObject.SetActive(true);
                }
            }
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.SaveAndShowRank();
        }

        top_10_magaer board = FindObjectOfType<top_10_magaer>(true);
        if (board != null)
        {
            board.RefreshLeaderboard();
        }

        if (resetRoutine != null)
        {
            StopCoroutine(resetRoutine);
        }
        resetRoutine = StartCoroutine(ResetAfterDelay(resetDelay));
    }

    private IEnumerator ResetAfterDelay(float seconds)
    {
        float remaining = seconds;
        while (remaining > 0f)
        {
            if (resetCountdownText != null)
            {
                resetCountdownText.text = $"Resetting in {Mathf.CeilToInt(remaining)}s...";
            }
            yield return new WaitForSecondsRealtime(1f);
            remaining -= 1f;
        }

        GoToStartScreen();
    }

    public void GoToStartScreen()
    {
        if (resetRoutine != null)
        {
            StopCoroutine(resetRoutine);
            resetRoutine = null;
        }

        if (sceneLoadRoutine != null)
        {
            StopCoroutine(sceneLoadRoutine);
            sceneLoadRoutine = null;
        }

        PrepareFreshRound();

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        if (!string.IsNullOrEmpty(startSceneName) &&
            Application.CanStreamedLevelBeLoaded(startSceneName))
        {
            SceneManager.LoadScene(startSceneName);
        }
        else
        {
            Debug.LogWarning($"Cannot load '{startSceneName}'. Make sure it is added in File > Build Settings!");
        }
    }

    private bool IsOnStartScene()
    {
        return !string.IsNullOrEmpty(startSceneName) &&
               SceneManager.GetActiveScene().name == startSceneName;
    }
}