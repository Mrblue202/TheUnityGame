using UnityEngine;
using TMPro;

public class SceneHudBinder : MonoBehaviour
{
    [Header("Level Gameplay UI")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public GameObject gameplayHudRoot;

    [Header("End Screen UI")]
    public GameObject endPanel;
    public TMP_Text resultText;
    public TMP_Text resetCountdownText;

    private void Start()
    {
        BindToManagers();
    }

    public void BindToManagers()
    {
        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }

        if (gameplayHudRoot != null)
        {
            gameplayHudRoot.SetActive(true);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.BindSceneUI(timerText, endPanel, resetCountdownText, gameplayHudRoot);
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.BindSceneUI(scoreText, resultText);
        }
    }
}