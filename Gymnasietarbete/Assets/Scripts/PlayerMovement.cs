using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Bas")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;
    public CrouchScript crouchscript;

    [Header("Förbättrad rörelse (aktiveras bara i scen 0)")]
    public bool enhancedMovement = false;
    public float acceleration = 70f;
    public float deceleration = 90f;
    public float airAcceleration = 40f;
    public float airDeceleration = 25f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.12f;
    public float jumpCutMultiplier = 0.45f;
    public float crouchSpeedMultiplier = 0.45f;

    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;
    private float lastGroundedTime = -999f;
    private float lastJumpPressedTime = -999f;
    private bool jumpCutUsed;
    public GameObject helpMenu;

    public bool IsGrounded => isGrounded;
    public int FacingDirection { get; private set; } = 1;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (horizontalInput > 0.01f) FacingDirection = 1;
        else if (horizontalInput < -0.01f) FacingDirection = -1;

        isGrounded = groundCheck != null &&
                     Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer) != null;

        if (isGrounded)
            lastGroundedTime = Time.time;

        bool crouching = crouchscript != null && crouchscript.isCrouching;

        if (!enhancedMovement)
        {
            if (Input.GetButtonDown("Jump") && isGrounded && !crouching)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            return;
        }

        // Kom ihåg senaste hopptryck (gör att hopp strax före landning fungerar)
        if (Input.GetButtonDown("Jump"))
            lastJumpPressedTime = Time.time;

        bool canJump = Time.time - lastGroundedTime <= coyoteTime;
        bool wantsJump = Time.time - lastJumpPressedTime <= jumpBufferTime;

        if (wantsJump && canJump && !crouching)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            lastJumpPressedTime = -999f;
            lastGroundedTime = -999f;
            jumpCutUsed = false;
        }

        // Variabel hopphöjd: släpper man knappen tidigt blir hoppet kortare
        if (Input.GetButtonUp("Jump") && !jumpCutUsed && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            jumpCutUsed = true;
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            helpMenu.SetActive(!helpMenu.activeSelf);
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        bool crouching = crouchscript != null && crouchscript.isCrouching;
        float targetSpeed = horizontalInput * moveSpeed;

        if (enhancedMovement)
        {
            if (crouching)
                targetSpeed *= crouchSpeedMultiplier;

            bool accelerating = Mathf.Abs(targetSpeed) > 0.01f;
            float rate = isGrounded
                ? (accelerating ? acceleration : deceleration)
                : (accelerating ? airAcceleration : airDeceleration);

            float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
        }
    }

    private void OnDisable()
    {
        if (enhancedMovement && rb != null)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }


}
