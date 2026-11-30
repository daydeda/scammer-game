using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Day 4 mini-game, "เช็กรูปก่อนโพสต์": the team wants a selfie for its album. The photo editor shows the selfie
/// just taken in the bedroom; the player taps anything in it that gives away who they are or where they live,
/// and it gets blurred. Some things in the photo are harmless. There is no timer and no hint about how many there
/// are; posting shows what was left in (and who could read it).
/// </summary>
public static class PhotoScrubUI
{
    class Spot
    {
        public string name, reveal;
        public bool personal;
        public Vector2 at, size;
        public Image cover;
        public bool done;
    }

    public static int Found { get; private set; }
    public static int Total { get; private set; }
    public static List<string> Missed { get; } = new List<string>();

    static readonly Color Skin = Look.Hex("F1C9A5"), Hair = Look.Hex("3A2A22"), Shirt = Look.Hex("F7F8FA"), Wall = Look.Hex("BFD8E8");

    public static IEnumerator Run()
    {
        GameInput.Locked = true;
        Found = 0;
        Missed.Clear();
        var layer = Look.Layer("PhotoScrub", 306);
        Look.Paint(Look.Fill("Dim", layer), new Color(0.05f, 0.06f, 0.08f, 0.9f));
        var app = Look.Box("App", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1240f, 1000f), Look.NightBg, 30f).rectTransform;
        Look.Label("Title", app, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -26f), new Vector2(800f, 50f), "แก้ไขรูป  ·  อัลบั้มทีม ม.2/3", Look.PlexBold, 32, Look.NightText);
        Look.Label("Sub", app, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -74f), new Vector2(1000f, 36f), "แตะตรงไหนในรูปก็ได้เพื่อเบลอ  ·  โพสต์แล้วทุกคนในเซิร์ฟเห็น", Look.Plex, 24, Look.NightMuted);
        var counter = Look.Label("Count", app, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(300f, 44f), "เบลอแล้ว 0", Look.PlexBold, 28, Look.PhoneOut, TextAnchor.MiddleRight);

        var photo = Look.Box("Photo", app, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -126f), new Vector2(1160f, 720f), Wall, 12f).rectTransform;
        photo.gameObject.AddComponent<RectMask2D>();
        var spots = Draw(photo);
        Total = 0;
        foreach (var s in spots) if (s.personal) Total++;

        // Feedback chip: a visible pill with an accent edge, so the line after each tap is noticed.
        var chip = Look.Box("HintChip", app, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 36f), new Vector2(820f, 80f), Look.NightLine, 20f);
        Look.Box("HintEdge", chip.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(8f, 80f), Look.PhoneOut, 4f).raycastTarget = false;
        chip.gameObject.SetActive(false);
        var hint = Look.Label("Hint", chip.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(28f, 0f), new Vector2(776f, 80f), "", Look.PlexBold, 28, Look.NightText, TextAnchor.MiddleLeft);
        bool post = false;
        var postButton = Look.MakeButton("Post", app, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 36f), new Vector2(300f, 76f), "โพสต์รูป", Look.PlexBold, 30, Look.PhoneOut, Color.white, 20f, () => post = true);

        int blurred = 0;
        foreach (var spot in spots)
        {
            var s = spot;
            var hit = Look.Box("Hit_" + s.name, photo, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), s.at, s.size, new Color(1f, 1f, 1f, 0f));
            Look.Tap(hit, () =>
            {
                if (s.done) return;
                s.done = true;
                Blur(photo, s);
                blurred++;
                counter.text = "เบลอแล้ว " + blurred;
                if (s.personal) { Found++; Sfx.Pop(0.4f); }
                else Sfx.Tick(0.4f);
                hint.text = s.personal ? s.reveal : "เบลอ " + s.reveal + " แล้ว (อันนี้ไม่ได้บอกอะไรเกี่ยวกับคุณ)";
                chip.gameObject.SetActive(true);
                Juice.Burst(Juice.PositionOf(hit.rectTransform), 10, 260f);
            }).transition = Selectable.Transition.None;
        }

        yield return new WaitUntil(() => post);
        postButton.interactable = false;
        Sfx.Whoosh();

        // What strangers can read in the posted photo.
        var leftIn = new List<Spot>();
        foreach (var s in spots) if (s.personal && !s.done) leftIn.Add(s);
        foreach (var s in leftIn)
        {
            Missed.Add(s.name);
            var ring = Look.Box("Ring", photo, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), s.at, s.size + new Vector2(16f, 16f), new Color(0f, 0f, 0f, 0f), 10f);
            var outline = ring.gameObject.AddComponent<Outline>();
            outline.effectColor = Look.GameRed;
            outline.effectDistance = new Vector2(5f, -5f);
            ring.raycastTarget = false;
            Look.Label("Tag", ring.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -6f), new Vector2(320f, 34f), s.reveal, Look.PlexBold, 20, Look.GameRed, TextAnchor.UpperCenter);
            Sfx.Tick(0.5f);
            yield return new WaitForSecondsRealtime(0.35f);
        }

        GameSession.GainFollowers(14 + leftIn.Count * 6, "โพสต์เซลฟี่ลงอัลบั้มทีม");
        if (leftIn.Count == 0)
        {
            hint.text = "โพสต์แล้ว · ไม่มีอะไรในรูปที่บอกได้ว่าคุณเป็นใคร อยู่ที่ไหน";
            chip.gameObject.SetActive(true);
            Sfx.Win();
            Juice.Shower(40);
            GameSession.Score(ProfileAxis.Privacy, 1, "เบลอข้อมูลส่วนตัวในรูปก่อนโพสต์ครบ");
        }
        else
        {
            hint.text = "โพสต์แล้ว · คนในเซิร์ฟอ่านจากรูปได้ " + leftIn.Count + " อย่าง";
            chip.gameObject.SetActive(true);
            GameSession.Score(ProfileAxis.Privacy, leftIn.Count >= 3 ? -2 : -1, "โพสต์รูปที่ยังเห็นข้อมูลส่วนตัว " + leftIn.Count + " อย่าง");
            GameSession.AddPin("selfie", "เซลฟี่ในอัลบั้มทีม: " + string.Join(", ", Missed));
        }

        // Read time, then it closes by itself (a tap closes it sooner).
        bool tapped = false;
        var catcher = Look.Shade(layer, new Color(0f, 0f, 0f, 0f), () => tapped = true);
        yield return null;
        yield return Pace.Wait(hint.text + string.Join("", Missed), () => tapped || GameInput.AdvancePressed);
        Object.Destroy(catcher.gameObject);
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }

    static void Blur(RectTransform photo, Spot s)
    {
        // Mosaic: a grid of grey squares over the spot.
        var root = Look.Node("Blur", photo, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), s.at, s.size);
        int cols = Mathf.Max(2, Mathf.RoundToInt(s.size.x / 22f)), rows = Mathf.Max(2, Mathf.RoundToInt(s.size.y / 22f));
        float w = s.size.x / cols, h = s.size.y / rows;
        for (int x = 0; x < cols; x++)
            for (int y = 0; y < rows; y++)
            {
                float g = 0.55f + 0.25f * Mathf.PerlinNoise(x * 0.9f + s.at.x, y * 0.9f + s.at.y);
                Look.Box("M", root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x * w, -y * h), new Vector2(w + 0.5f, h + 0.5f), new Color(g, g * 0.98f, g * 1.02f)).raycastTarget = false;
            }
    }

    /// <summary>Draws the selfie with simple shapes and returns the tappable spots (positions from the photo's top-left).</summary>
    static List<Spot> Draw(RectTransform photo)
    {
        Image B(string n, float x, float y, float w, float h, Color c, float r = 0f)
        {
            var image = Look.Box(n, photo, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(x, -y), new Vector2(w, h), c, r);
            image.raycastTarget = false;
            return image;
        }
        ThaiText T(string n, float x, float y, float w, float h, string text, int size, Color c, bool bold = false)
        {
            var label = Look.Label(n, photo, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(x, -y), new Vector2(w, h), text, bold ? Look.PlexBold : Look.Plex, size, c, TextAnchor.MiddleCenter);
            return label;
        }

        // Wall, floor and the window with the street outside.
        B("Floor", 580f, 650f, 1160f, 160f, Look.Hex("C9A37A"));
        B("Window", 170f, 230f, 260f, 300f, Look.Hex("FFFFFF"), 6f);
        B("Sky", 170f, 210f, 230f, 240f, Look.Hex("9FD0F0"));
        B("House", 120f, 290f, 90f, 90f, Look.Hex("E8B07A"));
        B("Pole", 230f, 270f, 8f, 140f, Look.Hex("6B6B6B"));
        B("Sign", 230f, 210f, 130f, 44f, Look.Hex("2F7A3E"), 4f);
        T("SignText", 230f, 210f, 126f, 40f, "ซ.บ้านสวน 12", 18, Color.white, true);
        B("Frame", 170f, 362f, 270f, 14f, Look.Hex("E0E0E0"));

        // Calendar from school on the wall; a cat poster; a plant.
        B("Calendar", 900f, 150f, 170f, 200f, Color.white, 6f);
        B("CalTop", 900f, 72f, 170f, 44f, Look.Hex("1F4B9B"), 6f);
        T("CalSchool", 900f, 72f, 166f, 40f, "รร.บ้านสวนวิทยา", 17, Color.white, true);
        T("CalMonth", 900f, 160f, 160f, 90f, "พ.ย.\n2569", 30, Look.PhoneText, true);
        B("Poster", 1060f, 170f, 150f, 190f, Look.Hex("F5D58A"), 6f);
        T("PosterText", 1060f, 170f, 140f, 90f, "MEOW\nCLUB", 30, Look.Hex("6B4E12"), true);
        B("Pot", 300f, 600f, 90f, 80f, Look.Hex("B5651D"), 8f);
        B("Leaf1", 280f, 530f, 50f, 90f, Look.Hex("4FA36B"), 25f);
        B("Leaf2", 320f, 520f, 50f, 110f, Look.Hex("3E8E5B"), 25f);

        // A parcel on the desk with its delivery label.
        B("Desk", 860f, 600f, 420f, 30f, Look.Hex("8A6A4A"));
        B("Box", 930f, 530f, 210f, 120f, Look.Hex("C8A06A"), 4f);
        B("Label", 950f, 525f, 150f, 70f, Color.white, 3f);
        T("LabelText", 950f, 525f, 146f, 66f, "ภัทร ศรีสุข\n99/12 ซ.บ้านสวน", 14, Look.PhoneText);
        B("Controller", 760f, 575f, 120f, 40f, Look.Hex("3A3F47"), 18f);

        // The player, in uniform, with the school badge and the name sewn on the shirt.
        B("Body", 580f, 600f, 330f, 330f, Shirt, 60f);
        B("Collar", 580f, 450f, 120f, 40f, Look.Hex("E3E6EA"), 10f);
        B("Neck", 580f, 420f, 70f, 50f, Skin);
        B("Head", 580f, 330f, 190f, 210f, Skin, 95f);
        B("Hair", 580f, 250f, 210f, 90f, Hair, 45f);
        B("EyeL", 545f, 335f, 18f, 22f, Hair, 9f);
        B("EyeR", 615f, 335f, 18f, 22f, Hair, 9f);
        B("Smile", 580f, 385f, 50f, 10f, Look.Hex("C77B66"), 5f);
        B("ArmUp", 760f, 470f, 50f, 170f, Shirt, 25f);
        B("Phone", 760f, 380f, 60f, 100f, Look.Hex("222222"), 10f);
        B("Badge", 660f, 520f, 56f, 64f, Look.Hex("1F4B9B"), 10f);
        T("BadgeText", 660f, 520f, 52f, 60f, "บส\nว", 16, Look.Hex("FFD45C"), true);
        T("Name", 500f, 520f, 120f, 34f, "ภัทร ศ.", 22, Look.Hex("1F4B9B"), true);

        return new List<Spot>
        {
            new Spot { name = "ป้ายซอย", reveal = "ป้ายซอยหน้าบ้าน", personal = true, at = new Vector2(230f, -210f), size = new Vector2(150f, 60f) },
            new Spot { name = "ปฏิทินโรงเรียน", reveal = "ชื่อโรงเรียนบนปฏิทิน", personal = true, at = new Vector2(900f, -80f), size = new Vector2(180f, 60f) },
            new Spot { name = "ฉลากพัสดุ", reveal = "ชื่อจริงและที่อยู่บนกล่อง", personal = true, at = new Vector2(950f, -525f), size = new Vector2(170f, 84f) },
            new Spot { name = "ตราโรงเรียน", reveal = "ตราโรงเรียนบนเสื้อ", personal = true, at = new Vector2(660f, -520f), size = new Vector2(76f, 82f) },
            new Spot { name = "ชื่อปักบนเสื้อ", reveal = "ชื่อปักบนเสื้อ", personal = true, at = new Vector2(500f, -520f), size = new Vector2(140f, 50f) },
            new Spot { name = "โปสเตอร์แมว", reveal = "โปสเตอร์แมว", personal = false, at = new Vector2(1060f, -170f), size = new Vector2(150f, 190f) },
            new Spot { name = "ต้นไม้", reveal = "ต้นไม้", personal = false, at = new Vector2(300f, -560f), size = new Vector2(110f, 160f) },
            new Spot { name = "จอยเกม", reveal = "จอยเกม", personal = false, at = new Vector2(760f, -575f), size = new Vector2(130f, 50f) },
        };
    }
}
