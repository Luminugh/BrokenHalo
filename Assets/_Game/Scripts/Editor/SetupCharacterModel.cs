using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using System.Collections.Generic;

/// <summary>
/// Editor utility that configures character models, extracts animation clips,
/// creates AnimatorControllers with clips assigned, and populates CharacterDatabase.
/// Run from: Tools > BrokenHalo > Setup Character Model.
/// </summary>
public static class SetupCharacterModel
{
    private const string MenuPath = "Tools/BrokenHalo/Setup Character Model";
    private const string ModelsPath = "Assets/_Game/Models/Characters";
    private const string AnimationsPath = "Assets/_Game/Animations";
    private const string ClipsPath = "Assets/_Game/Animations/Clips";
    private const string MaterialsPath = "Assets/_Game/Materials/Characters";
    private const string TexturesPath = "Assets/_Game/Textures/Characters";
    private const string PlayerControllerPath = "Assets/_Game/Animations/PlayerAnimator.controller";
    private const string EnemyControllerPath = "Assets/_Game/Animations/EnemyAnimator.controller";
    private const string AnimFBXPath = "Assets/_Game/Animations/UAL1_Standard_RM.fbx";
    private const string DatabasePath = "Assets/_Game/Data/CharacterDatabase.asset";

    private static readonly Dictionary<string, string> ClipNames = new Dictionary<string, string>
    {
        { "Idle", "Idle" },
        { "Walk", "Walk" },
        { "Run", "Run" },
        { "Jump", "Jump" },
        { "Fall", "Jump" },
        { "Crouch", "Crouch" },
        { "Attack", "Attack" },
        { "TakeDamage", "TakeDamage" },
        { "Dash", "Dash" },
        { "Death", "Death" }
    };

    [MenuItem(MenuPath)]
    public static void Setup()
    {
        if (!EditorUtility.DisplayDialog(
            "Setup Character Model",
            "This will:\n- Configure FBX rigs as Humanoid\n- Create character materials\n- Extract animation clips\n- Create AnimatorControllers with clips\n- Populate CharacterDatabase\n\nContinue?",
            "Yes", "Cancel"))
        {
            return;
        }

        EnsureFolders();
        ConfigureAllCharacterFBX();
        CreateCharacterMaterials();
        ExtractAnimationClips();
        RebuildPlayerAnimatorController();
        CreateEnemyAnimatorController();
        PopulateCharacterDatabase();

        EditorUtility.DisplayDialog("Done",
            "Character setup complete!\n\n" +
            "Materials: " + MaterialsPath + "\n" +
            "Clips: " + ClipsPath + "\n" +
            "Player Controller: " + PlayerControllerPath + "\n" +
            "Enemy Controller: " + EnemyControllerPath + "\n" +
            "Database: " + DatabasePath + "\n\n" +
            "IMPORTANT: Open PlayerAnimator.controller and add Animation Events:\n" +
            "- OnAttackHit at impact frame\n" +
            "- OnAttackEnd at clip end\n" +
            "Do the same for the Attack clip in EnemyAnimator.controller.\n\n" +
            "Next: Run 'Setup Combat Scene' from SampleScene.",
            "OK");
    }

