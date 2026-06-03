using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Player : MonoBehaviour
{
    [Header("Jump Settings")]
    public float jumpForce = 12f;
    public int maxJumps = 2;

    [Header("Gravity Settings")]
    public float baseGravity = 4f;
    public float fallGravity = 8f;
    public float jumpCutGravity = 4f;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float checkRadius = 0.25f;
    public LayerMask groundLayer;

    [Header("Input Settings")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode alternativeJumpKey = KeyCode.UpArrow;
    public bool useMouseClick = true;

    [Header("Events")]
    public UnityEvent OnJump;
    public UnityEvent OnLand;

    private Rigidbody2D rb;
    private int jumpsRemaining;
    private bool wasGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();

        rb.gravityScale = baseGravity;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Auto-create ground check at sprite bottom
        if (groundCheck == null)
        {
            GameObject check = new GameObject("GroundCheck");
            check.transform.parent = transform;

            // Auto-fit to collider bottom, fallback to -0.5f
            Collider2D col = GetComponent<Collider2D>();
            float bottomOffset = col != null ? col.bounds.extents.y : 0.5f;
            check.transform.localPosition = new Vector3(0, -bottomOffset, 0);
            groundCheck = check.transform;
        }

        // Initialize jumps so dino can jump immediately
        jumpsRemaining = maxJumps;
        wasGrounded = true;

        // Warn if ground layer is not set
        if (groundLayer.value == 0)
            Debug.LogWarning("AdvancedDinoController: 'Ground Layer' is not assigned! " +
                             "Please set it in the Inspector or the dino will fall forever.");
    }

    void Update()
    {
        bool isGrounded = IsGrounded();

        // Reset jumps whenever grounded
        if (isGrounded)
        {
            jumpsRemaining = maxJumps;

            // Fire OnLand event only on the frame we land
            if (!wasGrounded)
            {
                OnLand?.Invoke();
                Debug.Log("Landed!");
            }
        }

        // Handle jump input
        bool jumpPressed = Input.GetKeyDown(jumpKey)
                        || Input.GetKeyDown(alternativeJumpKey)
                        || (useMouseClick && Input.GetMouseButtonDown(0));

        if (jumpPressed && jumpsRemaining > 0)
        {
            PerformJump();
        }

        ApplyGravityModifiers();

        wasGrounded = isGrounded;
    }

    void PerformJump()
    {
        // Cancel any existing vertical velocity for consistent jump height
        rb.velocity = new Vector2(rb.velocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        jumpsRemaining--;

        OnJump?.Invoke();
        Debug.Log($"Jumped! Jumps remaining: {jumpsRemaining}");
    }

    void ApplyGravityModifiers()
    {
        if (rb.velocity.y < -0.01f)
        {
            // Falling — heavier gravity for snappy landing
            rb.gravityScale = fallGravity;
        }
        else if (rb.velocity.y > 0.01f && !Input.GetKey(jumpKey) && !Input.GetKey(alternativeJumpKey))
        {
            // Jump key released early — cut the jump short
            rb.gravityScale = jumpCutGravity;
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }

    public bool IsGrounded()
    {
        if (groundCheck == null) return false;
        return Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
    }

    public int GetJumpsRemaining() => jumpsRemaining;

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            // Green = grounded, Red = airborne
            Gizmos.color = IsGrounded() ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }

    // FIXED: Changed from 'Collider' to 'Collider2D' for 2D physics
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            GameManager.Instance.GameOver();
        }
    }
}