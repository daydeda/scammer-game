using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static UiKit;

/// <summary>
/// Generates Assets/Scenes/Parcel.unity (Chapter 3: the fake delivery-fee SMS on the player's phone).
/// Same layout family as the Phishing scene: a side panel, a message window with tools and actions,
/// and overlays for the courier app, the fake page, the aftermath, the outcome and the reflection.
/// Run it from Tools > Cyberbullying Game > Build Parcel Scene.
/// </summary>
static class ParcelSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Parcel.unity";
    const string FakeUrl = "http://songwai-th.delivery-fee.com/p8x";
    const int MailCount = 4;

    static readonly Color LinkBlue = new Color(0.2f, 0.42f, 0.95f);
    static readonly Color Courier = new Color(0.98f, 0.55f, 0.2f);
    static readonly Color FakeCourier = new Color(0.95f, 0.5f, 0.28f);

    [MenuItem("Tools/Cyberbullying Game/Build Parcel Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var canvas = NewCanvasScene(out var scene);
        var controller = canvas.gameObject.AddComponent<ParcelController>();
        var so = new SerializedObject(controller);

        TopBar(canvas, "บทที่ 3  ·  พัสดุของใคร?");
        BuildMyPhone(canvas, so);
        BuildInbox(canvas, controller, so);
        BuildCourierApp(canvas, controller, so);
        BuildFakePage(canvas, controller, so);
        BuildDrain(canvas, controller, so);
        BuildCall(canvas, controller, so);
        BuildOutcome(canvas, controller, so);
        BuildReflection(canvas, controller, so);
        so.ApplyModifiedPropertiesWithoutUndo();

        SaveScene(scene, ScenePath, "Assets/Scenes/Phishing.unity");
    }

    static void BuildMyPhone(Transform canvas, SerializedObject so)
    {
        var side = Box("MyPhone", canvas, new Vector2(-680f, -30f), new Vector2(480f, 900f), Panel);
        Label("Title", side, "มือถือของฉัน", 26, LightText, FontStyle.Bold, new Vector2(0f, 405f), new Vector2(420f, 40f));

        Label("SavingsLabel", side, "เงินเก็บในบัญชี", 26, LightText, FontStyle.Bold, new Vector2(0f, 300f), new Vector2(420f, 40f));
        Bind(so, "savingsText", Label("Savings", side, "3,250 บาท", 52, Gold, FontStyle.Bold, new Vector2(0f, 235f), new Vector2(440f, 70f)));
        Label("Card", side, "บัตรเดบิต •••• 4821", 24, LightText, FontStyle.Normal, new Vector2(0f, 175f), new Vector2(440f, 36f));

        Box("Divider", side, new Vector2(0f, 130f), new Vector2(400f, 2f), new Color(1f, 1f, 1f, 0.12f));
        Label("ParcelLabel", side, "พัสดุที่รออยู่", 26, LightText, FontStyle.Bold, new Vector2(0f, 85f), new Vector2(400f, 40f), TextAnchor.MiddleLeft);
        var parcel = Box("Parcel", side, new Vector2(0f, -5f), new Vector2(400f, 120f), new Color(1f, 1f, 1f, 0.08f));
        Box("Icon", parcel, new Vector2(-145f, 0f), new Vector2(80f, 80f), new Color(0.82f, 0.62f, 0.38f));
        Label("Name", parcel, "รองเท้าที่แม่สั่งให้", 26, Color.white, FontStyle.Bold, new Vector2(50f, 18f), new Vector2(280f, 40f), TextAnchor.MiddleLeft);
        Label("Shop", parcel, "ร้าน ShoeBox", 22, LightText, FontStyle.Normal, new Vector2(50f, -22f), new Vector2(280f, 34f), TextAnchor.MiddleLeft);

        Box("Divider2", side, new Vector2(0f, -110f), new Vector2(400f, 2f), new Color(1f, 1f, 1f, 0.12f));
        Label("Time", side, "20:15  ·  ค่ำวันเดียวกัน", 24, LightText, FontStyle.Normal, new Vector2(0f, -400f), new Vector2(400f, 36f));
    }

    static void BuildInbox(Transform canvas, ParcelController controller, SerializedObject so)
    {
        var window = Box("MessageWindow", canvas, new Vector2(250f, -30f), new Vector2(1300f, 900f), Card);
        Bind(so, "inboxHeader", Label("Header", window, "ข้อความ", 28, MutedText, FontStyle.Bold, new Vector2(0f, 405f), new Vector2(1220f, 44f), TextAnchor.MiddleLeft));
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
        Bind(so, "detailInitial", Label("Initial", avatar.transform, "#", 40, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(84f, 84f)));
        Bind(so, "detailName", Label("Name", detail, "", 34, DarkText, FontStyle.Bold, new Vector2(60f, 345f), new Vector2(700f, 48f), TextAnchor.MiddleLeft));
        Bind(so, "detailRole", Label("Role", detail, "", 22, MutedText, FontStyle.Normal, new Vector2(60f, 303f), new Vector2(700f, 32f), TextAnchor.MiddleLeft));
        Bind(so, "detailBody", Label("Body", detail, "", 28, DarkText, FontStyle.Normal, new Vector2(0f, 185f), new Vector2(820f, 190f), TextAnchor.UpperLeft));
        Bind(so, "detailLink", Label("Link", detail, "", 28, LinkBlue, FontStyle.Normal, new Vector2(0f, 75f), new Vector2(820f, 44f), TextAnchor.MiddleLeft));

        // Investigation tools: only two uses per message, so the player has to choose.
        Bind(so, "toolsLabel", Label("ToolsLabel", detail, "", 22, Brand, FontStyle.Bold, new Vector2(0f, 30f), new Vector2(820f, 36f), TextAnchor.MiddleLeft));
        var tools = new Object[3];
        for (int i = 0; i < 3; i++)
            tools[i] = MakeButton("Tool" + i, detail, "", new Vector2(-280f + i * 280f, -25f), new Vector2(270f, 72f), Brand, Color.white, null, 22);
        BindArray(so, "toolButtons", tools);

        var clue = Box("ClueBox", detail, new Vector2(0f, -155f), new Vector2(820f, 165f), Secondary);
        Bind(so, "clueBox", clue.GetComponent<Image>());
        Bind(so, "clueText", Label("Clues", clue, "", 20, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(780f, 155f), TextAnchor.UpperLeft));

        // Decisions. All the same colour so none of them looks like "the right answer".
        var actions = new Object[3];
        for (int i = 0; i < 3; i++)
            actions[i] = MakeButton("Action" + i, detail, "", new Vector2(-280f + i * 280f, -280f), new Vector2(270f, 72f), Brand, Color.white, null, 22);
        BindArray(so, "actionButtons", actions);

        Bind(so, "finishButton", MakeButton("FinishButton", detail, "ดูผลลัพธ์", new Vector2(0f, -358f), new Vector2(460f, 56f), Success, Color.white, controller.Finish, 26));
    }

    /// <summary>The courier's real app: the place to check a parcel yourself instead of trusting a link.</summary>
    static void BuildCourierApp(Transform canvas, ParcelController controller, SerializedObject so)
    {
        var overlay = Overlay("AppPanel", canvas);
        var page = Box("App", overlay, new Vector2(0f, -20f), new Vector2(1300f, 880f), Card);
        var bar = Box("AppBar", page, new Vector2(0f, 385f), new Vector2(1260f, 70f), Secondary);
        Label("Name", bar, "<color=#28A86B><b>แอปทางการ</b></color>   SongWai", 26, DarkText, FontStyle.Normal, new Vector2(-120f, 0f), new Vector2(980f, 60f), TextAnchor.MiddleLeft);
        MakeButton("CloseButton", bar, "ปิดแอป", new Vector2(540f, 0f), new Vector2(160f, 52f), Card, DarkText, controller.CloseApp, 24);

        var banner = Box("Banner", page, new Vector2(0f, 255f), new Vector2(1260f, 170f), Courier);
        Label("Logo", banner, "SONGWAI", 64, Color.white, FontStyle.Bold, new Vector2(0f, 20f), new Vector2(1200f, 80f));
        Label("Tagline", banner, "ติดตามพัสดุ", 28, Color.white, FontStyle.Bold, new Vector2(0f, -45f), new Vector2(1200f, 40f));

        var search = Box("Search", page, new Vector2(0f, 120f), new Vector2(1200f, 70f), Secondary);
        Bind(so, "appQuery", Label("Query", search, "", 26, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(1140f, 60f), TextAnchor.MiddleLeft));

        var parcel = Box("Tracking", page, new Vector2(0f, -40f), new Vector2(1200f, 200f), new Color(0.96f, 0.95f, 0.99f));
        Label("Title", parcel, "SW58213  ·  รองเท้าจากร้าน ShoeBox", 30, DarkText, FontStyle.Bold, new Vector2(0f, 55f), new Vector2(1140f, 44f), TextAnchor.MiddleLeft);
        Label("Status", parcel, "สถานะ: กำลังนำส่ง  ·  ถึงพรุ่งนี้ 13:00–17:00 น.", 26, DarkText, FontStyle.Normal, new Vector2(0f, 0f), new Vector2(1140f, 40f), TextAnchor.MiddleLeft);
        Label("Fee", parcel, "ค่าส่ง: <color=#28A86B><b>จ่ายแล้ว</b></color> (ผู้สั่งจ่ายตอนซื้อ)", 26, DarkText, FontStyle.Normal, new Vector2(0f, -50f), new Vector2(1140f, 40f), TextAnchor.MiddleLeft);

        var notice = Box("Notice", page, new Vector2(0f, -250f), new Vector2(1200f, 120f), new Color(0.96f, 0.95f, 0.99f));
        Label("Title", notice, "ประกาศจาก SongWai", 28, DarkText, FontStyle.Bold, new Vector2(0f, 25f), new Vector2(1140f, 40f), TextAnchor.MiddleLeft);
        Label("Body", notice, "SongWai <b>ไม่เก็บเงินเพิ่ม</b>ผ่าน SMS หรือ LINE และไม่ส่งลิงก์ให้กรอกเลขบัตร", 24, MutedText, FontStyle.Normal, new Vector2(0f, -22f), new Vector2(1140f, 40f), TextAnchor.MiddleLeft);

        Bind(so, "appPanel", overlay.gameObject);
    }

    /// <summary>The fake page: step 1 asks to confirm the address, step 2 asks for a card and an OTP for "15 baht".</summary>
    static void BuildFakePage(Transform canvas, ParcelController controller, SerializedObject so)
    {
        var overlay = Overlay("FakePanel", canvas);
        var page = Box("Browser", overlay, new Vector2(0f, -20f), new Vector2(1300f, 880f), Card);
        var bar = Box("AddressBar", page, new Vector2(0f, 385f), new Vector2(1260f, 70f), Secondary);
        Label("Url", bar, "<color=#DB3842><b>ไม่ปลอดภัย</b></color>   " + FakeUrl, 26, DarkText, FontStyle.Normal, new Vector2(-120f, 0f), new Vector2(980f, 60f), TextAnchor.MiddleLeft);
        Bind(so, "closeTabButton", MakeButton("CloseTabButton", bar, "ปิดแท็บ", new Vector2(540f, 0f), new Vector2(160f, 52f), Card, DarkText, controller.CloseFakePage, 24));

        var banner = Box("Banner", page, new Vector2(0f, 255f), new Vector2(1260f, 170f), FakeCourier);
        Label("Logo", banner, "S0NGWAI", 64, Color.white, FontStyle.Bold, new Vector2(0f, 20f), new Vector2(1200f, 80f));
        Label("Tagline", banner, "ศูนย์ชำระค่าจัดส่ง", 28, Color.white, FontStyle.Bold, new Vector2(0f, -45f), new Vector2(1200f, 40f));

        // Step 1: confirm name, address and phone.
        var address = Rect("AddressStep", page, Vector2.zero, new Vector2(1300f, 880f));
        Label("Heading", address, "พัสดุของคุณส่งไม่สำเร็จ กรุณายืนยันที่อยู่", 36, DarkText, FontStyle.Bold, new Vector2(0f, 120f), new Vector2(1200f, 52f));
        var field = MakeButton("AddressField", address, "", new Vector2(0f, -15f), new Vector2(700f, 170f), Secondary, DarkText, controller.FillAddress, 26);
        var value = field.GetComponentInChildren<Text>();
        value.alignment = TextAnchor.MiddleLeft;
        Bind(so, "addressValue", value);
        Label("Hint", address, "แตะช่องนี้แทนการพิมพ์ (ในเกมนี้ไม่ต้องใช้ข้อมูลจริง)", 20, MutedText, FontStyle.Normal, new Vector2(0f, -120f), new Vector2(700f, 30f), TextAnchor.MiddleLeft);
        Bind(so, "confirmAddressButton", MakeButton("ConfirmButton", address, "ยืนยันที่อยู่", new Vector2(0f, -205f), new Vector2(600f, 84f), FakeCourier, Color.white, controller.ConfirmAddress));
        Bind(so, "addressStep", address.gameObject);

        // Step 2: pay "15 baht" by card and OTP.
        var pay = Rect("PayStep", page, Vector2.zero, new Vector2(1300f, 880f));
        Label("Heading", pay, "ชำระค่าจัดส่งเพิ่ม 15 บาท", 40, DarkText, FontStyle.Bold, new Vector2(0f, 125f), new Vector2(1200f, 56f));
        Label("Sub", pay, "เพื่อให้พัสดุถูกนำส่งภายในวันนี้", 26, MutedText, FontStyle.Normal, new Vector2(0f, 75f), new Vector2(1200f, 40f));
        Label("CardLabel", pay, "เลขบัตร ATM / เดบิต", 26, DarkText, FontStyle.Bold, new Vector2(0f, 20f), new Vector2(600f, 36f), TextAnchor.MiddleLeft);
        var card = MakeButton("CardField", pay, "", new Vector2(0f, -30f), new Vector2(600f, 64f), Secondary, DarkText, controller.FillCard, 26);
        var cardText = card.GetComponentInChildren<Text>();
        cardText.alignment = TextAnchor.MiddleLeft;
        Bind(so, "cardValue", cardText);
        Label("OtpLabel", pay, "รหัส OTP ที่ส่งไปที่มือถือ", 26, DarkText, FontStyle.Bold, new Vector2(0f, -95f), new Vector2(600f, 36f), TextAnchor.MiddleLeft);
        var otp = MakeButton("OtpField", pay, "", new Vector2(0f, -145f), new Vector2(600f, 64f), Secondary, DarkText, controller.FillOtp, 30);
        otp.GetComponentInChildren<Text>().alignment = TextAnchor.MiddleLeft;
        Bind(so, "otpField", otp);
        Bind(so, "otpValue", otp.GetComponentInChildren<Text>());
        Bind(so, "payButton", MakeButton("PayButton", pay, "ชำระ 15 บาท", new Vector2(0f, -245f), new Vector2(600f, 84f), FakeCourier, Color.white, controller.Pay));
        Bind(so, "payStep", pay.gameObject);

        Bind(so, "fakeStatus", Label("Status", page, "", 26, MutedText, FontStyle.Bold, new Vector2(0f, -330f), new Vector2(1200f, 40f)));
        Label("Footer", page, "© S0NGWAI Delivery Center  ·  สอบถามโทร 02-018-4455", 20, MutedText, FontStyle.Normal, new Vector2(0f, -405f), new Vector2(1200f, 30f));

        // The bank's OTP SMS slides in over the page. It names the real amount.
        var banner2 = Box("OtpBanner", overlay, new Vector2(0f, 455f), new Vector2(1060f, 120f), new Color(0.12f, 0.12f, 0.18f, 0.97f));
        Label("Text", banner2, "<b>SMS · ธนาคาร</b>\nรหัส OTP 482915 สำหรับจ่ายเงิน <b>1,990.00 บาท</b> ที่ SWPAY ห้ามบอกรหัสนี้กับผู้อื่น", 24, Color.white, FontStyle.Normal, Vector2.zero, new Vector2(1000f, 100f), TextAnchor.MiddleLeft);
        Bind(so, "otpBanner", banner2.gameObject);

        Bind(so, "fakePanel", overlay.gameObject);
    }

    /// <summary>Stage 2: the card is being drained in real time; the player recovers in any order.</summary>
    static void BuildDrain(Transform canvas, ParcelController controller, SerializedObject so)
    {
        var overlay = Overlay("DrainPanel", canvas);
        var card = Box("Card", overlay, new Vector2(0f, -10f), new Vector2(1760f, 960f), Card);
        Label("Title", card, "เงินเก็บกำลังถูกตัด!", 50, Error, FontStyle.Bold, new Vector2(0f, 415f), new Vector2(1600f, 66f));
        Label("Subtitle", card, "ทุกวินาทีมีผล — เลือกว่าจะทำอะไรก่อน", 26, MutedText, FontStyle.Normal, new Vector2(0f, 360f), new Vector2(1600f, 40f));

        // Left: what is being lost.
        Label("BalanceLabel", card, "เงินในบัญชี", 28, Brand, FontStyle.Bold, new Vector2(-590f, 285f), new Vector2(480f, 40f));
        var box = Box("BalanceBox", card, new Vector2(-590f, 185f), new Vector2(440f, 150f), new Color(1f, 0.92f, 0.93f));
        Bind(so, "drainBalance", Label("Balance", box, "1,260 บาท", 60, Error, FontStyle.Bold, Vector2.zero, new Vector2(420f, 90f)));
        Bind(so, "drainCard", Label("CardState", card, "", 24, DarkText, FontStyle.Bold, new Vector2(-590f, 75f), new Vector2(440f, 40f)));

        // Middle: the bank notifications, and the fake "bank" call that shows up among them.
        Label("FeedLabel", card, "แจ้งเตือนจากธนาคาร", 28, Brand, FontStyle.Bold, new Vector2(20f, 285f), new Vector2(560f, 40f));
        var feedBox = Box("FeedBox", card, new Vector2(20f, 60f), new Vector2(560f, 390f), Secondary);
        feedBox.gameObject.AddComponent<RectMask2D>(); // older lines scroll off the top instead of spilling out
        Bind(so, "drainFeed", Label("Feed", feedBox, "", 22, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(520f, 370f), TextAnchor.LowerLeft));

        var trap = Box("Trap", card, new Vector2(20f, -255f), new Vector2(560f, 230f), new Color(1f, 0.96f, 0.85f));
        Bind(so, "trapText", Label("Text", trap, "", 22, DarkText, FontStyle.Normal, new Vector2(0f, 45f), new Vector2(520f, 130f), TextAnchor.UpperLeft));
        MakeButton("TellButton", trap, "บอกรหัส OTP", new Vector2(-135f, -75f), new Vector2(250f, 56f), Brand, Color.white, controller.TellTrapOtp, 24);
        MakeButton("HangUpButton", trap, "วางสาย", new Vector2(135f, -75f), new Vector2(250f, 56f), Brand, Color.white, controller.HangUpTrap, 24);
        Bind(so, "trapRoot", trap.gameObject);

        // Right: what the player can do. All one colour; the order is the player's call.
        Label("ActionsLabel", card, "ทำอะไรดี?", 28, Brand, FontStyle.Bold, new Vector2(620f, 285f), new Vector2(440f, 40f));
        var actions = new Object[4];
        for (int i = 0; i < 4; i++)
            actions[i] = MakeButton("Act" + i, card, "", new Vector2(620f, 200f - i * 100f), new Vector2(440f, 80f), Brand, Color.white, null, 26);
        BindArray(so, "drainButtons", actions);
        Bind(so, "drainDone", MakeButton("DoneButton", card, "ดูผลลัพธ์", new Vector2(620f, -290f), new Vector2(440f, 84f), Success, Color.white, controller.FinishDrain));
        Bind(so, "drainPanel", overlay.gameObject);
    }

    /// <summary>"Call the bank": which number? The one on the fake page, or the one on the card / in the bank's app.</summary>
    static void BuildCall(Transform canvas, ParcelController controller, SerializedObject so)
    {
        var overlay = Overlay("CallPanel", canvas);
        var card = Box("Card", overlay, Vector2.zero, new Vector2(900f, 560f), Card);
        Label("Title", card, "โทรหาธนาคาร ใช้เบอร์ไหน?", 40, DarkText, FontStyle.Bold, new Vector2(0f, 200f), new Vector2(820f, 56f));
        MakeButton("SmsNumber", card, "เบอร์ในหน้าเว็บค่าส่ง\n02-018-4455", new Vector2(0f, 65f), new Vector2(760f, 110f), Brand, Color.white, controller.CallSmsNumber, 26);
        MakeButton("CardNumber", card, "เบอร์หลังบัตร\nหรือในแอปธนาคาร", new Vector2(0f, -65f), new Vector2(760f, 110f), Brand, Color.white, controller.CallCardNumber, 26);
        MakeButton("Cancel", card, "ยกเลิก", new Vector2(0f, -200f), new Vector2(260f, 60f), Secondary, DarkText, controller.CloseCall, 24);
        Bind(so, "callPanel", overlay.gameObject);
    }

    static void BuildOutcome(Transform canvas, ParcelController controller, SerializedObject so)
    {
        var overlay = Overlay("OutcomePanel", canvas);
        var card = Box("Card", overlay, Vector2.zero, new Vector2(1000f, 760f), Card);
        Bind(so, "outcomeTitle", Label("Title", card, "", 46, DarkText, FontStyle.Bold, new Vector2(0f, 310f), new Vector2(920f, 60f)));
        Bind(so, "outcomeBody", Label("Body", card, "", 28, DarkText, FontStyle.Normal, new Vector2(0f, 10f), new Vector2(880f, 500f), TextAnchor.UpperLeft));
        Bind(so, "outcomeContinue", MakeButton("ContinueButton", card, "ย้อนดูเหตุการณ์", new Vector2(0f, -305f), new Vector2(460f, 84f), Brand, Color.white, controller.ShowReflection).gameObject);
        Bind(so, "outcomePanel", overlay.gameObject);
    }

    static void BuildReflection(Transform canvas, ParcelController controller, SerializedObject so)
    {
        var overlay = Overlay("ReflectionPanel", canvas);
        var card = Box("Card", overlay, new Vector2(0f, -10f), new Vector2(1640f, 960f), Card);
        Label("Title", card, "ย้อนดูเหตุการณ์", 46, DarkText, FontStyle.Bold, new Vector2(0f, 420f), new Vector2(1500f, 60f));

        Label("ChoicesHeading", card, "สิ่งที่คุณเลือก", 30, Brand, FontStyle.Bold, new Vector2(-470f, 350f), new Vector2(620f, 44f), TextAnchor.MiddleLeft);
        var chosen = Label("Choices", card, "", 24, DarkText, FontStyle.Normal, new Vector2(-470f, 190f), new Vector2(620f, 280f), TextAnchor.UpperLeft);
        chosen.lineSpacing = 1.1f;
        Bind(so, "reflectionChoices", chosen);

        var score = Box("ScoreBox", card, new Vector2(-470f, -60f), new Vector2(620f, 160f), Secondary);
        Label("ScoreCaption", score, "Digital Profile", 22, MutedText, FontStyle.Bold, new Vector2(0f, 52f), new Vector2(580f, 30f), TextAnchor.MiddleLeft);
        Bind(so, "reflectionScore", Label("Score", score, "", 24, DarkText, FontStyle.Normal, new Vector2(0f, -15f), new Vector2(580f, 100f), TextAnchor.UpperLeft));

        Box("ColumnDivider", card, new Vector2(-120f, 120f), new Vector2(2f, 520f), Divider);
        Label("ReviewHeading", card, "ข้อความแต่ละอันคืออะไร", 30, Brand, FontStyle.Bold, new Vector2(330f, 350f), new Vector2(820f, 44f), TextAnchor.MiddleLeft);
        Bind(so, "reflectionReview", Label("Review", card, "", 23, DarkText, FontStyle.Normal, new Vector2(330f, 105f), new Vector2(820f, 460f), TextAnchor.UpperLeft));

        // The short lesson: what to do if this happens for real.
        var lesson = Box("Lesson", card, new Vector2(0f, -275f), new Vector2(1500f, 210f), new Color(0.95f, 0.93f, 1f));
        Label("Heading", lesson, "ถ้าได้ SMS ให้จ่ายค่าส่ง", 28, Brand, FontStyle.Bold, new Vector2(0f, 72f), new Vector2(1440f, 40f), TextAnchor.MiddleLeft);
        Label("Left", lesson,
            "1.  ไม่กดลิงก์ใน SMS หรือ LINE ที่ขอเงินหรือขอข้อมูล\n2.  เช็กเลขพัสดุในแอปของบริษัทขนส่งเอง หรือถามคนที่สั่งของ",
            22, DarkText, FontStyle.Normal, new Vector2(-370f, -20f), new Vector2(700f, 130f), TextAnchor.UpperLeft);
        Label("Right", lesson,
            "3.  อ่าน SMS รหัส OTP ทุกครั้งว่าจ่ายเท่าไร และไม่บอก OTP กับใคร\n4.  ถ้าเผลอจ่ายไปแล้ว โทรอายัดบัตรด้วยเบอร์หลังบัตร บอกผู้ปกครอง เก็บหลักฐาน แล้วแจ้ง 1441",
            22, DarkText, FontStyle.Normal, new Vector2(370f, -20f), new Vector2(700f, 130f), TextAnchor.UpperLeft);

        MakeButton("ContinueButton", card, "ไปต่อ", new Vector2(0f, -425f), new Vector2(420f, 76f), Brand, Color.white, controller.Continue);
        Bind(so, "reflectionPanel", overlay.gameObject);
    }
}
