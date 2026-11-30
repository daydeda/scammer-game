using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static UiKit;
using static WorldKit;

/// <summary>
/// Generates Assets/Scenes/NovaWorld.unity: the online game's town plaza (Kenney Fantasy Town + Nature kits).
/// The player enters through the gate in the south, Mint and ภูมิ wait at the fountain in the middle,
/// other players stroll around, and ZeroX stands by a stall (not interactive yet).
/// Run it from Tools > Cyberbullying Game > Build Nova World Scene.
/// </summary>
static class NovaWorldSceneBuilder
{
    const string ScenePath = "Assets/Scenes/NovaWorld.unity";
    const string Town = Kenney + "FantasyTown/";
    const string Nature = Kenney + "Nature/";
    const float T = 2f;        // Fantasy Town units -> metres (one tile is 2 m)
    const float Half = 20f;    // the plaza spans -20..20 on x and z

    [MenuItem("Tools/Cyberbullying Game/Build Nova World Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = NewWorldScene(new Color(1f, 0.96f, 0.88f), 1.4f, new Vector3(45f, -35f, 0f));
        var world = new GameObject("NovaWorld").transform;

        BuildGround(world);
        BuildLandmarks(world);
        BuildHouses(world);
        BuildNature(world);

        var player = Player(world, new Vector3(0f, 0f, -9.5f), 0f, out var cameraRig);
        var playerTag = NameTag(player.transform, "player", Gold);
        playerTag.canvas.transform.localScale *= 0.6f; // it sits right in front of the camera

        var people = new GameObject("People").transform;
        people.SetParent(world, false);
        var mint = Npc("female-b", "Mint", "มิ้นท์", people, new Vector3(-1.2f, 0f, -4.6f), 160f);
        var phum = Npc("male-f", "Phum", "ภูมิ", people, new Vector3(1.0f, 0f, -4.9f), 200f);
        var mintTalk = MakeInteractable(mint, "คุย|กับ|มิ้นท์", 2.4f, 2.45f);
        var zerox = Npc("male-d", "ZeroX", "ZeroX", people, new Vector3(-12.5f, 0f, 9f), 120f);
        Wanderers(people);

        // Players who walk up to you during the story. Hidden until the director calls them over.
        var visitors = new[]
        {
            Visitor("female-a", "Fon", "Fon_2/3", people), Visitor("male-a", "Kai", "Kai_Gamer", people),
            Visitor("male-c", "Admin", "NovaW0rld_Admin", people), Visitor("male-e", "EventBot", "NovaW0rld_Event", people),
        };

        BuildHud();

        var director = new GameObject("Director").AddComponent<NovaWorldDirector>();
        var so = new SerializedObject(director);
        Bind(so, "player", player);
        Bind(so, "cameraRig", cameraRig);
        Bind(so, "pickerView", Spot("PickerView", world, new Vector3(0.4f, 1.5f, -7.4f), new Vector3(0f, 0.8f, -9.5f)));
        Bind(so, "playerNameTag", playerTag);
        Bind(so, "mint", mintTalk);
        Bind(so, "mintBody", mint.transform);
        Bind(so, "phumBody", phum.transform);
        Bind(so, "fonBody", visitors[0]);
        Bind(so, "kaiBody", visitors[1]);
        Bind(so, "adminBody", visitors[2]);
        Bind(so, "eventBody", visitors[3]);
        Bind(so, "zeroxBody", zerox.transform);
        so.ApplyModifiedPropertiesWithoutUndo();

        SaveScene(scene, ScenePath, "Assets/Scenes/Bedroom.unity");
    }

    static void BuildGround(Transform world)
    {
        var ground = new GameObject("Ground").transform;
        ground.SetParent(world, false);
        Block(PrimitiveType.Plane, "Grass", ground, Vector3.zero, new Vector3(12f, 1f, 12f),
            ColorMaterial("NovaGrass", new Color(0.42f, 0.74f, 0.42f)));

        // Paved square around the fountain, and four roads out of it.
        for (int x = -4; x <= 4; x++)
            for (int z = -4; z <= 4; z++)
                Piece(Town + "road.fbx", ground, new Vector3(x * T, 0.001f, z * T), 0f, T);
        for (int i = 5; i <= 9; i++)
        {
            Piece(Town + "road.fbx", ground, new Vector3(0f, 0.001f, -i * T), 0f, T);
            Piece(Town + "road.fbx", ground, new Vector3(0f, 0.001f, i * T), 0f, T);
            Piece(Town + "road.fbx", ground, new Vector3(-i * T, 0.001f, 0f), 0f, T);
            Piece(Town + "road.fbx", ground, new Vector3(i * T, 0.001f, 0f), 0f, T);
        }

        Barrier(ground, new Vector3(0f, 2f, Half), new Vector3(2f * Half, 4f, 1f));
        Barrier(ground, new Vector3(0f, 2f, -Half), new Vector3(2f * Half, 4f, 1f));
        Barrier(ground, new Vector3(Half, 2f, 0f), new Vector3(1f, 4f, 2f * Half));
        Barrier(ground, new Vector3(-Half, 2f, 0f), new Vector3(1f, 4f, 2f * Half));
    }

    static void BuildLandmarks(Transform world)
    {
        var landmarks = new GameObject("Landmarks").transform;
        landmarks.SetParent(world, false);

        Prop(Town + "fountain-round-detail.fbx", landmarks, Vector3.zero, 0f, 2.6f, "Fountain");

        // The gate the player walks in through: two pillars holding up the game's name.
        Prop(Town + "pillar-stone.fbx", landmarks, new Vector3(-2.6f, 0f, -17f), 0f, 4.2f, "GatePillar");
        Prop(Town + "pillar-stone.fbx", landmarks, new Vector3(2.6f, 0f, -17f), 0f, 4.2f, "GatePillar");
        var sign = new GameObject("Sign", typeof(Canvas)).GetComponent<RectTransform>();
        sign.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        sign.SetParent(landmarks, false);
        sign.sizeDelta = new Vector2(900f, 160f);
        sign.localPosition = new Vector3(0f, 3.9f, -17.4f);
        sign.localScale = Vector3.one * 0.0075f;
        Box("Board", sign, Vector2.zero, new Vector2(820f, 150f), Brand);
        Label("Title", sign, "NOVA WORLD", 110, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(900f, 150f));

        // Market stalls around the square.
        Prop(Town + "stall-red.fbx", landmarks, new Vector3(-7f, 0f, 6.5f), 135f, T);
        Prop(Town + "stall-green.fbx", landmarks, new Vector3(7f, 0f, 6.5f), 225f, T);
        Prop(Town + "stall.fbx", landmarks, new Vector3(7f, 0f, -6.5f), 315f, T);
        Prop(Town + "cart.fbx", landmarks, new Vector3(-7.5f, 0f, -6f), 30f, T);
        Prop(Town + "stall-bench.fbx", landmarks, new Vector3(-3.5f, 0f, 6f), 0f, T);
        Prop(Town + "stall-bench.fbx", landmarks, new Vector3(3.5f, 0f, 6f), 0f, T);

        foreach (var p in new[] { new Vector3(-2.5f, 0f, -9f), new Vector3(2.5f, 0f, -9f), new Vector3(-9f, 0f, 2.5f),
                     new Vector3(9f, 0f, 2.5f), new Vector3(-9f, 0f, -2.5f), new Vector3(9f, 0f, -2.5f), new Vector3(-2.5f, 0f, 9f), new Vector3(2.5f, 0f, 9f) })
            Prop(Town + "lantern.fbx", landmarks, p, 0f, T);

        Prop(Town + "banner-red.fbx", landmarks, new Vector3(-4.5f, 0f, -9f), 0f, T);
        Prop(Town + "banner-green.fbx", landmarks, new Vector3(4.5f, 0f, -9f), 0f, T);
        Prop(Town + "windmill.fbx", landmarks, new Vector3(14f, 0f, 15f), 200f, 3f);
        Prop(Town + "watermill.fbx", landmarks, new Vector3(-15f, 0f, 14f), 160f, 3f);
    }

    static void BuildHouses(Transform world)
    {
        var houses = new GameObject("Houses").transform;
        houses.SetParent(world, false);
        House(houses, new Vector3(-12f, 0f, -12f), "roof-point.fbx", false);
        House(houses, new Vector3(12f, 0f, -12f), "roof-high-point.fbx", true);
        House(houses, new Vector3(13f, 0f, 6f), "roof-point.fbx", true);
        House(houses, new Vector3(-13f, 0f, 3f), "roof-high-point.fbx", false);
        House(houses, new Vector3(4f, 0f, 15f), "roof-point.fbx", false);
        House(houses, new Vector3(-5f, 0f, 15f), "roof-high-point.fbx", true);
    }

    /// <summary>A one-room cottage: four walls, a pointed roof, and the door facing the fountain.</summary>
    static void House(Transform parent, Vector3 position, string roof, bool wood)
    {
        // The door is on the local -z side; turn it towards the plaza centre.
        float yaw = Mathf.Atan2(position.x, position.z) * Mathf.Rad2Deg;
        const float scale = 4f;
        var house = new GameObject("House").transform;
        house.SetParent(parent, false);
        house.localPosition = position;
        house.localRotation = Quaternion.Euler(0f, yaw, 0f);

        string prefix = wood ? "wall-wood" : "wall";
        // Each wall piece covers the -x edge of its cell; rotating it picks which edge.
        Piece(Town + prefix + "-door.fbx", house, Vector3.zero, 270f, scale);
        Piece(Town + prefix + "-window-shutters.fbx", house, Vector3.zero, 0f, scale);
        Piece(Town + prefix + "-window-shutters.fbx", house, Vector3.zero, 180f, scale);
        Piece(Town + prefix + ".fbx", house, Vector3.zero, 90f, scale);
        Piece(Town + roof, house, new Vector3(0f, scale, 0f), 0f, scale);
    }

    static void BuildNature(Transform world)
    {
        var nature = new GameObject("Nature").transform;
        nature.SetParent(world, false);
        var trees = new[] { "tree_oak", "tree_default", "tree_fat", "tree_detailed", "tree_blocks" };
        var spots = new[]
        {
            new Vector3(-17f, 0f, -17f), new Vector3(-6f, 0f, -17.5f), new Vector3(6f, 0f, -17.5f), new Vector3(17f, 0f, -17f),
            new Vector3(-17.5f, 0f, -5f), new Vector3(17.5f, 0f, -4f), new Vector3(-17.5f, 0f, 8f), new Vector3(17.5f, 0f, 1f),
            new Vector3(-10f, 0f, 17.5f), new Vector3(10f, 0f, 17.5f), new Vector3(0f, 0f, 18f), new Vector3(-17f, 0f, 17.5f),
            new Vector3(-10.5f, 0f, -16f), new Vector3(10.5f, 0f, -16f), new Vector3(16f, 0f, 9.5f),
        };
        for (int i = 0; i < spots.Length; i++)
            Prop(Nature + trees[i % trees.Length] + ".fbx", nature, spots[i], i * 47f, 4.5f);

        var flowers = new[] { "flower_purpleA", "flower_redA", "flower_yellowA", "plant_bush", "plant_bushSmall", "grass_large" };
        var random = new System.Random(7);
        for (int i = 0; i < 70; i++)
        {
            var p = new Vector3((float)random.NextDouble() * 36f - 18f, 0f, (float)random.NextDouble() * 36f - 18f);
            // Keep the paved square and the roads clear.
            if (Mathf.Abs(p.x) < 10f && Mathf.Abs(p.z) < 10f) continue;
            if (Mathf.Abs(p.x) < 1.6f || Mathf.Abs(p.z) < 1.6f) continue;
            var plant = Prop(Nature + flowers[i % flowers.Length] + ".fbx", nature, p, (float)random.NextDouble() * 360f, 3f);
            foreach (var c in plant.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
        }
    }

    static Transform Visitor(string model, string name, string handle, Transform people)
    {
        var npc = Npc(model, name, handle, people, new Vector3(0f, 0f, 30f), 0f);
        Object.DestroyImmediate(npc.GetComponent<CapsuleCollider>()); // they walk right up to the player
        npc.SetActive(false);
        return npc.transform;
    }

    static void Wanderers(Transform people)
    {
        var path = new GameObject("WanderPoints").transform;
        path.SetParent(people, false);
        var points = new[]
        {
            new Vector3(-6f, 0f, -3f), new Vector3(-5f, 0f, 4f), new Vector3(0f, 0f, 7.5f), new Vector3(5f, 0f, 4f),
            new Vector3(6f, 0f, -3f), new Vector3(3f, 0f, -7.5f), new Vector3(0f, 0f, 14f), new Vector3(-14f, 0f, 0f), new Vector3(14f, 0f, 0f),
        };
        var transforms = new Transform[points.Length];
        for (int i = 0; i < points.Length; i++) transforms[i] = Spot("Point" + i, path, points[i]);

        string[][] others =
        {
            new[] { "female-d", "Sky_99" }, new[] { "male-c", "แมวเหมียว" }, new[] { "female-e", "PrincessNova" }, new[] { "male-b", "ลุงเกมเมอร์" },
        };
        for (int i = 0; i < others.Length; i++)
        {
            var npc = Npc(others[i][0], others[i][1], others[i][1], people, points[(i * 2) % points.Length], i * 90f);
            Object.DestroyImmediate(npc.GetComponent<CapsuleCollider>()); // walkers shouldn't shove the player around
            var wanderer = npc.AddComponent<Wanderer>();
            var so = new SerializedObject(wanderer);
            var list = so.FindProperty("waypoints");
            list.arraySize = transforms.Length;
            for (int j = 0; j < transforms.Length; j++) list.GetArrayElementAtIndex(j).objectReferenceValue = transforms[j];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
