using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Animations;
using TMPro;
using System.IO;

/// <summary>
/// Editor utility that sets up the entire combat, health, and UI system.
/// Run from: Tools > BrokenHalo > Setup Combat Scene.
/// </summary>
public static class SetupCombatScene
{
    private const string MenuPath = "Tools/BrokenHalo/Setup Combat Scene";

    [MenuItem(MenuPath)]
    public static void Setup()
    {
        if (!EditorUtility.DisplayDialog(
            "Setup Combat Scene",
            "This will configure Player, Enemy, create prefabs, and UI.\n\nContinue?",
            "Yes", "Cancel"))
        {
            return;
        }

        int steps = 0;

        EnsureTags();
        steps++;
        EnsurePlayerLayer();
        steps++;
        CreateMaterials();
        steps++;

        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Debug.Log($"[Setup] Running on scene: {sceneName}");

        CleanupMisplacedComponents();

        GameObject player = FindPlayer();
        GameObject enemy = FindEnemy();

        // Cross-validation: make sure we didn't find the same object twice
        if (player != null && enemy != null && player == enemy)
        {
            Debug.LogError($"[Setup] CRITICAL: Both FindPlayer and FindEnemy returned '{player.name}'! Fixing...");

            if (player.GetComponent<EnemyController>() != null)
            {
                enemy = player;
                player = null;
                foreach (GameObject obj in Object.FindObjectsOfType<GameObject>())
                {
                    if (obj.GetComponent<PlayerMovement>() != null && obj != enemy)
                    {
                        player = obj;
                        break;
                    }
                }
            }
            else
            {
                enemy = null;
                foreach (GameObject obj in Object.FindObjectsOfType<GameObject>())
                {
                    if (obj.GetComponent<EnemyController>() != null && obj != player)
                    {
                        enemy = obj;
                        break;
                    }
                }
            }

            if (player != null) Debug.Log($"[Setup] Corrected player: '{player.name}'");
            if (enemy != null) Debug.Log($"[Setup] Corrected enemy: '{enemy.name}'");
        }

        // Set tags immediately so repeated runs don't confuse finders
        if (player != null) player.tag = "Player";
        if (enemy != null) enemy.tag = "Enemy";

        // Cross-validation: make sure player doesn't have EnemyController
        if (player != null && player.GetComponent<EnemyController>() != null)
        {
            Debug.LogError($"[Setup] Player '{player.name}' has EnemyController! Removing wrong components...");
            Object.DestroyImmediate(player.GetComponent<EnemyController>());
            Object.DestroyImmediate(player.GetComponent<EnemyVisionSensor>());
            Object.DestroyImmediate(player.GetComponent<EnemyMovement>());
            Object.DestroyImmediate(player.GetComponent<EnemyCombat>());
        }

        // Cross-validation: make sure enemy doesn't have PlayerMovement
        if (enemy != null && enemy.GetComponent<PlayerMovement>() != null)
        {
            Debug.LogError($"[Setup] Enemy '{enemy.name}' has PlayerMovement! Removing wrong components...");
            Object.DestroyImmediate(enemy.GetComponent<PlayerMovement>());
            Object.DestroyImmediate(enemy.GetComponent<PlayerCombat>());
            Object.DestroyImmediate(enemy.GetComponent<CameraController>());
            foreach (Transform child in enemy.transform)
            {
                if (child.name == "Sword")
                    Object.DestroyImmediate(child.gameObject);
            }
        }

        if (player != null)
        {
            SetupPlayer(player);
            steps++;
        }
        else
        {
            Debug.LogWarning("[Setup] Player NOT found. Make sure this scene has a Player with tag 'Player' or a PlayerMovement component.");
        }

        if (enemy != null)
        {
            SetupEnemy(enemy);
            steps++;
        }
        else
        {
            Debug.LogWarning("[Setup] Enemy NOT found. Make sure this scene has an 'Enemie' or 'Enemy' GameObject.");
        }

        CreateEnergyBallPrefab(enemy);
        steps++;
        CreateSwordPrefab();
        steps++;
        SetupPlayerUI(player);
        steps++;
        SetupGameOverUI();
        steps++;

        GameObject enemyPrefab = CreateEnemyPrefab(enemy);
        steps++;
        SetupSpawner(enemyPrefab);
        steps++;

        if (enemy != null)
        {
            enemy.SetActive(false);
            Debug.Log("[Setup] Scene enemy deactivated. Spawner will create enemies at runtime.");
        }

        if (player != null && enemy != null)
        {
            PlayerCombat pc = player.GetComponent<PlayerCombat>();
            EnemyCombat ec = enemy.GetComponent<EnemyCombat>();
            Debug.Log($"[Setup] Validation - PlayerCombat: {(pc != null ? "OK" : "MISSING")}, " +
                $"EnemyCombat: {(ec != null ? "OK" : "MISSING")}, " +
                $"Sword: {(pc != null && pc.GetComponentInChildren<Transform>() != null ? "OK" : "MISSING")}, " +
                $"ProjectilePrefab: {(ec != null ? "check inspector" : "MISSING")}");
        }

        EditorUtility.DisplayDialog("Done",
            $"Setup complete! ({steps} steps)\n\nScene: {sceneName}\n" +
            $"Player: {(player != null ? "OK" : "NOT FOUND")}\n" +
            $"Enemy: {(enemy != null ? "OK" : "NOT FOUND")}\n\nPress Play to test.",
            "OK");
    }

    // ── Finders ────────────────────────────────────────────────────────────

