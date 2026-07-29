using UnityEngine;

/// <summary>
/// ScriptableObject that holds enemy configuration data.
/// Create assets via: Assets > Create > BrokenHalo > Enemy Data.
/// </summary>
[CreateAssetMenu(fileName = "NewEnemy", menuName = "BrokenHalo/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Display name of the enemy type.")]
    public string enemyName = "Basic Enemy";

    [Header("Health")]
    [Tooltip("Maximum hit points.")]
    public float maxHealth = 50f;

    [Header("Movement")]
    [Tooltip("Movement speed while patrolling.")]
    public float patrolSpeed = 3f;

    [Tooltip("Movement speed while chasing.")]
    public float chaseSpeed = 6f;

    [Header("Combat")]
    [Tooltip("Distance at which the enemy starts shooting.")]
    public float attackRange = 12f;

    [Tooltip("Seconds between shots.")]
    public float fireRate = 1.5f;

    [Tooltip("Damage dealt by each projectile.")]
    public float projectileDamage = 10f;

    [Tooltip("Speed of the projectile.")]
    public float projectileSpeed = 15f;

    [Header("Prefabs")]
    [Tooltip("The enemy prefab to instantiate.")]
    public GameObject enemyPrefab;

    [Tooltip("The projectile prefab used by this enemy.")]
    public GameObject projectilePrefab;
}
