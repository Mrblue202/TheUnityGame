using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Movement Variables
    public float moveSpeed = 8f;
    public float acceleration = 60f;
    public float deceleration = 60f;

    // Camera Variables
    public float cameraLookAhead = 3f;
    public float cameraSmooth = 10f;

    // Visibility / Line of Sight Variables
    public float viewDistance = 15f;
    public LayerMask wallLayer; // Select your Wall layer in the Inspector!
    public string hideableTag = "Enemy"; // Objects with this tag will hide behind walls

    private Rigidbody2D rb;
    private Camera cam;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;

        // Setup rigidbody for top down
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Get WASD or Arrow key input
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;

        // Run our functions
        LookAtMouse();
        MoveCamera();
        CheckVisibility();
    }

    void FixedUpdate()
    {
        // Move the player smoothly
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

        // Push camera slightly towards the mouse
        Vector3 targetPos = transform.position + (mousePos - transform.position) / cameraLookAhead;
        targetPos.z = cam.transform.position.z;

        cam.transform.position = Vector3.Lerp(cam.transform.position, targetPos, cameraSmooth * Time.deltaTime);
    }

    void CheckVisibility()
    {
        // Find everything in the scene with the tag we want to hide
        GameObject[] objectsToCheck = GameObject.FindGameObjectsWithTag(hideableTag);

        foreach (GameObject obj in objectsToCheck)
        {
            SpriteRenderer sprite = obj.GetComponent<SpriteRenderer>();
            if (sprite == null) continue; // Skip if it has no sprite

            // Check how far away the object is
            float distance = Vector2.Distance(transform.position, obj.transform.position);

            if (distance > viewDistance)
            {
                // Too far away, hide it
                sprite.enabled = false;
            }
            else
            {
                // Draw an invisible laser from player to the object to see if a wall is in the way
                Vector2 direction = obj.transform.position - transform.position;
                RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, wallLayer);

                if (hit.collider != null)
                {
                    // The laser hit a wall! Hide the object
                    sprite.enabled = false;
                }
                else
                {
                    // Nothing is blocking the view! Show the object
                    sprite.enabled = true;
                }
            }
        }
    }
}