    private static GameObject FindPlayer()
    {
        GameObject go = GameObject.FindGameObjectWithTag("Player");
        if (go != null)
        {
            Debug.Log($"[Setup] FindPlayer: found by tag 'Player' -> '{go.name}'");
            return go;
        }

        go = GameObject.Find("Player");
        if (go != null)
        {
            Debug.Log($"[Setup] FindPlayer: found by name 'Player' -> '{go.name}'");
            return go;
        }

        foreach (GameObject obj in Object.FindObjectsOfType<GameObject>())
        {
            if (obj.GetComponent<PlayerMovement>() != null && obj.GetComponent<EnemyController>() == null)
            {
                Debug.Log($"[Setup] FindPlayer: found by PlayerMovement -> '{obj.name}'");
                return obj;
            }
        }

        Debug.LogWarning("[Setup] FindPlayer: no player found!");
        return null;
    }

    private static GameObject FindEnemy()
    {
        GameObject go = GameObject.Find("Enemie");
        if (go != null)
        {
            Debug.Log($"[Setup] FindEnemy: found by name 'Enemie' -> '{go.name}'");
            return go;
        }

        go = GameObject.Find("Enemy");
        if (go != null)
        {
            Debug.Log($"[Setup] FindEnemy: found by name 'Enemy' -> '{go.name}'");
            return go;
        }

        foreach (GameObject obj in Object.FindObjectsOfType<GameObject>())
        {
            if (obj.GetComponent<EnemyController>() != null && obj.GetComponent<PlayerMovement>() == null)
            {
                Debug.Log($"[Setup] FindEnemy: found by EnemyController -> '{obj.name}'");
                return obj;
            }
        }

        Debug.LogWarning("[Setup] FindEnemy: no enemy found!");
        return null;
    }

    // ── Cleanup ────────────────────────────────────────────────────────────

    private static void CleanupMisplacedComponents()
    {
        foreach (GameObject obj in Object.FindObjectsOfType<GameObject>())
        {
            // Enemy should NOT have PlayerCombat, PlayerMovement, or Sword children
            if (obj.GetComponent<EnemyController>() != null)
            {
                RemoveComponent<PlayerCombat>(obj);
                RemoveComponent<PlayerMovement>(obj);
                RemoveComponent<CameraController>(obj);

                foreach (Transform child in obj.transform)
                {
                    if (child.name == "Sword")
                    {
                        Object.DestroyImmediate(child.gameObject);
                        Debug.Log($"[Setup] Removed misplaced Sword from enemy '{obj.name}'.");
                    }
                }
            }

            // Player should NOT have EnemyCombat, EnemyController, etc.
            if (obj.GetComponent<PlayerMovement>() != null)
            {
                RemoveComponent<EnemyCombat>(obj);
                RemoveComponent<EnemyController>(obj);
                RemoveComponent<EnemyVisionSensor>(obj);
                RemoveComponent<EnemyMovement>(obj);
            }
        }
    }

    private static void RemoveComponent<T>(GameObject obj) where T : Component
    {
        T comp = obj.GetComponent<T>();
        if (comp != null)
        {
            Object.DestroyImmediate(comp);
            Debug.Log($"[Setup] Removed misplaced {typeof(T).Name} from '{obj.name}'.");
        }
    }

    // ── Tags & Layers ──────────────────────────────────────────────────────

