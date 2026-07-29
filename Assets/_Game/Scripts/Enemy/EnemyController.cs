using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Controls the enemy FSM: Patrol (Wander), Chase, Attack.
/// Patrol generates random wander points with path validation and anti-stuck.
/// Reads speed and range from <see cref="EnemyData"/> when assigned.
/// Requires a baked NavMesh in the scene for pathfinding.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyVisionSensor))]
public class EnemyController : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }

    [Header("Data")]
    [SerializeField]
    [Tooltip("Enemy configuration data. Overrides speed/range fields when assigned.")]
    private EnemyData enemyData;

    [Header("Patrol (Wander)")]
    [SerializeField]
    private float patrolSpeed = 3f;

    [SerializeField]
    private float patrolStoppingDistance = 0.5f;

    [SerializeField]
    private float patrolMinDistance = 3f;

    [SerializeField]
    private float patrolMaxDistance = 15f;

    [SerializeField]
    private float patrolWaitMin = 1.5f;

    [SerializeField]
    private float patrolWaitMax = 4f;

    [SerializeField]
    private int maxPathRetries = 5;

    [SerializeField]
    private float stuckThreshold = 2f;

    [Header("Chase")]
    [SerializeField]
    private float chaseSpeed = 6f;

    [SerializeField]
    private float chaseStoppingDistance = 1.5f;

    [Header("Attack")]
    [SerializeField]
    [Tooltip("Distance at which the enemy stops chasing and starts shooting.")]
    private float attackRange = 12f;

    [SerializeField]
    [Tooltip("Speed while attacking (strafe).")]
    private float attackSpeed = 2f;

    [Header("Debug")]
    [SerializeField]
    private bool showDebug = true;

    private NavMeshAgent agent;
    private EnemyMovement movement;
    private EnemyVisionSensor vision;
    private EnemyCombat combat;
    private Animator animator;
    private State currentState;
    private Vector3 currentPatrolTarget;
    private float waitTimer;
    private float currentWaitTime;
    private float stuckTimer;
    private Vector3 lastPosition;
    private bool isWaiting;
    private bool hasPatrolTarget;
    private bool navMeshValid;
    private NavMeshPath cachedPath;

    public State CurrentState => currentState;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        movement = GetComponent<EnemyMovement>();
        vision = GetComponent<EnemyVisionSensor>();
        combat = GetComponent<EnemyCombat>();
        animator = GetComponent<Animator>();

        agent.updatePosition = false;
        agent.updateRotation = false;
        cachedPath = new NavMeshPath();
    }
 
    private void Start()
    {
        ApplyEnemyData();

        navMeshValid = NavMesh.SamplePosition(transform.position, out _, 25f, NavMesh.AllAreas);

        if (!navMeshValid)
        {
            Vector3 snapped = SnapToNearestNavMesh(25f);

            if (snapped != Vector3.zero)
            {
                transform.position = snapped;
                navMeshValid = true;

                if (showDebug)
                    Debug.Log($"[Enemy] Snapped to NavMesh at {snapped}", gameObject);
            }
            else
            {
                Debug.LogWarning("[Enemy] No NavMesh found. Enemy may not move correctly.", gameObject);
            }
        }

        vision.OnTargetDetected += HandleTargetDetected;
        vision.OnTargetLost += HandleTargetLost;

        lastPosition = transform.position;
        ChangeState(State.Patrol);
    }

    /// <summary>
    /// Applies values from <see cref="EnemyData"/> if assigned, overriding serialized defaults.
    /// </summary>
    private void ApplyEnemyData()
    {
        if (enemyData == null)
            return;

        patrolSpeed = enemyData.patrolSpeed;
        chaseSpeed = enemyData.chaseSpeed;
        attackRange = enemyData.attackRange;
    }

    private void Update()
    {
        SyncCharacterControllerPosition();

        switch (currentState)
        {
            case State.Patrol:
                UpdatePatrol();
                break;
            case State.Chase:
                UpdateChase();
                break;
            case State.Attack:
                UpdateAttack();
                break;
        }

        agent.nextPosition = transform.position;
    }

    private void LateUpdate()
    {
        Vector3 desiredVelocity = agent.desiredVelocity;
        Vector3 moveDirection = desiredVelocity.sqrMagnitude > 0.01f ? desiredVelocity.normalized : Vector3.zero;

        movement.Move(moveDirection);

        if (moveDirection.sqrMagnitude > 0.001f)
            movement.RotateTowards(moveDirection);

        UpdateAnimator(moveDirection);
    }

    /// <summary>
    /// Synchronizes the CharacterController's internal position with the transform
    /// after the NavMeshAgent has moved the object. This prevents double-movement
    /// by ensuring the CharacterController starts from the correct position before
    /// applying gravity in <see cref="EnemyMovement"/>.
    /// </summary>
    private void SyncCharacterControllerPosition()
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null && cc.enabled)
        {
            cc.enabled = false;
            cc.enabled = true;
        }
    }

    private void UpdateAnimator(Vector3 moveDirection)
    {
        if (animator == null)
            return;

        float normalizedSpeed = movement.CurrentSpeed / chaseSpeed;
        animator.SetFloat("Speed", normalizedSpeed);
        animator.SetBool("IsGrounded", movement.IsGrounded);
    }

    // ── Patrol (Wander) ────────────────────────────────────────────────────

    private void UpdatePatrol()
    {
        agent.speed = patrolSpeed;
        agent.stoppingDistance = patrolStoppingDistance;

        if (isWaiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= currentWaitTime)
            {
                isWaiting = false;
                waitTimer = 0f;
                PickNewPatrolPoint();
            }

            return;
        }

        if (agent.pathPending)
            return;

        if (!hasPatrolTarget)
        {
            PickNewPatrolPoint();
            return;
        }

        float distance = Vector3.Distance(transform.position, currentPatrolTarget);

        if (distance <= agent.stoppingDistance + 0.1f)
        {
            agent.ResetPath();
            movement.Stop();
            isWaiting = true;
            waitTimer = 0f;
            currentWaitTime = Random.Range(patrolWaitMin, patrolWaitMax);
            hasPatrolTarget = false;
            return;
        }

        float movedDistance = Vector3.Distance(transform.position, lastPosition);

        if (movedDistance < 0.05f)
        {
            stuckTimer += Time.deltaTime;

            if (stuckTimer > stuckThreshold)
            {
                stuckTimer = 0f;
                PickNewPatrolPoint();
            }
        }
        else
        {
            stuckTimer = 0f;
        }

        lastPosition = transform.position;
        agent.SetDestination(currentPatrolTarget);
    }

    private void PickNewPatrolPoint()
    {
        for (int attempt = 0; attempt < maxPathRetries; attempt++)
        {
            Vector3 randomDir = Random.insideUnitSphere * patrolMaxDistance;
            randomDir.y = 0f;
            Vector3 candidate = transform.position + randomDir;

            float distFromSelf = Vector3.Distance(transform.position, candidate);

            if (distFromSelf < patrolMinDistance)
                continue;

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, patrolMaxDistance, NavMesh.AllAreas))
                continue;

            candidate = hit.position;

            if (agent.CalculatePath(candidate, cachedPath) && cachedPath.status == NavMeshPathStatus.PathComplete)
            {
                currentPatrolTarget = candidate;
                hasPatrolTarget = true;
                agent.SetDestination(currentPatrolTarget);
                return;
            }
        }

        hasPatrolTarget = false;
    }

    private Vector3 SnapToNearestNavMesh(float radius)
    {
        for (float r = 1f; r <= radius; r += 2f)
        {
            Vector3[] offsets = {
                Vector3.forward * r,
                Vector3.back * r,
                Vector3.left * r,
                Vector3.right * r,
                (Vector3.forward + Vector3.right).normalized * r,
                (Vector3.forward + Vector3.left).normalized * r,
                (Vector3.back + Vector3.right).normalized * r,
                (Vector3.back + Vector3.left).normalized * r
            };

            foreach (Vector3 offset in offsets)
            {
                Vector3 candidate = transform.position + offset;

                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                    return hit.position;
            }
        }

        return Vector3.zero;
    }

    // ── Chase ──────────────────────────────────────────────────────────────

    private void UpdateChase()
    {
        if (vision.Target == null)
        {
            ChangeState(State.Patrol);
            return;
        }

        float distance = Vector3.Distance(transform.position, vision.Target.position);

        if (distance <= attackRange)
        {
            ChangeState(State.Attack);
            return;
        }

        agent.speed = chaseSpeed;
        agent.stoppingDistance = chaseStoppingDistance;
        agent.SetDestination(vision.Target.position);
    }

    // ── Attack ─────────────────────────────────────────────────────────────

    private void UpdateAttack()
    {
        if (vision.Target == null)
        {
            ChangeState(State.Patrol);
            return;
        }

        float distance = Vector3.Distance(transform.position, vision.Target.position);

        if (distance > attackRange * 1.2f)
        {
            ChangeState(State.Chase);
            return;
        }

        agent.speed = attackSpeed;
        agent.stoppingDistance = attackRange * 0.8f;
        agent.SetDestination(vision.Target.position);

        if (combat != null)
            combat.TryFire(vision.Target.position);
    }

    // ── State transitions ──────────────────────────────────────────────────

    private void ChangeState(State newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
        waitTimer = 0f;

        if (newState == State.Attack && animator != null)
            animator.SetTrigger("Attack");

        if (showDebug)
            Debug.Log($"[Enemy] State -> {newState}", gameObject);
    }

    private void HandleTargetDetected()
    {
        if (combat != null)
            combat.ResetFireTimer();

        ChangeState(State.Chase);
    }

    private void HandleTargetLost()
    {
        isWaiting = false;
        waitTimer = 0f;
        hasPatrolTarget = false;
        ChangeState(State.Patrol);
    }

    // ── Debug ──────────────────────────────────────────────────────────────

