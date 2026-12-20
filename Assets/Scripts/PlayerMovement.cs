using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
    public int maxJumps = 2;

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

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        // Track landing transition so jumps only refill when touching ground after being airborne
        bool wasGrounded = isGrounded;
        isGrounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        if (isGrounded && !wasGrounded && rb.linearVelocity.y <= 0.1f)
        {
            jumpsRemaining = maxJumps;
        }

        if (wallCheck != null)
        {
            Vector2 dir = facingRight ? Vector2.right : Vector2.left;
            isTouchingWall = Physics2D.Raycast(wallCheck.position, dir, wallCheckDistance, wallLayer);
        }

        // Jump (works while moving left/right and allows double jump in mid-air)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            if (jumpsRemaining > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpsRemaining--;
            }
        }

        FlipSprite();
    }

    void FixedUpdate()
    {
        float targetY = rb.linearVelocity.y;

        if (!isGrounded && isTouchingWall)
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