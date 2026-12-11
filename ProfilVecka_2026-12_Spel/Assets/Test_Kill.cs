using UnityEngine;

public class TestWinClearEnemies : MonoBehaviour
{
    [Header("Test Trigger Key")]
    public KeyCode clearAllEnemiesKey = KeyCode.K;
    public string enemyTag = "Enemy";

    [Header("Options")]
    [Tooltip("Award kill score for each cleared enemy before winning.")]
    public bool awardKillScoreForEach = true;
    [Tooltip("If true, calls GameManager.Instance.WinRound(); if false, just clears enemies and lets GameManager detect 0 enemies.")]
    public bool callWinRoundDirectly = true;

    private void Update()
    {
        if (Input.GetKeyDown(clearAllEnemiesKey))
        {
            ClearAllEnemiesAndTestWin();
        }
    }

    public void ClearAllEnemiesAndTestWin()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        foreach (GameObject enemyObj in enemies)
        {
            if (enemyObj == null) continue;

            if (awardKillScoreForEach && ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddEnemyKill();
            }

            // Untag first so FindGameObjectsWithTag won't still count objects waiting for Destroy() at end of frame
            enemyObj.tag = "Untagged";
            Destroy(enemyObj);
        }

        if (callWinRoundDirectly && GameManager.Instance != null)
        {
            GameManager.Instance.WinRound();
        }
    }
}