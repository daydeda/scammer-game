using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static UiKit;

/// <summary>
/// Generates Assets/Scenes/Phishing.unity (Chapter 2: the Nova World inbox).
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
        BuildInbox(canvas, controller, so);
        BuildOfficialSite(canvas, controller, so);
        BuildFakeSite(canvas, controller, so);
        BuildOutcome(canvas, controller, so);
        BuildReflection(canvas, controller, so);
        BuildBreach(canvas, controller, so);
        BuildRecovery(canvas, controller, so);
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

    const int MailCount = 6;

    static void BuildInbox(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var window = Box("MessageWindow", canvas, new Vector2(250f, -30f), new Vector2(1300f, 900f), Card);
        Bind(so, "inboxHeader", Label("Header", window, "กล่อง|ข้อความ", 28, MutedText, FontStyle.Bold, new Vector2(0f, 405f), new Vector2(1220f, 44f), TextAnchor.MiddleLeft));
        Box("HeaderDivider", window, new Vector2(0f, 372f), new Vector2(1220f, 2f), Divider);

        // Message list on the left. The controller fills in each row's Title and Preview.
        var rows = new Object[MailCount];
        for (int i = 0; i < MailCount; i++)
        {
            var row = MakeButton("Row" + i, window, "", new Vector2(-440f, 310f - i * 128f), new Vector2(380f, 112f), Secondary, DarkText, null, 20);
            Circle("Dot", row.transform, new Vector2(-165f, 24f), 18f, Brand);
            Label("Title", row.transform, "", 26, DarkText, FontStyle.Bold, new Vector2(20f, 24f), new Vector2(300f, 40f), TextAnchor.MiddleLeft);
            Label("Preview", row.transform, "", 20, MutedText, FontStyle.Normal, new Vector2(10f, -22f), new Vector2(340f, 36f), TextAnchor.MiddleLeft);
            rows[i] = row;
        }
        BindArray(so, "rows", rows);
        Box("ListDivider", window, new Vector2(-215f, -10f), new Vector2(2f, 740f), Divider);

        // The open message on the right.
        var detail = Rect("Detail", window, new Vector2(215f, -10f), new Vector2(860f, 780f));
        var avatar = Circle("Avatar", detail, new Vector2(-350f, 330f), 84f, Brand);
        Bind(so, "detailAvatar", avatar);
        Bind(so, "detailInitial", Label("Initial", avatar.transform, "N", 40, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(84f, 84f)));
        Bind(so, "detailName", Label("Name", detail, "", 34, DarkText, FontStyle.Bold, new Vector2(60f, 345f), new Vector2(700f, 48f), TextAnchor.MiddleLeft));
        Bind(so, "detailRole", Label("Role", detail, "", 22, MutedText, FontStyle.Normal, new Vector2(60f, 303f), new Vector2(700f, 32f), TextAnchor.MiddleLeft));
        Bind(so, "detailBody", Label("Body", detail, "", 28, DarkText, FontStyle.Normal, new Vector2(0f, 195f), new Vector2(820f, 180f), TextAnchor.UpperLeft));
        Bind(so, "detailLink", Label("Link", detail, "", 28, LinkBlue, FontStyle.Normal, new Vector2(-190f, 85f), new Vector2(440f, 44f), TextAnchor.MiddleLeft));

        var timer = Box("CountdownBox", detail, new Vector2(250f, 85f), new Vector2(340f, 56f), new Color(1f, 0.92f, 0.93f));
        Bind(so, "countdown", Label("Countdown", timer, "สิทธิ์หมดใน 00:59", 26, Error, FontStyle.Bold, Vector2.zero, new Vector2(320f, 52f)));
        Bind(so, "countdownRoot", timer.gameObject);

        // Investigation tools. Each message allows only some of them, so the player has to choose.
        Bind(so, "toolsLabel", Label("ToolsLabel", detail, "", 22, Brand, FontStyle.Bold, new Vector2(0f, 35f), new Vector2(820f, 36f), TextAnchor.MiddleLeft));
        var tools = new Object[3];
        for (int i = 0; i < 3; i++)
            tools[i] = MakeButton("Tool" + i, detail, "", new Vector2(-280f + i * 280f, -20f), new Vector2(270f, 72f), Brand, Color.white, null, 22);
        BindArray(so, "toolButtons", tools);

        var clue = Box("ClueBox", detail, new Vector2(0f, -150f), new Vector2(820f, 160f), Secondary);
        Bind(so, "clueBox", clue.GetComponent<Image>());
        Bind(so, "clueText", Label("Clues", clue, "", 20, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(780f, 150f), TextAnchor.UpperLeft));

        // Decisions. All the same colour so none of them looks like "the right answer".
        var actions = new Object[3];
        for (int i = 0; i < 3; i++)
            actions[i] = MakeButton("Action" + i, detail, "", new Vector2(-280f + i * 280f, -275f), new Vector2(270f, 72f), Brand, Color.white, null, 22);
        BindArray(so, "actionButtons", actions);

        Bind(so, "finishButton", MakeButton("FinishButton", detail, "ดู|ผลลัพธ์", new Vector2(0f, -355f), new Vector2(460f, 56f), Success, Color.white, controller.Finish, 26));
    }

    static void BindArray(SerializedObject so, string field, Object[] values)
    {
        var property = so.FindProperty(field);
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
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
        Bind(so, "officialQuery", Label("Query", search, "", 26, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(1140f, 60f), TextAnchor.MiddleLeft));

        NewsItem(page, 15f, "อัปเดตแพตช์ 2.3", "แผนที่|ใหม่ “Crystal Bay” และ|โหมด|ทีม 4 คน");
        NewsItem(page, -105f, "ปิดปรับปรุงระบบวันเสาร์ 02:00–04:00 น.", "ช่วง|นั้น|จะ|เข้า|เกม|ไม่ได้ ขออภัย|ใน|ความ|ไม่|สะดวก");
        NewsItem(page, -225f, "เร็ว ๆ นี้: กิจกรรมกล่องสุ่ม Galaxy Box", "ลุ้น|รับ|สกิน|หายาก|จาก|กล่อง|สุ่ม|ใน|ร้านค้า|ของ|เกม");
        NewsItem(page, -345f, "ประกาศเรื่องความปลอดภัย", "Nova World <b>จะ|ไม่|ขอ|รหัสผ่าน</b>|ของคุณ|ผ่าน|ข้อความ|หรือ|ลิงก์|ใด ๆ ทั้งสิ้น และ|ไม่|ควร|แบ่ง|ปัน|บัญชี|ให้|ใคร");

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

    /// <summary>Stage 2: the official recovery page, where the new password is set.</summary>
    static void BuildRecovery(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var overlay = Overlay("RecoverPanel", canvas);
        var page = Box("Browser", overlay, new Vector2(0f, -20f), new Vector2(1300f, 880f), Card);
        var bar = Box("AddressBar", page, new Vector2(0f, 385f), new Vector2(1260f, 70f), Secondary);
        Label("Url", bar, "<color=#28A86B><b>ปลอดภัย</b></color>   https://novaworld.com/recover", 26, DarkText, FontStyle.Normal, new Vector2(-120f, 0f), new Vector2(980f, 60f), TextAnchor.MiddleLeft);
        MakeButton("CloseButton", bar, "ปิดแท็บ", new Vector2(540f, 0f), new Vector2(160f, 52f), Card, DarkText, controller.CloseRecovery, 24);

        var banner = Box("Banner", page, new Vector2(0f, 255f), new Vector2(1260f, 170f), Brand);
        Label("Logo", banner, "NOVA WORLD", 64, Color.white, FontStyle.Bold, new Vector2(0f, 20f), new Vector2(1200f, 80f));
        Label("Tagline", banner, "กู้คืนบัญชี", 28, Gold, FontStyle.Bold, new Vector2(0f, -45f), new Vector2(1200f, 40f));

        Label("Heading", page, "ตั้ง|รหัสผ่าน|ใหม่|ให้|บัญชี|ของคุณ", 40, DarkText, FontStyle.Bold, new Vector2(0f, 100f), new Vector2(1200f, 56f));
        Label("Tips", page, "•  ใช้|รหัสผ่าน|ที่|ไม่|ซ้ำ|กับ|เกม|หรือ|เว็บ|อื่น\n•  ยาว|พอ และ|ไม่|ใช้|วัน|เกิด|หรือ|ชื่อ|ของ|ตัวเอง\n•  Nova World จะ|ไม่|ขอ|รหัสผ่าน|ผ่าน|แชต", 26, MutedText, FontStyle.Normal, new Vector2(0f, -50f), new Vector2(900f, 150f), TextAnchor.UpperLeft);
        Bind(so, "recoverSetPassword", MakeButton("SetPasswordButton", page, "ตั้ง|รหัสผ่าน|ใหม่", new Vector2(0f, -230f), new Vector2(600f, 84f), Brand, Color.white, controller.SetNewPassword));
        Bind(so, "recoverStatus", Label("Status", page, "", 26, MutedText, FontStyle.Normal, new Vector2(0f, -320f), new Vector2(1200f, 50f)));
        Bind(so, "recoverPanel", overlay.gameObject);
    }

    /// <summary>Stage 2: the live aftermath. Skins vanish, the scam spreads to friends, and the player recovers in order.</summary>
    static void BuildBreach(Transform canvas, PhishingController controller, SerializedObject so)
    {
        var overlay = Overlay("BreachPanel", canvas);
        var card = Box("Card", overlay, new Vector2(0f, -10f), new Vector2(1760f, 960f), Card);
        Label("Title", card, "บัญชี|ของคุณ|ถูก|ยึด!", 50, Error, FontStyle.Bold, new Vector2(0f, 415f), new Vector2(1600f, 66f));
        Label("Subtitle", card, "ทุก|วินาที|มี|ผล — เลือก|ว่า|จะ|ทำ|อะไร|ก่อน", 26, MutedText, FontStyle.Normal, new Vector2(0f, 360f), new Vector2(1600f, 40f));

        // Left: what is being lost.
        Label("SkinsLabel", card, "สกิน|ของคุณ", 28, Brand, FontStyle.Bold, new Vector2(-590f, 285f), new Vector2(480f, 40f));
        var skins = new Object[3];
        Color[] skinColors = { new Color(0.95f, 0.45f, 0.35f), Accent, new Color(0.55f, 0.85f, 0.4f) };
        string[] skinNames = { "Fire Fox", "Ice Ninja", "Leaf Mage" };
        for (int i = 0; i < 3; i++)
        {
            var skin = Box("Skin" + i, card, new Vector2(-725f + i * 135f, 195f), new Vector2(120f, 110f), skinColors[i]);
            Label("Name", skin, skinNames[i], 18, Color.white, FontStyle.Bold, new Vector2(0f, -32f), new Vector2(116f, 30f));
            Circle("Gem", skin, new Vector2(0f, 14f), 46f, new Color(1f, 1f, 1f, 0.5f));
            skins[i] = skin.gameObject;
        }
        BindArray(so, "breachSkins", skins);

        var hit = Box("FriendsBox", card, new Vector2(-590f, 40f), new Vector2(440f, 150f), new Color(1f, 0.92f, 0.93f));
        Label("Caption", hit, "เพื่อน|ที่|ได้|รับ|ลิงก์|หลอก", 24, MutedText, FontStyle.Bold, new Vector2(0f, 42f), new Vector2(400f, 36f));
        Bind(so, "breachFriends", Label("Count", hit, "0 / 8 คน", 54, Error, FontStyle.Bold, new Vector2(0f, -22f), new Vector2(400f, 80f)));
        Bind(so, "breachStatus", Label("Status", card, "", 24, DarkText, FontStyle.Normal, new Vector2(-590f, -150f), new Vector2(440f, 130f), TextAnchor.UpperLeft));

        // Middle: the live feed, and the trap that shows up in it.
        Label("FeedLabel", card, "แชต|ที่|ถูก|ส่ง|ในนาม|คุณ", 28, Brand, FontStyle.Bold, new Vector2(20f, 285f), new Vector2(560f, 40f));
        var feedBox = Box("FeedBox", card, new Vector2(20f, 60f), new Vector2(560f, 390f), Secondary);
        feedBox.gameObject.AddComponent<RectMask2D>(); // older lines scroll off the top instead of spilling out
        Bind(so, "breachFeed", Label("Feed", feedBox, "", 22, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(520f, 370f), TextAnchor.LowerLeft));

        var trap = Box("Trap", card, new Vector2(20f, -255f), new Vector2(560f, 230f), new Color(1f, 0.96f, 0.85f));
        Bind(so, "trapText", Label("Text", trap, "", 22, DarkText, FontStyle.Normal, new Vector2(0f, 45f), new Vector2(520f, 130f), TextAnchor.UpperLeft));
        MakeButton("PayButton", trap, "จ่าย ฿100", new Vector2(-135f, -75f), new Vector2(250f, 56f), Brand, Color.white, controller.PayTrap, 24);
        MakeButton("IgnoreButton", trap, "ไม่|สนใจ", new Vector2(135f, -75f), new Vector2(250f, 56f), Brand, Color.white, controller.IgnoreTrap, 24);
        Bind(so, "trapRoot", trap.gameObject);

        // Right: what the player can do. All one colour; the order is the player's call.
        Label("ActionsLabel", card, "ทำ|อะไร|ดี?", 28, Brand, FontStyle.Bold, new Vector2(620f, 285f), new Vector2(440f, 40f));
        var actions = new Object[4];
        for (int i = 0; i < 4; i++)
            actions[i] = MakeButton("Act" + i, card, "", new Vector2(620f, 200f - i * 100f), new Vector2(440f, 80f), Brand, Color.white, null, 26);
        BindArray(so, "breachButtons", actions);
        Bind(so, "breachDone", MakeButton("DoneButton", card, "ดู|ผลลัพธ์", new Vector2(620f, -290f), new Vector2(440f, 84f), Success, Color.white, controller.FinishAftermath));
        Bind(so, "breachPanel", overlay.gameObject);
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
