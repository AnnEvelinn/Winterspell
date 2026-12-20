using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D playerRb;
    public float speed = 5f;
    public float input;

    public SpriteRenderer spriteRenderer;
    public float jumpForce = 8f;

    [Header("Double Jump & Wall Climb")]
    public int maxJumps = 2;
    public float wallJumpForceX = 6f;
    public float wallJumpForceY = 9f;
    public float wallSlideMaxSpeed = -2f;
    public LayerMask groundLayer;
    public Transform wallCheck;
    public float wallCheckDistance = 0.2f;

    private int jumpsRemaining;
    private bool isGrounded;
    private bool isTouchingWall;
    private int wallDirection; // -1 left, 1 right

    void Update()
    {
        // Horizontal movement input
        input = Input.GetAxisRaw("Horizontal");

        // Flip character based on direction
        if (input > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (input < 0)
        {
            spriteRenderer.flipX = true;
        }

        // Detect wall in front of the player (or facing direction)
        CheckWall();

        // Jump (ground / double jump / wall climb jump)
        if (Input.GetButtonDown("Jump"))
        {
            if (isTouchingWall && !isGrounded)
            {
                // Climb / kick off the wall upward
                float climbDir = input != 0 ? input : -wallDirection;
                playerRb.linearVelocity = new Vector2(climbDir * wallJumpForceX, wallJumpForceY);
                jumpsRemaining = maxJumps - 1;
            }
            else if (jumpsRemaining > 0)
            {
                playerRb.linearVelocity = new Vector2(
                    playerRb.linearVelocity.x,
                    jumpForce
                );
                jumpsRemaining--;
                isGrounded = false;
            }
        }
    }

    void FixedUpdate()
    {
        // Apply horizontal movement
        playerRb.linearVelocity = new Vector2(
            input * speed,
            playerRb.linearVelocity.y
        );

        // Slow fall when sliding against a wall while airborne
        if (isTouchingWall && !isGrounded && playerRb.linearVelocity.y < wallSlideMaxSpeed)
        {
            playerRb.linearVelocity = new Vector2(
                playerRb.linearVelocity.x,
                wallSlideMaxSpeed
            );
        }
    }

    private void CheckWall()
    {
        Vector2 origin = wallCheck != null ? (Vector2)wallCheck.position : (Vector2)transform.position;
        int facing = spriteRenderer != null && spriteRenderer.flipX ? -1 : 1;

        RaycastHit2D hitFront = Physics2D.Raycast(origin, Vector2.right * facing, wallCheckDistance, groundLayer);
        if (hitFront.collider != null)
        {
            isTouchingWall = true;
            wallDirection = facing;
            return;
        }

        RaycastHit2D hitBack = Physics2D.Raycast(origin, Vector2.left * facing, wallCheckDistance, groundLayer);
        if (hitBack.collider != null)
        {
            isTouchingWall = true;
            wallDirection = -facing;
            return;
        }

        isTouchingWall = false;
        wallDirection = 0;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
            jumpsRemaining = maxJumps;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
            jumpsRemaining = maxJumps;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 origin = wallCheck != null ? (Vector2)wallCheck.position : (Vector2)transform.position;
        int facing = spriteRenderer != null && spriteRenderer.flipX ? -1 : 1;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(origin, origin + Vector2.right * facing * wallCheckDistance);
    }
}