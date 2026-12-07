using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Editor Builder สำหรับสร้าง Dungeon Survivor (Unity 6 URP) แบบอัตโนมัติผ่าน CLI หรือ Menu
/// รองรับทั้ง Snapshot: w1-dirty และ w2-start
/// </summary>
public static class DungeonSurvivorBuilder
{
    private const string ScenePath = "Assets/Scenes/ArenaScene.unity";
    private const string MatDir = "Assets/Materials";
    private const string PrefabDir = "Assets/Prefabs";
    private const string AnimDir = "Assets/Animations";

    [MenuItem("GI245/Build W2-Start Scene")]
    public static void BuildW2Start()
    {
        ConfigureProjectSettings();
        EnsureTmpResources();
        EnsureDirectories();

        var mats = CreateMaterials();
        var animCtrl = BuildPlayerAnimatorController();

        var boltPrefab = CreateArcaneBoltPrefab(mats.arcaneBolt, mats.vfxSpark);
        var aoeRingPrefab = CreateAoeRingPrefab(mats.aoeRing);
        var deathVfxPrefab = CreateDeathVfxPrefab(mats.vfxSpark);

        var normalEnemyPrefab = CreateEnemyPrefab(
            "NormalEnemy",
            "Assets/Art/KayKit/Characters/Skeleton_Minion.fbx",
            "Assets/Art/KayKit/Weapons/Skeleton_Blade.fbx",
            mats.skeleton,
            1.0f,
            3.2f, 30, 10, 10,
            deathVfxPrefab);

        var fastEnemyPrefab = CreateEnemyPrefab(
            "FastEnemy",
            "Assets/Art/KayKit/Characters/Skeleton_Rogue.fbx",
            "Assets/Art/KayKit/Weapons/Skeleton_Axe.fbx",
            mats.skeleton,
            0.92f,
            5.6f, 15, 5, 15,
            deathVfxPrefab);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildLightingAndEnvironment(mats.dungeon);
        Transform[] spawnPoints = CreateSpawnPoints();

        GameObject player = CreatePlayerRoot(mats.mage, mats.dungeon, animCtrl, out GameObject visualPivot, out Transform firePoint, out Animator animator);
        AudioSource playerAudio = player.GetComponent<AudioSource>();

        GameObject hudGo = CreateHudCanvasAndReturnRoot();
        TMP_Text hpText = hudGo.transform.Find("HPText").GetComponent<TMP_Text>();
        TMP_Text scoreText = hudGo.transform.Find("ScoreText").GetComponent<TMP_Text>();
        TMP_Text waveText = hudGo.transform.Find("WaveText").GetComponent<TMP_Text>();
        Slider hpBar = hudGo.transform.Find("HPBar").GetComponent<Slider>();
        GameObject gameOverPanel = hudGo.transform.Find("GameOverPanel").gameObject;

        GameObject managersObj = new GameObject("Managers");
        AudioSource gmAudio = managersObj.AddComponent<AudioSource>();
        gmAudio.playOnAwake = false;

        // Player components (Part A + B SRP split)
        PlayerHealth playerHealth = player.AddComponent<PlayerHealth>();
        SerializedObject phSo = new SerializedObject(playerHealth);
        phSo.FindProperty("maxHp").intValue = 100;
        phSo.FindProperty("hpText").objectReferenceValue = hpText;
        phSo.FindProperty("hpBar").objectReferenceValue = hpBar;
        phSo.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
        phSo.FindProperty("sfxSource").objectReferenceValue = gmAudio;
        phSo.FindProperty("hitClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_hit.wav");
        phSo.ApplyModifiedPropertiesWithoutUndo();

        PlayerInputReader inputReader = player.AddComponent<PlayerInputReader>();

        PlayerMovement movement = player.AddComponent<PlayerMovement>();
        SerializedObject pmSo = new SerializedObject(movement);
        pmSo.FindProperty("moveSpeed").floatValue = 6.5f;
        pmSo.FindProperty("input").objectReferenceValue = inputReader;
        pmSo.FindProperty("health").objectReferenceValue = playerHealth;
        pmSo.ApplyModifiedPropertiesWithoutUndo();

        PlayerShooter shooter = player.AddComponent<PlayerShooter>();
        SerializedObject psSo = new SerializedObject(shooter);
        psSo.FindProperty("bulletPrefab").objectReferenceValue = boltPrefab;
        psSo.FindProperty("firePoint").objectReferenceValue = firePoint;
        psSo.FindProperty("fireCooldown").floatValue = 0.22f;
        psSo.FindProperty("aoeRadius").floatValue = 5f;
        psSo.FindProperty("aoeDamage").intValue = 20;
        psSo.FindProperty("aoeCooldown").floatValue = 3f;
        psSo.FindProperty("aoeRingPrefab").objectReferenceValue = aoeRingPrefab;
        psSo.FindProperty("playerSfx").objectReferenceValue = playerAudio;
        psSo.FindProperty("castClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_cast.wav");
        psSo.FindProperty("aoeClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_aoe.wav");
        psSo.FindProperty("input").objectReferenceValue = inputReader;
        psSo.FindProperty("health").objectReferenceValue = playerHealth;
        psSo.ApplyModifiedPropertiesWithoutUndo();

        PlayerAnimator playerAnimator = player.AddComponent<PlayerAnimator>();
        SerializedObject paSo = new SerializedObject(playerAnimator);
        paSo.FindProperty("animator").objectReferenceValue = animator;
        paSo.FindProperty("input").objectReferenceValue = inputReader;
        paSo.FindProperty("health").objectReferenceValue = playerHealth;
        paSo.ApplyModifiedPropertiesWithoutUndo();

        // Managers components (Part A + B SRP split)
        ScoreTracker scoreTracker = managersObj.AddComponent<ScoreTracker>();
        SerializedObject stSo = new SerializedObject(scoreTracker);
        stSo.FindProperty("scoreText").objectReferenceValue = scoreText;
        stSo.FindProperty("sfxSource").objectReferenceValue = gmAudio;
        stSo.FindProperty("scoreClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_score.wav");
        stSo.ApplyModifiedPropertiesWithoutUndo();

        WaveSpawner waveSpawner = managersObj.AddComponent<WaveSpawner>();
        SerializedObject wsSo = new SerializedObject(waveSpawner);
        wsSo.FindProperty("normalEnemyPrefab").objectReferenceValue = normalEnemyPrefab;
        wsSo.FindProperty("fastEnemyPrefab").objectReferenceValue = fastEnemyPrefab;
        SerializedProperty spProp = wsSo.FindProperty("spawnPoints");
        spProp.arraySize = spawnPoints.Length;
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            spProp.GetArrayElementAtIndex(i).objectReferenceValue = spawnPoints[i];
        }
        wsSo.FindProperty("waveText").objectReferenceValue = waveText;
        wsSo.FindProperty("playerHealth").objectReferenceValue = playerHealth;
        wsSo.ApplyModifiedPropertiesWithoutUndo();

