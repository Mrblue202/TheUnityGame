using UnityEngine;

public class GameManager : MonoBehaviour
{
    public string enemyTag = "Enemy";
    public GameObject winScreen;
    private bool hasWon = false;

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

        if (winScreen != null)
        {
            winScreen.SetActive(true);
        }
    }
}
