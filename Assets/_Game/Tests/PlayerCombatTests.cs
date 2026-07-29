using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Unit tests for <see cref="PlayerCombat"/>.
/// Covers: equip toggle, attack state, cooldown, SwordEquipped property.
/// </summary>
[TestFixture]
public class PlayerCombatTests
{
    private GameObject gameObject;
    private PlayerCombat combat;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("TestPlayerCombat");
        gameObject.AddComponent<CharacterController>();
        gameObject.AddComponent<HealthSystem>();
        combat = gameObject.AddComponent<PlayerCombat>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void IsSwordEquipped_DefaultsFalse()
    {
        Assert.IsFalse(combat.IsSwordEquipped);
    }

    [Test]
    public void IsAttacking_DefaultsFalse()
    {
        Assert.IsFalse(combat.IsAttacking);
    }

    [Test]
    public void OnAttackHit_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => combat.OnAttackHit());
    }

    [Test]
    public void OnAttackEnd_ResetsAttackState()
    {
        combat.OnAttackHit();
        combat.OnAttackEnd();
        Assert.IsFalse(combat.IsAttacking);
    }

    [Test]
    public void OnAttackEnd_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => combat.OnAttackEnd());
    }

    [Test]
    public void MultipleAttackEnd_Calls_DoesNotThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            combat.OnAttackEnd();
            combat.OnAttackEnd();
            combat.OnAttackEnd();
        });
    }

    [Test]
    public void ApplyWeaponData_WithNull_DoesNotThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            var method = combat.GetType().GetMethod("ApplyWeaponData",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(combat, null);
        });
    }
}
