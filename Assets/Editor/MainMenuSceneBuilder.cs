using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using static UiKit;
using static WorldKit;

/// <summary>
/// Generates Assets/Scenes/MainMenu.unity: the bedroom (the same room as the game) at golden hour, the monitor
/// showing Nova World, and a camera that drifts between two views behind the menu. The menu itself is built at
/// runtime by <see cref="MainMenuDirector"/>. Run Tools > Cyberbullying Game > Build Main Menu Scene.
/// </summary>
static class MainMenuSceneBuilder
{
    const string ScenePath = "Assets/Scenes/MainMenu.unity";

    [MenuItem("Tools/Cyberbullying Game/Build Main Menu Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = NewWorldScene(new Color(1f, 0.7f, 0.45f), 1.2f, new Vector3(12f, -160f, 0f));
        var world = new GameObject("Bedroom").transform;
        BedroomSceneBuilder.BuildRoom(world);
        BedroomSceneBuilder.BuildFurniture(world, out _, out _, out _, out _, out _, out _);

        // Nothing to use here: drop the interaction parts the room builder adds.
        foreach (var interactable in world.GetComponentsInChildren<Interactable>(true))
        {
            var marker = new SerializedObject(interactable).FindProperty("marker").objectReferenceValue as Transform;
            if (marker != null) Object.DestroyImmediate(marker.gameObject);
            Object.DestroyImmediate(interactable);
        }
        foreach (var c in world.GetComponentsInChildren<PhonePickup>(true)) Object.DestroyImmediate(c);
        foreach (var c in world.GetComponentsInChildren<FootprintBoard>(true)) Object.DestroyImmediate(c);
        Notes(world);
        MonitorScreen(world);

        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.GetComponent<Camera>();
        camera.fieldOfView = 50f;
        camera.nearClipPlane = 0.05f;
        var data = cameraObject.AddComponent<UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;

        // Both views keep the desk and monitor on the right side of the frame (the menu text is on the left).
        var viewA = Spot("ViewA", world, new Vector3(-1.2f, 1.45f, -2.3f), new Vector3(0.25f, 1.2f, 2.5f));
        var viewB = Spot("ViewB", world, new Vector3(-0.4f, 1.4f, -1.6f), new Vector3(0.7f, 1.2f, 2.3f));
        cameraObject.transform.SetPositionAndRotation(viewA.position, viewA.rotation);

        var director = new GameObject("Director").AddComponent<MainMenuDirector>();
        var so = new SerializedObject(director);
        Bind(so, "cameraTransform", cameraObject.transform);
        Bind(so, "viewA", viewA);
        Bind(so, "viewB", viewB);
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, ScenePath);
        // The menu must stay the first scene in the build.
        var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log("Built " + ScenePath);
    }

    /// <summary>A few paper notes on the corkboard, so the board isn't empty behind the menu.</summary>
    static void Notes(Transform world)
    {
        var board = world.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Surface");
        if (board == null) return;
        var colors = new[] { new Color(1f, 0.93f, 0.55f), new Color(0.75f, 0.88f, 1f), new Color(1f, 0.55f, 0.5f), new Color(1f, 0.93f, 0.55f), new Color(1f, 0.72f, 0.45f) };
        var spots = new[] { new Vector2(-0.5f, 0.22f), new Vector2(-0.1f, 0.25f), new Vector2(0.4f, 0.2f), new Vector2(-0.3f, -0.18f), new Vector2(0.15f, -0.2f) };
        for (int i = 0; i < spots.Length; i++)
        {
            var note = Block(PrimitiveType.Cube, "Note" + i, board, new Vector3(spots[i].x, spots[i].y, -0.03f), new Vector3(0.3f, 0.24f, 0.01f),
                ColorMaterial("MenuNote" + i, colors[i]), collider: false);
            note.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(i * 12.9898f) * 8f);
        }
    }

    /// <summary>The computer shows the Nova World title screen (a world-space canvas on the monitor's face).</summary>
    static void MonitorScreen(Transform world)
    {
        var monitor = world.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "computerScreen");
        if (monitor == null) return;
        var bounds = WorldBounds(monitor.gameObject);
        var canvasObject = new GameObject("MonitorScreen", typeof(Canvas));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rect = (RectTransform)canvasObject.transform;
        rect.SetParent(world, false);
        const float pixels = 1000f;
        // The monitor leans back about 8 degrees, so the glass is a tilted plane: measured by ray casts,
        // its face is at z = 2.677 at y 0.95 and 2.726 at y 1.30 (for the monitor at z 2.7).
        float w = bounds.size.x * 0.82f, h = bounds.size.y * 0.66f;
        rect.sizeDelta = new Vector2(w * pixels, h * pixels);
        rect.localScale = Vector3.one / pixels;
        float cy = bounds.center.y + 0.09f;
        float faceZ = (bounds.center.z - 2.7f) + 2.677f + (cy - 0.95f) * 0.14f;
        rect.position = new Vector3(bounds.center.x, cy, faceZ - 0.006f);
        rect.rotation = Quaternion.Euler(8f, 0f, 0f);
        Box("Glow", rect, Vector2.zero, rect.sizeDelta, new Color(0.18f, 0.42f, 0.28f));
        Label("Logo", rect, "NOVA WORLD", Mathf.RoundToInt(h * pixels * 0.22f), Color.white, FontStyle.Bold, new Vector2(0f, h * pixels * 0.08f), new Vector2(w * pixels, h * pixels * 0.4f));
        Label("Press", rect, "กดเพื่อเริ่ม", Mathf.RoundToInt(h * pixels * 0.1f), new Color(1f, 0.85f, 0.55f), FontStyle.Normal, new Vector2(0f, -h * pixels * 0.25f), new Vector2(w * pixels, h * pixels * 0.2f));
    }
}
