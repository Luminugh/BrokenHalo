using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Unit tests for <see cref="EnemyData"/> and <see cref="WeaponData"/> ScriptableObjects.
/// Verifies default values and data integrity.
/// Follows AAA (Arrange-Act-Assert) pattern per csharp-xunit skill.
/// </summary>
[TestFixture]
public class ScriptableObjectTests
{
    [Test]
    public void EnemyData_DefaultValues_AreValid()
    {
        // Arrange
        EnemyData data = ScriptableObject.CreateInstance<EnemyData>();

        // Assert
        Assert.Greater(data.maxHealth, 0f);
        Assert.Greater(data.patrolSpeed, 0f);
        Assert.Greater(data.chaseSpeed, 0f);
        Assert.Greater(data.attackRange, 0f);
        Assert.Greater(data.fireRate, 0f);
        Assert.Greater(data.projectileDamage, 0f);
        Assert.Greater(data.projectileSpeed, 0f);
    }

    [Test]
    public void WeaponData_DefaultValues_AreValid()
    {
        // Arrange
        WeaponData data = ScriptableObject.CreateInstance<WeaponData>();

        // Assert
        Assert.Greater(data.damage, 0f);
        Assert.Greater(data.attackRange, 0f);
        Assert.Greater(data.attackCooldown, 0f);
        Assert.Greater(data.swingAngle, 0f);
        Assert.Greater(data.swingDuration, 0f);
    }

    [Test]
    public void EnemyData_ChaseSpeed_GreaterThanPatrolSpeed()
    {
        // Arrange
        EnemyData data = ScriptableObject.CreateInstance<EnemyData>();

        // Assert
        Assert.GreaterOrEqual(data.chaseSpeed, data.patrolSpeed);
    }

    [Test]
    public void WeaponData_WeaponName_IsNotEmpty()
    {
        // Arrange
        WeaponData data = ScriptableObject.CreateInstance<WeaponData>();

        // Assert
        Assert.IsFalse(string.IsNullOrEmpty(data.weaponName));
    }

    [Test]
    public void EnemyData_EnemyName_IsNotEmpty()
    {
        // Arrange
        EnemyData data = ScriptableObject.CreateInstance<EnemyData>();

        // Assert
        Assert.IsFalse(string.IsNullOrEmpty(data.enemyName));
    }
}
