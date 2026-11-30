using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UiKit;

/// <summary>
/// Shared helpers for generating the 3D scenes: lighting, Kenney props, characters, the player rig, the orbit camera
/// and the HUD (objective, prompt, dialogue, phone, notice, character picker, touch joystick, fade).
/// </summary>
static class WorldKit
{
    public const string Kenney = "Assets/ThirdParty/Kenney/";
    public const float CharacterScale = 2f;

    const string AnimatorPath = "Assets/Art/Characters/KenneyCharacter.controller";
    const string MarkerMaterialPath = "Assets/Art/Materials/Marker.mat";

    /// <summary>The looks the player can pick from in the bedroom (Mint, ภูมิ and ZeroX use others).</summary>
    // HUD colours: neutral dark glass over the 3D world, with Nova World's green (no app-style purple).
    public static readonly Color HudDark = new Color(0.06f, 0.08f, 0.07f, 0.72f);
    public static readonly Color HudInk = new Color(0.17f, 0.23f, 0.18f);
    public static readonly Color HudGreen = new Color(0.24f, 0.56f, 0.36f);
    public static readonly Color HudAccent = new Color(0.62f, 0.88f, 0.7f);

    public static readonly string[] PlayerModels = { "female-f", "male-a", "female-a", "male-e", "female-c" };

    public static string CharacterModel(string id) => Kenney + "MiniCharacters/character-" + id + ".fbx";

    // ---- Scene ----

    /// <summary>An empty scene with sun, sky and ambient light, an event system and the HUD loaded resources.</summary>
    public static Scene NewWorldScene(Color sunColor, float sunIntensity, Vector3 sunAngles)
    {
        LoadResources();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = sunColor;
        sun.intensity = sunIntensity;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.6f;
        sun.transform.rotation = Quaternion.Euler(sunAngles);
        RenderSettings.sun = sun;

        RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.78f, 0.82f, 0.95f);
        RenderSettings.ambientEquatorColor = new Color(0.62f, 0.6f, 0.68f);
        RenderSettings.ambientGroundColor = new Color(0.36f, 0.32f, 0.36f);

