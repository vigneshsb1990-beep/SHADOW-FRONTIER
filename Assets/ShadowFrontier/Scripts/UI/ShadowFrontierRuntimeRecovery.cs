using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class ShadowFrontierRuntimeRecovery
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RecoverInitialScene()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        BuildRecoveryFor(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BuildRecoveryFor(scene);
    }

    private static void BuildRecoveryFor(Scene scene)
    {
        if (scene.name == "MainMenu")
        {
            if (Object.FindFirstObjectByType<Canvas>() == null)
                CreateMenu("SHADOW FRONTIER", "TAP TO ENTER", "WorldSelect");
            EnsureEventSystem();
            return;
        }

        if (scene.name == "WorldSelect")
        {
            if (Object.FindFirstObjectByType<Canvas>() == null)
            {
                Canvas canvas = CreateCanvas();
                AddTitle(canvas.transform, "SELECT YOUR WORLD");
                AddButton(canvas.transform, "FANTASY WORLD", new Vector2(0, 110), "FantasyWorld");
                AddButton(canvas.transform, "MILITARY WORLD", new Vector2(0, 35), "MilitaryWorld");
                AddButton(canvas.transform, "SURVIVAL WORLD", new Vector2(0, -40), "SurvivalWorld");
                AddButton(canvas.transform, "CITY WORLD", new Vector2(0, -115), "CityWorld");
                AddButton(canvas.transform, "BACK TO MENU", new Vector2(0, -190), "MainMenu");
            }
            EnsureEventSystem();
            return;
        }

        if (scene.name.EndsWith("World"))
            EnsureWorldVisible(scene);
    }

    private static void CreateMenu(string title, string buttonText, string nextScene)
    {
        Canvas canvas = CreateCanvas();
        AddTitle(canvas.transform, title);
        AddButton(canvas.transform, buttonText, new Vector2(0, -40), nextScene);
        AddLabel(canvas.transform, "Offline adventure  |  Android", new Vector2(0, -105));
        EnsureEventSystem();
    }

    private static Canvas CreateCanvas()
    {
        GameObject root = new GameObject("Runtime Recovery Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        return canvas;
    }

    private static void AddTitle(Transform parent, string value)
    {
        AddLabel(parent, value, new Vector2(0, 150), 58);
    }

    private static void AddLabel(Transform parent, string value, Vector2 position, int size = 30)
    {
        GameObject go = new GameObject(value + " Label", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(1000, 100);
        rect.anchoredPosition = position;
        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = value;
    }

    private static void AddButton(Transform parent, string label, Vector2 position, string scene)
    {
        GameObject go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(620, 78);
        rect.anchoredPosition = position;
        go.GetComponent<Image>().color = new Color(0.08f, 0.22f, 0.38f, 0.98f);
        Button button = go.GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            if (Application.CanStreamedLevelBeLoaded(scene))
                SceneManager.LoadScene(scene);
            else
                Debug.LogError("Scene is not included in the Android build: " + scene);
        });
        GameObject labelObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
        labelObject.transform.SetParent(go.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        Text text = labelObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 28;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = label;
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("Runtime EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static void EnsureWorldVisible(Scene scene)
    {
        if (Camera.main == null && Object.FindFirstObjectByType<Camera>() == null)
        {
            GameObject cameraObject = new GameObject("Recovery Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 7, -10);
            cameraObject.transform.rotation = Quaternion.Euler(25, 0, 0);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.12f, 0.18f, 0.25f);
            camera.fieldOfView = 60;
        }

        if (Object.FindFirstObjectByType<Light>() == null)
        {
            GameObject lightObject = new GameObject("Recovery Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);
        }

        bool hasGround =
            GameObject.Find(scene.name + " Ground") != null ||
            GameObject.Find("Ground") != null ||
            GameObject.Find("Recovery Ground") != null;

        if (!hasGround)
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Recovery Ground";
            ground.transform.localScale = new Vector3(8, 1, 8);
            ground.GetComponent<Renderer>().material.color = new Color(0.22f, 0.36f, 0.24f);
        }

        bool hasPlayer =
            Object.FindFirstObjectByType<PlayerMotor>() != null ||
            GameObject.Find("Player") != null ||
            GameObject.Find("Recovery Player") != null;

        if (!hasPlayer)
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Recovery Player";
            player.transform.position = new Vector3(0, 1, 0);
            player.GetComponent<Renderer>().material.color = new Color(0.2f, 0.55f, 0.9f);
        }
    }
}