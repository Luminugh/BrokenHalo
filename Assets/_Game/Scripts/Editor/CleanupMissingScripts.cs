using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Utility editor menus to remove missing MonoBehaviour scripts from GameObjects.
/// Use Tools > Cleanup > Remove Missing Scripts In Scene (or In Selection).
/// </summary>
public static class CleanupMissingScripts
{
    [MenuItem("Tools/Cleanup/Remove Missing Scripts In Scene")]
    public static void RemoveMissingScriptsInScene()
    {
        int removedCount = 0;
        var scene = SceneManager.GetActiveScene();
        var roots = scene.GetRootGameObjects();

        foreach (var root in roots)
        {
            Undo.RegisterFullObjectHierarchyUndo(root, "Remove Missing Scripts In Scene");
            removedCount += RemoveMissingScriptsInGameObject(root);
        }

        if (removedCount > 0)
            EditorSceneManager.MarkSceneDirty(scene);

        EditorUtility.DisplayDialog("Cleanup Missing Scripts", $"Removed {removedCount} missing script(s).", "OK");
    }

    [MenuItem("Tools/Cleanup/Remove Missing Scripts In Selection")]
    public static void RemoveMissingScriptsInSelection()
    {
        int removed = 0;
        foreach (GameObject go in Selection.gameObjects)
        {
            Undo.RegisterFullObjectHierarchyUndo(go, "Remove Missing Scripts In Selection");
            removed += RemoveMissingScriptsInGameObject(go);
            EditorUtility.SetDirty(go);
        }
        EditorUtility.DisplayDialog("Cleanup Missing Scripts", $"Removed {removed} missing script(s) from selection.", "OK");
    }

    static int RemoveMissingScriptsInGameObject(GameObject go)
    {
        int removed = 0;
        int count = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        if (count > 0)
        {
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            removed += count;
        }

        foreach (Transform child in go.transform)
            removed += RemoveMissingScriptsInGameObject(child.gameObject);

        return removed;
    }
}