        GameReloader reloader = managersObj.AddComponent<GameReloader>();
        SerializedObject grSo = new SerializedObject(reloader);
        grSo.FindProperty("playerHealth").objectReferenceValue = playerHealth;
        grSo.ApplyModifiedPropertiesWithoutUndo();

        SetupCamera(player.transform);

        SaveSceneAndBuildSettings(scene);
        Debug.Log("[GI245] BuildW2Start completed successfully.");
    }

    private static void ConfigureProjectSettings()
    {
        PlayerSettings.productName = "Dungeon Survivor (GI245)";
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (assets != null && assets.Length > 0)
        {
            SerializedObject so = new SerializedObject(assets[0]);
            SerializedProperty inputProp = so.FindProperty("activeInputHandler");
            if (inputProp != null)
            {
                inputProp.intValue = 2; // Both (Old Input Manager + New Input System)
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }

    private static void EnsureTmpResources()
    {
        if (AssetDatabase.IsValidFolder("Assets/TextMesh Pro")) return;

        string[] searchRoots = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), "Library", "PackageCache"),
            Path.Combine(Directory.GetCurrentDirectory(), "Packages")
        };

        foreach (string root in searchRoots)
        {
            if (!Directory.Exists(root)) continue;
            string[] matches = Directory.GetFiles(root, "TMP Essential Resources.unitypackage", SearchOption.AllDirectories);
            if (matches.Length > 0)
            {
                Debug.Log("[GI245] Importing TMP Essential Resources from: " + matches[0]);
                AssetDatabase.ImportPackage(matches[0], false);
                AssetDatabase.Refresh();
                return;
            }
        }

        Debug.LogWarning("[GI245] TMP Essential Resources package not found automatically; using fallback font search.");
    }

    private static void EnsureDirectories()
    {
        foreach (string dir in new[] { "Assets/Scenes", MatDir, PrefabDir, AnimDir })
        {
            if (!AssetDatabase.IsValidFolder(dir))
            {
                string parent = Path.GetDirectoryName(dir).Replace("\\", "/");
                string name = Path.GetFileName(dir);
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }

    private struct MaterialSet
    {
        public Material dungeon;
        public Material mage;
        public Material skeleton;
        public Material arcaneBolt;
        public Material aoeRing;
        public Material vfxSpark;
    }

    private static MaterialSet CreateMaterials()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        Shader particle = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? unlit;

        var set = new MaterialSet
        {
            dungeon = CreateTexturedLitMat($"{MatDir}/Mat_Dungeon.mat", lit, "Assets/Art/KayKit/Dungeon/dungeon_texture.png", 0.15f),
            mage = CreateTexturedLitMat($"{MatDir}/Mat_Mage.mat", lit, "Assets/Art/KayKit/Characters/mage_texture.png", 0.2f),
            skeleton = CreateTexturedLitMat($"{MatDir}/Mat_Skeleton.mat", lit, "Assets/Art/KayKit/Characters/skeleton_texture.png", 0.15f),
            arcaneBolt = CreateGlowMat($"{MatDir}/Mat_ArcaneBolt.mat", lit, new Color(0.2f, 0.9f, 1f, 1f), new Color(0.35f, 1.8f, 2.4f, 1f)),
            aoeRing = CreateTransparentGlowMat($"{MatDir}/Mat_AoeRing.mat", unlit, new Color(0.25f, 0.85f, 1f, 0.42f)),
            vfxSpark = CreateParticleMat($"{MatDir}/Mat_VfxSpark.mat", particle, new Color(0.35f, 0.92f, 1f, 1f))
        };

        AssetDatabase.SaveAssets();
        return set;
    }

    private static Material CreateTexturedLitMat(string path, Shader shader, string texPath, float smoothness)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }

        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (tex != null)
        {
            mat.SetTexture("_BaseMap", tex);
            mat.mainTexture = tex;
        }
        mat.SetColor("_BaseColor", Color.white);
        mat.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Material CreateGlowMat(string path, Shader shader, Color baseColor, Color emission)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", baseColor);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", emission);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Material CreateTransparentGlowMat(string path, Shader shader, Color color)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.renderQueue = 3000;
        mat.SetColor("_BaseColor", color);
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Material CreateParticleMat(string path, Shader shader, Color color)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", color);
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static AnimatorController BuildPlayerAnimatorController()
    {
        string ctrlPath = $"{AnimDir}/PlayerAnimatorController.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath) != null)
        {
            AssetDatabase.DeleteAsset(ctrlPath);
        }

        AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("IsDead", AnimatorControllerParameterType.Bool);

        AnimationClip idleClip = CreateProceduralClip($"{AnimDir}/Player_Idle.anim", true,
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.6f, 0.04f), new Keyframe(1.2f, 0f)),
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1.2f, 0f)));

        AnimationClip runClip = CreateProceduralClip($"{AnimDir}/Player_Run.anim", true,
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.15f, 0.14f), new Keyframe(0.3f, 0f), new Keyframe(0.45f, 0.14f), new Keyframe(0.6f, 0f)),
            new AnimationCurve(new Keyframe(0f, 5f), new Keyframe(0.3f, 8f), new Keyframe(0.6f, 5f)));

        AnimationClip deathClip = CreateProceduralClip($"{AnimDir}/Player_Death.anim", false,
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.4f, 0.15f)),
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.4f, -85f)));

        AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
        AnimatorState idleState = sm.AddState("Idle");
        idleState.motion = idleClip;
        AnimatorState runState = sm.AddState("Run");
        runState.motion = runClip;
        AnimatorState deathState = sm.AddState("Death");
        deathState.motion = deathClip;
        sm.defaultState = idleState;

        var toRun = idleState.AddTransition(runState);
        toRun.hasExitTime = false;
        toRun.duration = 0.08f;
        toRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");

        var toIdle = runState.AddTransition(idleState);
        toIdle.hasExitTime = false;
        toIdle.duration = 0.08f;
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");

        var toDeath = sm.AddAnyStateTransition(deathState);
        toDeath.hasExitTime = false;
        toDeath.canTransitionToSelf = false;
        toDeath.duration = 0.1f;
        toDeath.AddCondition(AnimatorConditionMode.If, 0f, "IsDead");

        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
        return ctrl;
    }

    private static AnimationClip CreateProceduralClip(string path, bool loop, AnimationCurve posYCurve, AnimationCurve rotXCurve)
    {
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(path) != null)
        {
            AssetDatabase.DeleteAsset(path);
        }

        AnimationClip clip = new AnimationClip();
        clip.SetCurve("Visual", typeof(Transform), "localPosition.y", posYCurve);
        clip.SetCurve("Visual", typeof(Transform), "localEulerAngles.x", rotXCurve);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    private static GameObject CreateArcaneBoltPrefab(Material boltMat, Material trailMat)
    {
        string path = $"{PrefabDir}/ArcaneBolt.prefab";
        GameObject root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        root.name = "ArcaneBolt";
        root.transform.localScale = Vector3.one * 0.36f;
        root.GetComponent<MeshRenderer>().sharedMaterial = boltMat;
        root.GetComponent<SphereCollider>().isTrigger = true;
        root.GetComponent<SphereCollider>().radius = 0.7f;

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        TrailRenderer trail = root.AddComponent<TrailRenderer>();
        trail.time = 0.18f;
        trail.startWidth = 0.24f;
        trail.endWidth = 0.02f;
        trail.sharedMaterial = trailMat;
        trail.startColor = new Color(0.3f, 0.95f, 1f, 0.9f);
        trail.endColor = new Color(0.2f, 0.4f, 1f, 0f);

        Bullet b = root.AddComponent<Bullet>();
        b.speed = 18f;
        b.damage = 15;
        b.lifeTime = 2f;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static GameObject CreateAoeRingPrefab(Material ringMat)
    {
        string path = $"{PrefabDir}/AoeNovaRing.prefab";
        GameObject root = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        root.name = "AoeNovaRing";
        Object.DestroyImmediate(root.GetComponent<Collider>());
        root.transform.localScale = new Vector3(1f, 0.06f, 1f);
        root.GetComponent<MeshRenderer>().sharedMaterial = ringMat;
        root.AddComponent<AoeRingVisual>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static GameObject CreateDeathVfxPrefab(Material sparkMat)
    {
        string path = $"{PrefabDir}/DeathBurstVfx.prefab";
        GameObject root = new GameObject("DeathBurstVfx");
        ParticleSystem ps = root.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 0.6f;
        main.loop = false;
        main.startLifetime = 0.45f;
        main.startSpeed = 4.5f;
        main.startSize = 0.22f;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.4f, 0.95f, 1f), new Color(0.95f, 0.45f, 0.2f));
        main.stopAction = ParticleSystemStopAction.None;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.3f;

        var psr = root.GetComponent<ParticleSystemRenderer>();
        psr.sharedMaterial = sparkMat;

        root.AddComponent<AutoDestroyVfx>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static GameObject CreateEnemyPrefab(
        string prefabName,
        string modelPath,
        string weaponPath,
        Material mat,
        float scale,
        float speed, int hp, int dmg, int reward,
        GameObject deathVfxPrefab)
    {
        string path = $"{PrefabDir}/{prefabName}.prefab";
        GameObject root = new GameObject(prefabName);

        CapsuleCollider col = root.AddComponent<CapsuleCollider>();
        col.isTrigger = true;
        col.center = new Vector3(0f, 1f, 0f);
        col.height = 2f;
        col.radius = 0.45f;

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        root.AddComponent<HitFlash>();
        DirtyEnemy enemy = root.AddComponent<DirtyEnemy>();
        enemy.moveSpeed = speed;
        enemy.maxHp = hp;
        enemy.damage = dmg;
        enemy.scoreReward = reward;
        enemy.attackRange = 1.6f;
        enemy.attackWindup = 0.4f;
        enemy.deathVfxPrefab = deathVfxPrefab;

        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (modelAsset != null)
        {
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            visual.name = "Visual";
            visual.transform.SetParent(root.transform, false);
            visual.transform.localScale = Vector3.one * scale;
            ApplyMaterialRecursive(visual, mat);
        }

        GameObject weaponAsset = AssetDatabase.LoadAssetAtPath<GameObject>(weaponPath);
        if (weaponAsset != null)
        {
            GameObject weapon = (GameObject)PrefabUtility.InstantiatePrefab(weaponAsset);
            weapon.name = "Weapon";
            weapon.transform.SetParent(root.transform, false);
            weapon.transform.localPosition = new Vector3(0.48f * scale, 0.9f * scale, 0.35f * scale);
            weapon.transform.localEulerAngles = new Vector3(70f, 0f, 0f);
            weapon.transform.localScale = Vector3.one * (0.9f * scale);
            ApplyMaterialRecursive(weapon, mat);
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static void BuildLightingAndEnvironment(Material dungeonMat)
    {
        // Directional Light
        GameObject lightGo = new GameObject("Directional Light");
        Light dirLight = lightGo.AddComponent<Light>();
        dirLight.type = LightType.Directional;
        dirLight.color = new Color(1f, 0.92f, 0.82f);
        dirLight.intensity = 1.15f;
        dirLight.shadows = LightShadows.Soft;
        lightGo.transform.rotation = Quaternion.Euler(52f, -32f, 0f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.18f, 0.20f, 0.28f);

        GameObject envRoot = new GameObject("DungeonArena");

        GameObject floorTile = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/floor_tile_large.fbx");
        GameObject grateTile = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/floor_tile_big_grate.fbx");
        GameObject wallFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/wall.fbx");
        GameObject wallArchedFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/wall_arched.fbx");
        GameObject wallGatedFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/wall_gated.fbx");
        GameObject wallCornerFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/wall_corner.fbx");
        GameObject pillarFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/pillar_decorated.fbx");
        GameObject torchFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/torch_lit.fbx");
        GameObject barrelFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/barrel_large_decorated.fbx");
        GameObject cratesFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/crates_stacked.fbx");
        GameObject chestFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/chest_gold.fbx");
        GameObject bannerFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Dungeon/banner_red.fbx");

        // Fallback ground collider so rays and physics always stay solid
        GameObject floorCol = new GameObject("FloorCollider");
        floorCol.transform.SetParent(envRoot.transform, false);
        BoxCollider fc = floorCol.AddComponent<BoxCollider>();
        fc.center = new Vector3(0f, -0.25f, 0f);
        fc.size = new Vector3(26f, 0.5f, 26f);

        // 6x6 Grid of 4m floor tiles (-10, -6, -2, 2, 6, 10)
        float[] coords = { -10f, -6f, -2f, 2f, 6f, 10f };
        for (int ix = 0; ix < coords.Length; ix++)
        {
            for (int iz = 0; iz < coords.Length; iz++)
            {
                bool isCenter = (ix == 2 || ix == 3) && (iz == 2 || iz == 3);
                GameObject tileAsset = (isCenter && grateTile != null) ? grateTile : floorTile;
                SpawnProp(tileAsset, envRoot.transform, $"Floor_{ix}_{iz}", new Vector3(coords[ix], 0f, coords[iz]), Quaternion.identity, dungeonMat);
            }
        }

        // Perimeter walls along +-12
        for (int i = 0; i < coords.Length; i++)
        {
            float c = coords[i];
            GameObject northWall = (i == 2 || i == 3) ? wallGatedFbx : ((i == 1 || i == 4) ? wallArchedFbx : wallFbx);
            SpawnProp(northWall, envRoot.transform, $"Wall_N_{i}", new Vector3(c, 0f, 12f), Quaternion.Euler(0f, 180f, 0f), dungeonMat);
            SpawnProp(wallFbx, envRoot.transform, $"Wall_S_{i}", new Vector3(c, 0f, -12f), Quaternion.identity, dungeonMat);
            SpawnProp(wallArchedFbx ?? wallFbx, envRoot.transform, $"Wall_E_{i}", new Vector3(12f, 0f, c), Quaternion.Euler(0f, -90f, 0f), dungeonMat);
            SpawnProp(wallArchedFbx ?? wallFbx, envRoot.transform, $"Wall_W_{i}", new Vector3(-12f, 0f, c), Quaternion.Euler(0f, 90f, 0f), dungeonMat);
        }

        // 4 Corners
        SpawnProp(wallCornerFbx, envRoot.transform, "Corner_NE", new Vector3(12f, 0f, 12f), Quaternion.Euler(0f, 180f, 0f), dungeonMat);
        SpawnProp(wallCornerFbx, envRoot.transform, "Corner_NW", new Vector3(-12f, 0f, 12f), Quaternion.Euler(0f, 90f, 0f), dungeonMat);
        SpawnProp(wallCornerFbx, envRoot.transform, "Corner_SE", new Vector3(12f, 0f, -12f), Quaternion.Euler(0f, -90f, 0f), dungeonMat);
        SpawnProp(wallCornerFbx, envRoot.transform, "Corner_SW", new Vector3(-12f, 0f, -12f), Quaternion.identity, dungeonMat);

        // Invisible arena bounds colliders
        CreateWallCollider(envRoot.transform, "Bound_N", new Vector3(0f, 1.5f, 12.2f), new Vector3(25f, 3f, 0.8f));
        CreateWallCollider(envRoot.transform, "Bound_S", new Vector3(0f, 1.5f, -12.2f), new Vector3(25f, 3f, 0.8f));
        CreateWallCollider(envRoot.transform, "Bound_E", new Vector3(12.2f, 1.5f, 0f), new Vector3(0.8f, 3f, 25f));
        CreateWallCollider(envRoot.transform, "Bound_W", new Vector3(-12.2f, 1.5f, 0f), new Vector3(0.8f, 3f, 25f));

        // 4 Decorated Pillars + flickering Torches
        Vector3[] pillarPositions =
        {
            new Vector3(-6f, 0f, 6f),
            new Vector3(6f, 0f, 6f),
            new Vector3(-6f, 0f, -6f),
            new Vector3(6f, 0f, -6f)
        };
        for (int i = 0; i < pillarPositions.Length; i++)
        {
            Vector3 p = pillarPositions[i];
            GameObject pillar = SpawnProp(pillarFbx, envRoot.transform, $"Pillar_{i + 1}", p, Quaternion.identity, dungeonMat);
            if (pillar != null)
            {
                CapsuleCollider pc = pillar.AddComponent<CapsuleCollider>();
                pc.center = new Vector3(0f, 1.5f, 0f);
                pc.radius = 0.65f;
                pc.height = 3f;
            }

            Vector3 torchPos = p + new Vector3(0f, 2.2f, -0.7f);
            SpawnProp(torchFbx, envRoot.transform, $"Torch_{i + 1}", torchPos, Quaternion.identity, dungeonMat);

            GameObject tl = new GameObject($"TorchLight_{i + 1}");
            tl.transform.SetParent(envRoot.transform, false);
            tl.transform.position = torchPos + Vector3.up * 0.4f;
            Light pl = tl.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = new Color(1f, 0.58f, 0.18f);
            pl.range = 10f;
            pl.intensity = 9f;
            tl.AddComponent<TorchFlicker>();
        }

        // Edge props for dungeon atmosphere
        SpawnProp(barrelFbx, envRoot.transform, "Barrel_NW", new Vector3(-10.5f, 0f, 8f), Quaternion.identity, dungeonMat);
        SpawnProp(cratesFbx, envRoot.transform, "Crates_NE", new Vector3(10.5f, 0f, 8f), Quaternion.Euler(0f, -35f, 0f), dungeonMat);
        SpawnProp(chestFbx, envRoot.transform, "Chest_N", new Vector3(0f, 0f, 10.6f), Quaternion.identity, dungeonMat);
        SpawnProp(bannerFbx, envRoot.transform, "Banner_N1", new Vector3(-4f, 0.2f, 11.4f), Quaternion.Euler(0f, 180f, 0f), dungeonMat);
        SpawnProp(bannerFbx, envRoot.transform, "Banner_N2", new Vector3(4f, 0.2f, 11.4f), Quaternion.Euler(0f, 180f, 0f), dungeonMat);
    }

    private static GameObject SpawnProp(GameObject asset, Transform parent, string name, Vector3 pos, Quaternion rot, Material mat)
    {
        if (asset == null) return null;
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = rot;
        ApplyMaterialRecursive(go, mat);
        return go;
    }

    private static void CreateWallCollider(Transform parent, string name, Vector3 center, Vector3 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = center;
        BoxCollider bc = go.AddComponent<BoxCollider>();
        bc.size = size;
    }

    private static Transform[] CreateSpawnPoints()
    {
        GameObject root = new GameObject("SpawnPoints");
        Vector3[] positions =
        {
            new Vector3(-9.5f, 0f, 9.5f),
            new Vector3(9.5f, 0f, 9.5f),
            new Vector3(-9.5f, 0f, -9.5f),
            new Vector3(9.5f, 0f, -9.5f)
        };

        Transform[] pts = new Transform[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject sp = new GameObject($"SpawnPoint_0{i + 1}");
            sp.transform.SetParent(root.transform, false);
            sp.transform.position = positions[i];
            pts[i] = sp.transform;
        }
        return pts;
    }

    private static GameObject CreatePlayerRoot(
        Material mageMat,
        Material propMat,
        AnimatorController animCtrl,
        out GameObject visualPivot,
        out Transform firePoint,
        out Animator animator)
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";

        CapsuleCollider col = player.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0f, 1f, 0f);
        col.height = 2f;
        col.radius = 0.45f;

        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;

        AudioSource audio = player.AddComponent<AudioSource>();
        audio.playOnAwake = false;

        animator = player.AddComponent<Animator>();
        animator.runtimeAnimatorController = animCtrl;

        GameObject mageAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Characters/Mage.fbx");
        if (mageAsset != null)
        {
            visualPivot = (GameObject)PrefabUtility.InstantiatePrefab(mageAsset);
            visualPivot.name = "Visual";
            visualPivot.transform.SetParent(player.transform, false);
            ApplyMaterialRecursive(visualPivot, mageMat);
        }
        else
        {
            visualPivot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visualPivot.name = "Visual";
            visualPivot.transform.SetParent(player.transform, false);
            visualPivot.transform.localPosition = new Vector3(0f, 1f, 0f);
        }

        GameObject staffAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/KayKit/Weapons/staff.fbx");
        if (staffAsset != null)
        {
            GameObject staff = (GameObject)PrefabUtility.InstantiatePrefab(staffAsset);
            staff.name = "ArcaneStaff";
            staff.transform.SetParent(visualPivot.transform, false);
            staff.transform.localPosition = new Vector3(0.55f, 0.95f, 0.35f);
            staff.transform.localEulerAngles = new Vector3(15f, 0f, -10f);
            ApplyMaterialRecursive(staff, mageMat);
        }

        GameObject fpObj = new GameObject("FirePoint");
        fpObj.transform.SetParent(player.transform, false);
        fpObj.transform.localPosition = new Vector3(0f, 1.15f, 0.95f);
        firePoint = fpObj.transform;

        return player;
    }

    private static void SetupCamera(Transform playerTarget)
    {
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.07f, 0.08f, 0.12f);
        cam.fieldOfView = 50f;
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 14f, -10f);
        camGo.transform.LookAt(Vector3.up * 0.8f);

        CameraFollow follow = camGo.AddComponent<CameraFollow>();
        SerializedObject so = new SerializedObject(follow);
        so.FindProperty("target").objectReferenceValue = playerTarget;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject CreateHudCanvasAndReturnRoot()
    {
        GameObject canvasGo = new GameObject("HUDCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGo.AddComponent<GraphicRaycaster>();

        // Decorative Top Bar (does not alter direct child paths of HPText/ScoreText/WaveText/HPBar/GameOverPanel)
        GameObject topBg = CreateUiPanel(canvasGo.transform, "TopBarBg", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(0f, 96f), new Color(0.05f, 0.06f, 0.1f, 0.72f));

        // HP Bar Slider (Direct child of HUDCanvas for DirtyGameManager)
        CreateHpSlider(canvasGo.transform, "HPBar");

        // Direct TMP children matching DirtyGameManager.Start()
        CreateTmpText(canvasGo.transform, "HPText", "HP: 100/100", 26, TextAlignmentOptions.Left,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -18f), new Vector2(320f, 40f), Color.white);

        CreateTmpText(canvasGo.transform, "ScoreText", "Score: 0", 30, TextAlignmentOptions.Center,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(360f, 48f), new Color(1f, 0.86f, 0.38f));

        CreateTmpText(canvasGo.transform, "WaveText", "Wave: 1", 30, TextAlignmentOptions.Right,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -24f), new Vector2(320f, 48f), new Color(0.58f, 0.92f, 1f));

        CreateTmpText(canvasGo.transform, "ControlsHint", "[WASD] Move   |   [Left Mouse] Cast Bolt   |   [Q] Arcane Nova", 22, TextAlignmentOptions.Left,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(32f, 24f), new Vector2(900f, 36f), new Color(0.85f, 0.88f, 0.94f, 0.85f));

        // GameOverPanel (Direct child of HUDCanvas)
        GameObject gameOver = CreateUiPanel(canvasGo.transform, "GameOverPanel", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.05f, 0.02f, 0.04f, 0.78f));
        CreateTmpText(gameOver.transform, "GameOverTitle", "YOU DIED IN THE DUNGEON", 64, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(1000f, 90f), new Color(1f, 0.35f, 0.35f));
        CreateTmpText(gameOver.transform, "RetryPrompt", "Press [R] to Retry", 34, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -35f), new Vector2(600f, 54f), Color.white);
        gameOver.SetActive(false);
        return canvasGo;
    }

    private static GameObject CreateUiPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;
        Image img = go.AddComponent<Image>();
        img.color = color;
        return go;
    }

    private static void CreateHpSlider(Transform parent, string name)
    {
        GameObject sliderGo = new GameObject(name);
        sliderGo.transform.SetParent(parent, false);
        RectTransform rt = sliderGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(36f, -58f);
        rt.sizeDelta = new Vector2(320f, 22f);

        Slider slider = sliderGo.AddComponent<Slider>();
        slider.interactable = false;
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.value = 100f;

        GameObject bg = CreateUiPanel(sliderGo.transform, "Background", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.18f, 0.18f, 0.22f, 0.95f));
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform faRt = fillArea.AddComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero;
        faRt.anchorMax = Vector2.one;
        faRt.offsetMin = new Vector2(3f, 3f);
        faRt.offsetMax = new Vector2(-3f, -3f);

        GameObject fill = CreateUiPanel(fillArea.transform, "Fill", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.86f, 0.22f, 0.24f, 1f));
        slider.fillRect = fill.GetComponent<RectTransform>();
    }

    private static TMP_Text CreateTmpText(Transform parent, string name, string text, float fontSize, TextAlignmentOptions align,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = align;
        tmp.color = color;

        string[] fontGuids = AssetDatabase.FindAssets("t:TMP_FontAsset");
        if (fontGuids != null && fontGuids.Length > 0)
        {
            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(fontGuids[0]));
            if (fontAsset != null) tmp.font = fontAsset;
        }
        return tmp;
    }

    private static void ApplyMaterialRecursive(GameObject root, Material mat)
    {
        if (root == null || mat == null) return;
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            int count = Mathf.Max(1, r.sharedMaterials.Length);
            Material[] mats = new Material[count];
            for (int i = 0; i < count; i++) mats[i] = mat;
            r.sharedMaterials = mats;
        }
    }

    private static void SaveSceneAndBuildSettings(Scene scene)
    {
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
