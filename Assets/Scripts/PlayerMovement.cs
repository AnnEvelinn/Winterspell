using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 10f;
    public int maxJumps = 3; // 1 ground jump + 2 mid-air jumps

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Wall Climb / Slide")]
    public Transform wallCheck;
    public float wallCheckDistance = 0.25f;
    public LayerMask wallLayer;
    public float wallClimbSpeed = 4f;
    public float wallSlideSpeed = -1.5f;

    private Rigidbody2D rb;
    private float moveX;
    private float moveY;
    private bool isGrounded;
    private bool isTouchingWall;
    private int jumpsRemaining;
    private bool facingRight = true;

    private float jumpBufferTimer;
    private const float jumpBufferTime = 0.12f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        // Buffer jump input briefly so fast/low-FPS presses aren't dropped
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            jumpBufferTimer = jumpBufferTime;
        }
        else
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        // Ground check + reliable refill (not blocked by tiny upward bounce)
        bool wasGrounded = isGrounded;
        isGrounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        if (isGrounded && (!wasGrounded || rb.linearVelocity.y <= 0.05f))
        {
            jumpsRemaining = maxJumps;
        }

        if (wallCheck != null)
        {
            Vector2 dir = facingRight ? Vector2.right : Vector2.left;
            isTouchingWall = Physics2D.Raycast(wallCheck.position, dir, wallCheckDistance, wallLayer);
        }
        else
        {
            isTouchingWall = false;
        }

        // Execute jump if buffered and jumps remain
        if (jumpBufferTimer > 0f && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            jumpBufferTimer = 0f;
        }

        FlipSprite();
    }

    void FixedUpdate()
    {
        float targetY = rb.linearVelocity.y;

        // Only apply wall slide/climb if NOT actively rising from a jump
        if (!isGrounded && isTouchingWall && rb.linearVelocity.y <= 0.05f)
        {
            if (moveY > 0.01f)
            {
                targetY = moveY * wallClimbSpeed;
            }
            else if (rb.linearVelocity.y < wallSlideSpeed)
            {
                targetY = wallSlideSpeed;
            }
        }

        rb.linearVelocity = new Vector2(moveX * moveSpeed, targetY);
    }

    private void FlipSprite()
    {
        if (moveX > 0.01f && !facingRight)
        {
            facingRight = true;
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (moveX < -0.01f && facingRight)
        {
            facingRight = false;
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.cyan;
            Vector2 dir = facingRight ? Vector2.right : Vector2.left;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + (Vector3)(dir * wallCheckDistance));
        }
    }
}