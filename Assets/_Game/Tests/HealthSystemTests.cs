using System.Linq;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Expanded unit tests for <see cref="HealthSystem"/>.
/// Covers: take damage, heal, reset, death, events, AllInstances registry.
/// </summary>
[TestFixture]
public class HealthSystemTests
{
    private GameObject gameObject;
    private HealthSystem healthSystem;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("TestEntity");
        healthSystem = gameObject.AddComponent<HealthSystem>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    // ── TakeDamage ────────────────────────────────────────────────────────

    [Test]
    public void TakeDamage_ReducesHealth()
    {
        float initial = healthSystem.CurrentHealth;
        healthSystem.TakeDamage(10f);
        Assert.Less(healthSystem.CurrentHealth, initial);
    }

    [Test]
    public void TakeDamage_CorrectAmount()
    {
        float before = healthSystem.CurrentHealth;
        healthSystem.TakeDamage(25f);
        Assert.AreEqual(before - 25f, healthSystem.CurrentHealth, 0.001f);
    }

    [Test]
    public void TakeDamage_DoesNotReduceBelowZero()
    {
        healthSystem.TakeDamage(999f);
        Assert.GreaterOrEqual(healthSystem.CurrentHealth, 0f);
    }

    [Test]
    public void TakeDamage_ZeroAmount_DoesNothing()
    {
        float initial = healthSystem.CurrentHealth;
        healthSystem.TakeDamage(0f);
        Assert.AreEqual(initial, healthSystem.CurrentHealth);
    }

    [Test]
    public void TakeDamage_NegativeAmount_DoesNothing()
    {
        float initial = healthSystem.CurrentHealth;
        healthSystem.TakeDamage(-5f);
        Assert.AreEqual(initial, healthSystem.CurrentHealth);
    }

    [Test]
    public void TakeDamage_WhenDead_DoesNothing()
    {
        healthSystem.TakeDamage(999f);
        float before = healthSystem.CurrentHealth;
        healthSystem.TakeDamage(10f);
        Assert.AreEqual(before, healthSystem.CurrentHealth);
    }

    [Test]
    public void TakeDamage_ExactLethal_DeathTriggered()
    {
        bool died = false;
        healthSystem.OnDeath += () => died = true;

        healthSystem.TakeDamage(healthSystem.MaxHealth);
        Assert.IsTrue(died);
        Assert.IsFalse(healthSystem.IsAlive);
    }

    [Test]
    public void TakeDamage_Lethal_DoesNotDoubleFire()
    {
        int deathCount = 0;
        healthSystem.OnDeath += () => deathCount++;

        healthSystem.TakeDamage(healthSystem.MaxHealth);
        healthSystem.TakeDamage(50f);
        Assert.AreEqual(1, deathCount);
    }

    // ── Heal ──────────────────────────────────────────────────────────────

    [Test]
    public void Heal_RestoresHealth()
    {
        healthSystem.TakeDamage(30f);
        float afterDamage = healthSystem.CurrentHealth;
        healthSystem.Heal(10f);
        Assert.Greater(healthSystem.CurrentHealth, afterDamage);
    }

    [Test]
    public void Heal_CorrectAmount()
    {
        healthSystem.TakeDamage(30f);
        float before = healthSystem.CurrentHealth;
        healthSystem.Heal(15f);
        Assert.AreEqual(before + 15f, healthSystem.CurrentHealth, 0.001f);
    }

    [Test]
    public void Heal_DoesNotExceedMaxHealth()
    {
        healthSystem.TakeDamage(10f);
        healthSystem.Heal(999f);
        Assert.LessOrEqual(healthSystem.CurrentHealth, healthSystem.MaxHealth);
    }

    [Test]
    public void Heal_ZeroAmount_DoesNothing()
    {
        healthSystem.TakeDamage(20f);
        float before = healthSystem.CurrentHealth;
        healthSystem.Heal(0f);
        Assert.AreEqual(before, healthSystem.CurrentHealth);
    }

    [Test]
    public void Heal_NegativeAmount_DoesNothing()
    {
        healthSystem.TakeDamage(20f);
        float before = healthSystem.CurrentHealth;
        healthSystem.Heal(-10f);
        Assert.AreEqual(before, healthSystem.CurrentHealth);
    }

