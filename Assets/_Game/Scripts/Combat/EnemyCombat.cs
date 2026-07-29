using UnityEngine;

/// <summary>
/// Handles the enemy's ranged combat: fires energy projectiles at the player during Chase.
/// Reads configuration from <see cref="EnemyData"/> when assigned; falls back to serialized fields.
/// Integrates with <see cref="EnemyController"/> state changes.
/// </summary>
public class EnemyCombat : MonoBehaviour
{
    [Header("Data")]
    [SerializeField]
    [Tooltip("Enemy configuration data. Overrides serialized fields when assigned.")]
    private EnemyData enemyData;

    [Header("References")]
    [SerializeField]
    [Tooltip("The projectile prefab to instantiate. Overridden by EnemyData if assigned.")]
    private GameObject projectilePrefab;

    [SerializeField]
    [Tooltip("Transform from where projectiles are fired.")]
    private Transform firePoint;

    [Header("Fire Settings")]
    [SerializeField]
    [Tooltip("Seconds between shots. Overridden by EnemyData if assigned.")]
    private float fireRate = 1.5f;

    [SerializeField]
    [Tooltip("Maximum distance to start shooting. Overridden by EnemyData if assigned.")]
    private float attackRange = 12f;

    [SerializeField]
    [Tooltip("Damage dealt by each projectile. Overridden by EnemyData if assigned.")]
    private float projectileDamage = 10f;

    [SerializeField]
    [Tooltip("Speed of the projectile. Overridden by EnemyData if assigned.")]
    private float projectileSpeed = 15f;

    [Header("Animation")]
    [SerializeField]
    private Animator animator;

    private float fireTimer;
    private EnemyController enemyController;
    private HealthSystem healthSystem;

    /// <summary>
    /// Gets a value indicating whether the enemy can fire.
    /// </summary>
    public bool CanFire => fireTimer <= 0f;

    private void Awake()
    {
        enemyController = GetComponent<EnemyController>();
        healthSystem = GetComponent<HealthSystem>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Start()
    {
        ApplyEnemyData();
        fireTimer = fireRate;
    }

    private void Update()
    {
        if (healthSystem != null && !healthSystem.IsAlive)
            return;

        if (fireTimer > 0f)
            fireTimer -= Time.deltaTime;
    }

    /// <summary>
    /// Applies values from <see cref="EnemyData"/> if assigned, overriding serialized defaults.
    /// </summary>
    private void ApplyEnemyData()
    {
        if (enemyData == null)
            return;

        if (enemyData.projectilePrefab != null)
            projectilePrefab = enemyData.projectilePrefab;

        fireRate = enemyData.fireRate;
        attackRange = enemyData.attackRange;
        projectileDamage = enemyData.projectileDamage;
        projectileSpeed = enemyData.projectileSpeed;
    }

    /// <summary>
    /// Called by EnemyController when in Chase state to evaluate shooting.
    /// </summary>
    /// <param name="targetPosition">World position of the player.</param>
    public void TryFire(Vector3 targetPosition)
    {
        if (projectilePrefab == null)
            return;

        if (fireTimer > 0f)
            return;

        float distance = Vector3.Distance(transform.position, targetPosition);

        if (distance > attackRange)
            return;

        FireProjectile(targetPosition);
        fireTimer = fireRate;
    }

    /// <summary>
    /// Spawns a projectile aimed at the target position and sets its owner to prevent self-damage.
    /// Uses <see cref="ObjectPool"/> when available; falls back to Instantiate.
    /// </summary>
    /// <param name="targetPosition">World position to aim the projectile toward.</param>
    private void FireProjectile(Vector3 targetPosition)
    {
        if (animator != null)
            animator.SetTrigger("Attack");

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 1.5f;
        Vector3 direction = (targetPosition - spawnPos).normalized;
        Quaternion rotation = Quaternion.LookRotation(direction);

        GameObject projectile;

        if (ObjectPool.Instance != null)
            projectile = ObjectPool.Instance.Get(projectilePrefab, spawnPos, rotation);
        else
            projectile = Instantiate(projectilePrefab, spawnPos, rotation);

        Projectile proj = projectile.GetComponent<Projectile>();
        if (proj != null)
            proj.SetSpeed(projectileSpeed);

        DamageDealer dealer = projectile.GetComponent<DamageDealer>();
        if (dealer != null)
        {
            dealer.Damage = projectileDamage;
            dealer.SetOwner(gameObject);
        }

        GameEvents.OnProjectileFired(spawnPos, direction);
    }

    /// <summary>
    /// Resets the fire timer. Called when entering Chase state.
    /// </summary>
    public void ResetFireTimer()
    {
        fireTimer = fireRate;
    }

    /// <summary>
    /// Called by Animation Event at the projectile spawn frame.
    /// Currently unused for ranged enemies; reserved for melee integration.
    /// </summary>
    public void OnAttackHit()
    {
    }

    /// <summary>
    /// Called by Animation Event when the attack animation ends.
    /// Currently unused for ranged enemies; reserved for melee integration.
    /// </summary>
    public void OnAttackEnd()
    {
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
