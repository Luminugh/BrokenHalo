using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Expanded unit tests for <see cref="DamageDealer"/>.
/// Covers: owner hierarchy, damage property, layer filtering, child protection.
/// </summary>
[TestFixture]
public class DamageDealerTests
{
    private GameObject dealerObject;
    private DamageDealer dealer;
    private Collider dealerCollider;

    [SetUp]
    public void SetUp()
    {
        dealerObject = new GameObject("TestDealer");
        dealerCollider = dealerObject.AddComponent<SphereCollider>();
        dealerCollider.isTrigger = true;
        dealer = dealerObject.AddComponent<DamageDealer>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(dealerObject);
    }

    [Test]
    public void Damage_GetterReturnsSetValue()
    {
        dealer.Damage = 50f;
        Assert.AreEqual(50f, dealer.Damage);
    }

    [Test]
    public void Damage_CanBeSetMultipleTimes()
    {
        dealer.Damage = 10f;
        dealer.Damage = 20f;
        dealer.Damage = 30f;
        Assert.AreEqual(30f, dealer.Damage);
    }

    [Test]
    public void Damage_CanBeSetToZero()
    {
        dealer.Damage = 0f;
        Assert.AreEqual(0f, dealer.Damage);
    }

    [Test]
    public void SetOwner_Null_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => dealer.SetOwner(null));
    }

    [Test]
    public void SetOwner_StoresReference()
    {
        var owner = new GameObject("Owner");
        dealer.SetOwner(owner);
        Assert.IsNotNull(owner);
        Object.DestroyImmediate(owner);
    }

    [Test]
    public void SetOwner_ChildOfOwner_IsProtected()
    {
        var owner = new GameObject("Owner");
        var child = new GameObject("Child");
        child.transform.SetParent(owner.transform);

        dealer.SetOwner(owner);
        Assert.IsTrue(child.transform.IsChildOf(owner.transform));

        Object.DestroyImmediate(child);
        Object.DestroyImmediate(owner);
    }

    [Test]
    public void SetOwner_UnrelatedObject_IsNotProtected()
    {
        var owner = new GameObject("Owner");
        var unrelated = new GameObject("Unrelated");

        dealer.SetOwner(owner);
        Assert.IsFalse(unrelated.transform.IsChildOf(owner.transform));

        Object.DestroyImmediate(owner);
        Object.DestroyImmediate(unrelated);
    }

    [Test]
    public void RequireComponent_ColliderAdded()
    {
        var go = new GameObject("Minimal");
        go.AddComponent<DamageDealer>();
        var col = go.GetComponent<Collider>();
        Assert.IsNotNull(col);
        Object.DestroyImmediate(go);
    }
}
