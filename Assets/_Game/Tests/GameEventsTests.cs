using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Tests for <see cref="GameEvents"/> static event bus.
/// </summary>
[TestFixture]
public class GameEventsTests
{
    [SetUp]
    public void SetUp()
    {
        GameEvents.ClearAll();
    }

    [TearDown]
    public void TearDown()
    {
        GameEvents.ClearAll();
    }

    [Test]
    public void EntityDied_RaisesCorrectly()
    {
        bool raised = false;
        Vector3 receivedPos = Vector3.zero;
        GameEvents.EntityDied += (t, p) => { raised = true; receivedPos = p; };

        Vector3 pos = new Vector3(1f, 2f, 3f);
        GameEvents.OnEntityDied(null, pos);

        Assert.IsTrue(raised);
        Assert.AreEqual(pos, receivedPos);
    }

    [Test]
    public void EnemyKilled_RaisesCorrectly()
    {
        int receivedScore = 0;
        GameEvents.EnemyKilled += (p, s) => receivedScore = s;

        GameEvents.OnEnemyKilled(Vector3.zero, 100);
        Assert.AreEqual(100, receivedScore);
    }

    [Test]
    public void PlayerDamaged_RaisesCorrectly()
    {
        float receivedDmg = 0f;
        float receivedHp = 0f;
        GameEvents.PlayerDamaged += (d, h) => { receivedDmg = d; receivedHp = h; };

        GameEvents.OnPlayerDamaged(25f, 75f);
        Assert.AreEqual(25f, receivedDmg);
        Assert.AreEqual(75f, receivedHp);
    }

    [Test]
    public void GameOverShown_RaisesCorrectly()
    {
        bool raised = false;
        GameEvents.GameOverShown += () => raised = true;

        GameEvents.OnGameOverShown();
        Assert.IsTrue(raised);
    }

    [Test]
    public void GamePaused_RaisesCorrectly()
    {
        bool receivedValue = false;
        GameEvents.GamePaused += v => receivedValue = v;

        GameEvents.OnGamePaused(true);
        Assert.IsTrue(receivedValue);
    }

    [Test]
    public void ClearAll_RemovesAllSubscribers()
    {
        bool raised = false;
        GameEvents.EntityDied += (t, p) => raised = true;
        GameEvents.ClearAll();

        GameEvents.OnEntityDied(null, Vector3.zero);
        Assert.IsFalse(raised);
    }

    [Test]
    public void MultipleSubscribers_AllReceive()
    {
        int count = 0;
        GameEvents.EnemyKilled += (p, s) => count++;
        GameEvents.EnemyKilled += (p, s) => count++;
        GameEvents.EnemyKilled += (p, s) => count++;

        GameEvents.OnEnemyKilled(Vector3.zero, 10);
        Assert.AreEqual(3, count);
    }

    [Test]
    public void EnemySpawned_RaisesCorrectly()
    {
        Vector3 receivedPos = Vector3.zero;
        GameEvents.EnemySpawned += (t, p) => receivedPos = p;

        Vector3 spawnPos = new Vector3(10f, 0f, 5f);
        GameEvents.OnEnemySpawned(null, spawnPos);
        Assert.AreEqual(spawnPos, receivedPos);
    }
}
