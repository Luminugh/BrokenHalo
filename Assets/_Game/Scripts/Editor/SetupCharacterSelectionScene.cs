using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

/// <summary>
/// Editor utility that creates the Character Selection scene with full UI.
/// Run from: Tools > BrokenHalo > Setup Character Selection Scene.
/// </summary>
public static class SetupCharacterSelectionScene
{
    private const string MenuPath = "Tools/BrokenHalo/Setup Character Selection Scene";
    private const string ScenePath = "Assets/_Game/Scenes/CharacterSelection.unity";
    private const string DatabasePath = "Assets/_Game/Data/CharacterDatabase.asset";

    [MenuItem(MenuPath)]
    public static void Setup()
    {
        if (!EditorUtility.DisplayDialog(
            "Setup Character Selection Scene",
            "This will create the Character Selection scene with UI.\n\nContinue?",
            "Yes", "Cancel"))
        {
            return;
        }

        EnsureFolders();
        CreateCharacterDatabase();
        CreateSelectionScene();

        EditorUtility.DisplayDialog("Done",
            "Character Selection scene created!\n\n" +
            "1. Open Assets/_Game/Scenes/CharacterSelection.unity\n" +
            "2. Add it to Build Settings as the first scene\n" +
            "3. Configure the CharacterDatabase at " + DatabasePath,
            "OK");
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Game"))
            AssetDatabase.CreateFolder("Assets", "_Game");
        if (!AssetDatabase.IsValidFolder("Assets/_Game/Data"))
            AssetDatabase.CreateFolder("Assets/_Game", "Data");
        if (!AssetDatabase.IsValidFolder("Assets/_Game/Scenes"))
            AssetDatabase.CreateFolder("Assets/_Game", "Scenes");
    }

