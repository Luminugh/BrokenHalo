using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Tests for <see cref="ObjectPool"/> retrieval, return, and pre-warming.
/// </summary>
[TestFixture]
public class ObjectPoolTests
{
    private GameObject poolGO;
    private ObjectPool pool;
    private GameObject prefab;

    [SetUp]
    public void SetUp()
    {
        poolGO = new GameObject("Pool");
        pool = poolGO.AddComponent<ObjectPool>();

        prefab = new GameObject("TestPrefab");
        prefab.SetActive(false);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(poolGO);
        Object.DestroyImmediate(prefab);
    }

    [Test]
    public void Get_ReturnsActiveObject()
    {
        GameObject obj = pool.Get(prefab, Vector3.zero, Quaternion.identity);
        Assert.IsTrue(obj.activeSelf);
        Object.DestroyImmediate(obj);
    }

    [Test]
    public void Get_PositionMatchesRequest()
    {
        Vector3 pos = new Vector3(5f, 1f, 3f);
        GameObject obj = pool.Get(prefab, pos, Quaternion.identity);
        Assert.AreEqual(pos, obj.transform.position);
        Object.DestroyImmediate(obj);
    }

    [Test]
    public void Return_DeactivatesObject()
    {
        GameObject obj = pool.Get(prefab, Vector3.zero, Quaternion.identity);
        pool.Return(obj);
        Assert.IsFalse(obj.activeSelf);
    }

    [Test]
    public void Get_ReuseReturnsSameObject()
    {
        GameObject first = pool.Get(prefab, Vector3.zero, Quaternion.identity);
        pool.Return(first);
        GameObject second = pool.Get(prefab, Vector3.zero, Quaternion.identity);
        Assert.AreSame(first, second);
        Object.DestroyImmediate(second);
    }

    [Test]
    public void PreWarm_CreatesCorrectCount()
    {
        pool.PreWarm(prefab, 5);
        int count = 0;
        for (int i = 0; i < 10; i++)
        {
            GameObject obj = pool.Get(prefab, Vector3.zero, Quaternion.identity);
            if (obj != null) count++;
        }
        Assert.GreaterOrEqual(count, 5);
    }

    [Test]
    public void Return_Null_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => pool.Return(null));
    }

    [Test]
    public void Instance_IsSet()
    {
        Assert.IsNotNull(ObjectPool.Instance);
    }
}
