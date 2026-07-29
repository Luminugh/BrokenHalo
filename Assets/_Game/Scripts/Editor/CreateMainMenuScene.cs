using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

/// <summary>
/// Creates the MainMenu scene and configures build settings.
/// Run from: Tools > BrokenHalo > Create Main Menu Scene.
/// </summary>
public static class CreateMainMenuScene
{
    private const string ScenePath = "Assets/_Game/Scenes/MainMenu.unity";

    [MenuItem("Tools/BrokenHalo/Create Main Menu Scene")]
    public static void Create()
    {
        if (!EditorUtility.DisplayDialog(
            "Create Main Menu Scene",
            "This will create MainMenu.unity and add it to build settings.\n\nContinue?",
            "Yes", "Cancel"))
        {
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // DO NOT destroy the camera - we need it for rendering

        // Create MainMenu controller
        GameObject menuObj = new GameObject("MainMenuController");
        menuObj.AddComponent<MainMenu>();

        EditorSceneManager.SaveScene(scene, ScenePath);

        AddSceneToBuild(ScenePath);
        AddSelectionSceneToBuild();
        AddGameSceneToBuild();

        EditorUtility.DisplayDialog("Done",
            "MainMenu scene created!\n\n" +
            "Build order: MainMenu (0) -> CharacterSelection (1) -> SampleScene (2)\n\n" +
            "Open MainMenu scene to test the menu.",
            "OK");
    }

    private static void AddSceneToBuild(string scenePath)
    {
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        foreach (EditorBuildSettingsScene s in scenes)
        {
            if (s.path == scenePath) return;
        }

        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes);
        list.Insert(0, new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
    }

    private static void AddSelectionSceneToBuild()
    {
        string selectionPath = "Assets/_Game/Scenes/CharacterSelection.unity";
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        foreach (EditorBuildSettingsScene s in scenes)
        {
            if (s.path == selectionPath) return;
        }

        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes);
        list.Add(new EditorBuildSettingsScene(selectionPath, true));
        EditorBuildSettings.scenes = list.ToArray();
    }

    private static void AddGameSceneToBuild()
    {
        string gameScenePath = "Assets/_Game/Scenes/SampleScene.unity";
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        foreach (EditorBuildSettingsScene s in scenes)
        {
            if (s.path == gameScenePath) return;
        }

        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes);
        list.Add(new EditorBuildSettingsScene(gameScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
