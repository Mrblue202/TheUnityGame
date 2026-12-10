using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Score")]
    public int scoreValue = 100;

    [Header("Sprites")]
    public Sprite aliveSprite;
    public Sprite[] deadSprites;
    [Tooltip("Keep at 0 so the dead sprite stays in the scene.")]
    public float destroyAfterDeadDelay = 0f;

    [Header("Corpse Physics")]
    public float deathKnockbackForce = 6f;
    public float corpseShotForce = 4f;
    public float corpseLinearDrag = 6f;
    public float corpseAngularDrag = 6f;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Rigidbody2D rb;
    private bool isDead = false;

    public bool IsDead => isDead;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer != null && aliveSprite != null)
        {
            spriteRenderer.enabled = true;
            spriteRenderer.sprite = aliveSprite;
        }
    }

    public void Die()
    {
        Die(Vector2.zero);
    }

    public void Die(Vector2 hitDirection)
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Enemy died: " + gameObject.name);

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddEnemyKill(scoreValue);
        }

        if (animator != null)
        {
            animator.enabled = false;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            Sprite chosen = GetRandomValidDeadSprite();
            if (chosen != null)
            {
                spriteRenderer.sprite = chosen;
            }
        }

        rb.linearDamping = corpseLinearDrag;
        rb.angularDamping = corpseAngularDrag;

        if (hitDirection.sqrMagnitude > 0.0001f)
        {
            Vector2 dir = hitDirection.normalized;
            rb.AddForce(dir * deathKnockbackForce, ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-1f, 1f) * deathKnockbackForce * 0.35f, ForceMode2D.Impulse);
        }

        if (destroyAfterDeadDelay > 0f)
        {
            StartCoroutine(CleanupAfterDelay(destroyAfterDeadDelay));
        }
    }

    public void OnShot(Vector2 hitDirection, Vector2 hitPoint, float customForce = -1f)
    {
        Vector2 dir = hitDirection.sqrMagnitude > 0.0001f ? hitDirection.normalized : Vector2.right;

        if (!isDead)
        {
            Die(dir);
            return;
        }

        float force = customForce >= 0f ? customForce : corpseShotForce;
        rb.AddForceAtPosition(dir * force, hitPoint, ForceMode2D.Impulse);
        rb.AddTorque(Random.Range(-0.8f, 0.8f) * force * 0.25f, ForceMode2D.Impulse);
    }

    private Sprite GetRandomValidDeadSprite()
    {
        if (deadSprites == null || deadSprites.Length == 0) return null;

        int startIndex = Random.Range(0, deadSprites.Length);
        for (int i = 0; i < deadSprites.Length; i++)
        {
            Sprite candidate = deadSprites[(startIndex + i) % deadSprites.Length];
            if (candidate != null)
            {
                return candidate;
            }
        }
        return null;
    }

    private IEnumerator CleanupAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}