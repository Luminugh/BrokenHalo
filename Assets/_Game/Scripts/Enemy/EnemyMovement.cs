using UnityEngine;

/// <summary>
/// Handles gravity and vertical physics for the enemy via a <see cref="CharacterController"/>.
/// Horizontal movement is driven exclusively by the NavMeshAgent through <see cref="EnemyController"/>.
/// Inherits shared gravity and rotation from <see cref="MovementBase"/>.
/// </summary>
/// <remarks>
/// The stored <c>velocity</c> vector is used solely for animation queries (<see cref="CurrentSpeed"/>).
/// Horizontal components are kept for animation blending but are never
/// applied to the CharacterController, preventing double-movement with the NavMeshAgent.
/// </remarks>
[RequireComponent(typeof(CharacterController))]
public class EnemyMovement : MovementBase
{
    [Header("Animation Speed")]
    [SerializeField]
    [Tooltip("Maximum speed used to normalize the Speed animator parameter.")]
    private float speed = 5f;

    private Vector3 velocity;

    /// <summary>
    /// Gets the current horizontal speed of the enemy (animation-only, not applied to physics).
    /// </summary>
    public float CurrentSpeed => new Vector3(velocity.x, 0f, velocity.z).magnitude;

    /// <summary>
    /// Gets the configured maximum speed, used to normalize animator parameters.
    /// </summary>
    public float MaxSpeed => speed;

    /// <summary>
    /// Initializes component references via base class.
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
    }

    /// <summary>
    /// Synchronizes the CharacterController position with the transform after NavMeshAgent
    /// movement, then applies gravity and vertical displacement.
    /// </summary>
    private void Update()
    {
        if (Controller == null || !Controller.enabled || !gameObject.activeInHierarchy)
            return;

        SyncPositionFromAgent();
        ApplyGravity();
        VerticalVelocity = VerticalVelocity;
        ApplyVerticalMovement();
    }

    /// <summary>
    /// Stores the desired horizontal direction for animation blending.
    /// Does NOT move the enemy; horizontal movement is handled by the NavMeshAgent.
    /// </summary>
    /// <param name="direction">Normalized world-space direction of movement.</param>
    public void Move(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
        {
            velocity.x = Mathf.Lerp(velocity.x, 0f, 8f * Time.deltaTime);
            velocity.z = Mathf.Lerp(velocity.z, 0f, 8f * Time.deltaTime);
            return;
        }

        velocity.x = direction.x * speed;
        velocity.z = direction.z * speed;
    }

    /// <summary>
    /// Rotates the enemy smoothly toward <paramref name="direction"/>.
    /// Delegates to <see cref="MovementBase.ApplyRotation"/>.
    /// </summary>
    /// <param name="direction">Target direction in world space.</param>
    public void RotateTowards(Vector3 direction)
    {
        ApplyRotation(direction);
    }

    /// <summary>
    /// Stops all horizontal animation speed immediately.
    /// </summary>
    public void Stop()
    {
        velocity.x = 0f;
        velocity.z = 0f;
    }

    /// <summary>
    /// Synchronizes the CharacterController position with the transform
    /// so that gravity is applied from the correct origin after NavMeshAgent movement.
    /// </summary>
    private void SyncPositionFromAgent()
    {
        Controller.enabled = false;
        transform.position = transform.position;
        Controller.enabled = true;
    }

    /// <summary>
    /// Applies only vertical velocity (gravity) to the CharacterController.
    /// Horizontal movement is excluded to prevent double-movement with the NavMeshAgent.
    /// </summary>
    private void ApplyVerticalMovement()
    {
        Vector3 verticalMove = new Vector3(0f, VerticalVelocity, 0f) * Time.deltaTime;
        Controller.Move(verticalMove);
    }
}
