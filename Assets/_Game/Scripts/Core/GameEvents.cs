using System;
using UnityEngine;

/// <summary>
/// Static event bus that decouples systems from each other.
/// Subscribe/unsubscribe in OnEnable/OnDisable to avoid leaks.
/// </summary>
/// <remarks>
/// <para>Usage:</para>
/// <code>
/// // Publisher
/// GameEvents.EnemyKilled.Invoke(enemy.transform.position, enemyPoints);
///
/// // Subscriber (in OnEnable)
/// GameEvents.EnemyKilled += OnEnemyKilled;
/// </code>
/// All events are thread-safe and null-checked before invocation.
/// </remarks>
public static class GameEvents
{
    // ── Combat ────────────────────────────────────────────────────────────

    /// <summary>
    /// Raised when any entity dies. Parameters: dead entity's transform, position.
    /// </summary>
    public static event Action<Transform, Vector3> EntityDied;

    /// <summary>
    /// Raised when the player kills an enemy. Parameters: enemy position, score value.
    /// </summary>
    public static event Action<Vector3, int> EnemyKilled;

    /// <summary>
    /// Raised when the player takes damage. Parameters: damage amount, remaining health.
    /// </summary>
    public static event Action<float, float> PlayerDamaged;

    /// <summary>
    /// Raised when the player heals. Parameters: heal amount, current health.
    /// </summary>
    public static event Action<float, float> PlayerHealed;

    /// <summary>
    /// Raised when the player fires a projectile. Parameters: fire origin, direction.
    /// </summary>
    public static event Action<Vector3, Vector3> ProjectileFired;

    // ── UI ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Raised when the game over screen should appear.
    /// </summary>
    public static event Action GameOverShown;

    /// <summary>
    /// Raised when the game is paused or unpaused. Parameters: isPaused.
    /// </summary>
    public static event Action<bool> GamePaused;

    // ── Spawning ──────────────────────────────────────────────────────────

    /// <summary>
    /// Raised when an enemy is spawned. Parameters: spawned enemy transform, spawn position.
    /// </summary>
    public static event Action<Transform, Vector3> EnemySpawned;

    // ── Invocation helpers ────────────────────────────────────────────────

    /// <summary>
    /// Raises <see cref="EntityDied"/>.
    /// </summary>
    /// <param name="entity">The entity that died.</param>
    /// <param name="position">World position of death.</param>
    public static void OnEntityDied(Transform entity, Vector3 position)
    {
        EntityDied?.Invoke(entity, position);
    }

    /// <summary>
    /// Raises <see cref="EnemyKilled"/>.
    /// </summary>
    /// <param name="position">Enemy position at death.</param>
    /// <param name="scoreValue">Score awarded for the kill.</param>
    public static void OnEnemyKilled(Vector3 position, int scoreValue)
    {
        EnemyKilled?.Invoke(position, scoreValue);
    }

    /// <summary>
    /// Raises <see cref="PlayerDamaged"/>.
    /// </summary>
    /// <param name="amount">Damage dealt.</param>
    /// <param name="remainingHealth">Player's health after damage.</param>
    public static void OnPlayerDamaged(float amount, float remainingHealth)
    {
        PlayerDamaged?.Invoke(amount, remainingHealth);
    }

    /// <summary>
    /// Raises <see cref="PlayerHealed"/>.
    /// </summary>
    /// <param name="amount">Health restored.</param>
    /// <param name="currentHealth">Player's health after healing.</param>
    public static void OnPlayerHealed(float amount, float currentHealth)
    {
        PlayerHealed?.Invoke(amount, currentHealth);
    }

    /// <summary>
    /// Raises <see cref="ProjectileFired"/>.
    /// </summary>
    /// <param name="origin">World position of the fire point.</param>
    /// <param name="direction">Normalized direction of travel.</param>
    public static void OnProjectileFired(Vector3 origin, Vector3 direction)
    {
        ProjectileFired?.Invoke(origin, direction);
    }

    /// <summary>
    /// Raises <see cref="GameOverShown"/>.
    /// </summary>
    public static void OnGameOverShown()
    {
        GameOverShown?.Invoke();
    }

    /// <summary>
    /// Raises <see cref="GamePaused"/>.
    /// </summary>
    /// <param name="isPaused">Whether the game is now paused.</param>
    public static void OnGamePaused(bool isPaused)
    {
        GamePaused?.Invoke(isPaused);
    }

    /// <summary>
    /// Raises <see cref="EnemySpawned"/>.
    /// </summary>
    /// <param name="enemy">Spawned enemy transform.</param>
    /// <param name="position">Spawn world position.</param>
    public static void OnEnemySpawned(Transform enemy, Vector3 position)
    {
        EnemySpawned?.Invoke(enemy, position);
    }

    /// <summary>
    /// Removes all subscribers. Call on scene unload to prevent leaks.
    /// </summary>
    public static void ClearAll()
    {
        EntityDied = null;
        EnemyKilled = null;
        PlayerDamaged = null;
        PlayerHealed = null;
        ProjectileFired = null;
        GameOverShown = null;
        GamePaused = null;
        EnemySpawned = null;
    }
}
