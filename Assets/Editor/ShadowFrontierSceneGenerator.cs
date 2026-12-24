using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ShadowFrontierSceneGenerator
{
    private const string Root = "Assets/ShadowFrontier/Scenes";

    [MenuItem("Shadow Frontier/Generate All Game Scenes")]
    public static void GenerateAllScenes()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Directory.CreateDirectory(Root);

        CreateMainMenu();
        CreateWorldSelect();

        CreateWorld("FantasyWorld", new Color(0.20f, 0.48f, 0.22f));
        CreateWorld("MilitaryWorld", new Color(0.25f, 0.30f, 0.34f));
        CreateWorld("SurvivalWorld", new Color(0.30f, 0.38f, 0.20f));
        CreateWorld("CityWorld", new Color(0.35f, 0.38f, 0.45f));

        string[] scenePaths =
        {
            Root + "/MainMenu.unity",
            Root + "/WorldSelect.unity",
            Root + "/FantasyWorld.unity",
            Root + "/MilitaryWorld.unity",
            Root + "/SurvivalWorld.unity",
            Root + "/CityWorld.unity"
        };

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[scenePaths.Length];

        for (int i = 0; i < scenePaths.Length; i++)
            EditorBuildSettings.scenes[i] =
                new EditorBuildSettingsScene(scenePaths[i], true);

        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "SHADOW FRONTIER",
            "All six scenes have been generated and added to Build Settings.",
            "Excellent!"
        );
    }

    private static void CreateMainMenu()
    {
        NewScene("MainMenu");

        MainMenuController controller =
            new GameObject("Main Menu Controller")
            .AddComponent<MainMenuController>();

        Canvas canvas = CreateCanvas();

        CreateButton(canvas.transform, "OFFLINE PLAY",
            new Vector2(0, 65), () => controller.PlayOffline());

        CreateButton(canvas.transform, "ONLINE PLAY - COMING SOON",
            new Vector2(0, 0), () => controller.PlayOnline());

        CreateButton(canvas.transform, "QUIT",
            new Vector2(0, -65), () => controller.QuitGame());

        SaveScene("MainMenu");
    }

    private static void CreateWorldSelect()
    {
        NewScene("WorldSelect");

        WorldSelection worldSelection =
            new GameObject("World Selection Controller")
            .AddComponent<WorldSelection>();

        WorldSelectNavigation navigation =
            new GameObject("World Navigation Controller")
            .AddComponent<WorldSelectNavigation>();

        Canvas canvas = CreateCanvas();

        CreateButton(canvas.transform, "FANTASY WORLD",
            new Vector2(-180, 100), () => worldSelection.LoadFantasy());

        CreateButton(canvas.transform, "MILITARY WORLD",
            new Vector2(180, 100), () => worldSelection.LoadMilitary());

        CreateButton(canvas.transform, "SURVIVAL WORLD",
            new Vector2(-180, 0), () => worldSelection.LoadSurvival());

        CreateButton(canvas.transform, "OPEN WORLD CITY",
            new Vector2(180, 0), () => worldSelection.LoadCity());

        CreateButton(canvas.transform, "BACK TO MAIN MENU",
            new Vector2(0, -120), () => navigation.BackToMainMenu());

        SaveScene("WorldSelect");
    }

    private static void CreateWorld(string sceneName, Color groundColor)
    {
        NewScene(sceneName);

        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = sceneName + " Ground";
        ground.transform.localScale = new Vector3(8, 1, 8);
        ground.GetComponent<Renderer>().material.color = groundColor;

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0, 1, 0);

        CharacterController characterController =
            player.AddComponent<CharacterController>();

        characterController.height = 2f;
        characterController.radius = 0.5f;

        player.AddComponent<PlayerMotor>();

        for (int i = 0; i < 12; i++)
        {
            GameObject obstacle =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            obstacle.name = "World Object " + (i + 1);
            obstacle.transform.position =
                new Vector3((i % 4 - 2) * 3f, 1f, (i / 4) * 4f + 5f);

            obstacle.transform.localScale =
                new Vector3(2f, 2f, 2f);

            obstacle.GetComponent<Renderer>().material.color =
                Color.Lerp(groundColor, Color.gray, 0.5f);
        }

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 4, -6);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 60;

        ThirdPersonCamera follow =
            cameraObject.AddComponent<ThirdPersonCamera>();

        follow.SetTarget(player.transform);

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObject.transform.rotation =
            Quaternion.Euler(50, -30, 0);

        SaveScene(sceneName);
    }

    private static void NewScene(string sceneName)
    {
        EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );
    }

    private static void SaveScene(string sceneName)
    {
        EditorSceneManager.SaveScene(
            SceneManager.GetActiveScene(),
            Root + "/" + sceneName + ".unity"
        );
    }

    private static Canvas CreateCanvas()
    {
        GameObject canvasObject = new GameObject(
            "Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject eventObject = new GameObject(
            "EventSystem",
            typeof(EventSystem),
            typeof(StandaloneInputModule)
        );

        return canvas;
    }

    private static void CreateButton(
        Transform parent,
        string label,
        Vector2 position,
        UnityAction action)
    {
        GameObject buttonObject = new GameObject(
            label + " Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(360, 65);
        rect.anchoredPosition = position;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.08f, 0.15f, 0.25f, 0.95f);

        Button button = buttonObject.GetComponent<Button>();
        button.onClick.AddListener(action);

        GameObject textObject = new GameObject(
            "Button Text",
            typeof(RectTransform),
            typeof(Text)
        );

        textObject.transform.SetParent(buttonObject.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontSize = 22;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
}
