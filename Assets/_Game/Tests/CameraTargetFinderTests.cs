using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Unit tests for <see cref="CameraTargetFinder"/>.
/// Follows AAA (Arrange-Act-Assert) pattern per csharp-xunit skill.
/// </summary>
[TestFixture]
public class CameraTargetFinderTests
{
    private GameObject cameraObject;
    private CameraTargetFinder finder;

    [SetUp]
    public void SetUp()
    {
        cameraObject = new GameObject("TestCamera");
        finder = cameraObject.AddComponent<CameraTargetFinder>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(cameraObject);
    }

    [Test]
    public void Target_InitiallyNull()
    {
        Assert.IsNull(finder.Target);
    }

    [Test]
    public void IsTargetEnemy_InitiallyFalse()
    {
        Assert.IsFalse(finder.IsTargetEnemy);
    }

    [Test]
    public void TargetIntentionallyLost_InitiallyFalse()
    {
        Assert.IsFalse(finder.TargetIntentionallyLost);
    }

    [Test]
    public void LoseTarget_SetsTargetNull()
    {
        // Act
        finder.LoseTarget();

        // Assert
        Assert.IsNull(finder.Target);
        Assert.IsTrue(finder.TargetIntentionallyLost);
    }

    [Test]
    public void TryRecoverTarget_WhenNoPlayerTransform_ReturnsFalse()
    {
        // Act
        bool result = finder.TryRecoverTarget();

        // Assert
        Assert.IsFalse(result);
    }

    [Test]
    public void ValidateTarget_WhenNullTarget_SetsEnemyFalse()
    {
        // Act
        finder.ValidateTarget();

        // Assert
        Assert.IsFalse(finder.IsTargetEnemy);
    }

    [Test]
    public void RestoreTargetIfEnemy_WhenNotEnemy_ReturnsFalse()
    {
        // Act
        bool result = finder.RestoreTargetIfEnemy();

        // Assert
        Assert.IsFalse(result);
    }
}
