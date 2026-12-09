using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Score & Win Tracking")]
    public int scoreValue = 100;

    [Header("Sprites")]
    public Sprite aliveSprite;
    public Sprite[] deadSprites;
    [Tooltip("Optional: leave at 0 to keep the dead sprite in the scene forever.")]
    public float destroyAfterDeadDelay = 0f;

    private SpriteRenderer spriteRenderer;
    private bool isDead = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer != null && aliveSprite != null)
        {
            spriteRenderer.sprite = aliveSprite;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemy();
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Enemy died: " + gameObject.name);

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.RegisterEnemyKill(scoreValue);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UnregisterEnemy();
        }

        // Colliders stay enabled so you can keep shooting dead enemies
        if (spriteRenderer != null && deadSprites != null && deadSprites.Length > 0)
        {
            int randomIndex = Random.Range(0, deadSprites.Length);
            if (deadSprites[randomIndex] != null)
            {
                spriteRenderer.sprite = deadSprites[randomIndex];
            }
        }

        if (destroyAfterDeadDelay > 0f)
        {
            StartCoroutine(CleanupAfterDelay(destroyAfterDeadDelay));
        }
    }

    private IEnumerator CleanupAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}