    private static void EnsureFolders()
    {
        string[] folders = {
            "Assets/_Game",
            "Assets/_Game/Models",
            ModelsPath,
            "Assets/_Game/Animations",
            ClipsPath,
            "Assets/_Game/Materials",
            MaterialsPath,
            "Assets/_Game/Textures",
            "Assets/_Game/Data"
        };

        for (int i = 0; i < folders.Length; i++)
        {
            string parent = Path.GetDirectoryName(folders[i]).Replace("\\", "/");
            string folderName = Path.GetFileName(folders[i]);
            if (!AssetDatabase.IsValidFolder(folders[i]))
                AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    // ── FBX Rig Configuration ──────────────────────────────────────────────

    private static void ConfigureAllCharacterFBX()
    {
        string[] fbxFiles = { "Superhero_Male_FullBody.fbx", "Superhero_Female_FullBody.fbx" };

        foreach (string fbxName in fbxFiles)
        {
            string fbxPath = ModelsPath + "/" + fbxName;
            if (!File.Exists(fbxPath))
            {
                Debug.LogWarning("[SetupCharacter] FBX not found: " + fbxPath);
                continue;
            }

            ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
            if (importer == null) continue;

            if (importer.animationType != ModelImporterAnimationType.Human)
            {
                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.SaveAndReimport();
                Debug.Log("[SetupCharacter] Configured Humanoid rig: " + fbxName);
            }
        }

        string hairPath = ModelsPath + "/Hair";
        if (Directory.Exists(hairPath))
        {
            string[] hairFBX = Directory.GetFiles(hairPath, "*.fbx");
            foreach (string file in hairFBX)
            {
                string assetPath = file.Replace("\\", "/");
                ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
                if (importer != null && importer.animationType == ModelImporterAnimationType.None)
                {
                    importer.animationType = ModelImporterAnimationType.Generic;
                    importer.SaveAndReimport();
                }
            }
        }
    }

    // ── Materials ──────────────────────────────────────────────────────────

    private static void CreateCharacterMaterials()
    {
        CreateCharacterMaterial("CharacterMale_Dark", "T_Superhero_Male_Dark", "T_Superhero_Male_Normal", "T_Superhero_Male_Roughness");
        CreateCharacterMaterial("CharacterMale_Light", "T_Superhero_Male_Ligh", "T_Superhero_Male_Normal", "T_Superhero_Male_Roughness");
        CreateCharacterMaterial("CharacterFemale_Dark", "T_Superhero_Female_Dark_BaseColor", "T_Superhero_Female_Normal", "T_Superhero_Female_Roughness");
        CreateCharacterMaterial("CharacterFemale_Light", "T_Superhero_Female_Light_BaseColor", "T_Superhero_Female_Normal", "T_Superhero_Female_Roughness");
        CreateCharacterMaterial("EyeMaterial", "T_Eye_Brown", "T_Eye_Normal", null);
        CreateCharacterMaterial("HairMaterial", "T_Hair_1_BaseColor", "T_Hair_1_Normal", null);
    }

    private static void CreateCharacterMaterial(string matName, string albedoTexName, string normalTexName, string roughnessTexName)
    {
        string matPath = MaterialsPath + "/" + matName + ".mat";

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat, matPath);
        }

        string bodyTexPath = TexturesPath + "/Body/";
        string hairTexPath = TexturesPath + "/Hair/";

        Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(bodyTexPath + albedoTexName + ".png");
        if (albedo == null)
            albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(hairTexPath + albedoTexName + ".png");

        Texture2D normal = null;
        if (!string.IsNullOrEmpty(normalTexName))
        {
            normal = AssetDatabase.LoadAssetAtPath<Texture2D>(bodyTexPath + normalTexName + ".png");
            if (normal == null)
                normal = AssetDatabase.LoadAssetAtPath<Texture2D>(hairTexPath + normalTexName + ".png");
        }

        Texture2D roughness = null;
        if (!string.IsNullOrEmpty(roughnessTexName))
            roughness = AssetDatabase.LoadAssetAtPath<Texture2D>(bodyTexPath + roughnessTexName + ".png");

        if (albedo != null) mat.SetTexture("_MainTex", albedo);
        if (normal != null) { mat.SetTexture("_BumpMap", normal); mat.EnableKeyword("_NORMALMAP"); }
        if (roughness != null) mat.SetTexture("_SpecGlossMap", roughness);

        mat.SetFloat("_Metallic", 0f);
        mat.SetFloat("_Glossiness", 0.3f);
        EditorUtility.SetDirty(mat);
    }

    // ── Animation Clip Extraction ──────────────────────────────────────────

    private static Dictionary<string, AnimationClip> ExtractAnimationClips()
    {
        Dictionary<string, AnimationClip> clips = new Dictionary<string, AnimationClip>();

        if (!File.Exists(AnimFBXPath))
        {
            Debug.LogWarning("[SetupCharacter] Animation FBX not found: " + AnimFBXPath);
            return clips;
        }

        ModelImporter importer = AssetImporter.GetAtPath(AnimFBXPath) as ModelImporter;
        if (importer == null) return clips;

        if (importer.animationType != ModelImporterAnimationType.Human)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        }

        importer.animationCompression = ModelImporterAnimationCompression.Off;

        importer.SaveAndReimport();

        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(AnimFBXPath);
        List<AnimationClip> allClips = new List<AnimationClip>();
        foreach (Object obj in assets)
        {
            if (obj is AnimationClip clip && !clip.name.StartsWith("__"))
                allClips.Add(clip);
        }

        Debug.Log("[SetupCharacter] Found " + allClips.Count + " animation clips in UAL1 FBX.");

        if (allClips.Count == 0)
        {
            Debug.LogWarning("[SetupCharacter] No clips found. The FBX may need manual clip splitting in the Inspector.");
            return clips;
        }

