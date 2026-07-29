using UnityEngine;

/// <summary>
/// ScriptableObject that holds projectile configuration data.
/// Create assets via: Assets > Create > BrokenHalo > Projectile Data.
/// </summary>
[CreateAssetMenu(fileName = "NewProjectile", menuName = "BrokenHalo/Projectile Data")]
public class ProjectileData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Display name of the projectile type.")]
    public string projectileName = "Energy Ball";

    [Header("Movement")]
    [Tooltip("Speed in units per second.")]
    public float speed = 15f;

    [Tooltip("Seconds before auto-destruction.")]
    public float lifetime = 5f;

    [Header("Damage")]
    [Tooltip("Damage dealt on hit.")]
    public float damage = 10f;

    [Header("Prefabs")]
    [Tooltip("The projectile prefab.")]
    public GameObject prefab;
}
