using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CombatTestSceneBuilder
{
    private const string MenuPath = "Tools/Rogue Sword/Build Playable Scene Flow";
    private const string TitleScenePath = "Assets/Scenes/Title.unity";
    private const string GameScenePath = "Assets/Scenes/Game.unity";
    private const string GameOverScenePath = "Assets/Scenes/GameOver.unity";
    private const string EnemyPrefabPath = "Assets/Prefabs/Test/Enemy_CombatTest.prefab";
    private const string AugmentFolder = "Assets/ScriptableObjects/Augments/Test";
    private const string GeneratedSpritePath = "Assets/Generated/CombatTest/CombatTestSquare.png";
    private const string PlayerSpritePath = "Assets/Art/Characters/Player/Player_EasternSwordswoman.png";
    private const string PlayerAttackSheetPath = "Assets/Art/Characters/Player/Player_EasternSwordswoman_AttackSheet.png";
    private const string WarriorIdleClipPath = "Assets/Warrior free set/Aniamtion/Idle.anim";
    private const string WarriorControllerPath = "Assets/Warrior free set/Aniamtion/Warrior.controller";
    private const string ForestAssetRoot = "Assets/Tiny Platformer - Forest Asset Pack";
    private const string ForestTilesetPath = ForestAssetRoot + "/Tileset(16x16)/Tileset.png";
    private const string ForestBackgroundLayer1Path = ForestAssetRoot + "/Background/Layer_01.png";
    private const string ForestBackgroundLayer2Path = ForestAssetRoot + "/Background/Layer_02.png";
    private const string ForestBackgroundLayer3Path = ForestAssetRoot + "/Background/Layer_03.png";
    private const string ForestEnemyRoot = ForestAssetRoot + "/Sprites/Enemies/Enemy_01";
    private const string ForestEnemyIdlePath = ForestEnemyRoot + "/idle.png";
    private const string ForestEnemyWalkPath = ForestEnemyRoot + "/walk.png";
    private const string ForestEnemyHitPath = ForestEnemyRoot + "/hit.png";
    private const string ForestEnemyDeathPath = ForestEnemyRoot + "/death.png";

    [MenuItem(MenuPath)]
    public static void BuildPlayableSceneFlow()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
        {
            EditorUtility.DisplayDialog(
                "Builder Unavailable",
                "Exit Play Mode and wait for script compilation before building the scene flow.",
                "OK");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        bool flowAlreadyExists =
            AssetDatabase.LoadAssetAtPath<SceneAsset>(TitleScenePath) != null ||
            AssetDatabase.LoadAssetAtPath<SceneAsset>(GameScenePath) != null ||
            AssetDatabase.LoadAssetAtPath<SceneAsset>(GameOverScenePath) != null;

        if (flowAlreadyExists &&
            !EditorUtility.DisplayDialog(
                "Rebuild Playable Scene Flow",
                "One or more generated scenes already exist. Rebuild Title, Game, and GameOver?",
                "Rebuild",
                "Cancel"))
        {
            return;
        }

        EnsureAssetFolder("Assets/Scenes");
        EnsureAssetFolder("Assets/Prefabs/Test");
        EnsureAssetFolder(AugmentFolder);
        EnsureAssetFolder("Assets/Generated/CombatTest");

        int playerLayer = EnsureLayer("CombatPlayer", 8);
        int enemyLayer = EnsureLayer("CombatEnemy", 9);
        int groundLayer = EnsureLayer("Ground", 10);
        Sprite squareSprite = GetOrCreateSquareSprite();
        RuntimeAnimatorController playerAnimatorController =
            AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(WarriorControllerPath);
        Sprite playerSprite = GetWarriorIdleSprite() ?? GetOrConfigurePlayerSprite();
        Texture2D playerAttackSheet = playerAnimatorController == null
            ? GetOrConfigurePlayerAttackSheet()
            : null;
        Sprite forestGroundLeft = LoadSpriteSubAsset(ForestTilesetPath, "Tileset_0");
        Sprite forestGroundMiddle = LoadSpriteSubAsset(ForestTilesetPath, "Tileset_1");
        Sprite forestGroundRight = LoadSpriteSubAsset(ForestTilesetPath, "Tileset_2");
        Sprite[] enemyIdleFrames = LoadSpriteFrames(ForestEnemyIdlePath);
        Sprite[] enemyWalkFrames = LoadSpriteFrames(ForestEnemyWalkPath);
        Sprite[] enemyHitFrames = LoadSpriteFrames(ForestEnemyHitPath);
        Sprite[] enemyDeathFrames = LoadSpriteFrames(ForestEnemyDeathPath);
        playerSprite ??= squareSprite;
        List<AugmentDefinition> augments = CreateOrUpdateTestAugments();

        Scene gameScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildForestBackground();
        BuildGround(squareSprite, groundLayer, forestGroundLeft, forestGroundMiddle, forestGroundRight);
        GameObject player = BuildPlayer(
            playerSprite,
            squareSprite,
            playerAttackSheet,
            playerAnimatorController,
            playerLayer,
            enemyLayer,
            groundLayer,
            augments);
        GameObject enemy = BuildEnemy(
            squareSprite,
            enemyLayer,
            playerLayer,
            enemyIdleFrames,
            enemyWalkFrames,
            enemyHitFrames,
            enemyDeathFrames);
        GameObject enemyPrefab = SaveAndConnectEnemyPrefab(enemy);
        BuildCamera();
        BuildGameSystems(player, enemy, enemyPrefab);

        EditorSceneManager.MarkSceneDirty(gameScene);
        EditorSceneManager.SaveScene(gameScene, GameScenePath);
        BuildTitleScene();
        BuildGameOverScene();
        ConfigureSceneFlowBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorSceneManager.OpenScene(TitleScenePath, OpenSceneMode.Single);
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(TitleScenePath);
        EditorGUIUtility.PingObject(sceneAsset);
        EditorUtility.DisplayDialog(
            "Playable Flow Ready",
            "Title, Game, and GameOver scenes were created with the forest map and animated enemy. Press Play from Title to start.",
            "OK");
    }

    [MenuItem(MenuPath, true)]
    private static bool ValidateBuildPlayableSceneFlow()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
    }

    private static void BuildTitleScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildCamera();

        GameObject controllerObject = new GameObject("TitleSceneController");
        controllerObject.AddComponent<TitleSceneController>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, TitleScenePath);
    }

    private static void BuildGameOverScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildCamera();

        GameObject controllerObject = new GameObject("GameOverSceneController");
        controllerObject.AddComponent<GameOverSceneController>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, GameOverScenePath);
    }

    private static void BuildForestBackground()
    {
        GameObject backgroundRoot = new GameObject("ForestBackground");
        CreateBackgroundStrip(
            backgroundRoot.transform,
            "Sky",
            AssetDatabase.LoadAssetAtPath<Sprite>(ForestBackgroundLayer3Path),
            11f,
            -30);
        CreateBackgroundStrip(
            backgroundRoot.transform,
            "DistantTrees",
            AssetDatabase.LoadAssetAtPath<Sprite>(ForestBackgroundLayer2Path),
            10.5f,
            -20);
        CreateBackgroundStrip(
            backgroundRoot.transform,
            "ForestCanopy",
            AssetDatabase.LoadAssetAtPath<Sprite>(ForestBackgroundLayer1Path),
            10.5f,
            -10);
    }

    private static void CreateBackgroundStrip(
        Transform parent,
        string name,
        Sprite sprite,
        float targetHeight,
        int sortingOrder)
    {
        if (sprite == null || sprite.bounds.size.x <= 0f || sprite.bounds.size.y <= 0f)
        {
            return;
        }

        GameObject strip = new GameObject(name);
        strip.transform.SetParent(parent, false);

        float scale = targetHeight / sprite.bounds.size.y;
        float scaledWidth = sprite.bounds.size.x * scale;
        int copyCount = Mathf.Max(3, Mathf.CeilToInt(24f / scaledWidth) + 2);

        for (int i = 0; i < copyCount; i++)
        {
            GameObject layerObject = new GameObject($"{name}_{i + 1}");
            layerObject.transform.SetParent(strip.transform, false);
            float offset = (i - (copyCount - 1) * 0.5f) * scaledWidth;
            layerObject.transform.localPosition = new Vector3(offset, 0.25f, 0f);
            layerObject.transform.localScale = Vector3.one * scale;

            SpriteRenderer renderer = layerObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
        }
    }

    private static void BuildGround(
        Sprite fallbackSprite,
        int groundLayer,
        Sprite leftTile,
        Sprite middleTile,
        Sprite rightTile)
    {
        GameObject ground = new GameObject("Ground");
        ground.layer = groundLayer;
        ground.transform.position = new Vector3(0f, -2f, 0f);

        BoxCollider2D collider = ground.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(20f, 1f);

        if (middleTile == null)
        {
            GameObject fallbackVisual = new GameObject("GroundFallbackVisual");
            fallbackVisual.transform.SetParent(ground.transform, false);
            fallbackVisual.transform.localScale = new Vector3(20f, 1f, 1f);
            SpriteRenderer fallbackRenderer = fallbackVisual.AddComponent<SpriteRenderer>();
            fallbackRenderer.sprite = fallbackSprite;
            fallbackRenderer.color = new Color(0.22f, 0.28f, 0.34f, 1f);
            fallbackRenderer.sortingOrder = 0;
            return;
        }

        GameObject visualRoot = new GameObject("ForestGroundVisual");
        visualRoot.transform.SetParent(ground.transform, false);

        for (int x = -10; x < 10; x++)
        {
            Sprite tileSprite = x == -10 && leftTile != null
                ? leftTile
                : x == 9 && rightTile != null
                    ? rightTile
                    : middleTile;

            GameObject tileObject = new GameObject($"GroundTile_{x + 10:00}");
            tileObject.transform.SetParent(visualRoot.transform, false);
            tileObject.transform.localPosition = new Vector3(
                x - tileSprite.bounds.min.x,
                -0.5f - tileSprite.bounds.min.y,
                0f);

            SpriteRenderer renderer = tileObject.AddComponent<SpriteRenderer>();
            renderer.sprite = tileSprite;
            renderer.sortingOrder = 0;
        }
    }

    private static GameObject BuildPlayer(
        Sprite playerSprite,
        Sprite effectSprite,
        Texture2D attackSheet,
        RuntimeAnimatorController animatorController,
        int playerLayer,
        int enemyLayer,
        int groundLayer,
        IReadOnlyList<AugmentDefinition> augments)
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.layer = playerLayer;
        player.transform.position = new Vector3(-2.5f, -0.45f, 0f);

        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 4f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        BoxCollider2D bodyCollider = player.AddComponent<BoxCollider2D>();
        bodyCollider.size = new Vector2(0.8f, 1.8f);
        bodyCollider.isTrigger = false;

        PlayerInputHandler input = player.AddComponent<PlayerInputHandler>();
        PlayerMovement movement = player.AddComponent<PlayerMovement>();
        PlayerCombat combat = player.AddComponent<PlayerCombat>();
        PlayerDefense defense = player.AddComponent<PlayerDefense>();
        PlayerStats stats = player.AddComponent<PlayerStats>();
        PlayerProgression progression = player.AddComponent<PlayerProgression>();
        player.AddComponent<KnockbackHandler>();
        StatusEffectController statusEffects = player.AddComponent<StatusEffectController>();
        AugmentEffectProcessor effectProcessor = player.AddComponent<AugmentEffectProcessor>();
        BuildTagTracker tagTracker = player.AddComponent<BuildTagTracker>();
        AugmentManager augmentManager = player.AddComponent<AugmentManager>();
        AugmentOfferGenerator offerGenerator = player.AddComponent<AugmentOfferGenerator>();
        player.AddComponent<PlayerController>();

        SpriteRenderer bodyRenderer = CreateVisual(
            player.transform,
            "Visual",
            playerSprite,
            Vector2.one,
            Color.white,
            2);
        FitVisualHeight(bodyRenderer, 1.95f);
        CreatePlayerFeedbackVisuals(player.transform, effectSprite, out GameObject parryShield);

        if (animatorController != null)
        {
            Animator characterAnimator = bodyRenderer.gameObject.AddComponent<Animator>();
            characterAnimator.runtimeAnimatorController = animatorController;
            characterAnimator.applyRootMotion = false;

            PlayerAnimator playerAnimator = player.AddComponent<PlayerAnimator>();
            ConfigurePlayerAnimator(playerAnimator, characterAnimator, body, movement, combat, defense, stats);
        }

        AudioSource audioSource = player.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.7f;
        CombatTestPlayerFeedback feedback = player.AddComponent<CombatTestPlayerFeedback>();

        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform, false);
        groundCheck.transform.localPosition = new Vector3(0f, -0.98f, 0f);

        CreateHurtbox(player.transform, "HurtboxObject", playerLayer, new Vector2(0.82f, 1.82f), stats);
        Hitbox attackHitbox = CreateHitbox(
            player.transform,
            "AttackHitboxObject",
            playerLayer,
            new Vector2(0.85f, 0f),
            new Vector2(1.15f, 1.3f),
            1 << enemyLayer);

        ConfigurePlayerMovement(movement, input, stats, groundCheck.transform, 1 << groundLayer);
        ConfigurePlayerProgression(progression);
        ConfigurePlayerCombat(combat, input, stats, movement, attackHitbox, augmentManager);
        ConfigurePlayerDefense(defense, input, stats);
        SetObjectReference(effectProcessor, "playerStats", stats);
        ConfigureAugmentManager(augmentManager, effectProcessor, tagTracker, combat, defense);
        ConfigureOfferGenerator(offerGenerator, tagTracker, augments);
        ConfigurePlayerFeedback(
            feedback,
            combat,
            defense,
            movement,
            stats,
            statusEffects,
            bodyRenderer.transform,
            null,
            bodyRenderer,
            null,
            parryShield,
            effectSprite,
            attackSheet,
            audioSource);

        return player;
    }

    private static GameObject BuildEnemy(
        Sprite fallbackSprite,
        int enemyLayer,
        int playerLayer,
        Sprite[] idleFrames,
        Sprite[] walkFrames,
        Sprite[] hitFrames,
        Sprite[] deathFrames)
    {
        GameObject enemy = new GameObject("Enemy");
        enemy.layer = enemyLayer;
        enemy.transform.position = new Vector3(3f, -0.6f, 0f);

        Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
        body.gravityScale = 4f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        BoxCollider2D bodyCollider = enemy.AddComponent<BoxCollider2D>();
        bodyCollider.size = new Vector2(0.8f, 1.8f);
        bodyCollider.isTrigger = false;

        EnemyAI ai = enemy.AddComponent<EnemyAI>();
        EnemyCombat combat = enemy.AddComponent<EnemyCombat>();
        EnemyStats stats = enemy.AddComponent<EnemyStats>();
        enemy.AddComponent<KnockbackHandler>();
        StatusEffectController statusEffects = enemy.AddComponent<StatusEffectController>();
        enemy.AddComponent<EnemyController>();

        Sprite enemySprite = idleFrames != null && idleFrames.Length > 0
            ? idleFrames[0]
            : fallbackSprite;
        SpriteRenderer bodyRenderer = CreateVisual(
            enemy.transform,
            "Visual",
            enemySprite,
            Vector2.one,
            Color.white,
            2);
        float enemyFrameHeight = idleFrames != null && idleFrames.Length > 0 ? 3f : 2.2f;
        FitVisualHeight(bodyRenderer, enemyFrameHeight);
        AlignVisualBottomCenter(bodyRenderer, -1.4f);
        EnemySpriteAnimator spriteAnimator = enemy.AddComponent<EnemySpriteAnimator>();
        AudioSource audioSource = enemy.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.65f;
        CombatTestEnemyFeedback feedback = enemy.AddComponent<CombatTestEnemyFeedback>();

        CreateHurtbox(enemy.transform, "HurtboxObject", enemyLayer, new Vector2(0.82f, 1.82f), stats);
        Hitbox attackHitbox = CreateHitbox(
            enemy.transform,
            "EnemyAttackHitboxObject",
            enemyLayer,
            new Vector2(0.8f, 0f),
            new Vector2(1.05f, 1.3f),
            1 << playerLayer);

        ConfigureEnemyStats(stats);
        ConfigureEnemyAI(ai, stats, combat, statusEffects);
        ConfigureEnemyCombat(combat, stats, attackHitbox);
        ConfigureEnemySpriteAnimator(
            spriteAnimator,
            bodyRenderer,
            body,
            stats,
            idleFrames,
            walkFrames,
            hitFrames,
            deathFrames);
        ConfigureEnemyFeedback(
            feedback,
            combat,
            stats,
            statusEffects,
            bodyRenderer.transform,
            bodyRenderer,
            fallbackSprite,
            audioSource);
        return enemy;
    }

    private static GameObject SaveAndConnectEnemyPrefab(GameObject enemy)
    {
        GameObject connected = PrefabUtility.SaveAsPrefabAssetAndConnect(
            enemy,
            EnemyPrefabPath,
            InteractionMode.AutomatedAction);

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
        return prefab != null ? prefab : connected;
    }

    private static void BuildCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0.25f, -10f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.06f, 0.075f, 0.095f, 1f);
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        cameraObject.AddComponent<AudioListener>();
    }

    private static void BuildGameSystems(
        GameObject player,
        GameObject enemy,
        GameObject enemyPrefab)
    {
        GameObject systemsObject = new GameObject("GameSystems");
        CombatHealthHUD healthHud = systemsObject.AddComponent<CombatHealthHUD>();
        AugmentSelectionController selectionController = systemsObject.AddComponent<AugmentSelectionController>();
        CombatEncounterController encounterController = systemsObject.AddComponent<CombatEncounterController>();
        GameSceneController gameSceneController = systemsObject.AddComponent<GameSceneController>();

        GameObject spawnPoint = new GameObject("EnemySpawnPoint");
        spawnPoint.transform.SetParent(systemsObject.transform, false);
        spawnPoint.transform.position = new Vector3(5.5f, -0.6f, 0f);

        PlayerStats playerStats = player.GetComponent<PlayerStats>();
        PlayerProgression progression = player.GetComponent<PlayerProgression>();
        AugmentManager augmentManager = player.GetComponent<AugmentManager>();
        AugmentOfferGenerator offerGenerator = player.GetComponent<AugmentOfferGenerator>();

        SerializedObject serializedHud = new SerializedObject(healthHud);
        serializedHud.FindProperty("playerStats").objectReferenceValue = playerStats;
        serializedHud.FindProperty("playerProgression").objectReferenceValue = progression;
        serializedHud.FindProperty("trackedEnemy").objectReferenceValue = enemy != null ? enemy.GetComponent<EnemyStats>() : null;
        serializedHud.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject serializedSelection = new SerializedObject(selectionController);
        serializedSelection.FindProperty("progression").objectReferenceValue = progression;
        serializedSelection.FindProperty("offerGenerator").objectReferenceValue = offerGenerator;
        serializedSelection.FindProperty("augmentManager").objectReferenceValue = augmentManager;
        serializedSelection.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject serializedEncounter = new SerializedObject(encounterController);
        serializedEncounter.FindProperty("progression").objectReferenceValue = progression;
        serializedEncounter.FindProperty("enemyPrefab").objectReferenceValue = enemyPrefab;
        serializedEncounter.FindProperty("spawnPoint").objectReferenceValue = spawnPoint.transform;
        serializedEncounter.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject serializedSceneController = new SerializedObject(gameSceneController);
        serializedSceneController.FindProperty("playerStats").objectReferenceValue = playerStats;
        serializedSceneController.ApplyModifiedPropertiesWithoutUndo();
    }

    private static SpriteRenderer CreateVisual(
        Transform parent,
        string name,
        Sprite sprite,
        Vector2 size,
        Color color,
        int sortingOrder)
    {
        GameObject visual = new GameObject(name);
        visual.transform.SetParent(parent, false);
        visual.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        return renderer;
    }

    private static void FitVisualHeight(SpriteRenderer renderer, float targetHeight)
    {
        if (renderer == null || renderer.sprite == null || renderer.sprite.bounds.size.y <= 0f)
        {
            return;
        }

        float uniformScale = targetHeight / renderer.sprite.bounds.size.y;
        renderer.transform.localScale = Vector3.one * uniformScale;
    }

    private static void AlignVisualBottomCenter(SpriteRenderer renderer, float localBottom)
    {
        if (renderer == null || renderer.sprite == null)
        {
            return;
        }

        Vector3 scale = renderer.transform.localScale;
        Bounds bounds = renderer.sprite.bounds;
        renderer.transform.localPosition = new Vector3(
            -bounds.center.x * scale.x,
            localBottom - bounds.min.y * scale.y,
            0f);
    }

    private static void CreatePlayerFeedbackVisuals(
        Transform parent,
        Sprite sprite,
        out GameObject parryShield)
    {
        parryShield = new GameObject("ParryShield");
        parryShield.transform.SetParent(parent, false);
        parryShield.transform.localScale = new Vector3(1.12f, 2.08f, 1f);
        SpriteRenderer shieldRenderer = parryShield.AddComponent<SpriteRenderer>();
        shieldRenderer.sprite = sprite;
        shieldRenderer.color = new Color(0.18f, 0.9f, 1f, 0.28f);
        shieldRenderer.sortingOrder = 3;
        parryShield.SetActive(false);
    }

    private static Hurtbox CreateHurtbox(
        Transform parent,
        string name,
        int layer,
        Vector2 size,
        MonoBehaviour damageableSource)
    {
        GameObject hurtboxObject = new GameObject(name);
        hurtboxObject.layer = layer;
        hurtboxObject.transform.SetParent(parent, false);

        BoxCollider2D collider = hurtboxObject.AddComponent<BoxCollider2D>();
        collider.size = size;
        collider.isTrigger = true;

        Hurtbox hurtbox = hurtboxObject.AddComponent<Hurtbox>();
        SetObjectReference(hurtbox, "damageableSource", damageableSource);
        return hurtbox;
    }

    private static Hitbox CreateHitbox(
        Transform parent,
        string name,
        int layer,
        Vector2 localPosition,
        Vector2 size,
        int targetMask)
    {
        GameObject hitboxObject = new GameObject(name);
        hitboxObject.layer = layer;
        hitboxObject.transform.SetParent(parent, false);
        hitboxObject.transform.localPosition = localPosition;

        BoxCollider2D collider = hitboxObject.AddComponent<BoxCollider2D>();
        collider.size = size;
        collider.isTrigger = true;

        Hitbox hitbox = hitboxObject.AddComponent<Hitbox>();
        SetLayerMask(hitbox, "targetLayers", targetMask);
        return hitbox;
    }

    private static void ConfigurePlayerMovement(
        PlayerMovement movement,
        PlayerInputHandler input,
        PlayerStats stats,
        Transform groundCheck,
        int groundMask)
    {
        SerializedObject serializedMovement = new SerializedObject(movement);
        serializedMovement.FindProperty("input").objectReferenceValue = input;
        serializedMovement.FindProperty("stats").objectReferenceValue = stats;
        serializedMovement.FindProperty("groundCheck").objectReferenceValue = groundCheck;
        serializedMovement.FindProperty("groundLayer").intValue = groundMask;
        serializedMovement.FindProperty("dashDuration").floatValue = 0.22f;
        serializedMovement.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurePlayerProgression(PlayerProgression progression)
    {
        SerializedObject serializedProgression = new SerializedObject(progression);
        serializedProgression.FindProperty("currentLevel").intValue = 1;
        serializedProgression.FindProperty("currentExperience").intValue = 0;
        serializedProgression.FindProperty("baseExperienceToLevel").intValue = 20;
        serializedProgression.FindProperty("experienceGrowth").floatValue = 1f;
        serializedProgression.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurePlayerCombat(
        PlayerCombat combat,
        PlayerInputHandler input,
        PlayerStats stats,
        PlayerMovement movement,
        Hitbox attackHitbox,
        AugmentManager augmentManager)
    {
        SerializedObject serializedCombat = new SerializedObject(combat);
        serializedCombat.FindProperty("input").objectReferenceValue = input;
        serializedCombat.FindProperty("stats").objectReferenceValue = stats;
        serializedCombat.FindProperty("movement").objectReferenceValue = movement;
        serializedCombat.FindProperty("attackHitbox").objectReferenceValue = attackHitbox;
        serializedCombat.FindProperty("augmentManager").objectReferenceValue = augmentManager;
        serializedCombat.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurePlayerDefense(PlayerDefense defense, PlayerInputHandler input, PlayerStats stats)
    {
        SerializedObject serializedDefense = new SerializedObject(defense);
        serializedDefense.FindProperty("input").objectReferenceValue = input;
        serializedDefense.FindProperty("stats").objectReferenceValue = stats;
        serializedDefense.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurePlayerAnimator(
        PlayerAnimator playerAnimator,
        Animator animator,
        Rigidbody2D body,
        PlayerMovement movement,
        PlayerCombat combat,
        PlayerDefense defense,
        PlayerStats stats)
    {
        SerializedObject serializedAnimator = new SerializedObject(playerAnimator);
        serializedAnimator.FindProperty("animator").objectReferenceValue = animator;
        serializedAnimator.FindProperty("body").objectReferenceValue = body;
        serializedAnimator.FindProperty("movement").objectReferenceValue = movement;
        serializedAnimator.FindProperty("combat").objectReferenceValue = combat;
        serializedAnimator.FindProperty("defense").objectReferenceValue = defense;
        serializedAnimator.FindProperty("stats").objectReferenceValue = stats;
        serializedAnimator.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurePlayerFeedback(
        CombatTestPlayerFeedback feedback,
        PlayerCombat combat,
        PlayerDefense defense,
        PlayerMovement movement,
        PlayerStats stats,
        StatusEffectController statusEffects,
        Transform visualRoot,
        Transform weaponPivot,
        SpriteRenderer bodyRenderer,
        SpriteRenderer weaponRenderer,
        GameObject parryShield,
        Sprite effectSprite,
        Texture2D attackSheet,
        AudioSource audioSource)
    {
        SerializedObject serializedFeedback = new SerializedObject(feedback);
        serializedFeedback.FindProperty("combat").objectReferenceValue = combat;
        serializedFeedback.FindProperty("defense").objectReferenceValue = defense;
        serializedFeedback.FindProperty("movement").objectReferenceValue = movement;
        serializedFeedback.FindProperty("stats").objectReferenceValue = stats;
        serializedFeedback.FindProperty("statusEffects").objectReferenceValue = statusEffects;
        serializedFeedback.FindProperty("visualRoot").objectReferenceValue = visualRoot;
        serializedFeedback.FindProperty("weaponPivot").objectReferenceValue = weaponPivot;
        serializedFeedback.FindProperty("bodyRenderer").objectReferenceValue = bodyRenderer;
        serializedFeedback.FindProperty("weaponRenderer").objectReferenceValue = weaponRenderer;
        serializedFeedback.FindProperty("parryShield").objectReferenceValue = parryShield;
        serializedFeedback.FindProperty("effectSprite").objectReferenceValue = effectSprite;
        serializedFeedback.FindProperty("attackSheet").objectReferenceValue = attackSheet;
        serializedFeedback.FindProperty("audioSource").objectReferenceValue = audioSource;
        serializedFeedback.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureAugmentManager(
        AugmentManager manager,
        AugmentEffectProcessor effectProcessor,
        BuildTagTracker tagTracker,
        PlayerCombat combat,
        PlayerDefense defense)
    {
        SerializedObject serializedManager = new SerializedObject(manager);
        serializedManager.FindProperty("effectProcessor").objectReferenceValue = effectProcessor;
        serializedManager.FindProperty("buildTagTracker").objectReferenceValue = tagTracker;
        serializedManager.FindProperty("playerCombat").objectReferenceValue = combat;
        serializedManager.FindProperty("playerDefense").objectReferenceValue = defense;
        serializedManager.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureOfferGenerator(
        AugmentOfferGenerator generator,
        BuildTagTracker tracker,
        IReadOnlyList<AugmentDefinition> augments)
    {
        List<AugmentDefinition> validAugments = new List<AugmentDefinition>();
        for (int i = 0; i < augments.Count; i++)
        {
            if (augments[i] != null && !validAugments.Contains(augments[i]))
            {
                validAugments.Add(augments[i]);
            }
        }

        if (validAugments.Count == 0)
        {
            UnityEngine.Debug.LogWarning(
                "No persistent augment assets were available. Runtime fallback augments will be used.");
        }

        SerializedObject serializedGenerator = new SerializedObject(generator);
        serializedGenerator.FindProperty("buildTagTracker").objectReferenceValue = tracker;
        SerializedProperty available = serializedGenerator.FindProperty("availableAugments");
        available.arraySize = validAugments.Count;

        for (int i = 0; i < validAugments.Count; i++)
        {
            available.GetArrayElementAtIndex(i).objectReferenceValue = validAugments[i];
        }

        serializedGenerator.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(generator);
    }

    private static void ConfigureEnemyAI(
        EnemyAI ai,
        EnemyStats stats,
        EnemyCombat combat,
        StatusEffectController statusEffects)
    {
        SerializedObject serializedAi = new SerializedObject(ai);
        serializedAi.FindProperty("stats").objectReferenceValue = stats;
        serializedAi.FindProperty("combat").objectReferenceValue = combat;
        serializedAi.FindProperty("statusEffects").objectReferenceValue = statusEffects;
        serializedAi.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureEnemyStats(EnemyStats stats)
    {
        SerializedObject serializedStats = new SerializedObject(stats);
        serializedStats.FindProperty("maxHealth").floatValue = 80f;
        serializedStats.FindProperty("currentHealth").floatValue = 80f;
        serializedStats.FindProperty("experienceReward").intValue = 20;
        serializedStats.FindProperty("destroyDelay").floatValue = 0.7f;
        serializedStats.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureEnemySpriteAnimator(
        EnemySpriteAnimator spriteAnimator,
        SpriteRenderer bodyRenderer,
        Rigidbody2D body,
        EnemyStats stats,
        Sprite[] idleFrames,
        Sprite[] walkFrames,
        Sprite[] hitFrames,
        Sprite[] deathFrames)
    {
        SerializedObject serializedAnimator = new SerializedObject(spriteAnimator);
        serializedAnimator.FindProperty("bodyRenderer").objectReferenceValue = bodyRenderer;
        serializedAnimator.FindProperty("body").objectReferenceValue = body;
        serializedAnimator.FindProperty("stats").objectReferenceValue = stats;
        SetSpriteArray(serializedAnimator.FindProperty("idleFrames"), idleFrames);
        SetSpriteArray(serializedAnimator.FindProperty("walkFrames"), walkFrames);
        SetSpriteArray(serializedAnimator.FindProperty("hitFrames"), hitFrames);
        SetSpriteArray(serializedAnimator.FindProperty("deathFrames"), deathFrames);
        serializedAnimator.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetSpriteArray(SerializedProperty property, Sprite[] sprites)
    {
        int count = sprites != null ? sprites.Length : 0;
        property.arraySize = count;

        for (int i = 0; i < count; i++)
        {
            property.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }
    }

    private static void ConfigureEnemyCombat(EnemyCombat combat, EnemyStats stats, Hitbox attackHitbox)
    {
        SerializedObject serializedCombat = new SerializedObject(combat);
        serializedCombat.FindProperty("stats").objectReferenceValue = stats;
        serializedCombat.FindProperty("attackHitbox").objectReferenceValue = attackHitbox;
        serializedCombat.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureEnemyFeedback(
        CombatTestEnemyFeedback feedback,
        EnemyCombat combat,
        EnemyStats stats,
        StatusEffectController statusEffects,
        Transform visualRoot,
        SpriteRenderer bodyRenderer,
        Sprite effectSprite,
        AudioSource audioSource)
    {
        SerializedObject serializedFeedback = new SerializedObject(feedback);
        serializedFeedback.FindProperty("combat").objectReferenceValue = combat;
        serializedFeedback.FindProperty("stats").objectReferenceValue = stats;
        serializedFeedback.FindProperty("statusEffects").objectReferenceValue = statusEffects;
        serializedFeedback.FindProperty("visualRoot").objectReferenceValue = visualRoot;
        serializedFeedback.FindProperty("bodyRenderer").objectReferenceValue = bodyRenderer;
        serializedFeedback.FindProperty("effectSprite").objectReferenceValue = effectSprite;
        serializedFeedback.FindProperty("audioSource").objectReferenceValue = audioSource;
        serializedFeedback.ApplyModifiedPropertiesWithoutUndo();
    }

    private static List<AugmentDefinition> CreateOrUpdateTestAugments()
    {
        List<AugmentDefinition> augments = new List<AugmentDefinition>
        {
            CreateOrUpdateAugment(
                "Test_BasicAttackPower",
                "test_basic_attack_power",
                "기본 공격 강화",
                "공격력이 4 증가합니다.",
                AugmentCategory.Synergy,
                new[] { CombatTag.BasicAttack },
                AugmentEffectType.ModifyStat,
                StatType.AttackPower,
                4f,
                1,
                CombatTag.BasicAttack),
            CreateOrUpdateAugment(
                "Test_BasicAttackShock",
                "test_basic_attack_shock",
                "전격 칼날",
                "기본 공격 적중 시 감전 1중첩을 부여합니다.",
                AugmentCategory.Bridge,
                new[] { CombatTag.BasicAttack, CombatTag.Shock },
                AugmentEffectType.OnBasicAttackHit_ApplyShock,
                StatType.AttackPower,
                0f,
                1,
                CombatTag.BasicAttack),
            CreateOrUpdateAugment(
                "Test_ParryShock",
                "test_parry_shock",
                "뇌전 패링",
                "패링 성공 시 공격자에게 감전 1중첩을 부여합니다.",
                AugmentCategory.Bridge,
                new[] { CombatTag.Parry, CombatTag.Shock },
                AugmentEffectType.OnParrySuccess_ApplyShock,
                StatType.AttackPower,
                0f,
                1,
                CombatTag.Parry),
            CreateOrUpdateAugment(
                "Test_DashBonus",
                "test_dash_bonus",
                "질풍 참격",
                "대시 중 사용하는 공격이 추가 피해를 줍니다.",
                AugmentCategory.Synergy,
                new[] { CombatTag.Dash },
                AugmentEffectType.OnDashAttack_BonusDamage,
                StatType.AttackPower,
                6f,
                1,
                CombatTag.Dash),
            CreateOrUpdateAugment(
                "Test_SurvivalDefense",
                "test_survival_defense",
                "생존 본능",
                "방어력이 2 증가합니다.",
                AugmentCategory.Utility,
                new[] { CombatTag.Survival },
                AugmentEffectType.ModifyStat,
                StatType.Defense,
                2f,
                1,
                CombatTag.Survival)
        };

        AssetDatabase.SaveAssets();
        return augments;
    }

    private static AugmentDefinition CreateOrUpdateAugment(
        string assetName,
        string augmentId,
        string displayName,
        string description,
        AugmentCategory category,
        CombatTag[] primaryTags,
        AugmentEffectType effectType,
        StatType statType,
        float value,
        int statusStacks,
        CombatTag requiredTag)
    {
        string path = $"{AugmentFolder}/{assetName}.asset";
        AugmentDefinition augment = AssetDatabase.LoadAssetAtPath<AugmentDefinition>(path);

        if (augment == null)
        {
            augment = ScriptableObject.CreateInstance<AugmentDefinition>();
            AssetDatabase.CreateAsset(augment, path);
        }

        SerializedObject serializedAugment = new SerializedObject(augment);
        serializedAugment.FindProperty("augmentId").stringValue = augmentId;
        serializedAugment.FindProperty("displayName").stringValue = displayName;
        serializedAugment.FindProperty("description").stringValue = description;
        serializedAugment.FindProperty("category").enumValueIndex = (int)category;
        serializedAugment.FindProperty("rarity").enumValueIndex = (int)AugmentRarity.Common;
        serializedAugment.FindProperty("isConstraintAugment").boolValue = false;

        SerializedProperty primary = serializedAugment.FindProperty("primaryTags");
        primary.arraySize = primaryTags.Length;
        for (int i = 0; i < primaryTags.Length; i++)
        {
            primary.GetArrayElementAtIndex(i).enumValueIndex = (int)primaryTags[i];
        }

        serializedAugment.FindProperty("secondaryTags").arraySize = 0;

        SerializedProperty effects = serializedAugment.FindProperty("effects");
        effects.arraySize = 1;
        SerializedProperty effect = effects.GetArrayElementAtIndex(0);
        effect.FindPropertyRelative("effectType").enumValueIndex = (int)effectType;
        effect.FindPropertyRelative("statType").enumValueIndex = (int)statType;
        effect.FindPropertyRelative("value").floatValue = value;
        effect.FindPropertyRelative("statusStacks").intValue = statusStacks;
        effect.FindPropertyRelative("requiredTag").enumValueIndex = (int)requiredTag;

        serializedAugment.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(augment);
        return augment;
    }

    private static Sprite GetOrConfigurePlayerSprite()
    {
        if (!File.Exists(GetAbsoluteAssetPath(PlayerSpritePath)))
        {
            UnityEngine.Debug.LogWarning($"Player sprite was not found at {PlayerSpritePath}. Using the generated square fallback.");
            return null;
        }

        AssetDatabase.ImportAsset(PlayerSpritePath, ImportAssetOptions.ForceSynchronousImport);
        TextureImporter importer = AssetImporter.GetAtPath(PlayerSpritePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 512f;
            importer.filterMode = FilterMode.Bilinear;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(PlayerSpritePath);
    }

    private static Sprite GetWarriorIdleSprite()
    {
        AnimationClip idleClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(WarriorIdleClipPath);
        if (idleClip == null)
        {
            return null;
        }

        EditorCurveBinding[] bindings = AnimationUtility.GetObjectReferenceCurveBindings(idleClip);
        for (int i = 0; i < bindings.Length; i++)
        {
            ObjectReferenceKeyframe[] frames = AnimationUtility.GetObjectReferenceCurve(idleClip, bindings[i]);
            if (frames.Length > 0 && frames[0].value is Sprite sprite)
            {
                return sprite;
            }
        }

        UnityEngine.Debug.LogWarning($"No sprite frames were found in {WarriorIdleClipPath}.");
        return null;
    }

    private static Sprite LoadSpriteSubAsset(string assetPath, string spriteName)
    {
        UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
        for (int i = 0; i < assets.Length; i++)
        {
            if (assets[i] is Sprite sprite && sprite.name == spriteName)
            {
                return sprite;
            }
        }

        UnityEngine.Debug.LogWarning($"Sprite '{spriteName}' was not found in {assetPath}.");
        return null;
    }

    private static Sprite[] LoadSpriteFrames(string assetPath)
    {
        UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
        List<Sprite> frames = new List<Sprite>();

        for (int i = 0; i < assets.Length; i++)
        {
            if (assets[i] is Sprite sprite)
            {
                frames.Add(sprite);
            }
        }

        frames.Sort((left, right) =>
            GetSpriteFrameIndex(left.name).CompareTo(GetSpriteFrameIndex(right.name)));

        if (frames.Count == 0)
        {
            UnityEngine.Debug.LogWarning($"No sprite frames were found in {assetPath}.");
        }

        return frames.ToArray();
    }

    private static int GetSpriteFrameIndex(string spriteName)
    {
        int separatorIndex = spriteName.LastIndexOf('_');
        if (separatorIndex >= 0 &&
            int.TryParse(spriteName.Substring(separatorIndex + 1), out int frameIndex))
        {
            return frameIndex;
        }

        return int.MaxValue;
    }

    private static Texture2D GetOrConfigurePlayerAttackSheet()
    {
        if (!File.Exists(GetAbsoluteAssetPath(PlayerAttackSheetPath)))
        {
            UnityEngine.Debug.LogWarning($"Player attack sheet was not found at {PlayerAttackSheetPath}. Using procedural attack motion.");
            return null;
        }

        AssetDatabase.ImportAsset(PlayerAttackSheetPath, ImportAssetOptions.ForceSynchronousImport);
        TextureImporter importer = AssetImporter.GetAtPath(PlayerAttackSheetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Texture2D>(PlayerAttackSheetPath);
    }

    private static Sprite GetOrCreateSquareSprite()
    {
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedSpritePath);
        if (existing != null)
        {
            return existing;
        }

        Texture2D texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[16 * 16];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }

        texture.SetPixels(pixels);
        texture.Apply();
        File.WriteAllBytes(GetAbsoluteAssetPath(GeneratedSpritePath), texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(GeneratedSpritePath, ImportAssetOptions.ForceSynchronousImport);
        TextureImporter importer = AssetImporter.GetAtPath(GeneratedSpritePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(GeneratedSpritePath);
    }

    private static int EnsureLayer(string layerName, int preferredIndex)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");

        for (int i = 8; i < layers.arraySize; i++)
        {
            if (layers.GetArrayElementAtIndex(i).stringValue == layerName)
            {
                return i;
            }
        }

        int index = preferredIndex;
        if (index < 8 || index >= layers.arraySize || !string.IsNullOrEmpty(layers.GetArrayElementAtIndex(index).stringValue))
        {
            index = -1;
            for (int i = 8; i < layers.arraySize; i++)
            {
                if (string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue))
                {
                    index = i;
                    break;
                }
            }
        }

        if (index < 0)
        {
            throw new System.InvalidOperationException($"No free Unity layer is available for {layerName}.");
        }

        layers.GetArrayElementAtIndex(index).stringValue = layerName;
        tagManager.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        return index;
    }

    private static void SetObjectReference(UnityEngine.Object target, string propertyName, UnityEngine.Object value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(propertyName).objectReferenceValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetLayerMask(UnityEngine.Object target, string propertyName, int mask)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(propertyName).intValue = mask;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void EnsureAssetFolder(string assetPath)
    {
        string[] parts = assetPath.Split('/');
        string current = parts[0];

        for (int i = 1; i < parts.Length; i++)
        {
            string next = $"{current}/{parts[i]}";
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }

            current = next;
        }
    }

    private static string GetAbsoluteAssetPath(string assetPath)
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        return Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));
    }

    private static void ConfigureSceneFlowBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(TitleScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true),
            new EditorBuildSettingsScene(GameOverScenePath, true)
        };
    }
}