    [Test]
    public void Heal_WhenDead_DoesNothing()
    {
        healthSystem.TakeDamage(999f);
        healthSystem.Heal(50f);
        Assert.IsFalse(healthSystem.IsAlive);
    }

    [Test]
    public void Heal_InvokesOnHealthChanged()
    {
        bool invoked = false;
        healthSystem.OnHealthChanged += (c, m) => invoked = true;

        healthSystem.TakeDamage(10f);
        invoked = false;
        healthSystem.Heal(5f);
        Assert.IsTrue(invoked);
    }

    // ── ResetHealth ───────────────────────────────────────────────────────

    [Test]
    public void ResetHealth_RestoresToMax()
    {
        healthSystem.TakeDamage(50f);
        healthSystem.ResetHealth();
        Assert.AreEqual(healthSystem.MaxHealth, healthSystem.CurrentHealth);
    }

    [Test]
    public void ResetHealth_InvokesOnHealthChanged()
    {
        bool invoked = false;
        healthSystem.OnHealthChanged += (c, m) => invoked = true;

        healthSystem.TakeDamage(30f);
        invoked = false;
        healthSystem.ResetHealth();
        Assert.IsTrue(invoked);
    }

    // ── IsAlive / NormalizedHealth ────────────────────────────────────────

    [Test]
    public void IsAlive_WhenFullHealth_ReturnsTrue()
    {
        Assert.IsTrue(healthSystem.IsAlive);
    }

    [Test]
    public void IsAlive_WhenZeroHealth_ReturnsFalse()
    {
        healthSystem.TakeDamage(999f);
        Assert.IsFalse(healthSystem.IsAlive);
    }

    [Test]
    public void NormalizedHealth_FullHealth_ReturnsOne()
    {
        Assert.AreEqual(1f, healthSystem.NormalizedHealth, 0.001f);
    }

    [Test]
    public void NormalizedHealth_HalfHealth_ReturnsHalf()
    {
        healthSystem.TakeDamage(healthSystem.MaxHealth * 0.5f);
        Assert.AreEqual(0.5f, healthSystem.NormalizedHealth, 0.01f);
    }

    [Test]
    public void NormalizedHealth_Dead_ReturnsZero()
    {
        healthSystem.TakeDamage(999f);
        Assert.AreEqual(0f, healthSystem.NormalizedHealth, 0.001f);
    }

    // ── Events ────────────────────────────────────────────────────────────

    [Test]
    public void TakeDamage_InvokesOnDamaged()
    {
        bool damaged = false;
        healthSystem.OnDamaged += () => damaged = true;
        healthSystem.TakeDamage(10f);
        Assert.IsTrue(damaged);
    }

    [Test]
    public void TakeDamage_Lethal_InvokesOnDeath()
    {
        bool died = false;
        healthSystem.OnDeath += () => died = true;
        healthSystem.TakeDamage(999f);
        Assert.IsTrue(died);
    }

    [Test]
    public void TakeDamage_NonLethal_DoesNotInvokeOnDeath()
    {
        bool died = false;
        healthSystem.OnDeath += () => died = true;
        healthSystem.TakeDamage(1f);
        Assert.IsFalse(died);
    }

    [Test]
    public void TakeDamage_InvokesOnHealthChanged()
    {
        float receivedCur = -1f;
        float receivedMax = -1f;
        healthSystem.OnHealthChanged += (c, m) => { receivedCur = c; receivedMax = m; };

        healthSystem.TakeDamage(10f);
        Assert.AreEqual(healthSystem.CurrentHealth, receivedCur);
        Assert.AreEqual(healthSystem.MaxHealth, receivedMax);
    }

    // ── AllInstances ──────────────────────────────────────────────────────

    [Test]
    public void AllInstances_ContainsRegisteredHealthSystem()
    {
        Assert.IsTrue(HealthSystem.AllInstances.Contains(healthSystem));
    }

    [Test]
    public void AllInstances_RemovedOnDestroy()
    {
        var go = new GameObject("Temp");
        var hs = go.AddComponent<HealthSystem>();
        Assert.IsTrue(HealthSystem.AllInstances.Contains(hs));

        Object.DestroyImmediate(go);
        Assert.IsFalse(HealthSystem.AllInstances.Contains(hs));
    }
}
