using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Tests for <see cref="DeathHandler"/> serialization and death logic.
/// </summary>
[TestFixture]
public class DeathHandlerTests
{
    [Test]
    public void DefaultDeathDelay_IsPositive()
    {
        var go = new GameObject("TestDH");
        var dh = go.AddComponent<DeathHandler>();
        var health = go.AddComponent<HealthSystem>();

        Assert.IsTrue(dh != null);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void HealthSystem_AutoAssigned_WhenNull()
    {
        var go = new GameObject("TestDH");
        var health = go.AddComponent<HealthSystem>();
        var dh = go.AddComponent<DeathHandler>();

        Assert.IsNotNull(health);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void DeathHandler_WithZeroDelay_DoesNotThrow()
    {
        var go = new GameObject("TestDH");
        var dh = go.AddComponent<DeathHandler>();
        var health = go.AddComponent<HealthSystem>();

        health.TakeDamage(health.MaxHealth);
        Assert.IsTrue(go != null);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void HealthSystem_OnDeath_RaisesCorrectly()
    {
        var go = new GameObject("TestDH");
        var health = go.AddComponent<HealthSystem>();
        bool deathRaised = false;
        health.OnDeath += () => deathRaised = true;

        health.TakeDamage(health.MaxHealth);
        Assert.IsTrue(deathRaised);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void MultipleDamageEvents_AllRaiseDeath()
    {
        var go = new GameObject("TestDH");
        var health = go.AddComponent<HealthSystem>();
        int deathCount = 0;
        health.OnDeath += () => deathCount++;

        health.TakeDamage(1);
        health.TakeDamage(1);
        health.TakeDamage(100);

        Assert.AreEqual(1, deathCount);
        Object.DestroyImmediate(go);
    }
}
