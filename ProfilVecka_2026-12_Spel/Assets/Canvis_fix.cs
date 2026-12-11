using UnityEngine;
using TMPro;

[RequireComponent(typeof(Canvas))]
public class CanvasCleanup : MonoBehaviour
{
    [Header("End Panel (Child of This Canvas)")]
    public GameObject winPanel;

    [Header("Always Keep Visible During Gameplay")]
    public TMP_Text timerText;
    public TMP_Text scoreText;

    [Header("Placeholder Text Fix")]
    public bool hideNewTextPlaceholders = true;

    private bool isShowingWinScreen = false;

    private void Awake()
    {
        CleanCanvasForPlay();
    }

    private void OnEnable()
    {
        if (!isShowingWinScreen)
        {
            CleanCanvasForPlay();
        }
    }

    public void CleanCanvasForPlay()
    {
        isShowingWinScreen = false;

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (timerText != null)
        {
            timerText.gameObject.SetActive(true);
        }

        if (scoreText != null)
        {
            scoreText.gameObject.SetActive(true);
        }

        if (hideNewTextPlaceholders)
        {
            TMP_Text[] allTexts = GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text tmp in allTexts)
            {
                if (tmp == null) continue;
                if (winPanel != null && tmp.transform.IsChildOf(winPanel.transform))
                    continue;
                if (tmp == timerText || tmp == scoreText)
                    continue;

                if (tmp.text == "New Text")
                {
                    tmp.gameObject.SetActive(false);
                }
            }
        }
    }

    public void ShowWinPanel()
    {
        isShowingWinScreen = true;

        if (winPanel == null) return;

        winPanel.SetActive(true);

        TMP_Text[] children = winPanel.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text tmp in children)
        {
            if (tmp != null)
            {
                tmp.gameObject.SetActive(true);
            }
        }

        top_10_magaer board = winPanel.GetComponentInChildren<top_10_magaer>(true);
        if (board != null)
        {
            board.RefreshLeaderboard();
        }
    }
}