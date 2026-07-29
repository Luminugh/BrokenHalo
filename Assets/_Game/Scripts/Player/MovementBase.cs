using UnityEngine;

/// <summary>
/// Abstract base class providing shared gravity, ground detection, and smooth rotation
/// for both player and enemy movement controllers.
/// </summary>
/// <remarks>
/// Subclasses must call <see cref="ApplyGravity"/> and <see cref="ApplyRotation"/>
/// at the appropriate point in their update loop. This class does NOT own an Update method;
/// each subclass controls its own update lifecycle.
/// </remarks>
[RequireComponent(typeof(CharacterController))]
public abstract class MovementBase : MonoBehaviour
{
    /// <summary>
    /// Maximum downward velocity allowed before clamping (m/s).
    /// </summary>
    protected const float FallSpeedCap = -50f;

    [Header("Gravity")]
    [SerializeField]
    [Tooltip("Downward acceleration applied when airborne (m/s²).")]
    protected float gravity = -30f;

    [SerializeField]
    [Tooltip("Multiplier applied to gravity while falling to create a heavier feel.")]
    protected float fallMultiplier = 2.5f;

    [SerializeField]
    [Tooltip("Small downward force applied while grounded to keep the character pinned to the floor.")]
    protected float groundedGravity = -2f;

    [Header("Rotation")]
    [SerializeField]
    [Tooltip("Smoothing time for rotation toward movement direction (seconds).")]
    protected float rotationSmoothing = 0.1f;

    /// <summary>
    /// Cached CharacterController reference.
    /// </summary>
    protected CharacterController Controller { get; private set; }

    /// <summary>
    /// Current vertical velocity (m/s). Used by gravity and jump systems.
    /// </summary>
    protected float VerticalVelocity { get; set; }

    /// <summary>
    /// Gets a value indicating whether the character is on the ground.
    /// </summary>
    public bool IsGrounded => Controller.isGrounded;

    private float rotationVelocity;

    /// <summary>
    /// Obtains and caches the CharacterController reference.
    /// </summary>
    protected virtual void Awake()
    {
        Controller = GetComponent<CharacterController>();
    }

    /// <summary>
    /// Applies gravity to <see cref="VerticalVelocity"/> based on ground state and fall multiplier.
    /// Call this once per frame from the subclass Update.
    /// </summary>
    protected void ApplyGravity()
    {
        if (Controller.isGrounded && VerticalVelocity <= 0f)
        {
            VerticalVelocity = groundedGravity;
        }
        else
        {
            float effectiveGravity = VerticalVelocity < 0f ? gravity * fallMultiplier : gravity;
            VerticalVelocity += effectiveGravity * Time.deltaTime;

            if (VerticalVelocity < FallSpeedCap)
                VerticalVelocity = FallSpeedCap;
        }
    }

    /// <summary>
    /// Rotates the character smoothly toward <paramref name="direction"/>.
    /// </summary>
    /// <param name="direction">Target direction in world space.</param>
    protected void ApplyRotation(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationVelocity, rotationSmoothing);
        transform.rotation = Quaternion.Euler(0f, angle, 0f);
    }
}
