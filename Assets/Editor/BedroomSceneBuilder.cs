using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UiKit;
using static WorldKit;

/// <summary>
/// Generates Assets/Scenes/Bedroom.unity: the player's bedroom in real life (Kenney Furniture Kit).
/// The room spans x -4..4 and z -3..3 (north = +z); walls and roof are solid so the camera stays inside.
/// Run it from Tools > Cyberbullying Game > Build Bedroom Scene.
/// </summary>
static class BedroomSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Bedroom.unity";
    const string Furniture = Kenney + "Furniture/";
    const float S = 0.2f; // Furniture Kit units -> metres; one wall or floor piece is 2 m.

    [MenuItem("Tools/Cyberbullying Game/Build Bedroom Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = NewWorldScene(new Color(1f, 0.92f, 0.8f), 1.3f, new Vector3(40f, -150f, 0f));
        var world = new GameObject("Bedroom").transform;

        BuildRoom(world);
        BuildFurniture(world, out var phone, out var phonePickup, out var computer, out var bed, out var boardUse, out var footprint);

        var player = FirstPersonPlayer(world, new Vector3(-0.5f, 0f, -1f), 0f);
        BuildHud();

        var director = new GameObject("Director").AddComponent<BedroomDirector>();
        var so = new SerializedObject(director);
        Bind(so, "player", player);
        Bind(so, "phone", phone);
        Bind(so, "phonePickup", phonePickup);
        Bind(so, "computer", computer);
        Bind(so, "bed", bed);
        Bind(so, "boardUse", boardUse);
        Bind(so, "board", footprint);
        Bind(so, "monitorView", Spot("MonitorView", world, new Vector3(2.2f, 1.55f, 0.9f), new Vector3(2.2f, 1.05f, 2.7f)));
        Bind(so, "boardView", Spot("BoardView", world, new Vector3(-2.0f, 1.7f, 0.6f), new Vector3(-3.0f, 1.6f, 2.9f)));
        so.ApplyModifiedPropertiesWithoutUndo();

        SaveScene(scene, ScenePath, "Assets/Scenes/MainMenu.unity");
    }

    internal static void BuildRoom(Transform world)
    {
        var room = new GameObject("Room").transform;
        room.SetParent(world, false);

        for (int x = 0; x < 4; x++)
            for (int z = 0; z < 3; z++)
                Prop(Furniture + "floorFull.fbx", room, new Vector3(-3f + x * 2f, -0.1f, -2f + z * 2f), 0f, S, "Floor");

        // North wall (window), south wall (door), west and east walls. Each wall's forward points into the room.
        for (int i = 0; i < 4; i++)
        {
            float x = -3f + i * 2f;
            Wall(room, i == 1 ? "wallWindow" : "wall", new Vector3(x, 0f, 3f), 180f);
            Wall(room, i == 2 ? "wallDoorway" : "wall", new Vector3(x, 0f, -3f), 0f);
        }
        for (int i = 0; i < 3; i++)
        {
            float z = -2f + i * 2f;
            Wall(room, "wall", new Vector3(-4f, 0f, z), 90f);
            Wall(room, i == 2 ? "wallWindow" : "wall", new Vector3(4f, 0f, z), 270f);
        }

        // A closed door in the south doorway (the frame and leaf come as one model).
        Prop(Furniture + "doorway.fbx", room, new Vector3(1f, 0f, -3f), 0f, S, "Door");

        // Flat roof, 2.6 m up. Walls and roof are solid, so the camera stays inside the room.
        Block(PrimitiveType.Cube, "Roof", room, new Vector3(0f, 2.63f, 0f), new Vector3(8.4f, 0.1f, 6.4f),
            ColorMaterial("Roof", new Color(0.93f, 0.9f, 0.84f)));

        // Keep the player in the room for now: nothing to do outside, and the cutaway room has no roof.
        Barrier(room, new Vector3(1f, 1.5f, -3f), new Vector3(2.2f, 3f, 0.4f));

        // Grass outside the windows and door.
        Block(PrimitiveType.Plane, "Garden", room, new Vector3(0f, -0.12f, 0f), new Vector3(6f, 1f, 6f),
            ColorMaterial("Grass", new Color(0.45f, 0.72f, 0.38f)));
    }

    static void Lamp(Transform parent, string name, Vector3 position, Color color, float intensity, float range)
    {
        var light = new GameObject(name).AddComponent<Light>();
        light.transform.SetParent(parent, false);
        light.transform.localPosition = position;
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = name.Contains("Shadow") ? LightShadows.Soft : LightShadows.None;
        light.enabled = false;
    }

    static void Wall(Transform room, string model, Vector3 position, float yaw)
    {
        Prop(Furniture + model + ".fbx", room, position, yaw, S, "Wall");
    }

    internal static void BuildFurniture(Transform world, out Interactable phone, out PhonePickup pickup, out Interactable computer, out Interactable bed, out Interactable boardUse, out FootprintBoard footprint)
    {
        var props = new GameObject("Furniture").transform;
        props.SetParent(world, false);

        // Bed against the west wall with a bedside table; the phone buzzes on the table.
        var bedObject = Prop(Furniture + "bedSingle.fbx", props, new Vector3(-3.3f, 0f, 1.7f), 0f, S);
        bed = MakeInteractable(bedObject, "ไปนอน", 2.4f, 1.3f);
        Prop(Furniture + "sideTableDrawers.fbx", props, new Vector3(-3.4f, 0f, -0.15f), 90f, S);
        const float tableTop = 0.77f;
        Prop(Furniture + "lampRoundTable.fbx", props, new Vector3(-3.5f, tableTop, -0.35f), 0f, S);
        // Lamps: Atmosphere switches lights named "Lamp…" on in the evening; "Shadow" ones cast soft shadows.
        Lamp(props, "Lamp Shadow Bedside", new Vector3(-3.35f, tableTop + 0.32f, -0.3f), new Color(1f, 0.78f, 0.52f), 2.2f, 5f);
        Lamp(props, "Lamp Floor", new Vector3(-3.4f, 1.45f, -2.5f), new Color(1f, 0.8f, 0.58f), 1.4f, 4f);
        Lamp(props, "Lamp Monitor", new Vector3(2.2f, 1.1f, 2.35f), new Color(0.65f, 0.8f, 1f), 0.7f, 2.4f);
        var phoneObject = new GameObject("Phone").transform;
        phoneObject.SetParent(props, false);
        phoneObject.localPosition = new Vector3(-3.35f, tableTop, 0.05f);
        // Placeholder phone: a thin box. Swap the Model's children for the real asset (screen up, top of the phone toward +Z).
        var model = new GameObject("Model").transform;
        model.SetParent(phoneObject, false);
        Block(PrimitiveType.Cube, "Body", model, new Vector3(0f, 0.01f, 0f), new Vector3(0.09f, 0.018f, 0.17f),
            ColorMaterial("PhoneBody", new Color(0.12f, 0.12f, 0.16f)), collider: false);
        Block(PrimitiveType.Cube, "Screen", model, new Vector3(0f, 0.02f, 0f), new Vector3(0.078f, 0.004f, 0.15f),
            ColorMaterial("PhoneScreen", new Color(0.55f, 0.75f, 1f), unlit: true), collider: false);
        phone = MakeInteractable(phoneObject.gameObject, "ดู|โทรศัพท์", 1.7f, 0.6f);
        pickup = phoneObject.gameObject.AddComponent<PhonePickup>();
        var pickupSo = new SerializedObject(pickup);
        Bind(pickupSo, "model", model);
        pickupSo.ApplyModifiedPropertiesWithoutUndo();

        // Desk with the computer by the north wall, chair in front of it.
        // A desk with real legroom (the kit's desk has a solid front): top, four legs and a drawer block on the right.
        // The seat of the chair slides in under the left half.
        var wood = ColorMaterial("DeskWood", new Color(0.66f, 0.5f, 0.36f));
        var woodDark = ColorMaterial("DeskWoodDark", new Color(0.52f, 0.39f, 0.28f));
        var desk = new GameObject("Desk").transform;
        desk.SetParent(props, false);
        desk.localPosition = new Vector3(2.2f, 0f, 2.5f);
        Block(PrimitiveType.Cube, "Top", desk, new Vector3(0f, 0.75f, 0f), new Vector3(1.5f, 0.04f, 0.76f), wood);
        foreach (var lx in new[] { -0.7f, 0.7f })
            foreach (var lz in new[] { -0.33f, 0.33f })
                Block(PrimitiveType.Cube, "Leg", desk, new Vector3(lx, 0.365f, lz), new Vector3(0.05f, 0.73f, 0.05f), woodDark);
        Block(PrimitiveType.Cube, "Drawers", desk, new Vector3(0.45f, 0.38f, 0f), new Vector3(0.5f, 0.7f, 0.66f), wood);
        foreach (var dy in new[] { 0.14f, 0.38f, 0.62f })
            Block(PrimitiveType.Cube, "Drawer", desk, new Vector3(0.45f, dy, -0.335f), new Vector3(0.44f, 0.2f, 0.01f), woodDark, collider: false);
        Block(PrimitiveType.Cube, "Back", desk, new Vector3(-0.2f, 0.45f, 0.34f), new Vector3(0.9f, 0.5f, 0.02f), woodDark, collider: false);
        Prop(Furniture + "computerScreen.fbx", props, new Vector3(2.2f, 0.77f, 2.7f), 0f, S);
        Prop(Furniture + "computerKeyboard.fbx", props, new Vector3(2.2f, 0.77f, 2.35f), 0f, S);
        Prop(Furniture + "computerMouse.fbx", props, new Vector3(2.65f, 0.77f, 2.35f), 0f, S);
        // The chair model's backrest is on its +z side, so it needs a 180 turn to face the desk.
        var chair = Prop(Furniture + "chairDesk.fbx", props, new Vector3(1.9f, 0f, 1.75f), 170f, S);
        computer = MakeInteractable(chair, "ใช้|คอมพิวเตอร์", 1.5f, 1.6f);

        // The footprint board (กระดานร่องรอย) above the bed: every detail the player reveals gets pinned here.
        var boardRoot = new GameObject("FootprintBoard").transform;
        boardRoot.SetParent(props, false);
        boardRoot.localPosition = new Vector3(-3.0f, 1.6f, 2.9f);
        Block(PrimitiveType.Cube, "Frame", boardRoot, Vector3.zero, new Vector3(1.7f, 1.1f, 0.05f), ColorMaterial("BoardFrame", new Color(0.45f, 0.3f, 0.18f)), collider: false);
        Block(PrimitiveType.Cube, "Cork", boardRoot, new Vector3(0f, 0f, -0.03f), new Vector3(1.58f, 0.98f, 0.02f), ColorMaterial("Cork", new Color(0.78f, 0.58f, 0.36f)), collider: false);
        var surface = Spot("Surface", boardRoot, new Vector3(0f, 0f, -0.04f), null, 0f);
        footprint = boardRoot.gameObject.AddComponent<FootprintBoard>();
        var boardSo = new SerializedObject(footprint);
        Bind(boardSo, "surface", surface);
        Bind(boardSo, "paper", ColorMaterial("Paper", Color.white));
        boardSo.ApplyModifiedPropertiesWithoutUndo();
        var boardSpot = new GameObject("BoardUse").transform;
        boardSpot.SetParent(props, false);
        boardSpot.localPosition = new Vector3(-2.3f, 0f, 2.3f);
        boardUse = MakeInteractable(boardSpot.gameObject, "ดูกระดานร่องรอย", 1.7f, 1.7f);

        Prop(Furniture + "bookcaseOpen.fbx", props, new Vector3(3.7f, 0f, -1.2f), 270f, S);
        Prop(Furniture + "books.fbx", props, new Vector3(2.9f, 0.77f, 2.65f), 0f, S);
        Prop(Furniture + "rugRounded.fbx", props, new Vector3(-0.3f, 0f, 0.2f), 0f, S);
        Prop(Furniture + "loungeChairRelax.fbx", props, new Vector3(-2.7f, 0f, -2.2f), 45f, S);
        Prop(Furniture + "lampRoundFloor.fbx", props, new Vector3(-3.5f, 0f, -2.6f), 0f, S);
        Prop(Furniture + "pottedPlant.fbx", props, new Vector3(3.5f, 0f, -2.5f), 0f, S);
        Prop(Furniture + "speaker.fbx", props, new Vector3(1.1f, 0f, 2.7f), 180f, S);
        Prop(Furniture + "cardboardBoxClosed.fbx", props, new Vector3(3.5f, 0f, 0.6f), 20f, S);
    }
}
