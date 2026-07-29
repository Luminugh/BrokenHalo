using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Editor utility that reorganizes project assets into a clean folder structure.
/// Run from: Tools > BrokenHalo > Organize Project Assets.
/// Preserves all Unity GUIDs by using AssetDatabase.MoveAsset.
/// </summary>
public static class OrganizeProjectAssets
{
    private const string MenuPath = "Tools/BrokenHalo/Organize Project Assets";

    [MenuItem(MenuPath)]
    public static void Organize()
    {
        if (!EditorUtility.DisplayDialog(
            "Organize Project Assets",
            "This will reorganize all game assets into a clean folder structure.\n\n" +
            "Third-party assets will be moved to Assets/ThirdParty/.\n" +
            "Game assets will be moved to Assets/_Game/.\n\n" +
            "This preserves all Unity GUIDs.\n\nContinue?",
            "Yes", "Cancel"))
        {
            return;
        }

        int steps = 0;

        // Step 1: Create folder structure
        CreateFolderStructure();
        steps++;

        // Step 2: Move game scripts
        steps += MoveGameScripts();

        // Step 3: Move game materials
        steps += MoveGameMaterials();

        // Step 4: Move game prefabs
        steps += MoveGamePrefabs();

        // Step 5: Move game scenes
        steps += MoveGameScenes();

        // Step 6: Move game models
        steps += MoveGameModels();

        // Step 7: Move third-party assets
        steps += MoveThirdPartyAssets();

        // Step 8: Create ScriptableObject assets
        steps += CreateScriptableObjects();

        // Step 9: Cleanup empty folders
        CleanupEmptyFolders();
        steps++;

        AssetDatabase.Refresh();
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog("Done",
            $"Project organized! ({steps} steps)\n\n" +
            "New structure:\n" +
            "  Assets/_Game/     - All game code and assets\n" +
            "  Assets/ThirdParty/ - Third-party packages\n\n" +
            "ScriptableObjects created in Assets/_Game/Data/.\n" +
            "Press Play to verify everything works.",
            "OK");
    }

    // ── Folder Structure ──────────────────────────────────────────────────

