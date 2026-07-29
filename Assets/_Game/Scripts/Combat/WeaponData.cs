using UnityEngine;

/// <summary>
/// ScriptableObject that holds weapon configuration data.
/// Create assets via: Assets > Create > BrokenHalo > Weapon Data.
/// </summary>
[CreateAssetMenu(fileName = "NewWeapon", menuName = "BrokenHalo/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Display name of the weapon.")]
    public string weaponName = "Sword";

    [Header("Attack Settings")]
    [Tooltip("Damage dealt per hit.")]
    public float damage = 25f;

    [Tooltip("Radius of the attack hit detection.")]
    public float attackRange = 1.5f;

    [Tooltip("Seconds between attacks.")]
    public float attackCooldown = 0.5f;

    [Header("Swing Animation")]
    [Tooltip("Rotation angle of the swing.")]
    public float swingAngle = 90f;

    [Tooltip("Duration of the full swing (forth + back).")]
    public float swingDuration = 0.2f;

    [Header("Prefabs")]
    [Tooltip("The sword prefab to instantiate.")]
    public GameObject swordPrefab;
}
