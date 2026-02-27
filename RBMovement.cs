using UnityEngine;

/// <summary>
/// Rigidbody-based character movement controller with sliding and enhanced jump mechanics.
/// Features ground detection, air control, crouching, and momentum-based slide system.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class CharacterMovementController : MonoBehaviour
{
    #region Movement Settings
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 45f;
    [SerializeField] private float airControlFactor = 0.5f;
    [SerializeField] private float maxAirSpeed = 45f;
    [Tooltip("Rigidbody drag affects fall speed and deceleration")]
    [SerializeField] private float rigidbodyDrag = 1f;
    #endregion

    #region Jump Settings
    [Header("Jumping")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float enhancedJumpForce = 30f;
    #endregion

    #region Slide Settings
    [Header("Sliding")]
    [SerializeField] private float slideSpeed = 30f;
    [SerializeField] private float slideDuration = 1f;
    [SerializeField] private float slideCooldown = 0.7f;
    #endregion

    #region Crouch Settings
    [Header("Crouching")]
    [SerializeField] private float normalHeight = 2f;
    [SerializeField] private float crouchHeight = 1f;
    #endregion

    #region Ground Detection
    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheckNormal;
    [SerializeField] private Transform groundCheckCrouched;
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private LayerMask groundMask;
    #endregion

    #region External References
    [Header("References")]
    [SerializeField] private LadderClimbing ladderClimbing;
    #endregion

    // Component References
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    private Transform activeGroundCheck;

    // State Tracking
    private bool isGrounded;
    private bool isSliding;
    private bool isCrouching;
    private bool isJumpEnhanced;

    // Timers
    private float slideTimer;
    private float slideCooldownTimer;

    // Movement Data
    private Vector3 slideDirection;
    private Vector3 movementInput;

    // Public Properties for Animation System
    public float HorizontalInput { get; private set; }
    public float VerticalInput { get; private set; }
    public bool IsGrounded => isGrounded;
    public bool IsSliding => isSliding;
    public bool IsCrouching => isCrouching;

    #region Unity Lifecycle
    private void Start()
    {
        InitializeComponents();
    }

    private void Update()
    {
        HandleInput();
        UpdateTimers();
    }

    private void FixedUpdate()
    {
        CheckGroundStatus();
        ApplyMovement();
    }
    #endregion

    #region Initialization
    private void InitializeComponents()
    {
        rb = GetComponent<Rigidbody>();
        rb.drag = rigidbodyDrag;
        capsuleCollider = GetComponent<CapsuleCollider>();
        activeGroundCheck = groundCheckNormal;

        // Validate required references
        if (groundCheckNormal == null || groundCheckCrouched == null)
        {
            Debug.LogError($"Ground check transforms not assigned on {gameObject.name}");
        }
    }
    #endregion

    #region Input Handling
    private void HandleInput()
    {
        // Capture movement input
        HorizontalInput = Input.GetAxisRaw("Horizontal");
        VerticalInput = Input.GetAxisRaw("Vertical");

        movementInput = (transform.forward * VerticalInput + transform.right * HorizontalInput).normalized;

        // Jump input
        if (Input.GetButtonDown("Jump"))
        {
            HandleJump();
        }

        // Crouch input
        HandleCrouchInput();

        // Slide input
        if (Input.GetKeyDown(KeyCode.LeftShift) && CanStartSlide())
        {
            StartSlide();
        }
    }

    private void HandleJump()
    {
        if (isGrounded && !isSliding)
        {
            float force = isJumpEnhanced ? enhancedJumpForce : jumpForce;
            rb.AddForce(Vector3.up * force, ForceMode.Impulse);
            isJumpEnhanced = false;
        }
        else if (isSliding)
        {
            // Queue enhanced jump to trigger at the end of the slide
            isJumpEnhanced = true;
        }
    }

    private void HandleCrouchInput()
    {
        if (isSliding) return; // Can't manually crouch while sliding

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            SetCrouchState(true);
        }
        else if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            SetCrouchState(false);
        }
    }
    #endregion

    #region Movement Logic
    private void ApplyMovement()
    {
        // Skip movement if climbing
        if (ladderClimbing != null && ladderClimbing.isClimbing) return;

        if (isSliding)
        {
            ApplySlideMovement();
        }
        else if (isGrounded)
        {
            ApplyGroundMovement();
        }
        else
        {
            ApplyAirMovement();
        }
    }

    private void ApplyGroundMovement()
    {
        Vector3 newVelocity = movementInput * moveSpeed;
        newVelocity.y = rb.velocity.y; // Preserve vertical velocity
        rb.velocity = newVelocity;
    }

    private void ApplyAirMovement()
    {
        // Apply limited control while airborne
        Vector3 airMovement = movementInput * moveSpeed * airControlFactor;
        Vector3 newVelocity = rb.velocity + airMovement * Time.fixedDeltaTime;

        // Clamp horizontal speed
        Vector3 horizontalVelocity = new Vector3(newVelocity.x, 0, newVelocity.z);
        if (horizontalVelocity.magnitude > maxAirSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxAirSpeed;
            newVelocity = new Vector3(horizontalVelocity.x, newVelocity.y, horizontalVelocity.z);
        }

        rb.velocity = newVelocity;
    }

    private void ApplySlideMovement()
    {
        // Maintain consistent slide velocity
        Vector3 slideVelocity = slideDirection * slideSpeed;
        slideVelocity.y = rb.velocity.y; // Preserve vertical velocity
        rb.velocity = slideVelocity;
    }
    #endregion

    #region Sliding System
    private bool CanStartSlide()
    {
        return isGrounded && !isSliding && slideCooldownTimer <= 0f;
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;
        slideCooldownTimer = slideCooldown;

        // Determine slide direction based on current movement
        slideDirection = movementInput.magnitude > 0.1f ? movementInput : transform.forward;

        SetCrouchState(true);
    }

    private void EndSlide()
    {
        isSliding = false;
        SetCrouchState(false);

        // Perform queued enhanced jump automatically if player pressed jump during slide
        if (isJumpEnhanced)
        {
            rb.AddForce(Vector3.up * enhancedJumpForce, ForceMode.Impulse);
            isJumpEnhanced = false;
        }
    }

    private void UpdateSlideTimer()
    {
        if (!isSliding) return;

        slideTimer -= Time.deltaTime;
        if (slideTimer <= 0f)
        {
            EndSlide();
        }
    }
    #endregion

    #region Crouching System
    private void SetCrouchState(bool crouching)
    {
        isCrouching = crouching;
        capsuleCollider.height = crouching ? crouchHeight : normalHeight;
        activeGroundCheck = crouching ? groundCheckCrouched : groundCheckNormal;
    }
    #endregion

    #region Ground Detection
    private void CheckGroundStatus()
    {
        isGrounded = Physics.Raycast(
            activeGroundCheck.position,
            Vector3.down,
            groundCheckDistance,
            groundMask
        );
    }
    #endregion

    #region Timer Management
    private void UpdateTimers()
    {
        UpdateSlideTimer();

        if (slideCooldownTimer > 0f)
        {
            slideCooldownTimer -= Time.deltaTime;
        }
    }
    #endregion

    #region Debug Visualization
    private void OnDrawGizmosSelected()
    {
        if (activeGroundCheck == null) return;

        // Visualize ground check ray
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Vector3 start = activeGroundCheck.position;
        Vector3 end = start + Vector3.down * groundCheckDistance;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, 0.1f);

        // Visualize movement direction
        if (Application.isPlaying && movementInput.magnitude > 0.1f)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(transform.position, movementInput * 2f);
        }

        // Visualize slide direction
        if (Application.isPlaying && isSliding)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, slideDirection * 3f);
        }
    }
    #endregion
}