#if UNITY_EDITOR
    private void OnGUI()
    {
        if (!showDebug || !Application.isPlaying)
            return;

        GUILayout.BeginArea(new Rect(10, 10, 280, 100));
        GUILayout.Label($"<b>Enemy</b>  State: {currentState}", new GUIStyle(GUI.skin.label) { richText = true });

        if (currentState == State.Patrol)
        {
            string waitInfo = isWaiting ? $"Waiting {waitTimer:F1}/{currentWaitTime:F1}s" : (hasPatrolTarget ? "Moving" : "Picking point...");
            GUILayout.Label($"Wander: {waitInfo}  Stuck: {stuckTimer:F1}s");
        }
        else
        {
            GUILayout.Label($"Detected: {vision.IsTargetDetected}  Speed: {agent.speed:F1}  Attack: {attackRange:F0}m");
        }

        GUILayout.Label($"NavMesh: {(navMeshValid ? "<color=green>OK</color>" : "<color=red>MISSING</color>")}", new GUIStyle(GUI.skin.label) { richText = true });
        GUILayout.EndArea();
    }
#endif

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.1f);
        Gizmos.DrawWireSphere(transform.position, patrolMaxDistance);

        Gizmos.color = new Color(1f, 1f, 0f, 0.15f);
        Gizmos.DrawWireSphere(transform.position, patrolMinDistance);

        if (!Application.isPlaying || !hasPatrolTarget)
            return;

        Gizmos.color = isWaiting ? Color.gray : Color.yellow;
        Gizmos.DrawSphere(currentPatrolTarget, 0.35f);
        Gizmos.DrawLine(transform.position, currentPatrolTarget);
    }
}
