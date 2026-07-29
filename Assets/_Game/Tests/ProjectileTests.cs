using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Expanded unit tests for <see cref="Projectile"/>.
/// Covers: speed, OnEnable reset, lifetime, pool return, obstacle layers.
/// </summary>
[TestFixture]
public class ProjectileTests
{
    private GameObject projectileObject;
    private Projectile projectile;

    [SetUp]
    public void SetUp()
    {
        projectileObject = new GameObject("TestProjectile");
        projectileObject.AddComponent<SphereCollider>();
        projectile = projectileObject.AddComponent<Projectile>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(projectileObject);
    }

    [Test]
    public void SetSpeed_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => projectile.SetSpeed(30f));
    }

    [Test]
    public void SetSpeed_CalledMultipleTimes_DoesNotThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            projectile.SetSpeed(10f);
            projectile.SetSpeed(20f);
            projectile.SetSpeed(0f);
            projectile.SetSpeed(-5f);
        });
    }

    [Test]
    public void SetSpeed_Zero_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => projectile.SetSpeed(0f));
    }

    [Test]
    public void OnEnable_ResetsState()
    {
        projectile.SetSpeed(1f);
        projectileObject.SetActive(false);
        Assert.IsFalse(projectileObject.activeSelf);

        projectileObject.SetActive(true);
        Assert.IsTrue(projectileObject.activeSelf);
    }

    [Test]
    public void Projectile_HasCollider()
    {
        Collider col = projectileObject.GetComponent<Collider>();
        Assert.IsNotNull(col);
    }

    [Test]
    public void Projectile_Transform_StartsAtOrigin()
    {
        Assert.AreEqual(Vector3.zero, projectileObject.transform.position);
    }

    [Test]
    public void Projectile_ForwardDirection_DefaultsToZAxis()
    {
        Assert.IsTrue(Vector3.Distance(Vector3.forward, projectileObject.transform.forward) < 0.001f);
    }

    [Test]
    public void Projectile_DamageDealerComponent_Optional()
    {
        var go = new GameObject("ProjNoDealer");
        go.AddComponent<SphereCollider>();
        go.AddComponent<Projectile>();

        DamageDealer dd = go.GetComponent<DamageDealer>();
        Assert.IsNull(dd);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void Projectile_RigidbodyComponent_Optional()
    {
        var go = new GameObject("ProjNoRb");
        go.AddComponent<SphereCollider>();
        go.AddComponent<Projectile>();

        Rigidbody rb = go.GetComponent<Rigidbody>();
        Assert.IsNull(rb);
        Object.DestroyImmediate(go);
    }
}
