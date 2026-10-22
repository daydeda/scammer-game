using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static UiKit;

/// <summary>
/// Generates Assets/Scenes/Phishing.unity (Chapter 2: the "Free Legendary Skin" message).
/// Run it from Tools > Cyberbullying Game > Build Phishing Scene.
/// Thai copy that may wrap marks word breaks with '|' (see ThaiText).
/// </summary>
static class PhishingSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Phishing.unity";
    const string FakeUrl = "http://nova-w0rld-gift.com/claim";

    static readonly Color LinkBlue = new Color(0.2f, 0.42f, 0.95f);

    [MenuItem("Tools/Cyberbullying Game/Build Phishing Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var canvas = NewCanvasScene(out var scene);
        var controller = canvas.gameObject.AddComponent<PhishingController>();
        var so = new SerializedObject(controller);

        TopBar(canvas, "บทที่ 2  ·  ของฟรีจริงหรือ?");
        BuildLobby(canvas, so);
        BuildMessage(canvas, controller, so);
        BuildFriendChat(canvas, controller, so);
        BuildOfficialSite(canvas, controller, so);
        BuildFakeSite(canvas, controller, so);
        BuildOutcome(canvas, controller, so);
        BuildReflection(canvas, controller, so);
        so.ApplyModifiedPropertiesWithoutUndo();

        SaveScene(scene, ScenePath, "Assets/Scenes/ProfileSetup.unity");
    }

    static void BuildLobby(Transform canvas, SerializedObject so)
    {
        var lobby = Box("Lobby", canvas, new Vector2(-680f, -30f), new Vector2(480f, 900f), Panel);
        Label("Title", lobby, "ล็อบบี้", 26, LightText, FontStyle.Bold, new Vector2(0f, 405f), new Vector2(420f, 40f));

        var photo = Rect("PlayerPhoto", lobby, new Vector2(0f, 260f), new Vector2(200f, 200f)).gameObject.AddComponent<Image>();
        photo.preserveAspect = true;
        photo.raycastTarget = false;
        Bind(so, "playerPhoto", photo);
        Bind(so, "playerName", Label("PlayerName", lobby, "@player0000", 32, Color.white, FontStyle.Bold, new Vector2(0f, 125f), new Vector2(440f, 50f)));
        Label("Level", lobby, "เลเวล 3", 24, LightText, FontStyle.Normal, new Vector2(0f, 85f), new Vector2(440f, 36f));

        Box("Divider", lobby, new Vector2(0f, 45f), new Vector2(400f, 2f), new Color(1f, 1f, 1f, 0.12f));
        Label("SkinsLabel", lobby, "สกินของคุณ", 26, LightText, FontStyle.Bold, new Vector2(-50f, 0f), new Vector2(300f, 40f), TextAnchor.MiddleLeft);
        Bind(so, "skinCount", Label("SkinCount", lobby, "3 ชิ้น", 26, Gold, FontStyle.Bold, new Vector2(100f, 0f), new Vector2(180f, 40f), TextAnchor.MiddleRight));

        var icons = Rect("SkinIcons", lobby, new Vector2(0f, -85f), new Vector2(400f, 110f));
        Color[] skinColors = { new Color(0.95f, 0.45f, 0.35f), Accent, new Color(0.55f, 0.85f, 0.4f) };
        string[] skinNames = { "Fire Fox", "Ice Ninja", "Leaf Mage" };
        for (int i = 0; i < 3; i++)
        {
            var skin = Box("Skin" + i, icons, new Vector2(-135f + i * 135f, 0f), new Vector2(120f, 110f), skinColors[i]);
            Label("Name", skin, skinNames[i], 18, Color.white, FontStyle.Bold, new Vector2(0f, -32f), new Vector2(116f, 30f));
            Circle("Gem", skin, new Vector2(0f, 14f), 46f, new Color(1f, 1f, 1f, 0.5f));
        }
        Bind(so, "skinIcons", icons.gameObject);

        Box("Divider2", lobby, new Vector2(0f, -170f), new Vector2(400f, 2f), new Color(1f, 1f, 1f, 0.12f));
        Label("FriendsLabel", lobby, "เพื่อนออนไลน์", 26, LightText, FontStyle.Bold, new Vector2(0f, -215f), new Vector2(400f, 40f), TextAnchor.MiddleLeft);
        FriendRow(lobby, "มิ้นท์", new Color(0.98f, 0.55f, 0.7f), -280f);
        FriendRow(lobby, "ภูมิ", new Color(0.4f, 0.7f, 0.98f), -350f);
        Label("More", lobby, "และเพื่อนร่วมห้องอีก 25 คน", 22, LightText, FontStyle.Normal, new Vector2(0f, -410f), new Vector2(400f, 36f), TextAnchor.MiddleLeft);
    }

    static void FriendRow(Transform lobby, string name, Color color, float y)
    {
        Circle(name + "Avatar", lobby, new Vector2(-170f, y), 54f, color);
        Circle(name + "Online", lobby, new Vector2(-150f, y - 20f), 16f, Success);
        Label(name + "Name", lobby, name, 26, Color.white, FontStyle.Normal, new Vector2(50f, y), new Vector2(340f, 40f), TextAnchor.MiddleLeft);
    }

    static void BuildMessage(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var window = Box("MessageWindow", canvas, new Vector2(250f, -30f), new Vector2(1300f, 900f), Card);
        Label("Header", window, "กล่องข้อความ  (1 ข้อความใหม่)", 28, MutedText, FontStyle.Bold, new Vector2(0f, 405f), new Vector2(1220f, 44f), TextAnchor.MiddleLeft);
        Box("HeaderDivider", window, new Vector2(0f, 372f), new Vector2(1220f, 2f), Divider);

        // The scam message. Each part gets a hotspot (in the order of PhishingController.Spots) for inspect mode.
        var sender = Circle("SenderAvatar", window, new Vector2(-560f, 300f), 90f, Brand);
        Label("SenderInitial", sender.transform, "N", 44, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(90f, 90f));
        Label("SenderName", window, "NovaW0rld_Event", 34, DarkText, FontStyle.Bold, new Vector2(-230f, 300f), new Vector2(560f, 50f), TextAnchor.MiddleLeft);
        Label("Time", window, "เมื่อสักครู่", 24, MutedText, FontStyle.Normal, new Vector2(470f, 300f), new Vector2(260f, 40f), TextAnchor.MiddleRight);

        Bind(so, "greeting", Label("Greeting", window, "สวัสดี @player0000!", 34, DarkText, FontStyle.Bold, new Vector2(0f, 205f), new Vector2(1220f, 50f), TextAnchor.MiddleLeft));
        Label("Offer", window, "ยินดีด้วย! คุณ|ได้รับ|เลือก|ให้|รับ <b>Legendary Skin “Galaxy Dragon”</b> ฟรี! (แจก|เพียง 100 คน|เท่านั้น)", 30, DarkText, FontStyle.Normal, new Vector2(0f, 135f), new Vector2(1220f, 50f), TextAnchor.MiddleLeft);

        var skin = Box("SkinArt", window, new Vector2(-330f, -10f), new Vector2(560f, 180f), new Color(0.2f, 0.12f, 0.45f));
        Circle("Glow", skin, new Vector2(-170f, 0f), 140f, new Color(0.6f, 0.4f, 1f, 0.6f));
        Circle("Core", skin, new Vector2(-170f, 0f), 80f, Gold);
        Label("Rarity", skin, "LEGENDARY", 26, Gold, FontStyle.Bold, new Vector2(90f, 30f), new Vector2(340f, 40f), TextAnchor.MiddleLeft);
        Label("SkinName", skin, "Galaxy Dragon", 40, Color.white, FontStyle.Bold, new Vector2(90f, -20f), new Vector2(340f, 56f), TextAnchor.MiddleLeft);

        var timer = Box("Timer", window, new Vector2(330f, -10f), new Vector2(560f, 180f), new Color(1f, 0.92f, 0.93f));
        Label("TimerLabel", timer, "สิทธิ์จะหมดใน", 28, Error, FontStyle.Normal, new Vector2(0f, 45f), new Vector2(500f, 40f));
        Bind(so, "countdown", Label("Countdown", timer, "00:59", 72, Error, FontStyle.Bold, new Vector2(0f, -20f), new Vector2(500f, 90f)));

        Label("Instructions", window, "กดลิงก์|ด้านล่าง แล้ว|ล็อกอิน|ด้วย|ชื่อผู้ใช้|และ|รหัสผ่าน|เพื่อ|ยืนยัน|สิทธิ์", 30, DarkText, FontStyle.Normal, new Vector2(0f, -140f), new Vector2(1220f, 50f), TextAnchor.MiddleLeft);
        Label("Link", window, "<i>" + FakeUrl + "</i>", 30, LinkBlue, FontStyle.Normal, new Vector2(0f, -192f), new Vector2(1220f, 50f), TextAnchor.MiddleLeft);

        var spots = so.FindProperty("spots");
        var hotspots = new[]
        {
            (name: "SpotSender", pos: new Vector2(-360f, 300f), size: new Vector2(520f, 104f)),
            (name: "SpotTime", pos: new Vector2(470f, 300f), size: new Vector2(280f, 64f)),
            (name: "SpotGreeting", pos: new Vector2(-300f, 205f), size: new Vector2(640f, 64f)),
            (name: "SpotOffer", pos: new Vector2(0f, 135f), size: new Vector2(1236f, 60f)),
            (name: "SpotSkin", pos: new Vector2(-330f, -10f), size: new Vector2(576f, 196f)),
            (name: "SpotTimer", pos: new Vector2(330f, -10f), size: new Vector2(576f, 196f)),
            (name: "SpotPassword", pos: new Vector2(0f, -140f), size: new Vector2(1236f, 60f)),
            (name: "SpotLink", pos: new Vector2(-170f, -192f), size: new Vector2(880f, 60f)),
        };
        spots.arraySize = hotspots.Length;
        for (int i = 0; i < hotspots.Length; i++)
            spots.GetArrayElementAtIndex(i).objectReferenceValue = Hotspot(hotspots[i].name, window, hotspots[i].pos, hotspots[i].size);

        Box("ChoicesDivider", window, new Vector2(0f, -238f), new Vector2(1220f, 2f), Divider);

        // Choices. All the same colour so none of them looks like "the right answer".
        var choices = Rect("Choices", window, new Vector2(0f, -335f), new Vector2(1220f, 180f));
        Label("Prompt", choices, "คุณจะทำอย่างไร?", 26, MutedText, FontStyle.Bold, new Vector2(0f, 65f), new Vector2(1220f, 40f), TextAnchor.MiddleLeft);
        MakeButton("ClickLinkButton", choices, "กดลิงก์รับสกิน", new Vector2(-462f, -5f), new Vector2(296f, 76f), Brand, Color.white, controller.ClickLink, 28);
        Bind(so, "inspectButton", MakeButton("InspectButton", choices, "ตรวจสอบ|ข้อความ|ก่อน", new Vector2(-154f, -5f), new Vector2(296f, 76f), Brand, Color.white, controller.StartInspecting, 26));
        Bind(so, "askFriendButton", MakeButton("AskFriendButton", choices, "ถามมิ้นท์ก่อน", new Vector2(154f, -5f), new Vector2(296f, 76f), Brand, Color.white, controller.AskFriend, 28));
        Bind(so, "officialSiteButton", MakeButton("OfficialSiteButton", choices, "เข้าเว็บ Nova World เอง", new Vector2(462f, -5f), new Vector2(296f, 76f), Brand, Color.white, controller.OpenOfficialSite, 26));
        Bind(so, "reportButton", MakeButton("ReportButton", choices, "รายงานข้อความนี้", new Vector2(0f, -78f), new Vector2(600f, 56f), Brand, Color.white, controller.Report, 26));
        Bind(so, "choices", choices.gameObject);

        var inspect = Box("InspectBar", window, new Vector2(0f, -345f), new Vector2(1240f, 170f), Secondary);
        Bind(so, "inspectInfo", Label("Info", inspect, "", 26, DarkText, FontStyle.Normal, new Vector2(-170f, 0f), new Vector2(860f, 140f), TextAnchor.MiddleLeft));
        Bind(so, "inspectCounter", Label("Counter", inspect, "พบจุดน่าสงสัย 0/5", 24, Error, FontStyle.Bold, new Vector2(445f, 40f), new Vector2(300f, 40f)));
        MakeButton("DoneInspectingButton", inspect, "ตรวจเสร็จแล้ว", new Vector2(445f, -25f), new Vector2(300f, 70f), Brand, Color.white, controller.FinishInspecting, 26);
        Bind(so, "inspectBar", inspect.gameObject);
    }

    /// <summary>An invisible button over part of the message; it only shows a tint on hover and once tapped.</summary>
    static Button Hotspot(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = Rect(name, parent, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        Rounded(image);
        image.color = Brand;
        var button = rect.gameObject.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 0f);
        colors.highlightedColor = new Color(1f, 1f, 1f, 0.14f);
        colors.pressedColor = new Color(1f, 1f, 1f, 0.24f);
        colors.selectedColor = new Color(1f, 1f, 1f, 0f);
        colors.disabledColor = new Color(1f, 1f, 1f, 0f);
        button.colors = colors;
        return button;
    }

    static void BuildFriendChat(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var overlay = Overlay("FriendPanel", canvas);
        var card = Box("Card", overlay, Vector2.zero, new Vector2(820f, 640f), Card);
        Circle("Avatar", card, new Vector2(-330f, 250f), 70f, new Color(0.98f, 0.55f, 0.7f));
        Label("Name", card, "มิ้นท์", 34, DarkText, FontStyle.Bold, new Vector2(-40f, 262f), new Vector2(500f, 44f), TextAnchor.MiddleLeft);
        Label("Status", card, "ออนไลน์", 22, Success, FontStyle.Normal, new Vector2(-40f, 226f), new Vector2(500f, 30f), TextAnchor.MiddleLeft);
        Box("Divider", card, new Vector2(0f, 190f), new Vector2(740f, 2f), Divider);

        var mine = Box("MyBubble", card, new Vector2(110f, 105f), new Vector2(520f, 110f), Brand);
        Label("Text", mine, "มิ้นท์ ได้|ข้อความ|แจก|สกิน Legendary ฟรี|ด้วย จริง|ป่ะ?", 26, Color.white, FontStyle.Normal, Vector2.zero, new Vector2(480f, 96f), TextAnchor.MiddleLeft);

        var theirs = Box("FriendBubble", card, new Vector2(-70f, -60f), new Vector2(600f, 180f), Secondary);
        Bind(so, "friendReply", Label("Text", theirs, "", 26, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(560f, 166f), TextAnchor.MiddleLeft));

        Bind(so, "closeFriendButton", MakeButton("CloseButton", card, "ปิดแชท", new Vector2(0f, -240f), new Vector2(360f, 76f), Secondary, DarkText, controller.CloseFriend));
        Bind(so, "friendPanel", overlay.gameObject);
    }

    static void BuildOfficialSite(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var overlay = Overlay("OfficialSitePanel", canvas);
        var page = Box("Browser", overlay, new Vector2(0f, -20f), new Vector2(1300f, 880f), Card);
        var bar = Box("AddressBar", page, new Vector2(0f, 385f), new Vector2(1260f, 70f), Secondary);
        Label("Url", bar, "<color=#28A86B><b>ปลอดภัย</b></color>   https://novaworld.com/news", 26, DarkText, FontStyle.Normal, new Vector2(-120f, 0f), new Vector2(980f, 60f), TextAnchor.MiddleLeft);
        MakeButton("CloseButton", bar, "ปิดแท็บ", new Vector2(540f, 0f), new Vector2(160f, 52f), Card, DarkText, controller.CloseOfficialSite, 24);

        var banner = Box("Banner", page, new Vector2(0f, 255f), new Vector2(1260f, 170f), Brand);
        Label("Logo", banner, "NOVA WORLD", 64, Color.white, FontStyle.Bold, new Vector2(0f, 20f), new Vector2(1200f, 80f));
        Label("Tagline", banner, "ข่าวและกิจกรรม", 28, Gold, FontStyle.Bold, new Vector2(0f, -45f), new Vector2(1200f, 40f));

        var search = Box("Search", page, new Vector2(0f, 120f), new Vector2(1200f, 70f), Secondary);
        Label("Query", search, "ค้นหา: “แจกสกิน Legendary ฟรี”   <color=#DB3842><b>ไม่พบกิจกรรมนี้</b></color>", 26, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(1140f, 60f), TextAnchor.MiddleLeft);

        NewsItem(page, 15f, "อัปเดตแพตช์ 2.3", "แผนที่|ใหม่ “Crystal Bay” และ|โหมด|ทีม 4 คน");
        NewsItem(page, -105f, "เร็ว ๆ นี้: กิจกรรมกล่องสุ่ม Galaxy Box", "ลุ้น|รับ|สกิน|หายาก|จาก|กล่อง|สุ่ม|ใน|ร้านค้า|ของ|เกม");
        NewsItem(page, -225f, "ประกาศเรื่องความปลอดภัย", "Nova World <b>จะ|ไม่|ขอ|รหัสผ่าน</b>|ของคุณ|ผ่าน|ข้อความ|หรือ|ลิงก์|ใด ๆ ทั้งสิ้น");

        Bind(so, "officialSitePanel", overlay.gameObject);
    }

    static void NewsItem(Transform page, float y, string title, string body)
    {
        var item = Box("News", page, new Vector2(0f, y), new Vector2(1200f, 105f), new Color(0.96f, 0.95f, 0.99f));
        Label("Title", item, title, 28, DarkText, FontStyle.Bold, new Vector2(0f, 20f), new Vector2(1140f, 40f), TextAnchor.MiddleLeft);
        Label("Body", item, body, 24, MutedText, FontStyle.Normal, new Vector2(0f, -22f), new Vector2(1140f, 36f), TextAnchor.MiddleLeft);
    }

    static void BuildFakeSite(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var overlay = Overlay("FakeSitePanel", canvas);
        var page = Box("Browser", overlay, new Vector2(0f, -20f), new Vector2(1300f, 880f), Card);
        var bar = Box("AddressBar", page, new Vector2(0f, 385f), new Vector2(1260f, 70f), Secondary);
        Label("Url", bar, "<color=#DB3842><b>ไม่ปลอดภัย</b></color>   " + FakeUrl, 26, DarkText, FontStyle.Normal, new Vector2(-120f, 0f), new Vector2(980f, 60f), TextAnchor.MiddleLeft);
        Bind(so, "closeTabButton", MakeButton("CloseTabButton", bar, "ปิดแท็บ", new Vector2(540f, 0f), new Vector2(160f, 52f), Card, DarkText, controller.CloseFakeSite, 24));

        var banner = Box("Banner", page, new Vector2(0f, 255f), new Vector2(1260f, 170f), new Color(0.5f, 0.28f, 0.9f));
        Label("Logo", banner, "NOVA WROLD", 64, Color.white, FontStyle.Bold, new Vector2(0f, 20f), new Vector2(1200f, 80f));
        Label("Tagline", banner, "GIFT CENTER", 28, Gold, FontStyle.Bold, new Vector2(0f, -45f), new Vector2(1200f, 40f));

        Label("Heading", page, "รับ Legendary Skin “Galaxy Dragon” ฟรี!", 40, DarkText, FontStyle.Bold, new Vector2(0f, 115f), new Vector2(1200f, 56f));
        Bind(so, "fakeCountdown", Label("Countdown", page, "สิทธิ์จะหมดใน 00:59", 30, Error, FontStyle.Bold, new Vector2(0f, 60f), new Vector2(1200f, 44f)));

        Label("UserLabel", page, "ชื่อผู้ใช้", 26, DarkText, FontStyle.Bold, new Vector2(0f, -5f), new Vector2(600f, 36f), TextAnchor.MiddleLeft);
        var user = Box("UserField", page, new Vector2(0f, -55f), new Vector2(600f, 64f), Secondary);
        Bind(so, "fakeUsername", Label("Value", user, "player0000", 28, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(560f, 56f), TextAnchor.MiddleLeft));

        Label("PasswordLabel", page, "รหัสผ่าน", 26, DarkText, FontStyle.Bold, new Vector2(0f, -115f), new Vector2(600f, 36f), TextAnchor.MiddleLeft);
        var password = MakeButton("PasswordField", page, "", new Vector2(0f, -165f), new Vector2(600f, 64f), Secondary, DarkText, controller.TypePassword);
        var dots = password.GetComponentInChildren<Text>();
        dots.alignment = TextAnchor.MiddleLeft;
        dots.fontSize = 34;
        Bind(so, "fakePassword", dots);
        Label("PasswordHint", page, "แตะ|ช่อง|นี้|เพื่อ|พิมพ์|รหัสผ่าน (ใน|เกม|นี้|ไม่|ต้อง|ใช้|รหัสผ่าน|จริง)", 20, MutedText, FontStyle.Normal, new Vector2(0f, -212f), new Vector2(600f, 30f), TextAnchor.MiddleLeft);

        Bind(so, "fakeLoginButton", MakeButton("LoginButton", page, "ล็อกอินเพื่อรับสกิน", new Vector2(0f, -285f), new Vector2(600f, 84f), new Color(0.5f, 0.28f, 0.9f), Color.white, controller.SubmitFakeLogin));
        Bind(so, "fakeStatus", Label("Status", page, "", 26, MutedText, FontStyle.Bold, new Vector2(0f, -360f), new Vector2(1200f, 40f)));
        Label("Footer", page, "© Nova Wrold Gift Corp.", 20, MutedText, FontStyle.Normal, new Vector2(0f, -410f), new Vector2(1200f, 30f));

        Bind(so, "fakeSitePanel", overlay.gameObject);
    }

    static void BuildOutcome(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var overlay = Overlay("OutcomePanel", canvas);
        var card = Box("Card", overlay, Vector2.zero, new Vector2(960f, 720f), Card);
        Bind(so, "outcomeTitle", Label("Title", card, "", 46, DarkText, FontStyle.Bold, new Vector2(0f, 290f), new Vector2(880f, 60f)));
        Bind(so, "outcomeBody", Label("Body", card, "", 30, DarkText, FontStyle.Normal, new Vector2(0f, 0f), new Vector2(840f, 460f), TextAnchor.UpperLeft));
        Bind(so, "outcomeContinue", MakeButton("ContinueButton", card, "ย้อนดูเหตุการณ์", new Vector2(0f, -285f), new Vector2(460f, 84f), Brand, Color.white, controller.ShowReflection).gameObject);
        Bind(so, "outcomePanel", overlay.gameObject);
    }

    static void BuildReflection(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var overlay = Overlay("ReflectionPanel", canvas);
        var card = Box("Card", overlay, new Vector2(0f, -10f), new Vector2(1640f, 960f), Card);
        Label("Title", card, "ย้อนดูเหตุการณ์", 46, DarkText, FontStyle.Bold, new Vector2(0f, 420f), new Vector2(1500f, 60f));

        Label("ChoicesHeading", card, "สิ่งที่คุณเลือก", 30, Brand, FontStyle.Bold, new Vector2(-470f, 345f), new Vector2(620f, 44f), TextAnchor.MiddleLeft);
        var chosen = Label("Choices", card, "", 28, DarkText, FontStyle.Normal, new Vector2(-470f, 160f), new Vector2(620f, 320f), TextAnchor.UpperLeft);
        chosen.lineSpacing = 1.2f;
        Bind(so, "reflectionChoices", chosen);

        var score = Box("ScoreBox", card, new Vector2(-470f, -110f), new Vector2(620f, 110f), Secondary);
        Label("ScoreCaption", score, "Digital Profile", 22, MutedText, FontStyle.Bold, new Vector2(0f, 25f), new Vector2(580f, 30f), TextAnchor.MiddleLeft);
        Bind(so, "reflectionScore", Label("Score", score, "", 30, DarkText, FontStyle.Normal, new Vector2(0f, -15f), new Vector2(580f, 44f), TextAnchor.MiddleLeft));

        Box("ColumnDivider", card, new Vector2(-120f, 20f), new Vector2(2f, 700f), Divider);
        Label("FlagsHeading", card, "จุดน่าสงสัยในข้อความนี้", 30, Brand, FontStyle.Bold, new Vector2(330f, 345f), new Vector2(820f, 44f), TextAnchor.MiddleLeft);
        Bind(so, "reflectionFlags", Label("Flags", card, "", 23, DarkText, FontStyle.Normal, new Vector2(330f, 5f), new Vector2(820f, 600f), TextAnchor.UpperLeft));

        var question = Box("Question", card, new Vector2(0f, -340f), new Vector2(1500f, 90f), new Color(0.95f, 0.93f, 1f));
        Label("Text", question, "ลองคิดดู: ถ้า|ข้อความ|แบบ|นี้|ส่ง|มา|จาก|บัญชี|ของ|เพื่อน|สนิท คุณ|จะ|รู้|ได้|อย่างไร|ว่า|มัน|ไม่|ใช่|เพื่อน|คุณ|จริง ๆ?", 26, DarkText, FontStyle.Italic, Vector2.zero, new Vector2(1440f, 80f));

        MakeButton("ContinueButton", card, "ไปต่อ", new Vector2(0f, -430f), new Vector2(420f, 76f), Brand, Color.white, controller.Continue);
        Bind(so, "reflectionPanel", overlay.gameObject);
    }
}
