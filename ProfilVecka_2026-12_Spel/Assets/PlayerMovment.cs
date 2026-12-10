using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Movement Variables
    public float moveSpeed = 8f;
    public float acceleration = 60f;
    public float deceleration = 60f;

    // Animation Variables (Switch between two sprites)
    public SpriteRenderer playerSprite;
    public Sprite walkSpriteA;
    public Sprite walkSpriteB;
    public float walkAnimSpeed = 0.15f; // Seconds per frame while moving

    // Camera Variables
    public float cameraLookAhead = 3f;
    public float cameraSmooth = 10f;

    // Visibility
    public float viewDistance = 15f;
    public LayerMask wallLayer;
    public string hideableTag = "Enemy";

    private Rigidbody2D rb;
    private Camera cam;
    private Vector2 moveInput;
    private float animTimer;
    private bool useSpriteA = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;

        if (playerSprite == null)
        {
            playerSprite = GetComponent<SpriteRenderer>();
        }

        if (playerSprite != null && walkSpriteA != null)
        {
            playerSprite.sprite = walkSpriteA;
        }

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (cam == null)
        {
            cam = Camera.main;
            if (cam == null) return;
        }

        float moveVertical = Input.GetAxisRaw("Vertical");
        float moveHorizontal = Input.GetAxisRaw("Horizontal");

        moveInput = new Vector2(moveHorizontal, moveVertical).normalized;

        LookAtMouse();
        AnimatePlayer();
        MoveCamera();
        CheckVisibility();
    }

    void FixedUpdate()
    {
        Vector2 targetSpeed = moveInput * moveSpeed;

        if (moveInput.magnitude > 0)
        {
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetSpeed, acceleration * Time.fixedDeltaTime);
        }
        else
        {
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, Vector2.zero, deceleration * Time.fixedDeltaTime);
        }
    }

    void AnimatePlayer()
    {
        if (playerSprite == null || walkSpriteA == null || walkSpriteB == null) return;

        bool isMoving = rb.linearVelocity.magnitude > 0.1f;

        if (!isMoving)
        {
            animTimer = 0f;
            useSpriteA = true;
            playerSprite.sprite = walkSpriteA;
            return;
        }

        animTimer += Time.deltaTime;
        if (animTimer >= walkAnimSpeed)
        {
            animTimer = 0f;
            useSpriteA = !useSpriteA;
            playerSprite.sprite = useSpriteA ? walkSpriteA : walkSpriteB;
        }
    }

    void LookAtMouse()
    {
        if (cam == null) return;

        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookDir = mousePos - transform.position;

        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    void MoveCamera()
    {
        if (cam == null) return;

        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = cam.transform.position.z;

        Vector3 targetPos = transform.position + (mousePos - transform.position) / cameraLookAhead;
        targetPos.z = cam.transform.position.z;

        cam.transform.position = Vector3.Lerp(cam.transform.position, targetPos, cameraSmooth * Time.deltaTime);
    }

    void CheckVisibility()
    {
        GameObject[] objectsToCheck = GameObject.FindGameObjectsWithTag(hideableTag);

        foreach (GameObject obj in objectsToCheck)
        {
            SpriteRenderer sprite = obj.GetComponent<SpriteRenderer>();
            if (sprite == null) continue;

            float distance = Vector2.Distance(transform.position, obj.transform.position);

            if (distance > viewDistance)
            {
                sprite.enabled = false;
            }
            else
            {
                Vector2 direction = obj.transform.position - transform.position;
                RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, wallLayer);

                if (hit.collider != null)
                {
                    sprite.enabled = false;
                }
                else
                {
                    sprite.enabled = true;
                }
            }
        }
    }
}