using System;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ShadowFrontierSceneGenerator
{
    private const string Root = "Assets/ShadowFrontier/Scenes";
    private const string MaterialsRoot = "Assets/ShadowFrontier/Materials";
    private const string PrefabsRoot = "Assets/ShadowFrontier/Prefabs";
    private const string TrainingEnemyPrefabPath = PrefabsRoot + "/TrainingEnemy.prefab";

    [MenuItem("Shadow Frontier/Generate All Game Scenes")]
    public static void GenerateAllScenes()
    {
        if (!Application.isBatchMode &&
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Directory.CreateDirectory(Root);
        EnsureFolder(MaterialsRoot);
        EnsureFolder(PrefabsRoot);

        ShadowFrontierURPSetup.EnsureConfigured();

        EnemyHealth trainingEnemyPrefab = EnsureTrainingEnemyPrefab();

        CreateMainMenu();
        CreateWorldSelect();

        CreateWorld("FantasyWorld", new Color(0.20f, 0.48f, 0.22f), trainingEnemyPrefab);
        CreateWorld("MilitaryWorld", new Color(0.25f, 0.30f, 0.34f), trainingEnemyPrefab);
        CreateWorld("SurvivalWorld", new Color(0.30f, 0.38f, 0.20f), trainingEnemyPrefab);
        CreateWorld("CityWorld", new Color(0.35f, 0.38f, 0.45f), trainingEnemyPrefab);

        string[] names =
        {
            "MainMenu", "WorldSelect", "FantasyWorld",
            "MilitaryWorld", "SurvivalWorld", "CityWorld"
        };

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[names.Length];

        for (int i = 0; i < names.Length; i++)
        {
            EditorBuildSettings.scenes[i] =
                new EditorBuildSettingsScene(
                    Root + "/" + names[i] + ".unity", true);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!Application.isBatchMode)
        {
            EditorUtility.DisplayDialog(
                "SHADOW FRONTIER",
                "Six scene files generated and registered.",
                "OK");
        }
    }

    private static void CreateMainMenu()
    {
        NewScene();

        CreateMenuCamera(new Color(0.05f, 0.08f, 0.14f));

        var controller = new GameObject("Main Menu Controller")
            .AddComponent<MainMenuController>();
        new GameObject("Online Network Bootstrap").AddComponent<OnlineNetworkBootstrap>();

        Canvas canvas = CreateCanvas();

        CreateText(canvas.transform, "SHADOW FRONTIER",
            new Vector2(0, 180), 42);

        CreateButton(canvas.transform, "OFFLINE PLAY",
            new Vector2(0, 65), controller.PlayOffline);

        CreateButton(canvas.transform, "HOST ONLINE",
            new Vector2(0, -15), controller.PlayOnline);

        InputField joinCode = CreateInputField(canvas.transform,
            new Vector2(0, -80), "ENTER HOST JOIN CODE");
        controller.joinCodeInput = joinCode;

        CreateButton(canvas.transform, "JOIN ONLINE",
            new Vector2(0, -145), controller.JoinOnline);

        Text status = CreateText(canvas.transform, "ONLINE STATUS",
            new Vector2(0, -205), 18);
        controller.onlineStatus = status;

        CreateButton(canvas.transform, "QUIT",
            new Vector2(0, -270), controller.QuitGame);

        SaveScene("MainMenu");
    }


    private static InputField CreateInputField(Transform parent, Vector2 position, string placeholderText)
    {
        GameObject root = new GameObject("Join Code Input", typeof(RectTransform), typeof(Image), typeof(InputField));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(360, 48);
        rect.anchoredPosition = position;
        root.GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.15f, 0.95f);

        Text text = CreateText(root.transform, "Input Text", Vector2.zero, 22);
        text.text = string.Empty;
        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12, 4); textRect.offsetMax = new Vector2(-12, -4);
        text.alignment = TextAnchor.MiddleLeft;
        Text placeholder = CreateText(root.transform, "Placeholder", Vector2.zero, 20);
        placeholder.text = placeholderText;
        placeholder.color = new Color(0.7f, 0.7f, 0.7f, 0.7f);
        placeholder.alignment = TextAnchor.MiddleLeft;
        placeholder.rectTransform.anchorMin = Vector2.zero;
        placeholder.rectTransform.anchorMax = Vector2.one;
        placeholder.rectTransform.offsetMin = new Vector2(12, 4);
        placeholder.rectTransform.offsetMax = new Vector2(-12, -4);
        InputField input = root.GetComponent<InputField>();
        input.textComponent = text; input.placeholder = placeholder;
        input.characterLimit = 8; input.contentType = InputField.ContentType.Alphanumeric;
        return input;
    }

    private static Text CreateText(Transform parent, string objectName, Vector2 position, int fontSize)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = objectName;
        RectTransform rect = text.rectTransform;
        rect.sizeDelta = new Vector2(500, 40);
        rect.anchoredPosition = position;
        return text;
    }

    private static void CreateMenuCamera(Color backgroundColor)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = backgroundColor;
        camera.allowHDR = false;
        camera.allowMSAA = false;
        camera.useOcclusionCulling = false;
    }

    private static void CreateWorldSelect()
    {
        NewScene();

        CreateMenuCamera(new Color(0.06f, 0.09f, 0.16f));

        var worlds = new GameObject("World Selection Controller")
            .AddComponent<WorldSelection>();

        var navigation = new GameObject("Navigation Controller")
            .AddComponent<WorldSelectNavigation>();

        Canvas canvas = CreateCanvas();

        CreateText(canvas.transform, "SELECT YOUR WORLD",
            new Vector2(0, 200), 38);

        CreateButton(canvas.transform, "FANTASY WORLD",
            new Vector2(-190, 90), worlds.LoadFantasy);

        CreateButton(canvas.transform, "MILITARY WORLD",
            new Vector2(190, 90), worlds.LoadMilitary);

        CreateButton(canvas.transform, "SURVIVAL WORLD",
            new Vector2(-190, 0), worlds.LoadSurvival);

        CreateButton(canvas.transform, "OPEN WORLD CITY",
            new Vector2(190, 0), worlds.LoadCity);

        CreateButton(canvas.transform, "BACK",
            new Vector2(0, -130), navigation.BackToMainMenu);

        SaveScene("WorldSelect");
    }

    private static Material GetOrCreateMaterial(string assetName, Color color)
    {
        EnsureFolder(MaterialsRoot);
        string path = MaterialsRoot + "/" + assetName + ".mat";

        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            Debug.LogWarning(
                "SHADOW FRONTIER: 'Universal Render Pipeline/Lit' shader not found for " +
                assetName + ". Falling back to 'Standard'. Assign a URP Asset in Project Settings.");
            shader = Shader.Find("Standard");
        }

        if (shader == null)
        {
            Debug.LogError(
                "SHADOW FRONTIER: Neither 'Universal Render Pipeline/Lit' nor 'Standard' shader " +
                "was found. Skipping material creation/update for " + assetName + ".");
            return material;
        }

        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);

        EditorUtility.SetDirty(material);
        return material;
    }

    private static EnemyHealth EnsureTrainingEnemyPrefab()
    {
        Material enemyMaterial = GetOrCreateMaterial(
            "TrainingEnemy",
            new Color(0.75f, 0.18f, 0.18f));

        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        try
        {
            enemy.name = "TrainingEnemy";
            if (enemyMaterial != null)
                enemy.GetComponent<Renderer>().sharedMaterial = enemyMaterial;

            UnityEngine.Object.DestroyImmediate(enemy.GetComponent<CapsuleCollider>());
            CharacterController controller = enemy.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.5f;
            controller.center = Vector3.zero;

            EnemyHealth enemyHealth = enemy.AddComponent<EnemyHealth>();
            enemy.AddComponent<EnemyAI>();
            CreateEnemyHealthBar(enemy.transform, enemyHealth);

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(
                enemy,
                TrainingEnemyPrefabPath,
                out bool saveSuccess);

            if (!saveSuccess || savedPrefab == null)
            {
                throw new InvalidOperationException(
                    "SHADOW FRONTIER: Failed to save TrainingEnemy prefab at " +
                    TrainingEnemyPrefabPath + ".");
            }

            EnemyHealth savedHealth = savedPrefab.GetComponent<EnemyHealth>();
            EnemyAI savedAI = savedPrefab.GetComponent<EnemyAI>();
            if (savedHealth == null || savedAI == null)
            {
                throw new InvalidOperationException(
                    "SHADOW FRONTIER: Saved TrainingEnemy prefab is missing required " +
                    "EnemyHealth or EnemyAI component at " + TrainingEnemyPrefabPath + ".");
            }

            return savedHealth;
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(enemy);
        }
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static void CreateWorld(
        string sceneName,
        Color groundColor,
        EnemyHealth trainingEnemyPrefab)
    {
        NewScene();

        RenderSettings.ambientLight =
            new Color(0.55f, 0.55f, 0.55f);

        Material groundMaterial = GetOrCreateMaterial(sceneName + "_Ground", groundColor);
        Material obstacleMaterial = GetOrCreateMaterial(
            sceneName + "_Obstacle",
            Color.Lerp(groundColor, Color.gray, 0.5f));
        Material playerMaterial = GetOrCreateMaterial(
            "Player_Default",
            new Color(0.20f, 0.45f, 0.85f));

        GameObject ground =
            GameObject.CreatePrimitive(PrimitiveType.Plane);

        ground.name = sceneName + " Ground";
        ground.transform.localScale = new Vector3(8, 1, 8);
        if (groundMaterial != null)
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;
        ground.isStatic = true;

        GameObject player =
            GameObject.CreatePrimitive(PrimitiveType.Capsule);

        player.name = "Player";
        player.transform.position = new Vector3(0, 1, 0);
        if (playerMaterial != null)
            player.GetComponent<Renderer>().sharedMaterial = playerMaterial;

        UnityEngine.Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CharacterController playerController = player.AddComponent<CharacterController>();
        playerController.height = 2f;
        playerController.radius = 0.5f;
        playerController.center = Vector3.zero;
        player.AddComponent<PlayerMotor>();
        player.AddComponent<PlayerHealth>();
        PlayerCombat combat = player.AddComponent<PlayerCombat>();

        // Basic static environment objects (shifted clear of enemy spawn positions)
        for (int i = 0; i < 16; i++)
        {
            GameObject obj =
                GameObject.CreatePrimitive(
                    sceneName == "SurvivalWorld" ||
                    sceneName == "FantasyWorld"
                    ? PrimitiveType.Cylinder
                    : PrimitiveType.Cube);

            obj.name = sceneName + " Environment Object " + i;

            obj.transform.position = new Vector3(
                (i % 4 - 2) * 4f,
                1f,
                (i / 4) * 5f + 8f);

            obj.transform.localScale =
                sceneName == "CityWorld"
                ? new Vector3(2f, 5f, 2f)
                : new Vector3(2f, 2f, 2f);

            if (obstacleMaterial != null)
                obj.GetComponent<Renderer>().sharedMaterial = obstacleMaterial;
            obj.isStatic = true;
        }

        CreateTrainingEnemies(sceneName, player, trainingEnemyPrefab);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 4, -6);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 60f;
        camera.allowHDR = false;
        camera.useOcclusionCulling = false;

        var follow =
            cameraObject.AddComponent<ThirdPersonCamera>();

        follow.SetTarget(player.transform);

        GameObject lightObject =
            new GameObject("Directional Light");

        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        light.shadows = LightShadows.Hard;

        lightObject.transform.rotation =
            Quaternion.Euler(50, -30, 0);

        CreateMobileControls(player, follow, combat);

        SaveScene(sceneName);
    }


    private static void CreateTrainingEnemies(
        string sceneName,
        GameObject player,
        EnemyHealth trainingEnemyPrefab)
    {
        if (trainingEnemyPrefab == null)
        {
            throw new InvalidOperationException(
                "SHADOW FRONTIER: Cannot create training enemies in " + sceneName +
                " because trainingEnemyPrefab is null.");
        }

        Vector3[] positions =
        {
            new Vector3(0f, 1f, 3.2f),
            new Vector3(-3.5f, 1f, 5.5f),
            new Vector3(3.5f, 1f, 5.5f)
        };

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        GameObject spawnerObject = new GameObject("Enemy Spawner");
        Transform[] spawnPoints = new Transform[positions.Length];
        EnemyHealth[] initialEnemies = new EnemyHealth[positions.Length];

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject spawnPoint = new GameObject("Enemy Spawn " + (i + 1));
            spawnPoint.transform.SetParent(spawnerObject.transform, false);
            spawnPoint.transform.position = positions[i];
            spawnPoints[i] = spawnPoint.transform;

            GameObject enemyObject = PrefabUtility.InstantiatePrefab(
                trainingEnemyPrefab.gameObject) as GameObject;

            if (enemyObject == null)
            {
                throw new InvalidOperationException(
                    "SHADOW FRONTIER: Could not instantiate TrainingEnemy prefab in " +
                    sceneName + ".");
            }

            enemyObject.name = sceneName + " Training Enemy " + (i + 1);
            enemyObject.transform.position = positions[i];

            EnemyHealth enemyHealth = enemyObject.GetComponent<EnemyHealth>();
            EnemyAI ai = enemyObject.GetComponent<EnemyAI>();
            if (ai != null)
            {
                ai.Setup(playerHealth);
                PrefabUtility.RecordPrefabInstancePropertyModifications(ai);
            }

            initialEnemies[i] = enemyHealth;
        }

        EnemySpawner spawner = spawnerObject.AddComponent<EnemySpawner>();
        spawner.Configure(
            trainingEnemyPrefab,
            playerHealth,
            spawnPoints,
            initialEnemies,
            positions.Length,
            true,
            5f,
            5f);
    }


    private static void CreateEnemyHealthBar(
        Transform enemy,
        EnemyHealth enemyHealth)
    {
        GameObject canvasObject = new GameObject(
            "Enemy Health Bar",
            typeof(RectTransform),
            typeof(Canvas));

        canvasObject.transform.SetParent(enemy, false);
        canvasObject.transform.localPosition = new Vector3(0, 1.35f, 0);
        canvasObject.transform.localScale = Vector3.one * 0.01f;

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(160, 18);

        GameObject background = new GameObject(
            "Health Background",
            typeof(RectTransform),
            typeof(Image));
        background.transform.SetParent(canvasObject.transform, false);

        RectTransform bgRect = background.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image bgImage = background.GetComponent<Image>();
        bgImage.color = new Color(0.08f, 0.08f, 0.08f, 0.9f);
        bgImage.raycastTarget = false;

        GameObject fillObject = new GameObject(
            "Health Fill",
            typeof(RectTransform),
            typeof(Image));
        fillObject.transform.SetParent(background.transform, false);

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(2, 2);
        fillRect.offsetMax = new Vector2(-2, -2);

        Image fill = fillObject.GetComponent<Image>();
        fill.color = Color.red;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = 1f;
        fill.raycastTarget = false;

        EnemyHealthBar healthBar =
            canvasObject.AddComponent<EnemyHealthBar>();
        healthBar.Setup(enemyHealth, fill);
    }

    private static void CreateMobileControls(
        GameObject player,
        ThirdPersonCamera cameraController,
        PlayerCombat combat)
    {
        Canvas canvas = CreateCanvas();

        CreateCombatHUD(canvas.transform, player.GetComponent<PlayerHealth>());
        CreateCameraLookArea(canvas.transform, cameraController);
        CreateVirtualJoystick(canvas.transform, player);

        CreateActionButton(
            canvas.transform,
            "JUMP",
            new Vector2(-170, 150),
            player,
            MobileActionButton.ActionType.Jump,
            combat
        );

        CreateActionButton(
            canvas.transform,
            "SPRINT",
            new Vector2(-350, 150),
            player,
            MobileActionButton.ActionType.Sprint,
            combat
        );

        CreateActionButton(
            canvas.transform,
            "ATTACK",
            new Vector2(-170, 320),
            player,
            MobileActionButton.ActionType.Attack,
            combat
        );
    }


    private static void CreateCombatHUD(Transform parent, PlayerHealth playerHealth)
    {
        GameObject background = new GameObject(
            "Player Health Background", typeof(RectTransform), typeof(Image));
        background.transform.SetParent(parent, false);

        RectTransform bar = background.GetComponent<RectTransform>();
        bar.anchorMin = new Vector2(0, 1);
        bar.anchorMax = new Vector2(0, 1);
        bar.pivot = new Vector2(0, 1);
        bar.anchoredPosition = new Vector2(35, -35);
        bar.sizeDelta = new Vector2(400, 38);

        Image bg = background.GetComponent<Image>();
        bg.color = new Color(0.08f, 0.08f, 0.08f, 0.85f);
        bg.raycastTarget = false;

        GameObject fillObject = new GameObject(
            "Health Fill", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(background.transform, false);

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(4, 4);
        fillRect.offsetMax = new Vector2(-4, -4);

        Image fill = fillObject.GetComponent<Image>();
        fill.color = new Color(0.1f, 0.85f, 0.2f, 1f);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = 1f;
        fill.raycastTarget = false;

        GameObject defeat = new GameObject(
            "Player Defeated Panel", typeof(RectTransform), typeof(Image));
        defeat.transform.SetParent(parent, false);

        RectTransform defeatRect = defeat.GetComponent<RectTransform>();
        defeatRect.anchorMin = new Vector2(0.5f, 0.5f);
        defeatRect.anchorMax = new Vector2(0.5f, 0.5f);
        defeatRect.sizeDelta = new Vector2(520, 180);
        defeatRect.anchoredPosition = Vector2.zero;

        Image defeatImage = defeat.GetComponent<Image>();
        defeatImage.color = new Color(0.35f, 0.02f, 0.02f, 0.95f);
        defeatImage.raycastTarget = false;

        GameObject messageObject = new GameObject(
            "Defeat Message", typeof(RectTransform), typeof(Text));
        messageObject.transform.SetParent(defeat.transform, false);

        RectTransform messageRect = messageObject.GetComponent<RectTransform>();
        messageRect.anchorMin = Vector2.zero;
        messageRect.anchorMax = Vector2.one;
        messageRect.offsetMin = Vector2.zero;
        messageRect.offsetMax = Vector2.zero;

        Text message = messageObject.GetComponent<Text>();
        message.text = "PLAYER DEFEATED";
        message.alignment = TextAnchor.MiddleCenter;
        message.color = Color.white;
        message.fontSize = 38;
        message.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        message.raycastTarget = false;

        GameObject flashObject = new GameObject(
            "Player Damage Flash",
            typeof(RectTransform),
            typeof(Image));

        flashObject.transform.SetParent(parent, false);

        RectTransform flashRect =
            flashObject.GetComponent<RectTransform>();

        flashRect.anchorMin = Vector2.zero;
        flashRect.anchorMax = Vector2.one;
        flashRect.offsetMin = Vector2.zero;
        flashRect.offsetMax = Vector2.zero;

        Image flash = flashObject.GetComponent<Image>();
        flash.color = new Color(1f, 0f, 0f, 0f);
        flash.raycastTarget = false;

        flashObject.transform.SetAsLastSibling();

        CombatHUD hud = parent.gameObject.AddComponent<CombatHUD>();
        hud.Setup(playerHealth, fill, defeat, flash);
    }

    private static void CreateCameraLookArea(
        Transform parent,
        ThirdPersonCamera cameraController)
    {
        GameObject area = new GameObject(
            "Camera Look Area",
            typeof(RectTransform),
            typeof(Image),
            typeof(MobileCameraLook));

        area.transform.SetParent(parent, false);

        RectTransform rect = area.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = area.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0f);
        image.raycastTarget = true;

        area.GetComponent<MobileCameraLook>().Setup(cameraController);
    }

    private static void CreateVirtualJoystick(
        Transform parent,
        GameObject player)
    {
        GameObject background = new GameObject(
            "Movement Joystick",
            typeof(RectTransform),
            typeof(Image),
            typeof(MobileJoystick)
        );

        background.transform.SetParent(parent, false);

        RectTransform backgroundRect =
            background.GetComponent<RectTransform>();

        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.zero;
        backgroundRect.pivot = Vector2.zero;
        backgroundRect.sizeDelta = new Vector2(220, 220);
        backgroundRect.anchoredPosition = new Vector2(80, 80);

        Image backgroundImage = background.GetComponent<Image>();
        backgroundImage.color = new Color(0.1f, 0.15f, 0.2f, 0.55f);

        GameObject handle = new GameObject(
            "Joystick Handle",
            typeof(RectTransform),
            typeof(Image)
        );

        handle.transform.SetParent(background.transform, false);

        RectTransform handleRect =
            handle.GetComponent<RectTransform>();

        handleRect.anchorMin = new Vector2(0.5f, 0.5f);
        handleRect.anchorMax = new Vector2(0.5f, 0.5f);
        handleRect.pivot = new Vector2(0.5f, 0.5f);
        handleRect.sizeDelta = new Vector2(90, 90);
        handleRect.anchoredPosition = Vector2.zero;

        Image handleImage = handle.GetComponent<Image>();
        handleImage.color = new Color(0.3f, 0.65f, 1f, 0.9f);
        handleImage.raycastTarget = false;

        MobileJoystick joystick =
            background.GetComponent<MobileJoystick>();

        joystick.Setup(
            backgroundRect,
            handleRect,
            player.GetComponent<PlayerMotor>(),
            70f
        );
    }

    private static void CreateActionButton(
        Transform parent,
        string label,
        Vector2 position,
        GameObject player,
        MobileActionButton.ActionType actionType,
        PlayerCombat combat)
    {
        GameObject obj = new GameObject(
            label + " Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button),
            typeof(MobileActionButton)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(1, 0);
        rect.sizeDelta = new Vector2(145, 145);
        rect.anchoredPosition = position;

        obj.GetComponent<Image>().color =
            new Color(0.08f, 0.25f, 0.45f, 0.9f);

        MobileActionButton action =
            obj.GetComponent<MobileActionButton>();

        action.Setup(player.GetComponent<PlayerMotor>(), actionType, combat);

        GameObject textObj = new GameObject(
            "Button Text",
            typeof(RectTransform),
            typeof(Text)
        );

        textObj.transform.SetParent(obj.transform, false);

        RectTransform textRect =
            textObj.GetComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textObj.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontSize = 24;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    private static void NewScene()
    {
        EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single);
    }

    private static void SaveScene(string name)
    {
        EditorSceneManager.SaveScene(
            SceneManager.GetActiveScene(),
            Root + "/" + name + ".unity");
    }

    private static Canvas CreateCanvas()
    {
        GameObject obj = new GameObject(
            "Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        new GameObject(
            "EventSystem",
            typeof(EventSystem),
            typeof(StandaloneInputModule));

        return canvas;
    }

    private static void CreateButton(
        Transform parent,
        string label,
        Vector2 position,
        UnityAction action)
    {
        GameObject obj = new GameObject(
            label + " Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button));

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(400, 70);
        rect.anchoredPosition = position;

        Image image = obj.GetComponent<Image>();
        image.color = new Color(0.08f, 0.15f, 0.25f, 0.95f);

        Button button = obj.GetComponent<Button>();

        if (action != null)
            UnityEventTools.AddPersistentListener(button.onClick, action);

        GameObject textObj = new GameObject(
            "Button Text",
            typeof(RectTransform),
            typeof(Text));

        textObj.transform.SetParent(obj.transform, false);

        RectTransform textRect =
            textObj.GetComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textObj.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontSize = 22;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }
}
