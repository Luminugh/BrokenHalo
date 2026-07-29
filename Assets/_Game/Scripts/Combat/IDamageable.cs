/// <summary>
/// Defines the contract for any entity that can receive damage.
/// </summary>
public interface IDamageable
{
    /// <summary>
    /// Applies damage to this entity.
    /// </summary>
    /// <param name="amount">The amount of damage to apply.</param>
    void TakeDamage(float amount);

    /// <summary>
    /// Gets a value indicating whether this entity is alive.
    /// </summary>
    bool IsAlive { get; }

    /// <summary>
    /// Gets the current health value.
    /// </summary>
    float CurrentHealth { get; }

    /// <summary>
    /// Gets the maximum health value.
    /// </summary>
    float MaxHealth { get; }
}
