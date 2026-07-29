using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Provides a reusable health pool for any entity.
/// Attach to the Player or Enemy GameObject.
/// </summary>
public class HealthSystem : MonoBehaviour, IDamageable
{
    private static readonly HashSet<HealthSystem> allInstances = new HashSet<HealthSystem>();

    /// <summary>
    /// Gets all registered HealthSystem instances.
    /// </summary>
    public static IReadOnlyCollection<HealthSystem> AllInstances => allInstances;

    [Header("Health")]
    [SerializeField]
    [Tooltip("Maximum hit points.")]
    private float maxHealth = 100f;

    private float currentHealth;

    /// <summary>
    /// Occurs when health changes. Parameters: currentHealth, maxHealth.
    /// </summary>
    public event Action<float, float> OnHealthChanged;

    /// <summary>
    /// Occurs when the entity takes damage (non-lethal).
    /// </summary>
    public event Action OnDamaged;

    /// <summary>
    /// Occurs when the entity dies.
    /// </summary>
    public event Action OnDeath;

    /// <summary>
    /// Gets a value indicating whether this entity is alive.
    /// </summary>
    public bool IsAlive => currentHealth > 0f;

    /// <summary>
    /// Gets the current health value.
    /// </summary>
    public float CurrentHealth => currentHealth;

    /// <summary>
    /// Gets the maximum health value.
    /// </summary>
    public float MaxHealth => maxHealth;

    /// <summary>
    /// Gets the normalized health ratio (0–1).
    /// </summary>
    public float NormalizedHealth => maxHealth > 0f ? currentHealth / maxHealth : 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
        allInstances.Add(this);
    }

    private void OnDestroy()
    {
        allInstances.Remove(this);
    }

    /// <summary>
    /// Applies damage to this entity.
    /// </summary>
    /// <param name="amount">The amount of damage to apply.</param>
    public void TakeDamage(float amount)
    {
        if (!IsAlive || amount <= 0f)
            return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnDamaged?.Invoke();

        if (currentHealth <= 0f)
        {
            OnDeath?.Invoke();
        }
    }

    /// <summary>
    /// Restores health to this entity.
    /// </summary>
    /// <param name="amount">The amount of health to restore.</param>
    public void Heal(float amount)
    {
        if (!IsAlive || amount <= 0f)
            return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    /// <summary>
    /// Resets health to maximum.
    /// </summary>
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
