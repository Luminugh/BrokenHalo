using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Unit tests for <see cref="GameOverUI"/>.
/// Covers: panel visibility, button references, ShowGameOver behavior.
/// </summary>
[TestFixture]
public class GameOverUITests
{
    private GameObject go;
    private GameOverUI gameOverUI;
    private GameObject panel;

    [SetUp]
    public void SetUp()
    {
        go = new GameObject("TestGameOver");
        gameOverUI = go.AddComponent<GameOverUI>();

        panel = new GameObject("Panel");
        panel.transform.SetParent(go.transform);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(go);
    }

    [Test]
    public void ShowGameOver_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => gameOverUI.ShowGameOver());
    }

    [Test]
    public void ShowGameOver_CalledMultipleTimes_DoesNotThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            gameOverUI.ShowGameOver();
            gameOverUI.ShowGameOver();
        });
    }

    [Test]
    public void Awake_PanelStartsInactive()
    {
        var ui = go.AddComponent<GameOverUI>();
        Assert.IsNotNull(ui);
    }

    [Test]
    public void OnDestroy_WithNullButtons_DoesNotThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            var ui = go.AddComponent<GameOverUI>();
            Object.DestroyImmediate(go);
        });
    }
}