    private static void CreateCharacterDatabase()
    {
        if (AssetDatabase.LoadAssetAtPath<CharacterDatabase>(DatabasePath) != null)
        {
            Debug.Log("[SetupSelection] CharacterDatabase already exists.");
            return;
        }

        CharacterDatabase db = ScriptableObject.CreateInstance<CharacterDatabase>();
        AssetDatabase.CreateAsset(db, DatabasePath);

        string modelsPath = "Assets/_Game/Models/Characters";
        string materialsPath = "Assets/_Game/Materials/Characters";

        GameObject malePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelsPath + "/Superhero_Male_FullBody.fbx");
        GameObject femalePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelsPath + "/Superhero_Female_FullBody.fbx");
        Material maleDark = AssetDatabase.LoadAssetAtPath<Material>(materialsPath + "/CharacterMale_Dark.mat");
        Material maleLight = AssetDatabase.LoadAssetAtPath<Material>(materialsPath + "/CharacterMale_Light.mat");
        Material femaleDark = AssetDatabase.LoadAssetAtPath<Material>(materialsPath + "/CharacterFemale_Dark.mat");
        Material femaleLight = AssetDatabase.LoadAssetAtPath<Material>(materialsPath + "/CharacterFemale_Light.mat");

        SerializedObject so = new SerializedObject(db);
        SerializedProperty variantsProp = so.FindProperty("variants");
        variantsProp.arraySize = 4;

        SetVariant(variantsProp.GetArrayElementAtIndex(0), "Superhero Masculino", malePrefab, maleDark, maleLight);
        SetVariant(variantsProp.GetArrayElementAtIndex(1), "Superhero Femenino", femalePrefab, femaleDark, femaleLight);
        SetVariant(variantsProp.GetArrayElementAtIndex(2), "Superhero Masculino Claro", malePrefab, maleLight, maleDark);
        SetVariant(variantsProp.GetArrayElementAtIndex(3), "Superhero Femenino Claro", femalePrefab, femaleLight, femaleDark);

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        Debug.Log("[SetupSelection] CharacterDatabase populated with 4 variants.");
    }

    private static void SetVariant(SerializedProperty element,
        string charName, GameObject prefab, Material darkMat, Material lightMat)
    {
        element.FindPropertyRelative("characterName").stringValue = charName;
        element.FindPropertyRelative("modelPrefab").objectReferenceValue = prefab;
        element.FindPropertyRelative("bodyMaterialDark").objectReferenceValue = darkMat;
        element.FindPropertyRelative("bodyMaterialLight").objectReferenceValue = lightMat;
    }

    private static void CreateSelectionScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.position = new Vector3(0, 1, -5);
            mainCam.transform.rotation = Quaternion.identity;
            mainCam.backgroundColor = new Color(0.08f, 0.08f, 0.15f);
        }

        GameObject canvasObj = new GameObject("SelectionCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Background
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.08f, 0.08f, 0.15f, 1f);
        bgImg.raycastTarget = false;

        // Title
        GameObject titleObj = MakeText(canvasObj.transform, "Title", "BROKEN HALO", 56,
            new Color(0.9f, 0.85f, 0.6f), new Vector2(0.5f, 0.9f), new Vector2(600, 70));
        TextMeshProUGUI titleTMP = titleObj.GetComponent<TextMeshProUGUI>();
        titleTMP.fontStyle = FontStyles.Bold;
        titleTMP.alignment = TextAlignmentOptions.Center;

        // Subtitle
        GameObject subObj = MakeText(canvasObj.transform, "Subtitle", "SELECCIONA TU PERSONAJE", 28,
            new Color(0.7f, 0.7f, 0.8f), new Vector2(0.5f, 0.83f), new Vector2(600, 40));
        subObj.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;

        // Preview frame (border)
        GameObject frame = new GameObject("PreviewFrame");
        frame.transform.SetParent(canvasObj.transform, false);
        RectTransform frameRect = frame.AddComponent<RectTransform>();
        frameRect.anchorMin = new Vector2(0.5f, 0.32f);
        frameRect.anchorMax = new Vector2(0.5f, 0.78f);
        frameRect.sizeDelta = new Vector2(350, 500);
        Image frameImg = frame.AddComponent<Image>();
        frameImg.color = new Color(0.3f, 0.3f, 0.4f, 0.9f);
        frameImg.raycastTarget = false;

        // Preview image (inside frame)
        GameObject previewObj = new GameObject("PreviewImage");
        previewObj.transform.SetParent(frame.transform, false);
        RectTransform previewRect = previewObj.AddComponent<RectTransform>();
        previewRect.anchorMin = Vector2.zero;
        previewRect.anchorMax = Vector2.one;
        previewRect.sizeDelta = new Vector2(-10, -10);
        Image previewImg = previewObj.AddComponent<Image>();
        previewImg.color = new Color(0.15f, 0.15f, 0.25f, 1f);

        // Character name
        GameObject nameObj = MakeText(canvasObj.transform, "CharacterName", "", 34,
            Color.white, new Vector2(0.5f, 0.26f), new Vector2(600, 50));
        TextMeshProUGUI nameTMP = nameObj.GetComponent<TextMeshProUGUI>();
        nameTMP.alignment = TextAlignmentOptions.Center;
        nameTMP.fontStyle = FontStyles.Bold;

        // Skin tone label
        GameObject skinLabel = MakeText(canvasObj.transform, "SkinLabel", "", 22,
            new Color(0.8f, 0.8f, 0.8f), new Vector2(0.5f, 0.2f), new Vector2(400, 35));
        skinLabel.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;

        // Prev character button (left arrow)
        GameObject prevBtn = MakeButton(canvasObj.transform, "PrevButton", "<",
            new Color(0.25f, 0.25f, 0.35f), 40, new Vector2(80, 80));
        RectTransform prevR = prevBtn.GetComponent<RectTransform>();
        prevR.anchorMin = new Vector2(0.18f, 0.55f);
        prevR.anchorMax = new Vector2(0.18f, 0.55f);

        // Next character button (right arrow)
        GameObject nextBtn = MakeButton(canvasObj.transform, "NextButton", ">",
            new Color(0.25f, 0.25f, 0.35f), 40, new Vector2(80, 80));
        RectTransform nextR = nextBtn.GetComponent<RectTransform>();
        nextR.anchorMin = new Vector2(0.82f, 0.55f);
        nextR.anchorMax = new Vector2(0.82f, 0.55f);

        // Prev skin button
        GameObject prevSkin = MakeButton(canvasObj.transform, "PrevSkin", "<",
            new Color(0.35f, 0.25f, 0.15f), 28, new Vector2(55, 55));
        RectTransform psR = prevSkin.GetComponent<RectTransform>();
        psR.anchorMin = new Vector2(0.35f, 0.14f);
        psR.anchorMax = new Vector2(0.35f, 0.14f);

        // Next skin button
        GameObject nextSkin = MakeButton(canvasObj.transform, "NextSkin", ">",
            new Color(0.35f, 0.25f, 0.15f), 28, new Vector2(55, 55));
        RectTransform nsR = nextSkin.GetComponent<RectTransform>();
        nsR.anchorMin = new Vector2(0.65f, 0.14f);
        nsR.anchorMax = new Vector2(0.65f, 0.14f);

        // Confirm button
        GameObject confirmBtn = MakeButton(canvasObj.transform, "ConfirmButton", "JUGAR",
            new Color(0.15f, 0.55f, 0.25f), 30, new Vector2(280, 70));
        RectTransform cR = confirmBtn.GetComponent<RectTransform>();
        cR.anchorMin = new Vector2(0.5f, 0.04f);
        cR.anchorMax = new Vector2(0.5f, 0.04f);

        // Instructions
        GameObject instrObj = MakeText(canvasObj.transform, "Instructions",
            "Flechas izq/der o A/D: cambiar personaje | Espacio: confirmar",
            16, new Color(0.5f, 0.5f, 0.55f), new Vector2(0.5f, 0.0f), new Vector2(900, 30));
        instrObj.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;

        // Selection UI script
        CharacterSelectionUI selectionUI = canvasObj.AddComponent<CharacterSelectionUI>();
        SetField(selectionUI, "characterNameText", nameObj.GetComponent<TextMeshProUGUI>());
        SetField(selectionUI, "previewImage", previewImg);
        SetField(selectionUI, "skinToneText", skinLabel.GetComponent<TextMeshProUGUI>());
        SetField(selectionUI, "confirmButton", confirmBtn.GetComponent<Button>());
        SetField(selectionUI, "nextSkinButton", nextSkin.GetComponent<Button>());
        SetField(selectionUI, "prevSkinButton", prevSkin.GetComponent<Button>());
        SetField(selectionUI, "instructionText", instrObj.GetComponent<TextMeshProUGUI>());

        CharacterDatabase db = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(DatabasePath);
        if (db != null)
            SetField(selectionUI, "characterDatabase", db);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuild(ScenePath);
        Debug.Log("[SetupSelection] Scene saved to " + ScenePath);
    }

    private static void AddSceneToBuild(string scenePath)
    {
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        foreach (EditorBuildSettingsScene s in scenes)
        {
            if (s.path == scenePath) return;
        }

        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes);
        list.Insert(1, new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
    }

    private static GameObject MakeText(Transform parent, string name, string text,
        int fontSize, Color color, Vector2 anchor, Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = sizeDelta;
        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        return obj;
    }

    private static GameObject MakeButton(Transform parent, string name, string label,
        Color bgColor, int fontSize, Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = sizeDelta;
        Image img = obj.AddComponent<Image>();
        img.color = bgColor;
        Button btn = obj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = bgColor;
        cb.highlightedColor = bgColor * 1.3f;
        cb.pressedColor = bgColor * 0.7f;
        btn.colors = cb;

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(obj.transform, false);
        RectTransform tRect = textObj.AddComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.sizeDelta = Vector2.zero;
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;
        return obj;
    }

    private static void SetField(object target, string fieldName, object value)
    {
        if (target is UnityEngine.Object unityObj)
        {
            SerializedObject so = new SerializedObject(unityObj);
            SerializedProperty prop = so.FindProperty(fieldName);

            if (prop == null)
            {
                Debug.LogWarning($"[SetupSelection] Property '{fieldName}' not found on {unityObj.GetType().Name}.");
                return;
            }

            switch (value)
            {
                case UnityEngine.Object obj:
                    prop.objectReferenceValue = obj;
                    break;
                case float f:
                    prop.floatValue = f;
                    break;
                case int i:
                    prop.intValue = i;
                    break;
                case bool b:
                    prop.boolValue = b;
                    break;
                case string s:
                    prop.stringValue = s;
                    break;
            }

            so.ApplyModifiedProperties();
        }
    }
}
