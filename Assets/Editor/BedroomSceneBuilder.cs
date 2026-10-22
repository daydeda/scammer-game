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
        BuildFurniture(world, out var phone, out var computer, out var seat);

        var player = Player(world, new Vector3(-0.5f, 0f, -1f), 0f, out var cameraRig);
        var hud = BuildHud();

        var director = new GameObject("Director").AddComponent<BedroomDirector>();
        var so = new SerializedObject(director);
        Bind(so, "player", player);
        Bind(so, "cameraRig", cameraRig);
        Bind(so, "phone", phone);
        Bind(so, "computer", computer);
        Bind(so, "seat", seat);
        Bind(so, "pickerView", Spot("PickerView", world, new Vector3(-0.3f, 1.5f, 2.2f), new Vector3(-0.5f, 0.45f, -1f)));
        Bind(so, "monitorView", Spot("MonitorView", world, new Vector3(2.2f, 1.55f, 0.9f), new Vector3(2.2f, 1.05f, 2.7f)));
        so.ApplyModifiedPropertiesWithoutUndo();

        SaveScene(scene, ScenePath, "Assets/Scenes/MainMenu.unity");
    }

    static void BuildRoom(Transform world)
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

    static void Wall(Transform room, string model, Vector3 position, float yaw)
    {
        Prop(Furniture + model + ".fbx", room, position, yaw, S, "Wall");
    }

    static void BuildFurniture(Transform world, out Interactable phone, out Interactable computer, out Transform seat)
    {
        var props = new GameObject("Furniture").transform;
        props.SetParent(world, false);

        // Bed against the west wall with a bedside table; the phone buzzes on the table.
        Prop(Furniture + "bedSingle.fbx", props, new Vector3(-3.3f, 0f, 1.7f), 0f, S);
        Prop(Furniture + "sideTableDrawers.fbx", props, new Vector3(-3.4f, 0f, -0.15f), 90f, S);
        Prop(Furniture + "lampRoundTable.fbx", props, new Vector3(-3.5f, 0.53f, -0.35f), 0f, S);
        var phoneObject = new GameObject("Phone").transform;
        phoneObject.SetParent(props, false);
        phoneObject.localPosition = new Vector3(-3.35f, 0.53f, 0.05f);
        Block(PrimitiveType.Cube, "Body", phoneObject, new Vector3(0f, 0.01f, 0f), new Vector3(0.09f, 0.018f, 0.17f),
            ColorMaterial("PhoneBody", new Color(0.12f, 0.12f, 0.16f)), collider: false);
        Block(PrimitiveType.Cube, "Screen", phoneObject, new Vector3(0f, 0.02f, 0f), new Vector3(0.078f, 0.004f, 0.15f),
            ColorMaterial("PhoneScreen", new Color(0.55f, 0.75f, 1f), unlit: true), collider: false);
        phone = MakeInteractable(phoneObject.gameObject, "ดู|โทรศัพท์", 1.7f, 0.6f);

        // Desk with the computer by the north wall, chair in front of it.
        Prop(Furniture + "desk.fbx", props, new Vector3(2.2f, 0f, 2.5f), 180f, S);
        Prop(Furniture + "computerScreen.fbx", props, new Vector3(2.2f, 0.77f, 2.7f), 0f, S);
        Prop(Furniture + "computerKeyboard.fbx", props, new Vector3(2.2f, 0.77f, 2.35f), 0f, S);
        Prop(Furniture + "computerMouse.fbx", props, new Vector3(2.65f, 0.77f, 2.35f), 0f, S);
        // The chair model's backrest is on its +z side, so it needs a 180 turn to face the desk.
        var chair = Prop(Furniture + "chairDesk.fbx", props, new Vector3(2.2f, 0f, 1.75f), 180f, S);
        computer = MakeInteractable(chair, "ใช้|คอมพิวเตอร์", 1.5f, 1.6f);
        seat = Spot("Seat", props, new Vector3(2.2f, 0.3f, 1.85f), null, 0f);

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