    private static void EnsureTags()
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);

        SerializedProperty tags = tagManager.FindProperty("tags");
        AddTag(tags, "Enemy");
        AddTag(tags, "Player");
    }

    private static void AddTag(SerializedProperty tags, string tag)
    {
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                return;
        }

        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tags.serializedObject.ApplyModifiedProperties();
        Debug.Log("[Setup] Tag '" + tag + "' created.");
    }

    private static void EnsurePlayerLayer()
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);

        SerializedProperty layers = tagManager.FindProperty("layers");

        for (int i = 8; i < 32; i++)
        {
            if (layers.GetArrayElementAtIndex(i).stringValue == "Player")
                return;
        }

        for (int i = 8; i < 32; i++)
        {
            SerializedProperty sp = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(sp.stringValue))
            {
                sp.stringValue = "Player";
                tagManager.ApplyModifiedProperties();
                Debug.Log("[Setup] Layer 'Player' created at index " + i);
                return;
            }
        }
    }

    // ── Materials ──────────────────────────────────────────────────────────

    private static Material playerMat;
    private static Material enemyMat;
    private static Material energyBallMat;
    private static Material bladeMat;
    private static Material guardMat;
    private static Material handleMat;

    private static void CreateMaterials()
    {
        playerMat = CreateOrLoadMaterial("PlayerMat", new Color(0.35f, 0.55f, 1f));
        enemyMat = CreateOrLoadMaterial("EnemyMat", new Color(1f, 0.3f, 0.3f));
        bladeMat = CreateOrLoadMaterial("BladeMat", new Color(0.85f, 0.85f, 0.9f), metallic: 0.85f, smoothness: 0.7f);
        guardMat = CreateOrLoadMaterial("GuardMat", new Color(0.85f, 0.7f, 0.25f), metallic: 0.7f, smoothness: 0.5f);
        handleMat = CreateOrLoadMaterial("HandleMat", new Color(0.45f, 0.28f, 0.15f));
        energyBallMat = CreateOrLoadMaterial("EnergyBallMat", new Color(0.1f, 0.9f, 1f), emission: true, emissionColor: new Color(0.3f, 2.5f, 3.5f));

        Material charMaleDark = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/Characters/CharacterMale_Dark.mat");
        if (charMaleDark != null)
            enemyMat = charMaleDark;
    }

    private static Material CreateOrLoadMaterial(string name, Color color, float metallic = 0f, float smoothness = 0.3f, bool emission = false, Color? emissionColor = null)
    {
        string path = "Assets/_Game/Materials/" + name + ".mat";

        if (name.Contains("Player"))
            path = "Assets/_Game/Materials/Player/" + name + ".mat";
        else if (name.Contains("Enemy"))
            path = "Assets/_Game/Materials/Enemy/" + name + ".mat";
        else if (name.Contains("Blade") || name.Contains("Guard") || name.Contains("Handle") || name.Contains("EnergyBall"))
            path = "Assets/_Game/Materials/Combat/" + name + ".mat";

        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
            return existing;

        string folder = Path.GetDirectoryName(path).Replace("\\", "/");
        if (!AssetDatabase.IsValidFolder(folder))
        {
            string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
            string folderName = Path.GetFileName(folder);
            AssetDatabase.CreateFolder(parent, folderName);
        }

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Glossiness", smoothness);

        if (emission && emissionColor.HasValue)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionColor.Value);
        }

        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    // ── Lighting ────────────────────────────────────────────────────────────

    private static void FixDirectionalLight()
    {
        Light[] lights = Object.FindObjectsOfType<Light>();
        foreach (Light light in lights)
        {
            if (light.type == LightType.Directional)
            {
                light.shadows = LightShadows.Soft;
                light.shadowStrength = 0.65f;
                light.shadowBias = 0.02f;
                light.shadowNormalBias = 0.4f;
                light.intensity = 1.0f;
                EditorUtility.SetDirty(light);
                Debug.Log("[Setup] Directional light fixed: soft shadows, strength 0.65.");
                return;
            }
        }

        Debug.LogWarning("[Setup] No directional light found. Add one via GameObject > Light > Directional Light.");
    }

    // ── Player Setup ───────────────────────────────────────────────────────

    private static void SetupPlayer(GameObject player)
    {
        player.tag = "Player";
        player.layer = LayerMask.NameToLayer("Player");

        MeshRenderer renderer = player.GetComponent<MeshRenderer>();
        if (renderer != null)
            renderer.sharedMaterial = playerMat;

        Transform face = player.transform.Find("Face");
        if (face != null)
        {
            face.gameObject.layer = LayerMask.NameToLayer("Player");
            MeshRenderer fr = face.GetComponent<MeshRenderer>();
            if (fr != null) fr.sharedMaterial = playerMat;
        }

        AddIfMissing<HealthSystem>(player);

        Animator playerAnimator = AddIfMissing<Animator>(player);

        RuntimeAnimatorController playerAC = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/_Game/Animations/PlayerAnimator.controller");
        if (playerAC != null)
            playerAnimator.runtimeAnimatorController = playerAC;

        AddIfMissing<PlayerAnimationBridge>(player);

        if (player.GetComponent<DeathHandler>() == null)
        {
            DeathHandler dh = player.AddComponent<DeathHandler>();
            SetField(dh, "isPlayer", true);
        }

        if (player.GetComponent<PlayerCombat>() == null)
            player.AddComponent<PlayerCombat>();

        // Eliminar Swords duplicadas existentes antes de crear una nueva
        for (int i = player.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = player.transform.GetChild(i);
            if (child.name == "Sword")
            {
                Object.DestroyImmediate(child.gameObject);
                Debug.Log($"[Setup] Removed existing Sword duplicate from player.");
            }
        }

        GameObject sword = CreateSwordHierarchy(player);

        PlayerCombat pcRef = player.GetComponent<PlayerCombat>();
        if (pcRef != null)
        {
            SetField(pcRef, "swordObject", sword);
            Transform atkPt = sword.transform.Find("AttackPoint");
            if (atkPt != null) SetField(pcRef, "attackPoint", atkPt);
            SetField(pcRef, "hitLayers", ~0);
            SetField(pcRef, "animator", playerAnimator);
            Debug.Log($"[Setup] PlayerCombat wired: sword='{sword.name}', attackPoint={(atkPt != null ? "OK" : "MISSING")}");
        }
        else
        {
            Debug.LogWarning("[Setup] PlayerCombat component not found on player after AddComponent.");
        }

        PlayerAnimationBridge bridge = player.GetComponent<PlayerAnimationBridge>();
        if (bridge != null)
        {
            SetField(bridge, "animator", playerAnimator);
            SetField(bridge, "playerMovement", player.GetComponent<PlayerMovement>());
            SetField(bridge, "playerCombat", pcRef);
            SetField(bridge, "camara", player.GetComponentInChildren<CameraController>());
        }

        CharacterSwitcher switcher = AddIfMissing<CharacterSwitcher>(player);
        if (switcher != null)
        {
            CharacterDatabase db = AssetDatabase.LoadAssetAtPath<CharacterDatabase>("Assets/_Game/Data/CharacterDatabase.asset");
            if (db != null)
                SetField(switcher, "characterDatabase", db);

            RuntimeAnimatorController ac = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/_Game/Animations/PlayerAnimator.controller");
            if (ac != null)
                SetField(switcher, "playerAnimatorController", ac);

            Debug.Log("[Setup] CharacterSwitcher configured. Press key 2 to switch character.");
        }

        Debug.Log("[Setup] Player configured. Sword is hidden at runtime; press key 1 to equip.");
    }

    // ── Enemy Setup ────────────────────────────────────────────────────────

    private static void SetupEnemy(GameObject enemy)
    {
        enemy.tag = "Enemy";

        MeshRenderer renderer = enemy.GetComponent<MeshRenderer>();
        if (renderer != null)
            renderer.enabled = false;

        Transform face = enemy.transform.Find("FaceEnemie");
        if (face != null)
        {
            MeshRenderer fr = face.GetComponent<MeshRenderer>();
            if (fr != null) fr.enabled = false;
        }

        for (int i = enemy.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = enemy.transform.GetChild(i);
            if (child.name.Contains("Superhero"))
                Object.DestroyImmediate(child.gameObject);
        }

        GameObject modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Models/Characters/Superhero_Male_FullBody.fbx");
        if (modelPrefab != null)
        {
            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(modelPrefab, enemy.transform);
            model.name = "Superhero_Male_Enemy";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;

            SkinnedMeshRenderer smr = model.GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr != null && enemyMat != null)
                smr.sharedMaterial = enemyMat;

            Debug.Log("[Setup] Enemy model instantiated: Superhero_Male_FullBody");
        }
        else
        {
            Debug.LogWarning("[Setup] Superhero_Male_FullBody.fbx not found at Assets/_Game/Models/Characters/");
        }

        HealthSystem hs = AddIfMissing<HealthSystem>(enemy);
        if (hs != null)
        {
            SetField(hs, "maxHealth", 50f);
        }

        Animator enemyAnimator = enemy.GetComponent<Animator>();
        if (enemyAnimator == null)
            enemyAnimator = enemy.AddComponent<Animator>();

        RuntimeAnimatorController enemyAC = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/_Game/Animations/EnemyAnimator.controller");
        if (enemyAC == null)
        {
            enemyAC = CreateEnemyAnimatorController();
        }
        if (enemyAC != null)
        {
            enemyAnimator.runtimeAnimatorController = enemyAC;

            GameObject modelGO = enemy.transform.Find("Superhero_Male_Enemy")?.gameObject;
            if (modelGO != null)
            {
                Animator modelAnim = modelGO.GetComponentInChildren<Animator>();
                if (modelAnim != null && modelAnim.avatar != null)
                {
                    enemyAnimator.avatar = modelAnim.avatar;
                    Object.DestroyImmediate(modelAnim);
                }
            }
        }

        AddIfMissing<EnemyAnimationBridge>(enemy);

        if (enemy.GetComponent<DeathHandler>() == null)
        {
            DeathHandler dh = enemy.AddComponent<DeathHandler>();
            SetField(dh, "isPlayer", false);
        }

        if (enemy.GetComponent<EnemyCombat>() == null)
            enemy.AddComponent<EnemyCombat>();

        Transform firePoint = enemy.transform.Find("FirePoint");
        if (firePoint == null)
        {
            GameObject fp = new GameObject("FirePoint");
            fp.transform.SetParent(enemy.transform);
            fp.transform.localPosition = new Vector3(0f, 1.5f, 0.8f);
            firePoint = fp.transform;
        }

        EnemyCombat ecRef = enemy.GetComponent<EnemyCombat>();
        if (ecRef != null)
        {
            SetField(ecRef, "firePoint", firePoint);
            SetField(ecRef, "projectileDamage", 10f);
            SetField(ecRef, "fireRate", 1.5f);
            SetField(ecRef, "attackRange", 12f);
            SetField(ecRef, "projectileSpeed", 15f);
            SetField(ecRef, "animator", enemyAnimator);
        }

        EnemyAnimationBridge enemyBridge = enemy.GetComponent<EnemyAnimationBridge>();
        if (enemyBridge != null)
        {
            SetField(enemyBridge, "animator", enemyAnimator);
            SetField(enemyBridge, "enemyController", enemy.GetComponent<EnemyController>());
            SetField(enemyBridge, "enemyCombat", ecRef);
            SetField(enemyBridge, "enemyMovement", enemy.GetComponent<EnemyMovement>());
        }

        CreateEnemyHealthUI(enemy);

        Debug.Log("[Setup] Enemy configured.");
    }

    // ── EnergyBall Prefab ──────────────────────────────────────────────────

    private static void CreateEnergyBallPrefab(GameObject enemy)
    {
        string prefabPath = "Assets/_Game/Prefabs/Combat/EnergyBall.prefab";

        if (!AssetDatabase.IsValidFolder("Assets/_Game/Prefabs/Combat"))
            AssetDatabase.CreateFolder("Assets/_Game/Prefabs", "Combat");

        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (existing != null)
        {
            Debug.Log("[Setup] EnergyBall prefab already exists. Ensuring Rigidbody...");
            EnsureEnergyBallRigidbody(existing);
            WireEnemyProjectile(enemy, existing);
            return;
        }

        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "EnergyBall";
        ball.transform.localScale = Vector3.one * 0.3f;

        MeshRenderer renderer = ball.GetComponent<MeshRenderer>();
        if (renderer != null) renderer.sharedMaterial = energyBallMat;

        SphereCollider col = ball.GetComponent<SphereCollider>();
        if (col != null) col.isTrigger = true;

        Rigidbody rb = ball.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        GameObject lightObj = new GameObject("Glow");
        lightObj.transform.SetParent(ball.transform);
        lightObj.transform.localPosition = Vector3.zero;
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(0.1f, 0.9f, 1f);
        light.range = 3f;
        light.intensity = 2.5f;

        ball.AddComponent<Projectile>();

        DamageDealer dealer = ball.AddComponent<DamageDealer>();
        SetField(dealer, "damage", 10f);
        SetField(dealer, "destroyOnHit", true);

        GameObject trailObj = new GameObject("Trail");
        trailObj.transform.SetParent(ball.transform);
        trailObj.transform.localPosition = Vector3.zero;
        ParticleSystem ps = trailObj.AddComponent<ParticleSystem>();
        ConfigureProjectileTrail(ps);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(ball, prefabPath);
        GameObject.DestroyImmediate(ball);

        Debug.Log("[Setup] EnergyBall prefab created.");
        WireEnemyProjectile(enemy, prefab);
    }

    private static void WireEnemyProjectile(GameObject enemy, GameObject prefab)
    {
        if (enemy == null)
        {
            Debug.LogWarning("[Setup] WireEnemyProjectile: enemy is null, skipping.");
            return;
        }
        EnemyCombat ec = enemy.GetComponent<EnemyCombat>();
        if (ec != null)
        {
            SetField(ec, "projectilePrefab", prefab);
            Debug.Log($"[Setup] Wired projectile '{prefab.name}' to EnemyCombat on '{enemy.name}'.");
        }
        else
        {
            Debug.LogWarning("[Setup] WireEnemyProjectile: EnemyCombat not found on '{enemy.name}'.");
        }
    }

    private static void EnsureEnergyBallRigidbody(GameObject prefabAsset)
    {
        string path = AssetDatabase.GetAssetPath(prefabAsset);
        GameObject temp = (GameObject)PrefabUtility.LoadPrefabContents(path);
        if (temp == null) return;

        Rigidbody rb = temp.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = temp.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            PrefabUtility.SaveAsPrefabAsset(temp, path);
            Debug.Log("[Setup] Added kinematic Rigidbody to existing EnergyBall prefab.");
        }

        PrefabUtility.UnloadPrefabContents(temp);
    }

    private static void ConfigureProjectileTrail(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = 0.5f;
        main.startLifetime = 0.4f;
        main.startSpeed = 0f;
        main.startSize = 0.15f;
        main.startColor = new Color(0.1f, 0.9f, 1f, 0.8f);
        main.maxParticles = 30;
        main.loop = true;
        main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 40;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.05f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.1f, 0.9f, 1f), 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
    }

    // ── Sword Prefab ───────────────────────────────────────────────────────

    private static void CreateSwordPrefab()
    {
        string prefabPath = "Assets/_Game/Prefabs/Combat/Sword.prefab";

        if (!AssetDatabase.IsValidFolder("Assets/_Game/Prefabs/Combat"))
            AssetDatabase.CreateFolder("Assets/_Game/Prefabs", "Combat");

        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            Debug.Log("[Setup] Sword prefab already exists.");
            return;
        }

        GameObject sword = CreateSwordHierarchy(null);
        PrefabUtility.SaveAsPrefabAsset(sword, prefabPath);
        GameObject.DestroyImmediate(sword);
        Debug.Log("[Setup] Sword prefab created.");
    }

    private static GameObject CreateSwordHierarchy(GameObject parent)
    {
        GameObject swordRoot = new GameObject("Sword");
        if (parent != null)
            swordRoot.transform.SetParent(parent.transform);

        swordRoot.transform.localPosition = new Vector3(0.4f, -0.2f, 0.5f);

        GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
        blade.name = "Blade";
        blade.transform.SetParent(swordRoot.transform);
        blade.transform.localPosition = new Vector3(0f, 0.4f, 0f);
        blade.transform.localScale = new Vector3(0.05f, 0.8f, 0.1f);
        MeshRenderer br = blade.GetComponent<MeshRenderer>();
        if (br != null) br.sharedMaterial = bladeMat;
        Object.DestroyImmediate(blade.GetComponent<Collider>());

        GameObject guard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        guard.name = "Guard";
        guard.transform.SetParent(swordRoot.transform);
        guard.transform.localPosition = new Vector3(0f, 0f, 0f);
        guard.transform.localScale = new Vector3(0.2f, 0.05f, 0.1f);
        MeshRenderer gr = guard.GetComponent<MeshRenderer>();
        if (gr != null) gr.sharedMaterial = guardMat;
        Object.DestroyImmediate(guard.GetComponent<Collider>());

        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        handle.name = "Handle";
        handle.transform.SetParent(swordRoot.transform);
        handle.transform.localPosition = new Vector3(0f, -0.15f, 0f);
        handle.transform.localScale = new Vector3(0.03f, 0.15f, 0.03f);
        MeshRenderer hr = handle.GetComponent<MeshRenderer>();
        if (hr != null) hr.sharedMaterial = handleMat;
        Object.DestroyImmediate(handle.GetComponent<Collider>());

        GameObject attackPoint = new GameObject("AttackPoint");
        attackPoint.transform.SetParent(swordRoot.transform);
        attackPoint.transform.localPosition = new Vector3(0f, 0.85f, 0f);

        return swordRoot;
    }

    // ── Player UI ──────────────────────────────────────────────────────────

    private static void SetupPlayerUI(GameObject player)
    {
        if (Object.FindObjectOfType<PlayerHealthUI>() != null)
        {
            Debug.Log("[Setup] Player UI already exists.");
            return;
        }

        GameObject canvasObj = new GameObject("PlayerHUD");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        EnsureEventSystem();

        // Health bar container (bottom-left)
        GameObject healthPanel = MakePanel(canvasObj.transform, "HealthPanel",
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(320, 70), Vector2.zero);
        healthPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(20, 20);

        // "VIDA" label
        GameObject label = MakeText(healthPanel.transform, "Label", "VIDA", 16,
            new Color(0.9f, 0.9f, 0.9f), Vector2.zero, new Vector2(300, 25), TextAlignmentOptions.Left);
        RectTransform lr = label.GetComponent<RectTransform>();
        lr.anchorMin = new Vector2(0, 1);
        lr.anchorMax = new Vector2(0, 1);
        lr.pivot = new Vector2(0, 1);
        lr.anchoredPosition = new Vector2(5, -2);

        // Border
        GameObject border = MakeImage(healthPanel.transform, "Border",
            new Color(0.4f, 0.4f, 0.4f, 0.8f), new Vector2(304, 39));
        RectTransform borR = border.GetComponent<RectTransform>();
        borR.anchorMin = new Vector2(0, 0);
        borR.anchorMax = new Vector2(0, 0);
        borR.pivot = new Vector2(0, 0);
        borR.anchoredPosition = new Vector2(3, 3);
        border.transform.SetAsFirstSibling();

        // Background bar
        GameObject barBG = MakeImage(healthPanel.transform, "HealthBarBG",
            new Color(0.1f, 0.1f, 0.1f, 0.95f), new Vector2(300, 35));
        RectTransform bgR = barBG.GetComponent<RectTransform>();
        bgR.anchorMin = new Vector2(0, 0);
        bgR.anchorMax = new Vector2(0, 0);
        bgR.pivot = new Vector2(0, 0);
        bgR.anchoredPosition = new Vector2(5, 5);

        // Fill bar (stretches inside BG)
        GameObject barFill = MakeImage(barBG.transform, "HealthBarFill",
            new Color(0.2f, 0.85f, 0.2f), Vector2.zero);
        RectTransform fillR = barFill.GetComponent<RectTransform>();
        fillR.anchorMin = Vector2.zero;
        fillR.anchorMax = Vector2.one;
        fillR.offsetMin = new Vector2(2, 2);
        fillR.offsetMax = new Vector2(-2, -2);

        Image fillImage = barFill.GetComponent<Image>();
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = 0;
        fillImage.fillAmount = 1f;

        // Health text
        GameObject textObj = MakeText(barBG.transform, "HealthText", "100 / 100", 18,
            Color.white, Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);
        RectTransform tr = textObj.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;
        TextMeshProUGUI tmpText = textObj.GetComponent<TextMeshProUGUI>();
        tmpText.fontStyle = FontStyles.Bold;
        tmpText.outlineWidth = 0.2f;
        tmpText.outlineColor = new Color(0, 0, 0, 0.8f);

        // Weapon indicator (bottom-center)
        GameObject weaponPanel = MakePanel(canvasObj.transform, "WeaponPanel",
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(200, 40), Vector2.zero);
        weaponPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 20);

        GameObject weaponBG = MakeImage(weaponPanel.transform, "WeaponBG",
            new Color(0.15f, 0.15f, 0.15f, 0.85f), new Vector2(200, 35));
        RectTransform wbgR = weaponBG.GetComponent<RectTransform>();
        wbgR.anchorMin = new Vector2(0.5f, 0.5f);
        wbgR.anchorMax = new Vector2(0.5f, 0.5f);
        wbgR.pivot = new Vector2(0.5f, 0.5f);

        GameObject weaponText = MakeText(weaponBG.transform, "WeaponText", "[1] VACIO", 16,
            new Color(0.8f, 0.8f, 0.8f), Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);
        RectTransform wtR = weaponText.GetComponent<RectTransform>();
        wtR.anchorMin = Vector2.zero;
        wtR.anchorMax = Vector2.one;
        wtR.offsetMin = Vector2.zero;
        wtR.offsetMax = Vector2.zero;

        // Scripts
        PlayerHealthUI healthUI = canvasObj.AddComponent<PlayerHealthUI>();
        SetField(healthUI, "healthBarFill", fillImage);
        SetField(healthUI, "healthText", tmpText);

        // Damage flash
        GameObject flashObj = MakeImage(canvasObj.transform, "DamageFlash",
            new Color(1f, 0f, 0f, 0f), Vector2.zero);
        RectTransform fR = flashObj.GetComponent<RectTransform>();
        fR.anchorMin = Vector2.zero;
        fR.anchorMax = Vector2.one;
        fR.offsetMin = Vector2.zero;
        fR.offsetMax = Vector2.zero;
        Image flashImage = flashObj.GetComponent<Image>();
        flashImage.raycastTarget = false;
        SetField(healthUI, "damageFlashImage", flashImage);

        WeaponIndicatorUI weaponUI = canvasObj.AddComponent<WeaponIndicatorUI>();
        SetField(weaponUI, "weaponText", weaponText.GetComponent<TextMeshProUGUI>());
        SetField(weaponUI, "weaponBackground", weaponBG.GetComponent<Image>());

        Debug.Log("[Setup] Player HUD created.");
    }

    // ── Game Over UI ───────────────────────────────────────────────────────

    private static void SetupGameOverUI()
    {
        if (Object.FindObjectOfType<GameOverUI>() != null)
        {
            Debug.Log("[Setup] GameOverUI already exists.");
            return;
        }

        GameObject canvasObj = new GameObject("GameOverCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        EnsureEventSystem();

        // Panel (created first so overlay can reference it)
        GameObject panel = MakePanel(canvasObj.transform, "GameOverPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(450, 300), Vector2.zero);

        // Overlay (full-screen, starts invisible, shown by GameOverUI)
        GameObject overlay = MakeImage(canvasObj.transform, "Overlay",
            new Color(0f, 0f, 0f, 0.75f), Vector2.zero);
        RectTransform oR = overlay.GetComponent<RectTransform>();
        oR.anchorMin = Vector2.zero;
        oR.anchorMax = Vector2.one;
        oR.offsetMin = Vector2.zero;
        oR.offsetMax = Vector2.zero;
        overlay.GetComponent<Image>().raycastTarget = true;
        overlay.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
        overlay.transform.SetAsFirstSibling();

        // Panel background
        GameObject panelBG = MakeImage(panel.transform, "PanelBG",
            new Color(0.08f, 0.08f, 0.15f, 0.95f), Vector2.zero);
        RectTransform pbgR = panelBG.GetComponent<RectTransform>();
        pbgR.anchorMin = Vector2.zero;
        pbgR.anchorMax = Vector2.one;
        pbgR.offsetMin = Vector2.zero;
        pbgR.offsetMax = Vector2.zero;
        panelBG.transform.SetAsFirstSibling();

        // Title
        GameObject titleObj = MakeText(panel.transform, "Title", "GAME OVER", 40,
            new Color(0.95f, 0.2f, 0.2f), Vector2.zero, new Vector2(350, 60), TextAlignmentOptions.Center);
        RectTransform tR = titleObj.GetComponent<RectTransform>();
        tR.anchorMin = new Vector2(0.5f, 0.65f);
        tR.anchorMax = new Vector2(0.5f, 0.95f);
        tR.offsetMin = new Vector2(-175, 0);
        tR.offsetMax = new Vector2(175, 0);
        TextMeshProUGUI titleTMP = titleObj.GetComponent<TextMeshProUGUI>();
        titleTMP.fontStyle = FontStyles.Bold;
        titleTMP.outlineWidth = 0.3f;
        titleTMP.outlineColor = new Color(0, 0, 0, 0.9f);

        // Restart button
        GameObject restartBtn = MakeButton(panel.transform, "RestartButton", "REINICIAR",
            new Color(0.15f, 0.6f, 0.25f), 20, new Vector2(250, 55));
        RectTransform rR = restartBtn.GetComponent<RectTransform>();
        rR.anchorMin = new Vector2(0.5f, 0.35f);
        rR.anchorMax = new Vector2(0.5f, 0.35f);
        rR.offsetMin = new Vector2(-125, -27);
        rR.offsetMax = new Vector2(125, 27);

        // Menu button
        GameObject menuBtn = MakeButton(panel.transform, "MenuButton", "MENU PRINCIPAL",
            new Color(0.55f, 0.25f, 0.15f), 20, new Vector2(250, 55));
        RectTransform mR = menuBtn.GetComponent<RectTransform>();
        mR.anchorMin = new Vector2(0.5f, 0.1f);
        mR.anchorMax = new Vector2(0.5f, 0.1f);
        mR.offsetMin = new Vector2(-125, -27);
        mR.offsetMax = new Vector2(125, 27);

        // Scripts
        GameOverUI goUI = canvasObj.AddComponent<GameOverUI>();
        SetField(goUI, "panel", panel);
        SetField(goUI, "restartButton", restartBtn.GetComponent<Button>());
        SetField(goUI, "menuButton", menuBtn.GetComponent<Button>());
        SetField(goUI, "overlayImage", overlay.GetComponent<Image>());

        panel.SetActive(false);

        Debug.Log("[Setup] Game Over UI created.");
    }

    // ── Enemy Health UI (World Space) ──────────────────────────────────────

    private static void CreateEnemyHealthUI(GameObject enemy)
    {
        if (enemy.GetComponentInChildren<EnemyHealthUI>() != null)
        {
            Debug.Log("[Setup] Enemy health UI already exists.");
            return;
        }

        GameObject canvasObj = new GameObject("EnemyHealthCanvas");
        canvasObj.transform.SetParent(enemy.transform);
        canvasObj.transform.localPosition = new Vector3(0f, 2.5f, 0f);
        canvasObj.transform.localScale = Vector3.one * 0.008f;

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        CanvasScaler cs = canvasObj.AddComponent<CanvasScaler>();
        cs.dynamicPixelsPerUnit = 10;
        canvasObj.AddComponent<GraphicRaycaster>();

        // Border
        GameObject border = MakeImage(canvasObj.transform, "Border",
            new Color(0.5f, 0.15f, 0.15f, 0.9f), new Vector2(254, 26));
        RectTransform borR = border.GetComponent<RectTransform>();
        borR.anchorMin = new Vector2(0.5f, 0.5f);
        borR.anchorMax = new Vector2(0.5f, 0.5f);
        borR.pivot = new Vector2(0.5f, 0.5f);
        border.transform.SetAsFirstSibling();

        // Background
        GameObject barBG = MakeImage(canvasObj.transform, "HealthBarBG",
            new Color(0.1f, 0.1f, 0.1f, 0.95f), new Vector2(250, 22));
        RectTransform bgR = barBG.GetComponent<RectTransform>();
        bgR.anchorMin = new Vector2(0.5f, 0.5f);
        bgR.anchorMax = new Vector2(0.5f, 0.5f);
        bgR.pivot = new Vector2(0.5f, 0.5f);

        // Fill
        GameObject barFill = MakeImage(barBG.transform, "HealthBarFill",
            new Color(0.9f, 0.2f, 0.2f), Vector2.zero);
        RectTransform fillR = barFill.GetComponent<RectTransform>();
        fillR.anchorMin = Vector2.zero;
        fillR.anchorMax = Vector2.one;
        fillR.offsetMin = new Vector2(2, 2);
        fillR.offsetMax = new Vector2(-2, -2);

        Image fillImage = barFill.GetComponent<Image>();
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = 0;
        fillImage.fillAmount = 1f;

        // Text
        GameObject textObj = MakeText(barBG.transform, "HealthText", "50 / 50", 14,
            Color.white, Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);
        RectTransform tR = textObj.GetComponent<RectTransform>();
        tR.anchorMin = Vector2.zero;
        tR.anchorMax = Vector2.one;
        tR.offsetMin = Vector2.zero;
        tR.offsetMax = Vector2.zero;
        TextMeshProUGUI tmpText = textObj.GetComponent<TextMeshProUGUI>();
        tmpText.fontStyle = FontStyles.Bold;
        tmpText.outlineWidth = 0.15f;
        tmpText.outlineColor = new Color(0, 0, 0, 0.9f);

        CanvasGroup cg = canvasObj.AddComponent<CanvasGroup>();

        EnemyHealthUI healthUI = canvasObj.AddComponent<EnemyHealthUI>();
        SetField(healthUI, "healthBarFill", fillImage);
        SetField(healthUI, "canvasGroup", cg);
        SetField(healthUI, "healthText", tmpText);

        Debug.Log("[Setup] Enemy health UI created.");
    }

    // ── Enemy Prefab ────────────────────────────────────────────────────────

    private static GameObject CreateEnemyPrefab(GameObject enemy)
    {
        string prefabPath = "Assets/_Game/Prefabs/Enemy/Enemy.prefab";

        if (!AssetDatabase.IsValidFolder("Assets/_Game/Prefabs/Enemy"))
            AssetDatabase.CreateFolder("Assets/_Game/Prefabs", "Enemy");

        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (existing != null)
        {
            Debug.Log("[Setup] Enemy prefab already exists. Updating...");
            string exPath = AssetDatabase.GetAssetPath(existing);
            GameObject temp = (GameObject)PrefabUtility.LoadPrefabContents(exPath);

            CopyEnemyComponents(enemy, temp);

            PrefabUtility.SaveAsPrefabAsset(temp, exPath);
            PrefabUtility.UnloadPrefabContents(temp);
            Debug.Log("[Setup] Enemy prefab updated.");
            return existing;
        }

        GameObject prefabSource = PrefabUtility.SaveAsPrefabAsset(enemy, prefabPath);
        Debug.Log($"[Setup] Enemy prefab created at '{prefabPath}'.");
        return prefabSource;
    }

    private static void CopyEnemyComponents(GameObject src, GameObject dst)
    {
        HealthSystem srcHS = src.GetComponent<HealthSystem>();
        HealthSystem dstHS = dst.GetComponent<HealthSystem>();
        if (srcHS != null && dstHS != null)
            SetField(dstHS, "maxHealth", 50f);

        EnemyCombat srcEC = src.GetComponent<EnemyCombat>();
        EnemyCombat dstEC = dst.GetComponent<EnemyCombat>();
        if (srcEC != null && dstEC != null)
        {
            SetField(dstEC, "projectileDamage", 10f);
            SetField(dstEC, "fireRate", 1.5f);
            SetField(dstEC, "attackRange", 12f);
            SetField(dstEC, "projectileSpeed", 15f);
        }

        Transform srcFire = src.transform.Find("FirePoint");
        if (srcFire != null)
        {
            Transform dstFire = dst.transform.Find("FirePoint");
            if (dstFire != null && dstEC != null)
                SetField(dstEC, "firePoint", dstFire);
        }

        string ballPath = "Assets/_Game/Prefabs/Combat/EnergyBall.prefab";
        GameObject ballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ballPath);
        if (ballPrefab != null && dstEC != null)
            SetField(dstEC, "projectilePrefab", ballPrefab);
    }

    // ── Enemy Spawner ───────────────────────────────────────────────────────

    private static void SetupSpawner(GameObject enemyPrefab)
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("[Setup] Cannot setup spawner: enemy prefab is null.");
            return;
        }

        GameObject spawnerObj = GameObject.Find("EnemySpawner");

        if (spawnerObj == null)
        {
            spawnerObj = new GameObject("EnemySpawner");
            Debug.Log("[Setup] Created 'EnemySpawner' GameObject.");
        }

        EnemySpawner spawner = spawnerObj.GetComponent<EnemySpawner>();
        if (spawner == null)
            spawner = spawnerObj.AddComponent<EnemySpawner>();

        SetField(spawner, "enemyPrefab", enemyPrefab);
        SetField(spawner, "maxEnemies", 5);
        SetField(spawner, "initialCount", 3);
        SetField(spawner, "spawnInterval", 8f);
        SetField(spawner, "minSpawnDistance", 10f);
        SetField(spawner, "maxSpawnDistance", 25f);
        SetField(spawner, "navMeshSampleRadius", 15f);

        Debug.Log("[Setup] EnemySpawner configured: max=5, initial=3, interval=8s, range=10-25m.");
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static T AddIfMissing<T>(GameObject go) where T : Component
    {
        T comp = go.GetComponent<T>();
        if (comp == null)
            comp = go.AddComponent<T>();
        return comp;
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }

    private static GameObject MakePanel(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 pivot)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = sizeDelta;
        rect.pivot = pivot;
        return obj;
    }

    private static GameObject MakeImage(Transform parent, string name, Color color, Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = sizeDelta;
        Image img = obj.AddComponent<Image>();
        img.color = color;
        return obj;
    }

    private static GameObject MakeText(Transform parent, string name, string text,
        int fontSize, Color color, Vector2 anchor, Vector2 sizeDelta, TextAlignmentOptions align)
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
        tmp.alignment = align;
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

    private static RuntimeAnimatorController CreateEnemyAnimatorController()
    {
        string controllerPath = "Assets/_Game/Animations/EnemyAnimator.controller";
        RuntimeAnimatorController existing = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath);
        if (existing != null)
            return existing;

        if (!AssetDatabase.IsValidFolder("Assets/_Game/Animations"))
            AssetDatabase.CreateFolder("Assets/_Game", "Animations");

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("TakeDamage", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        AnimatorControllerLayer layer = controller.layers[0];
        layer.name = "Base Layer";
        layer.defaultWeight = 1f;
        AnimatorStateMachine sm = layer.stateMachine;

        sm.AddState("Idle", new Vector3(0, 0, 0));
        sm.AddState("Walk", new Vector3(300, -100, 0));
        sm.AddState("Run", new Vector3(300, 100, 0));
        sm.AddState("Attack", new Vector3(600, -100, 0));
        sm.AddState("TakeDamage", new Vector3(600, 100, 0));
        sm.AddState("Death", new Vector3(900, 0, 0));

        sm.defaultState = sm.states[0].state;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("[Setup] Basic EnemyAnimatorController created (no clips). Run 'Setup Character Model' for full animations.");
        return controller;
    }

    private static void SetField(object target, string fieldName, object value)
    {
        if (target is UnityEngine.Object unityObj)
        {
            SerializedObject so = new SerializedObject(unityObj);
            SerializedProperty prop = so.FindProperty(fieldName);

            if (prop == null)
            {
                Debug.LogWarning($"[Setup] Property '{fieldName}' not found on {unityObj.GetType().Name} ({unityObj.name}).");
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
                default:
                    var field = target.GetType().GetField(fieldName,
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Public);
                    if (field != null)
                        field.SetValue(target, value);
                    break;
            }

            so.ApplyModifiedProperties();
        }
        else
        {
            var field = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Public);
            if (field != null)
                field.SetValue(target, value);
        }
    }
}