        NewEventSystem();
        return scene;
    }

    // ---- Props ----

    /// <summary>
    /// Places a Kenney model with its footprint centred on <paramref name="position"/> and its bottom on the ground,
    /// so every kit can be positioned the same way whatever its pivot.
    /// </summary>
    public static GameObject Prop(string path, Transform parent, Vector3 position, float yaw = 0f, float scale = 1f, string name = null)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) throw new System.ArgumentException("Missing model " + path);

        var holder = new GameObject(name ?? prefab.name).transform;
        var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, holder);
        model.transform.localScale = Vector3.one * scale;
        var bounds = WorldBounds(model);
        model.transform.localPosition = new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z);

        holder.SetParent(parent, false);
        holder.localPosition = position;
        holder.localRotation = Quaternion.Euler(0f, yaw, 0f);
        SetStatic(holder.gameObject);
        return holder.gameObject;
    }

    /// <summary>Places a Kenney model by its own pivot (for modular kits whose pieces snap to a grid).</summary>
    public static GameObject Piece(string path, Transform parent, Vector3 position, float yaw, float scale)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) throw new System.ArgumentException("Missing model " + path);
        var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        model.transform.localPosition = position;
        model.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        model.transform.localScale = Vector3.one * scale;
        SetStatic(model);
        return model;
    }

    public static Bounds WorldBounds(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<Renderer>();
        var bounds = renderers[0].bounds;
        foreach (var r in renderers) bounds.Encapsulate(r.bounds);
        return bounds;
    }

    public static Material ColorMaterial(string name, Color color, bool unlit = false)
    {
        string path = "Assets/Art/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            System.IO.Directory.CreateDirectory("Assets/Art/Materials");
            material = new Material(Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        if (!unlit) material.SetFloat("_Smoothness", 0.15f);
        EditorUtility.SetDirty(material);
        return material;
    }

    /// <summary>A primitive (box, plane…) with a flat colour, e.g. the ground or a phone.</summary>
    public static GameObject Block(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool collider = true)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    /// <summary>An invisible wall that keeps the player inside the play area.</summary>
    public static void Barrier(Transform parent, Vector3 center, Vector3 size)
    {
        var go = new GameObject("Barrier", typeof(BoxCollider));
        go.layer = 2; // Ignore Raycast: blocks the player but not the camera
        go.transform.SetParent(parent, false);
        go.transform.localPosition = center;
        go.GetComponent<BoxCollider>().size = size;
    }

    // ---- Interaction ----

    /// <summary>Adds an Interactable with a bobbing gold diamond above it, disabled until a director enables it.</summary>
    public static Interactable MakeInteractable(GameObject go, string prompt, float range, float markerHeight)
    {
        var marker = Block(PrimitiveType.Cube, "Marker", go.transform, Vector3.up * markerHeight, Vector3.one * 0.22f,
            ColorMaterial("Marker", Gold, unlit: true), collider: false);
        marker.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
        marker.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        marker.SetActive(false);

        var interactable = go.AddComponent<Interactable>();
        var so = new SerializedObject(interactable);
        so.FindProperty("prompt").stringValue = prompt;
        so.FindProperty("range").floatValue = range;
        Bind(so, "marker", marker.transform);
        so.ApplyModifiedPropertiesWithoutUndo();
        interactable.enabled = false;
        return interactable;
    }

    // ---- Characters ----

    /// <summary>A Kenney mini character with the shared animator (idle/walk/sprint blend, sit, wave).</summary>
    public static GameObject Character(string modelId, string name, Transform parent, Vector3 position, float yaw)
    {
        var root = new GameObject(name).transform;
        root.SetParent(parent, false);
        root.localPosition = position;
        root.localRotation = Quaternion.Euler(0f, yaw, 0f);
        AddModel(modelId, root);
        return root.gameObject;
    }

    static GameObject AddModel(string modelId, Transform root)
    {
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModel(modelId)), root);
        model.transform.localScale = Vector3.one * CharacterScale;
        var animator = model.GetComponent<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();
        animator.runtimeAnimatorController = CharacterAnimator();
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        return model;
    }

    /// <summary>A character other players can bump into, with a floating name tag.</summary>
    public static GameObject Npc(string modelId, string name, string tag, Transform parent, Vector3 position, float yaw)
    {
        var npc = Character(modelId, name, parent, position, yaw);
        var capsule = npc.AddComponent<CapsuleCollider>();
        capsule.center = new Vector3(0f, 0.75f, 0f);
        capsule.height = 1.5f;
        capsule.radius = 0.35f;
        NameTag(npc.transform, tag, Brand);
        return npc;
    }

    /// <summary>A world-space name tag that floats above a character's head and faces the camera.</summary>
    public static Text NameTag(Transform character, string text, Color color)
    {
        var canvasObject = new GameObject("NameTag", typeof(Canvas), typeof(Billboard));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rect = (RectTransform)canvasObject.transform;
        rect.SetParent(character, false);
        rect.sizeDelta = new Vector2(400f, 70f);
        rect.localPosition = new Vector3(0f, 1.95f, 0f);
        rect.localScale = Vector3.one * 0.006f;

        var background = Box("Background", rect, Vector2.zero, new Vector2(40f + text.Length * 26f, 64f), HudDark);
        var label = Label("Name", rect, text, 36, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(400f, 64f));
        label.GetComponent<RectTransform>().SetAsLastSibling();
        return label;
    }

    /// <summary>The player: a CharacterController with every pickable look as a child (only the chosen one is active).</summary>
    public static PlayerMotor Player(Transform parent, Vector3 position, float yaw, out OrbitCamera cameraRig)
    {
        var root = Character(PlayerModels[0], "Player", parent, position, yaw);
        var first = root.transform.GetChild(0).gameObject;
        var models = new List<GameObject> { first };
        foreach (var id in PlayerModels.Skip(1))
        {
            var model = AddModel(id, root.transform);
            model.SetActive(false);
            models.Add(model);
        }

        var body = root.AddComponent<CharacterController>();
        body.center = new Vector3(0f, 0.78f, 0f);
        body.height = 1.5f;
        body.radius = 0.3f;
        body.stepOffset = 0.3f;
        foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2; // Ignore Raycast: the camera looks past the player

        var motor = root.AddComponent<PlayerMotor>();
        root.AddComponent<PlayerInteractor>();

        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(parent, false);
        var camera = cameraObject.GetComponent<Camera>();
        camera.fieldOfView = 50f;
        camera.nearClipPlane = 0.1f;
        cameraRig = cameraObject.AddComponent<OrbitCamera>();
        var cameraSo = new SerializedObject(cameraRig);
        Bind(cameraSo, "target", root.transform);
        cameraSo.FindProperty("yaw").floatValue = yaw;
        cameraSo.ApplyModifiedPropertiesWithoutUndo();

        var so = new SerializedObject(motor);
        Bind(so, "cameraTransform", cameraObject.transform);
        var list = so.FindProperty("models");
        list.arraySize = models.Count;
        for (int i = 0; i < models.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = models[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        return motor;
    }

    /// <summary>An empty marker transform, e.g. a seat or a camera view. A view looks from <paramref name="position"/> at <paramref name="lookAt"/>.</summary>
    /// <summary>The real-life player: no visible body, a camera at eye height, and the same interactor as the avatar.</summary>
    public static FirstPersonRig FirstPersonPlayer(Transform parent, Vector3 position, float yaw)
    {
        var root = new GameObject("Player");
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;
        root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        root.layer = 2; // Ignore Raycast

        var body = root.AddComponent<CharacterController>();
        body.center = new Vector3(0f, 0.85f, 0f);
        body.height = 1.7f;
        body.radius = 0.3f;
        body.stepOffset = 0.3f;
        root.AddComponent<PlayerInteractor>();

        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(parent, false);
        var camera = cameraObject.GetComponent<Camera>();
        camera.fieldOfView = 65f;
        camera.nearClipPlane = 0.05f;

        var rig = root.AddComponent<FirstPersonRig>();
        var so = new SerializedObject(rig);
        Bind(so, "cameraTransform", cameraObject.transform);
        so.ApplyModifiedPropertiesWithoutUndo();
        return rig;
    }

    public static Transform Spot(string name, Transform parent, Vector3 position, Vector3? lookAt = null, float yaw = 0f)
    {
        var spot = new GameObject(name).transform;
        spot.SetParent(parent, false);
        spot.localPosition = position;
        spot.localRotation = lookAt.HasValue ? Quaternion.LookRotation(lookAt.Value - position) : Quaternion.Euler(0f, yaw, 0f);
        return spot;
    }

    /// <summary>The shared animator controller: Move blend (Speed 0 idle, 1 walk, 2 sprint), Sit (bool) and Wave (trigger).</summary>
    public static AnimatorController CharacterAnimator()
    {
        var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorPath);
        if (existing != null) return existing;

        var clips = AssetDatabase.LoadAllAssetsAtPath(CharacterModel("female-a")).OfType<AnimationClip>()
            .Where(c => !c.name.StartsWith("__preview")).ToDictionary(c => c.name);

        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(AnimatorPath));
        var controller = AnimatorController.CreateAnimatorControllerAtPath(AnimatorPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Sit", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Wave", AnimatorControllerParameterType.Trigger);

        var machine = controller.layers[0].stateMachine;
        var move = controller.CreateBlendTreeInController("Move", out var tree, 0);
        tree.blendParameter = "Speed";
        tree.useAutomaticThresholds = false;
        tree.AddChild(clips["idle"], 0f);
        tree.AddChild(clips["walk"], 1f);
        tree.AddChild(clips["sprint"], 2f);
        machine.defaultState = move;

        var sit = machine.AddState("Sit");
        sit.motion = clips["sit"];
        var wave = machine.AddState("Wave");
        wave.motion = clips["emote-yes"];

        var toSit = move.AddTransition(sit);
        toSit.AddCondition(AnimatorConditionMode.If, 0f, "Sit");
        toSit.hasExitTime = false;
        toSit.duration = 0.15f;
        var fromSit = sit.AddTransition(move);
        fromSit.AddCondition(AnimatorConditionMode.IfNot, 0f, "Sit");
        fromSit.hasExitTime = false;
        fromSit.duration = 0.15f;

        var toWave = move.AddTransition(wave);
        toWave.AddCondition(AnimatorConditionMode.If, 0f, "Wave");
        toWave.hasExitTime = false;
        toWave.duration = 0.1f;
        var fromWave = wave.AddTransition(move);
        fromWave.hasExitTime = true;
        fromWave.exitTime = 1f;
        fromWave.duration = 0.15f;

        AssetDatabase.SaveAssets();
        return controller;
    }

    static void SetStatic(GameObject go)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.isStatic = true;
    }

    // ---- HUD ----

    /// <summary>Builds the HUD canvas and wires every reference and button of the <see cref="Hud"/> component.</summary>
    public static Hud BuildHud()
    {
        var canvas = NewCanvas("Hud", 10);
        var hud = canvas.gameObject.AddComponent<Hud>();
        var so = new SerializedObject(hud);

        var content = Stretch("Content", canvas);
        Bind(so, "content", content.gameObject.AddComponent<CanvasGroup>());

        // Dragging anywhere that isn't a button turns the camera.
        var look = Stretch("LookArea", content);
        look.gameObject.AddComponent<Image>().color = Color.clear;
        look.gameObject.AddComponent<LookArea>();

        // Objective, top-left.
        var objective = Box("Objective", content, new Vector2(330f, -64f), new Vector2(600f, 68f), HudDark);
        Anchor(objective, new Vector2(0f, 1f));
        Bind(so, "objectiveRoot", objective.gameObject);
        Bind(so, "objectiveText", Label("Text", objective, "", 28, Color.white, FontStyle.Normal, Vector2.zero, new Vector2(550f, 56f), TextAnchor.MiddleLeft));

        // Use prompt, bottom-right under the thumb: press E or tap it.
        var prompt = MakeButton("Prompt", content, "", new Vector2(-330f, 220f), new Vector2(480f, 84f), HudDark, Color.white, hud.Prompt, 30);
        Anchor((RectTransform)prompt.transform, new Vector2(1f, 0f));
        var promptLabel = prompt.GetComponentInChildren<Text>();
        promptLabel.rectTransform.offsetMin = new Vector2(80f, 0f);
        var key = Box("Key", prompt.transform, new Vector2(-180f, 0f), new Vector2(60f, 60f), Color.white);
        Label("E", key, "E", 32, HudInk, FontStyle.Bold, Vector2.zero, new Vector2(60f, 60f));
        Bind(so, "promptRoot", prompt.gameObject);
        Bind(so, "promptText", promptLabel);
        Bind(so, "promptKey", key.gameObject);

        // Touch joystick, bottom-left. It drives a virtual gamepad's left stick.
        var joystick = Rect("Joystick", content, new Vector2(240f, 240f), new Vector2(280f, 280f));
        Anchor(joystick, Vector2.zero);
        Circle("Base", joystick, Vector2.zero, 280f, new Color(1f, 1f, 1f, 0.22f));
        var knob = Circle("Knob", joystick, Vector2.zero, 130f, new Color(1f, 1f, 1f, 0.75f));
        knob.raycastTarget = true;
        var stick = knob.gameObject.AddComponent<OnScreenStick>();
        var stickSo = new SerializedObject(stick);
        stickSo.FindProperty("m_MovementRange").floatValue = 80f;
        stickSo.FindProperty("m_ControlPath").stringValue = "<Gamepad>/leftStick";
        stickSo.ApplyModifiedPropertiesWithoutUndo();
        Bind(so, "joystick", joystick.gameObject);

        BuildDialogue(content, hud, so);
        BuildPhone(content, hud, so);
        BuildNotice(content, hud, so);
        BuildPicker(content, hud, so);

        // Fade, above everything (also above the content that hides while a chapter screen is open).
        var fade = Stretch("Fade", canvas);
        var fadeImage = fade.gameObject.AddComponent<Image>();
        fadeImage.color = Background;
        Bind(so, "fade", fadeImage);
        Bind(so, "fadeText", Label("Caption", fade, "", 40, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(1200f, 80f)));

        so.ApplyModifiedPropertiesWithoutUndo();
        return hud;
    }

    static void BuildDialogue(Transform content, Hud hud, SerializedObject so)
    {
        var root = Rect("Dialogue", content, new Vector2(0f, 175f), new Vector2(1320f, 240f));
        Anchor(root, new Vector2(0.5f, 0f));
        Bind(so, "dialogueRoot", root.gameObject);

        // The whole box is a button: tap or click it to go on.
        var box = MakeButton("Box", root, "", Vector2.zero, new Vector2(1320f, 240f), HudDark, Color.white, hud.Advance);
        Object.DestroyImmediate(box.GetComponentInChildren<Text>().gameObject);

        var speaker = Rect("Speaker", root, new Vector2(-300f, 82f), new Vector2(680f, 44f));
        Bind(so, "dialogueSpeaker", Label("Name", speaker, "", 28, HudAccent, FontStyle.Bold, Vector2.zero, new Vector2(680f, 44f), TextAnchor.MiddleLeft));
        Bind(so, "dialogueText", Label("Text", root, "", 32, Color.white, FontStyle.Normal, new Vector2(0f, -18f), new Vector2(1200f, 140f), TextAnchor.UpperLeft));
        Bind(so, "dialogueNextHint", Label("Next", root, "▾", 30, new Color(1f, 1f, 1f, 0.6f), FontStyle.Normal, new Vector2(610f, -90f), new Vector2(60f, 40f)).gameObject);

        // Answers stack upwards on the right, above the box. They share one colour so none looks like the right answer.
        var buttons = so.FindProperty("choiceButtons");
        var labels = so.FindProperty("choiceLabels");
        buttons.arraySize = labels.arraySize = 4;
        for (int i = 0; i < 4; i++)
        {
            var choice = MakeButton("Choice" + i, root, "", new Vector2(380f, 205f + i * 92f), new Vector2(560f, 80f), HudDark, Color.white, null);
            UnityEventTools.AddIntPersistentListener(choice.onClick, hud.SelectChoice, i);
            buttons.GetArrayElementAtIndex(i).objectReferenceValue = choice;
            labels.GetArrayElementAtIndex(i).objectReferenceValue = choice.GetComponentInChildren<Text>();
        }
    }

    static void BuildPhone(Transform content, Hud hud, SerializedObject so)
    {
        var overlay = Overlay("Phone", content);
        Bind(so, "phoneRoot", overlay.gameObject);
        var body = Box("Body", overlay, Vector2.zero, new Vector2(540f, 920f), new Color(0.12f, 0.12f, 0.16f));
        var screen = Box("Screen", body, new Vector2(0f, -10f), new Vector2(500f, 860f), Secondary);
        var header = Box("Header", screen, new Vector2(0f, 380f), new Vector2(500f, 100f), Brand);
        Circle("Avatar", header, new Vector2(-190f, 0f), 64f, Gold);
        Bind(so, "phoneContact", Label("Contact", header, "", 32, Color.white, FontStyle.Bold, new Vector2(30f, 0f), new Vector2(340f, 60f), TextAnchor.MiddleLeft));

        var bubbles = so.FindProperty("phoneBubbles");
        var texts = so.FindProperty("phoneBubbleTexts");
        bubbles.arraySize = texts.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            var bubble = Box("Bubble" + i, screen, new Vector2(-20f, 240f - i * 150f), new Vector2(420f, 130f), Color.white);
            bubbles.GetArrayElementAtIndex(i).objectReferenceValue = bubble.gameObject;
            texts.GetArrayElementAtIndex(i).objectReferenceValue =
                Label("Text", bubble, "", 28, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(380f, 110f), TextAnchor.MiddleLeft);
        }
        Bind(so, "phoneTyping", Label("Typing", screen, "กำลัง|พิมพ์…", 24, MutedText, FontStyle.Normal, new Vector2(-110f, -200f), new Vector2(240f, 40f), TextAnchor.MiddleLeft).gameObject);

        var reply = MakeButton("Reply", screen, "", new Vector2(0f, -350f), new Vector2(440f, 84f), Brand, Color.white, hud.Advance);
        Bind(so, "phoneReply", reply);
        Bind(so, "phoneReplyText", reply.GetComponentInChildren<Text>());
    }

    static void BuildNotice(Transform content, Hud hud, SerializedObject so)
    {
        var overlay = Overlay("Notice", content);
        Bind(so, "noticeRoot", overlay.gameObject);
        var card = Box("Card", overlay, Vector2.zero, new Vector2(820f, 460f), Color.white);
        Bind(so, "noticeTitle", Label("Title", card, "", 40, HudInk, FontStyle.Bold, new Vector2(0f, 150f), new Vector2(740f, 60f)));
        Bind(so, "noticeBody", Label("Body", card, "", 30, HudInk, FontStyle.Normal, new Vector2(0f, 20f), new Vector2(720f, 170f)));
        var button = MakeButton("Button", card, "", new Vector2(0f, -150f), new Vector2(420f, 84f), HudGreen, Color.white, hud.Advance);
        Bind(so, "noticeButtonText", button.GetComponentInChildren<Text>());
    }

    static void BuildPicker(Transform content, Hud hud, SerializedObject so)
    {
        var root = Rect("Picker", content, new Vector2(0f, 220f), new Vector2(900f, 320f));
        Anchor(root, new Vector2(0.5f, 0f));
        Bind(so, "pickerRoot", root.gameObject);
        var title = Box("Title", root, new Vector2(0f, 100f), new Vector2(640f, 90f), HudDark);
        Label("Text", title, "เลือก|ตัว|ละคร|ของ|คุณ", 40, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(600f, 80f));
        MakeButton("Previous", root, "<", new Vector2(-340f, -40f), new Vector2(130f, 100f), Color.white, HudInk, hud.PickerPrevious, 48);
        MakeButton("Confirm", root, "เลือก|ตัว|นี้", new Vector2(0f, -40f), new Vector2(440f, 100f), HudGreen, Color.white, hud.PickerConfirm, 34);
        MakeButton("Next", root, ">", new Vector2(340f, -40f), new Vector2(130f, 100f), Color.white, HudInk, hud.PickerNext, 48);
    }

    /// <summary>Anchors a rect to a screen corner or edge so it stays there on any aspect ratio.</summary>
    static void Anchor(RectTransform rect, Vector2 anchor)
    {
        var position = rect.anchoredPosition;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
    }
}
