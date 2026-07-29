using System.Collections;
using UnityEngine;

/// <summary>
/// Handles the player's melee combat: equip sword with key 1, attack with left click.
/// Reads configuration from <see cref="WeaponData"/> when assigned; falls back to serialized fields.
/// Includes a swing animation and prevents self-damage.
/// </summary>
public class PlayerCombat : MonoBehaviour
{
    [Header("Data")]
    [SerializeField]
    [Tooltip("Weapon configuration data. Overrides serialized fields when assigned.")]
    private WeaponData weaponData;

    [Header("References")]
    [SerializeField]
    private GameObject swordObject;

    [SerializeField]
    private Transform attackPoint;

    [SerializeField]
    private Animator animator;

    [Header("Attack Settings")]
    [SerializeField]
    private float attackRange = 1.5f;

    [SerializeField]
    private float attackDamage = 25f;

    [SerializeField]
    private float attackCooldown = 0.5f;

    [SerializeField]
    private LayerMask hitLayers = ~0;

    [Header("Swing Animation")]
    [SerializeField]
    private float swingAngle = 90f;

    [SerializeField]
    private float swingDuration = 0.2f;

    private bool swordEquipped;
    private float cooldownTimer;
    private PlayerMovement playerMovement;
    private HealthSystem healthSystem;
    private Quaternion swordRestRotation;

    public bool IsSwordEquipped => swordEquipped;
    public bool IsAttacking { get; private set; }

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        healthSystem = GetComponent<HealthSystem>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Start()
    {
        ApplyWeaponData();

        if (swordObject != null)
        {
            swordObject.SetActive(false);
            swordRestRotation = swordObject.transform.localRotation;
        }
    }

    /// <summary>
    /// Applies values from <see cref="WeaponData"/> if assigned, overriding serialized defaults.
    /// </summary>
    private void ApplyWeaponData()
    {
        if (weaponData == null)
            return;

        attackDamage = weaponData.damage;
        attackRange = weaponData.attackRange;
        attackCooldown = weaponData.attackCooldown;
        swingAngle = weaponData.swingAngle;
        swingDuration = weaponData.swingDuration;
    }

    private void Update()
    {
        if (healthSystem != null && !healthSystem.IsAlive)
            return;

        HandleEquipToggle();
        HandleAttackInput();
        UpdateCooldown();
    }

    private void HandleEquipToggle()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            swordEquipped = !swordEquipped;

            if (swordObject != null)
                swordObject.SetActive(swordEquipped);

            if (!swordEquipped)
            {
                IsAttacking = false;
                if (playerMovement != null)
                    playerMovement.Atacando = false;
            }
        }
    }

    private void HandleAttackInput()
    {
        if (!swordEquipped)
            return;
        if (cooldownTimer > 0f)
            return;
        if (IsAttacking)
            return;
        if (Input.GetMouseButtonDown(0))
            PerformAttack();
    }

    private void PerformAttack()
    {
        IsAttacking = true;
        if (playerMovement != null)
            playerMovement.Atacando = true;

        cooldownTimer = attackCooldown;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }
        else
        {
            DealAttackDamage();
            StartCoroutine(FallbackSwingAnimation());
        }
    }

    /// <summary>
    /// Called by Animation Event at the sword impact frame.
    /// If no Animator exists, damage is dealt immediately in PerformAttack.
    /// </summary>
    public void OnAttackHit()
    {
        DealAttackDamage();
    }

    /// <summary>
    /// Called by Animation Event when the attack animation ends.
    /// </summary>
    public void OnAttackEnd()
    {
        IsAttacking = false;
        if (playerMovement != null)
            playerMovement.Atacando = false;
    }

    private void DealAttackDamage()
    {
        if (attackPoint == null)
            return;

        Collider[] hits = Physics.OverlapSphere(attackPoint.position, attackRange, hitLayers);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].gameObject == gameObject)
                continue;
            if (hits[i].transform.IsChildOf(transform))
                continue;

            IDamageable damageable = hits[i].GetComponent<IDamageable>();
            if (damageable == null)
                damageable = hits[i].GetComponentInParent<IDamageable>();

            if (damageable != null && damageable.IsAlive)
                damageable.TakeDamage(attackDamage);
        }
    }

    private IEnumerator FallbackSwingAnimation()
    {
        float elapsed = 0f;
        Quaternion startRot = swordRestRotation;
        Quaternion midRot = startRot * Quaternion.Euler(swingAngle, 0f, 0f);

        while (elapsed < swingDuration * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (swingDuration * 0.5f);
            t = t * t * (3f - 2f * t);
            if (swordObject != null)
                swordObject.transform.localRotation = Quaternion.Slerp(startRot, midRot, t);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < swingDuration * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (swingDuration * 0.5f);
            t = t * t * (3f - 2f * t);
            if (swordObject != null)
                swordObject.transform.localRotation = Quaternion.Slerp(midRot, startRot, t);
            yield return null;
        }

        if (swordObject != null)
            swordObject.transform.localRotation = startRot;

        IsAttacking = false;
        if (playerMovement != null)
            playerMovement.Atacando = false;
    }

    private void UpdateCooldown()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
