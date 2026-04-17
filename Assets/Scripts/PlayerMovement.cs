using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
  public float moveSpeed = 6f;
    public float acceleration = 10f;
    public float deceleration = 15f;

    public float jumpForce = 12f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;

    // Added ground check fields
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    private bool wantsJump;

    // Added smoothing fields
    public float velocitySmoothTime = 0.05f;
    private float velocityXSmoothing;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // enable interpolation for visual smoothing
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // Queue jump on key down (physics will apply it in FixedUpdate)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            wantsJump = true;
        }
    }

    void FixedUpdate()
    {
        // Reliable ground detection
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        else
            isGrounded = false; // fallback: set in inspector or assign groundCheck

        // Apply queued jump during physics step
        if (wantsJump)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            wantsJump = false;
        }

        // Replace AddForce with smoothed velocity assignment for less jitter
        float targetSpeed = moveInput * moveSpeed;
        float newVelX = Mathf.SmoothDamp(rb.velocity.x, targetSpeed, ref velocityXSmoothing, velocitySmoothTime);
        rb.velocity = new Vector2(newVelX, rb.velocity.y);

        // Better jump feel (execute in physics step)
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.velocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    // Optional: you can remove collision-based grounding now
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
