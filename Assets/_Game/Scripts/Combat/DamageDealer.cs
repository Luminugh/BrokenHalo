using UnityEngine;

/// <summary>
/// Attach to a projectile or weapon hitbox to deal damage on contact.
/// Requires a Collider set as trigger.
/// </summary>
/// <remarks>
/// Use <see cref="SetOwner"/> to prevent the damage source from harming itself.
/// The owner and all its children are ignored during collision checks.
/// When pooling is active, the object is returned to the <see cref="ObjectPool"/> instead of destroyed.
/// </remarks>
[RequireComponent(typeof(Collider))]
public class DamageDealer : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Damage dealt per hit.")]
    private float damage = 10f;

    [SerializeField]
    [Tooltip("Layers that can receive damage.")]
    private LayerMask damageableLayers = ~0;

    [SerializeField]
    [Tooltip("Return to pool after hitting a target (if ObjectPool exists).")]
    private bool destroyOnHit = true;

    private GameObject owner;

    /// <summary>
    /// Gets or sets the damage amount.
    /// </summary>
    public float Damage
    {
        get => damage;
        set => damage = value;
    }

    /// <summary>
    /// Sets the owner of this damage dealer to prevent self-damage.
    /// </summary>
    /// <param name="ownerObject">The GameObject that spawned this dealer (e.g. the firing enemy or player).</param>
    public void SetOwner(GameObject ownerObject)
    {
        owner = ownerObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsOwnerOrChild(other.gameObject))
            return;

        if (((1 << other.gameObject.layer) & damageableLayers) == 0)
            return;

        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable == null)
            damageable = other.GetComponentInParent<IDamageable>();

        if (damageable != null && damageable.IsAlive)
        {
            damageable.TakeDamage(damage);

            if (destroyOnHit)
                ReturnOrDestroy();
        }
    }

    /// <summary>
    /// Determines whether the given GameObject is the owner or a child of the owner.
    /// </summary>
    /// <param name="target">The GameObject to check.</param>
    /// <returns><see langword="true"/> if the target is the owner or a descendant; otherwise, <see langword="false"/>.</returns>
    private bool IsOwnerOrChild(GameObject target)
    {
        if (owner == null)
            return false;

        if (target == owner)
            return true;

        return target.transform.IsChildOf(owner.transform);
    }

    /// <summary>
    /// Returns the object to the pool if one exists; otherwise destroys it.
    /// </summary>
    private void ReturnOrDestroy()
    {
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Return(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
