using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Score & Win Tracking")]
    public int scoreValue = 100;

    [Header("Sprites")]
    public Sprite aliveSprite;
    public Sprite[] deadSprites;
    [Tooltip("Optional: leave at 0 to keep the dead sprite in the scene forever.")]
    public float destroyAfterDeadDelay = 0f;

    [Header("Corpse Physics")]
    [Tooltip("Knockback force applied when the enemy first dies.")]
    public float deathKnockbackForce = 6f;
    [Tooltip("Push force applied each time a shot hits a dead corpse.")]
    public float corpseShotForce = 4f;
    [Tooltip("Higher drag makes sliding corpses slow down faster.")]
    public float corpseLinearDrag = 6f;
    [Tooltip("Higher angular drag stops corpse spinning faster.")]
    public float corpseAngularDrag = 6f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private bool isDead = false;
    private float defaultLinearDrag;
    private float defaultAngularDrag;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        rb = GetComponent<Rigidbody2D>();
        defaultLinearDrag = rb.linearDamping;
        defaultAngularDrag = rb.angularDamping;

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
        Die(Vector2.zero);
    }

    public void Die(Vector2 hitDirection)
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

  
        if (spriteRenderer != null && deadSprites != null && deadSprites.Length > 0)
        {
            int randomIndex = Random.Range(0, deadSprites.Length);
            if (deadSprites[randomIndex] != null)
            {
                spriteRenderer.sprite = deadSprites[randomIndex];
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

    public bool IsDead => isDead;

    private IEnumerator CleanupAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}