    private static void CreateFolderStructure()
    {
        string[] folders = new string[]
        {
            "Assets/_Game",
            "Assets/_Game/Scripts",
            "Assets/_Game/Scripts/Player",
            "Assets/_Game/Scripts/Combat",
            "Assets/_Game/Scripts/Enemy",
            "Assets/_Game/Scripts/UI",
            "Assets/_Game/Scripts/Editor",
            "Assets/_Game/Prefabs",
            "Assets/_Game/Prefabs/Player",
            "Assets/_Game/Prefabs/Combat",
            "Assets/_Game/Prefabs/Enemy",
            "Assets/_Game/Prefabs/UI",
            "Assets/_Game/Materials",
            "Assets/_Game/Materials/Player",
            "Assets/_Game/Materials/Combat",
            "Assets/_Game/Materials/Enemy",
            "Assets/_Game/Models",
            "Assets/_Game/Models/Combat",
            "Assets/_Game/Models/Environment",
            "Assets/_Game/Textures",
            "Assets/_Game/Textures/Combat",
            "Assets/_Game/Data",
            "Assets/_Game/Data/Weapons",
            "Assets/_Game/Data/Enemies",
            "Assets/_Game/Data/Combat",
            "Assets/_Game/UI",
            "Assets/_Game/UI/Fonts",
            "Assets/_Game/UI/Sprites",
            "Assets/_Game/Scenes",
            "Assets/ThirdParty",
        };

        foreach (string folder in folders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
                string name = Path.GetFileName(folder);

                if (!AssetDatabase.IsValidFolder(parent))
                {
                    string grandparent = Path.GetDirectoryName(parent).Replace("\\", "/");
                    string parentName = Path.GetFileName(parent);
                    AssetDatabase.CreateFolder(grandparent, parentName);
                }

                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }

    // ── Move Scripts ──────────────────────────────────────────────────────

    private static int MoveGameScripts()
    {
        int moved = 0;

        // Player scripts
        moved += MoveAssetIfExists("Assets/Scripts/Player/PlayerMovement.cs", "Assets/_Game/Scripts/Player/PlayerMovement.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Player/Camara.cs", "Assets/_Game/Scripts/Player/Camara.cs");

        // Combat scripts
        moved += MoveAssetIfExists("Assets/Scripts/Combat/PlayerCombat.cs", "Assets/_Game/Scripts/Combat/PlayerCombat.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/EnemyCombat.cs", "Assets/_Game/Scripts/Combat/EnemyCombat.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/HealthSystem.cs", "Assets/_Game/Scripts/Combat/HealthSystem.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/IDamageable.cs", "Assets/_Game/Scripts/Combat/IDamageable.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/Projectile.cs", "Assets/_Game/Scripts/Combat/Projectile.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/DamageDealer.cs", "Assets/_Game/Scripts/Combat/DamageDealer.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/DeathHandler.cs", "Assets/_Game/Scripts/Combat/DeathHandler.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/WeaponData.cs", "Assets/_Game/Scripts/Combat/WeaponData.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/EnemyData.cs", "Assets/_Game/Scripts/Combat/EnemyData.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Combat/ProjectileData.cs", "Assets/_Game/Scripts/Combat/ProjectileData.cs");

        // Enemy scripts
        moved += MoveAssetIfExists("Assets/Scripts/Enemy/EnemyController.cs", "Assets/_Game/Scripts/Enemy/EnemyController.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Enemy/EnemyMovement.cs", "Assets/_Game/Scripts/Enemy/EnemyMovement.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Enemy/EnemyVisionSensor.cs", "Assets/_Game/Scripts/Enemy/EnemyVisionSensor.cs");
        moved += MoveAssetIfExists("Assets/Scripts/Enemy/EnemySpawner.cs", "Assets/_Game/Scripts/Enemy/EnemySpawner.cs");

        // UI scripts
        moved += MoveAssetIfExists("Assets/Scripts/UI/PlayerHealthUI.cs", "Assets/_Game/Scripts/UI/PlayerHealthUI.cs");
        moved += MoveAssetIfExists("Assets/Scripts/UI/EnemyHealthUI.cs", "Assets/_Game/Scripts/UI/EnemyHealthUI.cs");
        moved += MoveAssetIfExists("Assets/Scripts/UI/GameOverUI.cs", "Assets/_Game/Scripts/UI/GameOverUI.cs");
        moved += MoveAssetIfExists("Assets/Scripts/UI/MainMenu.cs", "Assets/_Game/Scripts/UI/MainMenu.cs");
        moved += MoveAssetIfExists("Assets/Scripts/UI/WeaponIndicatorUI.cs", "Assets/_Game/Scripts/UI/WeaponIndicatorUI.cs");

        // Editor scripts
        moved += MoveAssetIfExists("Assets/Editor/SetupCombatScene.cs", "Assets/_Game/Scripts/Editor/SetupCombatScene.cs");
        moved += MoveAssetIfExists("Assets/Editor/CreateMainMenuScene.cs", "Assets/_Game/Scripts/Editor/CreateMainMenuScene.cs");
        moved += MoveAssetIfExists("Assets/Editor/FindNavMeshAgentsEditor.cs", "Assets/_Game/Scripts/Editor/FindNavMeshAgentsEditor.cs");
        moved += MoveAssetIfExists("Assets/Editor/CleanupMissingScripts.cs", "Assets/_Game/Scripts/Editor/CleanupMissingScripts.cs");

        Debug.Log($"[Organize] Moved {moved} script files.");
        return moved;
    }

    // ── Move Materials ────────────────────────────────────────────────────

    private static int MoveGameMaterials()
    {
        int moved = 0;

        // Player materials
        moved += MoveAssetIfExists("Assets/Materials/PlayerMat.mat", "Assets/_Game/Materials/Player/PlayerMat.mat");

        // Combat materials
        moved += MoveAssetIfExists("Assets/Materials/BladeMat.mat", "Assets/_Game/Materials/Combat/BladeMat.mat");
        moved += MoveAssetIfExists("Assets/Materials/GuardMat.mat", "Assets/_Game/Materials/Combat/GuardMat.mat");
        moved += MoveAssetIfExists("Assets/Materials/HandleMat.mat", "Assets/_Game/Materials/Combat/HandleMat.mat");
        moved += MoveAssetIfExists("Assets/Materials/EnergyBallMat.mat", "Assets/_Game/Materials/Combat/EnergyBallMat.mat");

        // Enemy materials
        moved += MoveAssetIfExists("Assets/Materials/EnemyMat.mat", "Assets/_Game/Materials/Enemy/EnemyMat.mat");

        Debug.Log($"[Organize] Moved {moved} material files.");
        return moved;
    }

    // ── Move Prefabs ──────────────────────────────────────────────────────

    private static int MoveGamePrefabs()
    {
        int moved = 0;

        moved += MoveAssetIfExists("Assets/Prefabs/Sword.prefab", "Assets/_Game/Prefabs/Combat/Sword.prefab");
        moved += MoveAssetIfExists("Assets/Prefabs/EnergyBall.prefab", "Assets/_Game/Prefabs/Combat/EnergyBall.prefab");
        moved += MoveAssetIfExists("Assets/Prefabs/Enemy.prefab", "Assets/_Game/Prefabs/Enemy/Enemy.prefab");

        Debug.Log($"[Organize] Moved {moved} prefab files.");
        return moved;
    }

    // ── Move Scenes ───────────────────────────────────────────────────────

    private static int MoveGameScenes()
    {
        int moved = 0;

        moved += MoveAssetIfExists("Assets/Scenes/MainMenu.unity", "Assets/_Game/Scenes/MainMenu.unity");
        moved += MoveAssetIfExists("Assets/Scenes/SampleScene.unity", "Assets/_Game/Scenes/SampleScene.unity");

        Debug.Log($"[Organize] Moved {moved} scene files.");
        return moved;
    }

    // ── Move Models ───────────────────────────────────────────────────────

    private static int MoveGameModels()
    {
        int moved = 0;

        moved += MoveAssetIfExists("Assets/Models/Acantilado.fbx", "Assets/_Game/Models/Environment/Acantilado.fbx");

        Debug.Log($"[Organize] Moved {moved} model files.");
        return moved;
    }

    // ── Move Third-Party ──────────────────────────────────────────────────

    private static int MoveThirdPartyAssets()
    {
        int moved = 0;

        moved += MoveFolderIfExists("Assets/AllSkyFree", "Assets/ThirdParty/AllSkyFree");
        moved += MoveFolderIfExists("Assets/FantasyEnvironments", "Assets/ThirdParty/FantasyEnvironments");
        moved += MoveFolderIfExists("Assets/SUPER Character Controller", "Assets/ThirdParty/SUPER Character Controller");
        moved += MoveFolderIfExists("Assets/TextMesh Pro", "Assets/ThirdParty/TextMesh Pro");
        moved += MoveFolderIfExists("Assets/TerrainSampleAssets", "Assets/ThirdParty/TerrainSampleAssets");

        // HDRP resources are not needed with URP
        moved += DeleteAssetIfExists("Assets/HDRPDefaultResources/HDRenderPipelineGlobalSettings.asset");
        moved += DeleteFolderIfExists("Assets/HDRPDefaultResources");

        Debug.Log($"[Organize] Moved/deleted {moved} third-party items.");
        return moved;
    }

    // ── Create ScriptableObjects ──────────────────────────────────────────

    private static int CreateScriptableObjects()
    {
        int created = 0;

        // Sword data
        created += CreateWeaponDataAsset(
            "Assets/_Game/Data/Weapons/SwordData.asset",
            "Sword", 25f, 1.5f, 0.5f, 90f, 0.2f);

        // Basic enemy data
        created += CreateEnemyDataAsset(
            "Assets/_Game/Data/Enemies/BasicEnemyData.asset",
            "Basic Enemy", 50f, 3f, 6f, 12f, 1.5f, 10f, 15f);

        // Energy ball projectile data
        created += CreateProjectileDataAsset(
            "Assets/_Game/Data/Combat/EnergyBallData.asset",
            "Energy Ball", 15f, 5f, 10f);

        Debug.Log($"[Organize] Created {created} ScriptableObject assets.");
        return created;
    }

    private static int CreateWeaponDataAsset(string path, string name, float damage,
        float range, float cooldown, float swingAngle, float swingDuration)
    {
        if (AssetDatabase.LoadAssetAtPath<WeaponData>(path) != null)
            return 0;

        WeaponData data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponName = name;
        data.damage = damage;
        data.attackRange = range;
        data.attackCooldown = cooldown;
        data.swingAngle = swingAngle;
        data.swingDuration = swingDuration;

        AssetDatabase.CreateAsset(data, path);
        return 1;
    }

    private static int CreateEnemyDataAsset(string path, string name, float maxHealth,
        float patrolSpeed, float chaseSpeed, float attackRange, float fireRate,
        float projectileDamage, float projectileSpeed)
    {
        if (AssetDatabase.LoadAssetAtPath<EnemyData>(path) != null)
            return 0;

        EnemyData data = ScriptableObject.CreateInstance<EnemyData>();
        data.enemyName = name;
        data.maxHealth = maxHealth;
        data.patrolSpeed = patrolSpeed;
        data.chaseSpeed = chaseSpeed;
        data.attackRange = attackRange;
        data.fireRate = fireRate;
        data.projectileDamage = projectileDamage;
        data.projectileSpeed = projectileSpeed;

        AssetDatabase.CreateAsset(data, path);
        return 1;
    }

    private static int CreateProjectileDataAsset(string path, string name,
        float speed, float lifetime, float damage)
    {
        if (AssetDatabase.LoadAssetAtPath<ProjectileData>(path) != null)
            return 0;

        ProjectileData data = ScriptableObject.CreateInstance<ProjectileData>();
        data.projectileName = name;
        data.speed = speed;
        data.lifetime = lifetime;
        data.damage = damage;

        AssetDatabase.CreateAsset(data, path);
        return 1;
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static int MoveAssetIfExists(string source, string destination)
    {
        if (!AssetDatabase.IsValidFolder(Path.GetDirectoryName(source).Replace("\\", "/")))
            return 0;

        Object asset = AssetDatabase.LoadAssetAtPath<Object>(source);
        if (asset == null)
            return 0;

        string result = AssetDatabase.MoveAsset(source, destination);
        if (!string.IsNullOrEmpty(result))
        {
            Debug.LogWarning($"[Organize] Failed to move {source}: {result}");
            return 0;
        }

        return 1;
    }

    private static int MoveFolderIfExists(string source, string destination)
    {
        source = source.Replace("\\", "/");
        destination = destination.Replace("\\", "/");

        if (!AssetDatabase.IsValidFolder(source))
            return 0;

        if (!AssetDatabase.IsValidFolder(Path.GetDirectoryName(destination).Replace("\\", "/")))
            return 0;

        string[] guids = AssetDatabase.FindAssets("", new string[] { source });
        int moved = 0;

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            string relativePath = assetPath.Substring(source.Length);
            string destPath = destination + relativePath;

            string destDir = Path.GetDirectoryName(destPath).Replace("\\", "/");
            EnsureParentFolder(destDir);

            string result = AssetDatabase.MoveAsset(assetPath, destPath);
            if (!string.IsNullOrEmpty(result))
                Debug.LogWarning($"[Organize] Failed to move {assetPath}: {result}");
            else
                moved++;
        }

        // Try to delete the now-empty source folder
        AssetDatabase.DeleteAsset(source);
        return moved;
    }

    private static void EnsureParentFolder(string folderPath)
    {
        if (AssetDatabase.IsValidFolder(folderPath))
            return;

        string parent = Path.GetDirectoryName(folderPath).Replace("\\", "/");
        string name = Path.GetFileName(folderPath);

        if (!AssetDatabase.IsValidFolder(parent))
            EnsureParentFolder(parent);

        AssetDatabase.CreateFolder(parent, name);
    }

    private static int DeleteAssetIfExists(string path)
    {
        Object asset = AssetDatabase.LoadAssetAtPath<Object>(path);
        if (asset == null)
            return 0;

        AssetDatabase.DeleteAsset(path);
        return 1;
    }

    private static int DeleteFolderIfExists(string path)
    {
        if (!AssetDatabase.IsValidFolder(path.Replace("\\", "/")))
            return 0;

        AssetDatabase.DeleteAsset(path);
        return 1;
    }

    private static void CleanupEmptyFolders()
    {
        string[] emptyFolders = new string[]
        {
            "Assets/Scripts",
            "Assets/Editor",
            "Assets/Materials",
            "Assets/Prefabs",
            "Assets/Scenes",
            "Assets/Models",
        };

        foreach (string folder in emptyFolders)
        {
            string normalized = folder.Replace("\\", "/");
            if (!AssetDatabase.IsValidFolder(normalized))
                continue;

            // Check if folder is empty (only .meta files or nothing)
            string[] contents = AssetDatabase.FindAssets("", new string[] { normalized });
            if (contents.Length == 0)
            {
                AssetDatabase.DeleteAsset(normalized);
                Debug.Log($"[Organize] Deleted empty folder: {normalized}");
            }
        }
    }
}
