using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Unit tests for <see cref="MovementBase"/> concrete subclass.
/// Verifies gravity application, ground detection, and rotation.
/// </summary>
[TestFixture]
public class MovementBaseTests
{
    private GameObject gameObject;
    private TestMovement movement;

    /// <summary>
    /// Concrete subclass to test abstract MovementBase.
    /// </summary>
    private class TestMovement : MovementBase
    {
        public CharacterController PublicController => Controller;
        public void TestApplyGravity() => ApplyGravity();
        public void TestApplyRotation(Vector3 dir) => ApplyRotation(dir);
        public float TestVerticalVelocity => VerticalVelocity;
        public void SetVerticalVelocity(float v) => VerticalVelocity = v;
    }

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("TestMovement");
        gameObject.AddComponent<CharacterController>();
        movement = gameObject.AddComponent<TestMovement>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void Awake_ControllerCached()
    {
        Assert.IsNotNull(movement.PublicController);
    }

    [Test]
    public void IsGrounded_WithCharacterController_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => { bool g = movement.IsGrounded; });
    }

    [Test]
    public void ApplyGravity_IncreasesDownwardVelocity()
    {
        movement.SetVerticalVelocity(0f);
        movement.TestApplyGravity();
        Assert.Less(movement.TestVerticalVelocity, 0f);
    }

    [Test]
    public void ApplyGravity_ClampsToFallSpeedCap()
    {
        movement.SetVerticalVelocity(-100f);
        movement.TestApplyGravity();
        Assert.GreaterOrEqual(movement.TestVerticalVelocity, MovementBaseTests_Constants.FallSpeedCap);
    }

    [Test]
    public void ApplyRotation_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => movement.TestApplyRotation(Vector3.forward));
    }

    [Test]
    public void ApplyRotation_ZeroDirection_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => movement.TestApplyRotation(Vector3.zero));
    }

    [Test]
    public void ApplyRotation_ChangesTransformRotation()
    {
        Quaternion before = gameObject.transform.rotation;
        movement.TestApplyRotation(Vector3.right);
        Assert.AreNotEqual(before, gameObject.transform.rotation);
    }

    private static class MovementBaseTests_Constants
    {
        public const float FallSpeedCap = -50f;
    }
}
