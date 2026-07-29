using UnityEngine;

/// <summary>
/// Detects a target within a configurable field of view and line of sight.
/// Uses a 180° cone by default (90° to each side of forward).
/// </summary>
public class EnemyVisionSensor : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField]
    private float detectionRange = 15f;

    [SerializeField]
    [Range(30f, 180f)]
    private float fieldOfView = 180f;

    [SerializeField]
    private float eyeHeight = 1.7f;

    [Header("Target")]
    [SerializeField]
    private Transform target;

    [SerializeField]
    private string[] targetTags = { "Player" };

    [Header("Obstacles")]
    [SerializeField]
    [Tooltip("Layers that block line of sight (walls, props). If empty, no obstacles are detected.")]
    private LayerMask obstacleLayer = ~0;

    [Header("Debug")]
    [SerializeField]
    private bool drawFOV = false;

    private Vector3 eyePosition;
    private bool targetDetected;
    private Vector3 lastSeenPosition;

    /// <summary>
    /// Occurs when the target enters detection range and line of sight.
    /// </summary>
    public event System.Action OnTargetDetected;

    /// <summary>
    /// Occurs when the target leaves detection range or line of sight.
    /// </summary>
    public event System.Action OnTargetLost;

    /// <summary>
    /// Gets a value indicating whether the target is currently detected.
    /// </summary>
    public bool IsTargetDetected => targetDetected;

    /// <summary>
    /// Gets the last known world position of the target.
    /// </summary>
    public Vector3 LastSeenPosition => lastSeenPosition;

    /// <summary>
    /// Gets the current target transform.
    /// </summary>
    public Transform Target => target;

    private void Awake()
    {
        if (target == null)
            FindTargetByTag();

        if (target == null)
            Debug.LogWarning("[EnemyVision] No target found. Assign one in the Inspector or ensure the player has the 'Player' tag.", gameObject);
    }

    private void Update()
    {
        eyePosition = transform.position + Vector3.up * eyeHeight;

        if (target == null)
            return;

        bool canSee = CanSeeTarget();

        if (canSee && !targetDetected)
        {
            targetDetected = true;
            lastSeenPosition = target.position;
            OnTargetDetected?.Invoke();
        }
        else if (!canSee && targetDetected)
        {
            targetDetected = false;
            OnTargetLost?.Invoke();
        }

        if (canSee)
        {
            lastSeenPosition = target.position;
        }
    }

    /// <summary>
    /// Evaluates whether the target is within FOV and has clear line of sight.
    /// </summary>
    /// <returns><see langword="true"/> if the target is visible; otherwise, <see langword="false"/>.</returns>
    private bool CanSeeTarget()
    {
        Vector3 directionToTarget = target.position - eyePosition;
        float distance = directionToTarget.magnitude;

        if (distance > detectionRange)
            return false;

        float angle = Vector3.Angle(transform.forward, directionToTarget);

        if (angle > fieldOfView * 0.5f)
            return false;

        return HasLineOfSight(target.position);
    }

    /// <summary>
    /// Performs a raycast to verify there are no obstacles between the eye and the target.
    /// </summary>
    /// <param name="targetPosition">World position to raycast toward.</param>
    /// <returns><see langword="true"/> if the path is clear; otherwise, <see langword="false"/>.</returns>
    private bool HasLineOfSight(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - eyePosition).normalized;
        float distance = Vector3.Distance(eyePosition, targetPosition);

        if (Physics.Raycast(eyePosition, direction, out RaycastHit hit, distance, obstacleLayer))
        {
            if (!hit.transform.IsChildOf(target) && hit.transform != target)
                return false;
        }

        return true;
    }

    private void FindTargetByTag()
    {
        foreach (string tag in targetTags)
        {
            GameObject found = GameObject.FindWithTag(tag);
            if (found != null)
            {
                target = found.transform;
                return;
            }
        }
    }

    /// <summary>
    /// Assigns a new target at runtime.
    /// </summary>
    /// <param name="newTarget">Transform to track.</param>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    /// <summary>
    /// Resets the detection state.
    /// </summary>
    public void ResetState()
    {
        targetDetected = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawFOV)
            return;

        Vector3 eye = transform.position + Vector3.up * eyeHeight;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eye, detectionRange);

        float halfFOV = fieldOfView * 0.5f;

        Gizmos.color = Color.green;
        Vector3 leftDir = Quaternion.AngleAxis(-halfFOV, Vector3.up) * transform.forward;
        Vector3 rightDir = Quaternion.AngleAxis(halfFOV, Vector3.up) * transform.forward;

        Gizmos.DrawRay(eye, leftDir * detectionRange);
        Gizmos.DrawRay(eye, rightDir * detectionRange);

        int segments = 20;
        float angleStep = fieldOfView / segments;
        Vector3 prevPoint = eye + Quaternion.AngleAxis(-halfFOV, Vector3.up) * transform.forward * detectionRange;

        for (int i = 1; i <= segments; i++)
        {
            float currentAngle = -halfFOV + i * angleStep;
            Vector3 nextPoint = eye + Quaternion.AngleAxis(currentAngle, Vector3.up) * transform.forward * detectionRange;
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }

        if (target != null)
        {
            Gizmos.color = targetDetected ? Color.red : Color.gray;
            Gizmos.DrawLine(eye, target.position);
        }
    }
}