        if (!AssetDatabase.IsValidFolder(ClipsPath))
        {
            string parent = Path.GetDirectoryName(ClipsPath).Replace("\\", "/");
            AssetDatabase.CreateFolder(parent, "Clips");
        }

        foreach (string stateName in ClipNames.Keys)
        {
            string clipName = ClipNames[stateName];
            AnimationClip found = FindBestClip(allClips, clipName);

            if (found != null)
            {
                string destPath = ClipsPath + "/" + stateName + ".anim";
                AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(destPath);

                if (existing != null)
                {
                    EditorUtility.CopySerialized(found, existing);
                    EditorUtility.SetDirty(existing);
                    clips[stateName] = existing;
                }
                else
                {
                    AnimationClip newClip = Object.Instantiate(found);
                    newClip.name = stateName;
                    AssetDatabase.CreateAsset(newClip, destPath);
                    clips[stateName] = newClip;
                }

                Debug.Log("[SetupCharacter] Extracted clip: " + stateName + " <- " + found.name);
            }
            else
            {
                Debug.LogWarning("[SetupCharacter] No matching clip found for state '" + stateName + "'. Check UAL1 FBX in Inspector.");
            }
        }

        AssetDatabase.SaveAssets();

        AddAttackEvents(clips);

        return clips;
    }

    private static void AddAttackEvents(Dictionary<string, AnimationClip> clips)
    {
        if (!clips.ContainsKey("Attack") || clips["Attack"] == null)
            return;

        AnimationClip attackClip = clips["Attack"];
        float clipLength = attackClip.length;

        AnimationEvent hitEvent = new AnimationEvent();
        hitEvent.functionName = "OnAttackHit";
        hitEvent.time = Mathf.Min(0.3f, clipLength * 0.25f);

        AnimationEvent endEvent = new AnimationEvent();
        endEvent.functionName = "OnAttackEnd";
        endEvent.time = Mathf.Min(clipLength * 0.9f, clipLength - 0.05f);

        AnimationEvent[] existing = attackClip.events;
        AnimationEvent[] newEvents = new AnimationEvent[existing.Length + 2];
        for (int i = 0; i < existing.Length; i++)
            newEvents[i] = existing[i];
        newEvents[existing.Length] = hitEvent;
        newEvents[existing.Length + 1] = endEvent;

        attackClip.events = newEvents;

        EditorUtility.SetDirty(attackClip);
        AssetDatabase.SaveAssets();

        Debug.Log("[SetupCharacter] Added AnimationEvents to Attack clip: OnAttackHit at " + hitEvent.time.ToString("F2") + "s, OnAttackEnd at " + endEvent.time.ToString("F2") + "s");
    }

    private static AnimationClip FindBestClip(List<AnimationClip> allClips, string name)
    {
        foreach (AnimationClip clip in allClips)
        {
            if (clip.name.Equals(name, System.StringComparison.OrdinalIgnoreCase))
                return clip;
        }

        foreach (AnimationClip clip in allClips)
        {
            if (clip.name.IndexOf(name, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return clip;
        }

        if (allClips.Count > 0)
        {
            Debug.Log("[SetupCharacter] Using first available clip for '" + name + "': " + allClips[0].name);
            return allClips[0];
        }

        return null;
    }

    // ── Player AnimatorController ──────────────────────────────────────────

    private static void RebuildPlayerAnimatorController()
    {
        if (File.Exists(PlayerControllerPath))
        {
            AssetDatabase.DeleteAsset(PlayerControllerPath);
            AssetDatabase.SaveAssets();
        }

        Dictionary<string, AnimationClip> clips = ExtractAnimationClips();

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(PlayerControllerPath);

        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsCrouching", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("TakeDamage", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Dash", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        AnimatorControllerLayer layer = controller.layers[0];
        layer.name = "Base Layer";
        layer.defaultWeight = 1f;

        AnimatorStateMachine sm = layer.stateMachine;

        AnimatorState idleState = CreateState(sm, "Idle", clips, new Vector3(0, 0, 0));
        AnimatorState walkState = CreateState(sm, "Walk", clips, new Vector3(300, -100, 0));
        AnimatorState runState = CreateState(sm, "Run", clips, new Vector3(300, 100, 0));
        AnimatorState jumpState = CreateState(sm, "Jump", clips, new Vector3(600, -100, 0));
        AnimatorState fallState = CreateState(sm, "Fall", clips, new Vector3(600, 100, 0));
        AnimatorState crouchState = CreateState(sm, "Crouch", clips, new Vector3(300, -150, 0));
        AnimatorState attackState = CreateState(sm, "Attack", clips, new Vector3(600, -250, 0));
        AnimatorState takeDamageState = CreateState(sm, "TakeDamage", clips, new Vector3(600, 250, 0));
        AnimatorState dashState = CreateState(sm, "Dash", clips, new Vector3(600, 0, 0));
        AnimatorState deathState = CreateState(sm, "Death", clips, new Vector3(900, 0, 0));

        sm.AddAnyStateTransition(attackState).AddCondition(AnimatorConditionMode.If, 0, "Attack");
        sm.AddAnyStateTransition(takeDamageState).AddCondition(AnimatorConditionMode.If, 0, "TakeDamage");
        sm.AddAnyStateTransition(dashState).AddCondition(AnimatorConditionMode.If, 0, "Dash");
        sm.AddAnyStateTransition(deathState).AddCondition(AnimatorConditionMode.If, 0, "Die");

        AnimatorStateTransition t;

        t = idleState.AddTransition(walkState);
        t.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = idleState.AddTransition(runState);
        t.AddCondition(AnimatorConditionMode.Greater, 0.6f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = idleState.AddTransition(jumpState);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
        t.hasExitTime = false; t.duration = 0.1f;

        t = idleState.AddTransition(crouchState);
        t.AddCondition(AnimatorConditionMode.If, 0, "IsCrouching");
        t.hasExitTime = false; t.duration = 0.1f;

        t = walkState.AddTransition(idleState);
        t.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = walkState.AddTransition(runState);
        t.AddCondition(AnimatorConditionMode.Greater, 0.6f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = walkState.AddTransition(jumpState);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
        t.hasExitTime = false; t.duration = 0.1f;

        t = walkState.AddTransition(crouchState);
        t.AddCondition(AnimatorConditionMode.If, 0, "IsCrouching");
        t.hasExitTime = false; t.duration = 0.1f;

        t = runState.AddTransition(idleState);
        t.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = runState.AddTransition(walkState);
        t.AddCondition(AnimatorConditionMode.Less, 0.6f, "Speed");
        t.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = runState.AddTransition(jumpState);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
        t.hasExitTime = false; t.duration = 0.1f;

        t = runState.AddTransition(crouchState);
        t.AddCondition(AnimatorConditionMode.If, 0, "IsCrouching");
        t.hasExitTime = false; t.duration = 0.1f;

        t = jumpState.AddTransition(idleState);
        t.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        t.hasExitTime = false; t.duration = 0.2f;

        t = fallState.AddTransition(idleState);
        t.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        t.hasExitTime = false; t.duration = 0.2f;

        t = crouchState.AddTransition(idleState);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "IsCrouching");
        t.hasExitTime = false; t.duration = 0.1f;

        t = attackState.AddTransition(idleState);
        t.hasExitTime = true; t.exitTime = 0.9f; t.duration = 0.15f;

        t = takeDamageState.AddTransition(idleState);
        t.hasExitTime = true; t.exitTime = 0.9f; t.duration = 0.15f;

        t = dashState.AddTransition(idleState);
        t.hasExitTime = true; t.exitTime = 0.9f; t.duration = 0.1f;

        sm.defaultState = idleState;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        Debug.Log("[SetupCharacter] PlayerAnimatorController created with clips assigned.");
    }

    // ── Enemy AnimatorController ───────────────────────────────────────────

    private static void CreateEnemyAnimatorController()
    {
        if (File.Exists(EnemyControllerPath))
        {
            AssetDatabase.DeleteAsset(EnemyControllerPath);
            AssetDatabase.SaveAssets();
        }

        Dictionary<string, AnimationClip> clips = ExtractAnimationClips();

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(EnemyControllerPath);

        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("TakeDamage", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        AnimatorControllerLayer layer = controller.layers[0];
        layer.name = "Base Layer";
        layer.defaultWeight = 1f;

        AnimatorStateMachine sm = layer.stateMachine;

        AnimatorState idleState = CreateState(sm, "Idle", clips, new Vector3(0, 0, 0));
        AnimatorState walkState = CreateState(sm, "Walk", clips, new Vector3(300, -100, 0));
        AnimatorState runState = CreateState(sm, "Run", clips, new Vector3(300, 100, 0));
        AnimatorState attackState = CreateState(sm, "Attack", clips, new Vector3(600, -100, 0));
        AnimatorState takeDamageState = CreateState(sm, "TakeDamage", clips, new Vector3(600, 100, 0));
        AnimatorState deathState = CreateState(sm, "Death", clips, new Vector3(900, 0, 0));

        sm.AddAnyStateTransition(attackState).AddCondition(AnimatorConditionMode.If, 0, "Attack");
        sm.AddAnyStateTransition(takeDamageState).AddCondition(AnimatorConditionMode.If, 0, "TakeDamage");
        sm.AddAnyStateTransition(deathState).AddCondition(AnimatorConditionMode.If, 0, "Die");

        AnimatorStateTransition t;

        t = idleState.AddTransition(walkState);
        t.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = idleState.AddTransition(runState);
        t.AddCondition(AnimatorConditionMode.Greater, 0.6f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = walkState.AddTransition(idleState);
        t.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = walkState.AddTransition(runState);
        t.AddCondition(AnimatorConditionMode.Greater, 0.6f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = runState.AddTransition(idleState);
        t.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = runState.AddTransition(walkState);
        t.AddCondition(AnimatorConditionMode.Less, 0.6f, "Speed");
        t.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        t.hasExitTime = false; t.duration = 0.1f;

        t = attackState.AddTransition(idleState);
        t.hasExitTime = true; t.exitTime = 0.9f; t.duration = 0.15f;

        t = takeDamageState.AddTransition(idleState);
        t.hasExitTime = true; t.exitTime = 0.9f; t.duration = 0.15f;

        sm.defaultState = idleState;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        Debug.Log("[SetupCharacter] EnemyAnimatorController created with clips assigned.");
    }

    // ── Helper ─────────────────────────────────────────────────────────────

    private static AnimatorState CreateState(AnimatorStateMachine sm, string name,
        Dictionary<string, AnimationClip> clips, Vector3 pos)
    {
        AnimatorState state = sm.AddState(name, pos);
        if (clips.ContainsKey(name) && clips[name] != null)
        {
            state.motion = clips[name];
        }
        return state;
    }

    // ── CharacterDatabase Population ───────────────────────────────────────

    private static void PopulateCharacterDatabase()
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Game/Data"))
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Game"))
                AssetDatabase.CreateFolder("Assets", "_Game");
            AssetDatabase.CreateFolder("Assets/_Game", "Data");
        }

        CharacterDatabase db = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(DatabasePath);
        if (db == null)
        {
            db = ScriptableObject.CreateInstance<CharacterDatabase>();
            AssetDatabase.CreateAsset(db, DatabasePath);
        }

        SerializedObject so = new SerializedObject(db);
        SerializedProperty variantsProp = so.FindProperty("variants");

        if (variantsProp.arraySize > 0)
        {
            Debug.Log("[SetupCharacter] CharacterDatabase already has " + variantsProp.arraySize + " variants. Skipping population.");
            return;
        }

        GameObject malePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ModelsPath + "/Superhero_Male_FullBody.fbx");
        GameObject femalePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ModelsPath + "/Superhero_Female_FullBody.fbx");

        Material maleDark = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/CharacterMale_Dark.mat");
        Material maleLight = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/CharacterMale_Light.mat");
        Material femaleDark = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/CharacterFemale_Dark.mat");
        Material femaleLight = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/CharacterFemale_Light.mat");

        variantsProp.arraySize = 4;

        SetVariant(so, variantsProp.GetArrayElementAtIndex(0), "Superhero Masculino", malePrefab, maleDark, maleLight);
        SetVariant(so, variantsProp.GetArrayElementAtIndex(1), "Superhero Femenino", femalePrefab, femaleDark, femaleLight);
        SetVariant(so, variantsProp.GetArrayElementAtIndex(2), "Superhero Masculino Claro", malePrefab, maleLight, maleDark);
        SetVariant(so, variantsProp.GetArrayElementAtIndex(3), "Superhero Femenino Claro", femalePrefab, femaleLight, femaleDark);

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();

        Debug.Log("[SetupCharacter] CharacterDatabase populated with 4 variants.");
    }

    private static void SetVariant(SerializedObject so, SerializedProperty element,
        string charName, GameObject prefab, Material darkMat, Material lightMat)
    {
        element.FindPropertyRelative("characterName").stringValue = charName;
        element.FindPropertyRelative("modelPrefab").objectReferenceValue = prefab;
        element.FindPropertyRelative("bodyMaterialDark").objectReferenceValue = darkMat;
        element.FindPropertyRelative("bodyMaterialLight").objectReferenceValue = lightMat;
        element.FindPropertyRelative("hairMaterial").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/HairMaterial.mat");
    }
}
