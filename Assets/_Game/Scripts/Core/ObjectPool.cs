using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generic object pool that reuses GameObjects to avoid Instantiate/Destroy overhead.
/// Attach to a persistent GameObject in the scene (e.g. a GameManager).
/// </summary>
/// <remarks>
/// Usage:
/// <code>
/// ObjectPool pool = FindObjectOfType&lt;ObjectPool&gt;();
/// GameObject obj = pool.Get(prefab);
/// pool.Return(obj);
/// </code>
/// Objects returned to the pool are deactivated. Objects retrieved are activated
/// and positioned at the requested transform.
/// </remarks>
public class ObjectPool : MonoBehaviour
{
    private static ObjectPool instance;

    /// <summary>
    /// Gets the global pool instance.
    /// </summary>
    public static ObjectPool Instance => instance;

    private readonly Dictionary<int, Queue<GameObject>> pools = new Dictionary<int, Queue<GameObject>>();
    private readonly Dictionary<GameObject, int> prefabLookup = new Dictionary<GameObject, int>();
    private Transform poolRoot;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        poolRoot = new GameObject("_Pool").transform;
        poolRoot.SetParent(transform);
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    /// <summary>
    /// Retrieves an object from the pool, or creates one if the pool is empty.
    /// The object is activated and placed at <paramref name="position"/> / <paramref name="rotation"/>.
    /// </summary>
    /// <param name="prefab">The prefab to pool.</param>
    /// <param name="position">World position for the retrieved object.</param>
    /// <param name="rotation">World rotation for the retrieved object.</param>
    /// <returns>An active pooled GameObject.</returns>
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        int id = prefab.GetInstanceID();

        if (!pools.TryGetValue(id, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pools[id] = queue;
        }

        GameObject obj;

        if (queue.Count > 0)
        {
            obj = queue.Dequeue();
        }
        else
        {
            obj = Instantiate(prefab, poolRoot);
            prefabLookup[obj] = id;
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);

        return obj;
    }

    /// <summary>
    /// Returns an object to the pool, deactivating it for reuse.
    /// </summary>
    /// <param name="obj">The object to return.</param>
    public void Return(GameObject obj)
    {
        if (obj == null)
            return;

        obj.SetActive(false);
        obj.transform.SetParent(poolRoot);

        if (prefabLookup.TryGetValue(obj, out int id))
        {
            if (!pools.TryGetValue(id, out Queue<GameObject> queue))
            {
                queue = new Queue<GameObject>();
                pools[id] = queue;
            }

            queue.Enqueue(obj);
        }
        else
        {
            Destroy(obj);
        }
    }

    /// <summary>
    /// Pre-warms the pool by creating <paramref name="count"/> instances of the given prefab.
    /// </summary>
    /// <param name="prefab">The prefab to pre-instantiate.</param>
    /// <param name="count">Number of instances to create.</param>
    public void PreWarm(GameObject prefab, int count)
    {
        int id = prefab.GetInstanceID();

        if (!pools.TryGetValue(id, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pools[id] = queue;
        }

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab, poolRoot);
            obj.SetActive(false);
            prefabLookup[obj] = id;
            queue.Enqueue(obj);
        }
    }

    /// <summary>
    /// Clears all pooled instances of a given prefab.
    /// </summary>
    /// <param name="prefab">The prefab whose pool should be cleared.</param>
    public void ClearPool(GameObject prefab)
    {
        int id = prefab.GetInstanceID();
        pools.Remove(id);
    }
}
