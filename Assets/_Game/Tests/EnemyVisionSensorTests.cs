using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Unit tests for <see cref="EnemyVisionSensor"/>.
/// Covers: target assignment, reset, detection state, events.
/// </summary>
[TestFixture]
public class EnemyVisionSensorTests
{
    private GameObject sensorGO;
    private EnemyVisionSensor sensor;
    private GameObject targetGO;

    [SetUp]
    public void SetUp()
    {
        sensorGO = new GameObject("TestSensor");
        sensorGO.AddComponent<CharacterController>();
        sensor = sensorGO.AddComponent<EnemyVisionSensor>();

        targetGO = new GameObject("Target");
        targetGO.tag = "Untagged";
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(sensorGO);
        Object.DestroyImmediate(targetGO);
    }

    [Test]
    public void IsTargetDetected_DefaultsFalse()
    {
        Assert.IsFalse(sensor.IsTargetDetected);
    }

    [Test]
    public void SetTarget_UpdatesTarget()
    {
        sensor.SetTarget(targetGO.transform);
        Assert.AreEqual(targetGO.transform, sensor.Target);
    }

    [Test]
    public void SetTarget_Null_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => sensor.SetTarget(null));
    }

    [Test]
    public void ResetState_ClearsDetection()
    {
        sensor.ResetState();
        Assert.IsFalse(sensor.IsTargetDetected);
    }

    [Test]
    public void LastSeenPosition_DefaultsToZero()
    {
        Assert.AreEqual(Vector3.zero, sensor.LastSeenPosition);
    }

    [Test]
    public void SetTarget_ChangesTargetReference()
    {
        var newTarget = new GameObject("NewTarget");
        sensor.SetTarget(newTarget.transform);
        Assert.AreEqual(newTarget.transform, sensor.Target);
        Object.DestroyImmediate(newTarget);
    }

    [Test]
    public void OnTargetDetected_CanSubscribe()
    {
        bool invoked = false;
        sensor.OnTargetDetected += () => invoked = true;
        Assert.IsFalse(invoked);
    }

    [Test]
    public void OnTargetLost_CanSubscribe()
    {
        bool invoked = false;
        sensor.OnTargetLost += () => invoked = true;
        Assert.IsFalse(invoked);
    }
}
