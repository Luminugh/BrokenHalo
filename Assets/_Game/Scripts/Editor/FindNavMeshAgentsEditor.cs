using UnityEngine;
using UnityEditor;
using UnityEngine.AI;

/// <summary>
/// Utility to list or remove NavMeshAgent components in the open scene.
/// Menu: Tools/Cleanup/List NavMeshAgents
///       Tools/Cleanup/Remove All NavMeshAgents
/// </summary>
public static class FindNavMeshAgentsEditor
{
    [MenuItem("Tools/Cleanup/List NavMeshAgents")]
    static void ListAgents()
    {
        var agents = UnityEngine.Object.FindObjectsOfType<NavMeshAgent>();
        Debug.Log($"Found {agents.Length} NavMeshAgent(s) in the loaded scenes.");
        foreach (var a in agents)
        {
            Debug.Log($"Agent on GameObject: {a.gameObject.name} (path: {GetGameObjectPath(a.gameObject)})", a.gameObject);
        }
    }

    [MenuItem("Tools/Cleanup/Remove All NavMeshAgents")]
    static void RemoveAgents()
    {
        var agents = UnityEngine.Object.FindObjectsOfType<NavMeshAgent>();
        int removed = 0;
        foreach (var a in agents)
        {
            Undo.DestroyObjectImmediate(a);
            removed++;
        }
        Debug.Log($"Removed {removed} NavMeshAgent(s) from the loaded scenes.");
    }

    static string GetGameObjectPath(GameObject go)
    {
        string path = go.name;
        Transform t = go.transform.parent;
        while (t != null)
        {
            path = t.name + "/" + path;
            t = t.parent;
        }
        return path;
    }
}
