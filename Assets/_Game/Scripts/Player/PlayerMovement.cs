using UnityEngine;

/// <summary>
/// Player movement controller.
/// Handles ground movement, sprint, crouching, jumping, air acceleration, and double-shift dash.
/// Inherits gravity and smooth rotation from <see cref="MovementBase"/>.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MovementBase
{
    private const float GroundStopSpeed = 8f;
    private const float JumpRaycastOffset = 0.1f;
    private const float GroundSnapMargin = 0.05f;

    [Header("Movement")]
    [SerializeField]
    [InspectorName("Velocidad (m/s)")]
    private float moveSpeed = 5f;

    [SerializeField]
    [InspectorName("Suavizado giro (s)")]
    private float turnSmoothing = 0.1f;

    [Header("Sprint")]
    [SerializeField]
    [InspectorName("Multiplicador sprint")]
    private float sprintMultiplier = 1.8f;

    [Header("Crouch")]
    [SerializeField]
    [InspectorName("Multiplicador velocidad agachado")]
    [Tooltip("Crouch speed multiplier (0.6 = 60% normal speed)")]
    private float crouchSpeedMultiplier = 0.6f;

    [SerializeField]
    [InspectorName("Altura agachado (m)")]
    [Tooltip("Camera offset height while crouching")]
    private float crouchCameraHeight = 0.5f;

    [Header("Dash (Double Shift)")]
    [SerializeField]
    [InspectorName("Velocidad dash (m/s)")]
    private float dashSpeed = 18f;

    [SerializeField]
    [InspectorName("Duración dash (s)")]
    private float dashDuration = 0.12f;

    [SerializeField]
    [Tooltip("Max time between two Shift presses to trigger dash")]
    private float doubleTapWindow = 0.3f;

    [Header("Jump")]
    [SerializeField]
    [InspectorName("Altura salto (m)")]
    private float jumpHeight = 1.04f;

    [SerializeField]
    [InspectorName("Potencia salto")]
    private float jumpPower = 1.2f;

    [SerializeField]
    [InspectorName("Distancia para permitir salto cercano (m)")]
    private float groundJumpDistance = 0.3f;

    [Header("Bunny Hop / Air Acceleration")]
    [SerializeField]
    [InspectorName("Aceleración aérea (m/s^2)")]
    private float airAcceleration = 15f;

    [SerializeField]
    [InspectorName("Velocidad máxima en aire (m/s)")]
    private float maxAirSpeed = 0f;

    private Animator animator;
    private Vector3 velocity;
    private bool isCrouching;
    private bool isDashing;
    private bool dashUsedInAir;
    private float dashTimer;
    private float lastShiftTime = -1f;
    private Vector3 dashDirection = Vector3.forward;

    /// <summary>
    /// Gets a value indicating whether the player is crouching.
    /// </summary>
    public bool IsCrouching => isCrouching;

    /// <summary>
    /// Gets the crouch camera offset height used by <see cref="CameraController"/>.
    /// </summary>
    public float CrouchCameraHeight => crouchCameraHeight;

    /// <summary>
    /// Gets or sets a value indicating whether the player is currently attacking.
    /// Set externally by <see cref="PlayerCombat"/>.
    /// </summary>
    public bool Atacando { get; set; }

    /// <summary>
    /// Initializes component references.
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Executes the main movement cycle: input, state, gravity, dash, and final displacement.
    /// </summary>
    private void Update()
    {
        bool jumpPressed = GetJumpInput();
        isCrouching = GetCrouchInput();

        DetectDoubleShift();

        if (Controller.isGrounded)
            dashUsedInAir = false;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        if (isDashing)
        {
            UpdateDashMovement();
        }
        else if (Controller.isGrounded)
        {
            UpdateGroundMovement(horizontal, vertical);
        }
        else
        {
            UpdateAirMovement(horizontal, vertical);
        }

        UpdateGravity(jumpPressed);
        ApplyFinalMovement();
        UpdateAnimator();
    }

    private bool GetJumpInput()
    {
        return Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space);
    }

    private bool GetCrouchInput()
    {
        return Input.GetKey(KeyCode.LeftControl);
    }

    private void DetectDoubleShift()
    {
        bool shiftPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);

        if (shiftPressed)
        {
            bool withinWindow = lastShiftTime > 0f && Time.time - lastShiftTime <= doubleTapWindow;

            if (withinWindow)
            {
                StartDash();
                lastShiftTime = -1f;
            }
            else
            {
                lastShiftTime = Time.time;
            }
        }
        else if (lastShiftTime > 0f && Time.time - lastShiftTime > doubleTapWindow)
        {
            lastShiftTime = -1f;
        }
    }

    private float GetSprintMultiplier()
    {
        bool wantsSprint = !isDashing && !isCrouching && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        return wantsSprint ? sprintMultiplier : 1f;
    }

    private Vector3 GetHorizontalDirection(float horizontal, float vertical)
    {
        Vector3 input = new Vector3(horizontal, 0f, vertical);

        if (input.sqrMagnitude < 0.0001f)
            return Vector3.zero;

        return transform.TransformDirection(input.normalized).normalized;
    }

    private void UpdateGroundMovement(float horizontal, float vertical)
    {
        float sprintMult = GetSprintMultiplier();
        float crouchMult = isCrouching ? crouchSpeedMultiplier : 1f;
        float currentSpeed = moveSpeed * sprintMult * crouchMult;

        if (horizontal != 0f || vertical != 0f)
        {
            Vector3 dir = GetHorizontalDirection(horizontal, vertical);
            Vector3 horizVel = dir * currentSpeed;

            velocity.x = horizVel.x;
            velocity.z = horizVel.z;

            ApplyRotation(dir);
        }
        else
        {
            velocity.x = Mathf.Lerp(velocity.x, 0f, GroundStopSpeed * Time.deltaTime);
            velocity.z = Mathf.Lerp(velocity.z, 0f, GroundStopSpeed * Time.deltaTime);
        }
    }

    private void UpdateAirMovement(float horizontal, float vertical)
    {
        if (horizontal == 0f && vertical == 0f)
            return;

        Vector3 dir = GetHorizontalDirection(horizontal, vertical);
        Vector3 accel = dir * airAcceleration * Time.deltaTime;

        velocity.x += accel.x;
        velocity.z += accel.z;

        ClampAirSpeed();
        ApplyRotation(dir);
    }

    private void ClampAirSpeed()
    {
        if (maxAirSpeed <= 0f)
            return;

        Vector2 horizVel = new Vector2(velocity.x, velocity.z);

        if (horizVel.magnitude <= maxAirSpeed)
            return;

        Vector2 clamped = horizVel.normalized * maxAirSpeed;
        velocity.x = clamped.x;
        velocity.z = clamped.y;
    }

    private void StartDash()
    {
        if (!Controller.isGrounded && dashUsedInAir)
            return;

        Vector3 moveDir = GetHorizontalDirection(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        dashDirection = moveDir.sqrMagnitude > 0f ? moveDir : transform.forward;

        isDashing = true;
        dashTimer = dashDuration;

        if (animator != null)
            animator.SetTrigger("Dash");

        if (!Controller.isGrounded)
            dashUsedInAir = true;
    }

    private void UpdateDashMovement()
    {
        Vector3 dashVel = dashDirection * dashSpeed;
        velocity.x = dashVel.x;
        velocity.z = dashVel.z;

        if (!Controller.isGrounded)
            velocity.y = 0f;

        dashTimer -= Time.deltaTime;
        if (dashTimer <= 0f)
        {
            isDashing = false;
            velocity.x = 0f;
            velocity.z = 0f;
        }
    }

    private void UpdateGravity(bool jumpPressed)
    {
        if (isDashing && !Controller.isGrounded)
        {
            velocity.y = 0f;
            return;
        }

        if (Controller.isGrounded)
        {
            if (velocity.y < 0f)
                velocity.y = groundedGravity;

            if (jumpPressed && !isCrouching)
                velocity.y = CalculateJumpVelocity();

            return;
        }

        if (jumpPressed && !isCrouching && velocity.y <= 0f && CanGroundJump())
        {
            velocity.y = CalculateJumpVelocity();
            return;
        }

        ApplyGravity();
        velocity.y = VerticalVelocity;
    }

    private bool CanGroundJump()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * JumpRaycastOffset;
        float maxDist = groundJumpDistance + GroundSnapMargin;
        return Physics.Raycast(rayOrigin, Vector3.down, maxDist);
    }

    private float CalculateJumpVelocity()
    {
        return Mathf.Sqrt(2f * jumpHeight * -gravity) * jumpPower;
    }

    private void ApplyFinalMovement()
    {
        Vector3 move = velocity * Time.deltaTime;

        if (isDashing && !Controller.isGrounded)
            move.y = 0f;

        Controller.Move(move);
    }

    private void UpdateAnimator()
    {
        if (animator == null)
            return;

        float horizontalSpeed = new Vector3(velocity.x, 0f, velocity.z).magnitude;
        float normalizedSpeed = Mathf.InverseLerp(0f, moveSpeed * sprintMultiplier, horizontalSpeed);

        animator.SetFloat("Speed", normalizedSpeed);
        animator.SetBool("IsGrounded", Controller.isGrounded);
        animator.SetBool("IsCrouching", isCrouching);
    }
}
