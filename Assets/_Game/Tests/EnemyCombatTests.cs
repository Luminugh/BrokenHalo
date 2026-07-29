using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Unit tests for <see cref="EnemyCombat"/>.
/// Covers: fire timer, CanFire property, ResetFireTimer, fire rate.
/// </summary>
[TestFixture]
public class EnemyCombatTests
{
    private GameObject gameObject;
    private EnemyCombat combat;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("TestEnemyCombat");
        gameObject.AddComponent<HealthSystem>();
        combat = gameObject.AddComponent<EnemyCombat>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void CanFire_InitiallyTrue()
    {
        Assert.IsTrue(combat.CanFire);
    }

    [Test]
    public void ResetFireTimer_SetsCanFireFalse()
    {
        combat.ResetFireTimer();
        Assert.IsFalse(combat.CanFire);
    }

    [Test]
    public void TryFire_WithNullPrefab_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => combat.TryFire(Vector3.zero));
    }

    [Test]
    public void TryFire_FarTarget_DoesNotFire()
    {
        combat.TryFire(Vector3.one * 1000f);
        Assert.IsTrue(combat.CanFire);
    }

    [Test]
    public void OnAttackHit_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => combat.OnAttackHit());
    }

    [Test]
    public void OnAttackEnd_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => combat.OnAttackEnd());
    }

    [Test]
    public void ApplyEnemyData_WithNull_DoesNotThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            var method = combat.GetType().GetMethod("ApplyEnemyData",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(combat, null);
        });
    }
}
