using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class top_10_magaer : MonoBehaviour
{
    public TMP_Text top10ListText;
    public string savePrefix = "Top10Score_";

    private void OnEnable()
    {
        RefreshLeaderboard();
    }

    public void RefreshLeaderboard()
    {
        if (top10ListText == null) return;

        List<int> scores = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            int val = PlayerPrefs.GetInt(savePrefix + i, 0);
            if (val > 0)
            {
                scores.Add(val);
            }
        }

        scores.Sort((a, b) => b.CompareTo(a));

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine("TOP 10");

        for (int i = 0; i < 10; i++)
        {
            if (i < scores.Count)
            {
                sb.AppendLine($"{i + 1}. {scores[i]}");
            }
            else
            {
                sb.AppendLine($"{i + 1}. ---");
            }
        }

        top10ListText.text = sb.ToString();
    }
}