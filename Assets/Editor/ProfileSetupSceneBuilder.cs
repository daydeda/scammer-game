using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static UiKit;

/// <summary>
/// Generates Assets/Scenes/ProfileSetup.unity: the real Nova World sign-up page (novaworld.com) in a browser on the
/// bedroom computer, in the game's own look (white and green). Run Tools > Cyberbullying Game > Build Profile Setup Scene.
/// Thai copy that may wrap marks word breaks with '|' (see ThaiText).
/// </summary>
static class ProfileSetupSceneBuilder
{
    const string ScenePath = "Assets/Scenes/ProfileSetup.unity";
    const string PlexPath = "Assets/Resources/Fonts/IBMPlexSansThai-Regular.ttf";

    static readonly Color Page = new Color(0.93f, 0.95f, 0.94f);
    static readonly Color Green = new Color(0.24f, 0.56f, 0.36f);
    static readonly Color Ink = new Color(0.17f, 0.23f, 0.18f);
    static readonly Color Muted = new Color(0.36f, 0.42f, 0.37f);
    static readonly Color Soft = new Color(0.95f, 0.96f, 0.95f);
    static readonly Color Chrome = new Color(0.87f, 0.88f, 0.9f);

    [MenuItem("Tools/Cyberbullying Game/Build Profile Setup Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var canvas = NewCanvasScene(out var scene);
        var controller = canvas.gameObject.AddComponent<ProfileSetupController>();
        var so = new SerializedObject(controller);

        Fill("Page", canvas, Page);
        BuildBrowserBar(canvas);
        BuildSiteHeader(canvas);
        BuildForm(canvas, controller, so);
        BuildPreview(canvas, so);
        so.ApplyModifiedPropertiesWithoutUndo();

        SaveScene(scene, ScenePath, "Assets/Scenes/MainMenu.unity");
    }

    static void Fill(string name, Transform parent, Color color)
    {
        var rect = Stretch(name, parent);
        rect.gameObject.AddComponent<Image>().color = color;
    }

    static RectTransform Plain(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var rect = Rect(name, parent, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    /// <summary>The browser around the page: tab strip and the address bar showing the real site.</summary>
    static void BuildBrowserBar(Transform canvas)
    {
        var plex = AssetDatabase.LoadAssetAtPath<Font>(PlexPath);
        var strip = Plain("TabStrip", canvas, new Vector2(0f, 518f), new Vector2(1920f, 44f), Chrome);
        var tab = Box("Tab", strip, new Vector2(-760f, -2f), new Vector2(360f, 40f), Color.white);
        Label("Title", tab, "Nova World - สมัครสมาชิก", 20, Ink, FontStyle.Normal, new Vector2(-10f, 0f), new Vector2(320f, 36f), TextAnchor.MiddleLeft).font = plex;

        var bar = Plain("Toolbar", canvas, new Vector2(0f, 468f), new Vector2(1920f, 56f), Color.white);
        Label("Nav", bar, "‹   ›   ↻", 26, Muted, FontStyle.Normal, new Vector2(-860f, 0f), new Vector2(160f, 44f), TextAnchor.MiddleLeft).font = plex;
        var address = Box("Address", bar, new Vector2(-60f, 0f), new Vector2(1440f, 42f), new Color(0.95f, 0.95f, 0.96f));
        Label("Url", address, "novaworld.com/signup", 22, Ink, FontStyle.Normal, new Vector2(10f, 0f), new Vector2(1400f, 36f), TextAnchor.MiddleLeft).font = plex;
        Plain("Line", canvas, new Vector2(0f, 439f), new Vector2(1920f, 2f), Chrome);
    }

    static void BuildSiteHeader(Transform canvas)
    {
        Label("Logo", canvas, "NOVA WORLD", 46, Green, FontStyle.Bold, new Vector2(-560f, 385f), new Vector2(700f, 64f), TextAnchor.MiddleLeft);
        Label("SignIn", canvas, "มีบัญชีแล้ว? เข้าสู่ระบบ", 24, Muted, FontStyle.Normal, new Vector2(560f, 385f), new Vector2(600f, 40f), TextAnchor.MiddleRight);
    }

    static void BuildForm(Transform canvas, ProfileSetupController controller, SerializedObject so)
    {
        var form = Box("Form", canvas, new Vector2(-300f, -60f), new Vector2(920f, 780f), Color.white);
        Label("Heading", form, "สร้างบัญชีผู้เล่น", 44, Ink, FontStyle.Bold, new Vector2(0f, 330f), new Vector2(840f, 60f), TextAnchor.MiddleLeft);

        var note = Rect("Autofill", form, new Vector2(0f, 275f), new Vector2(840f, 40f));
        Circle("Dot", note, new Vector2(-405f, 0f), 26f, Green);
        Label("Text", note, "กรอกข้อมูลให้แล้วจากบัญชีของคุณ", 23, Green, FontStyle.Normal, new Vector2(25f, 0f), new Vector2(790f, 36f), TextAnchor.MiddleLeft);

        Field(form, so, "Name", "ชื่อที่แสดงในเกม", 205f, 840f, InputField.ContentType.Standard, 30, "nameInput");
        Field(form, so, "Age", "อายุ", 70f, 300f, InputField.ContentType.IntegerNumber, 2, "ageInput");
        Field(form, so, "School", "โรงเรียน", -65f, 840f, InputField.ContentType.Standard, 50, "schoolInput");

        Label("PhotoLabel", form, "รูปโปรไฟล์", 26, Ink, FontStyle.Bold, new Vector2(0f, -200f), new Vector2(840f, 40f), TextAnchor.MiddleLeft);
        Bind(so, "realPhotoButton", MakeButton("RealPhoto", form, "รูปถ่ายจริง", new Vector2(-285f, -255f), new Vector2(270f, 64f), Soft, Ink, controller.ChooseRealPhoto, 26));
        Bind(so, "avatarButton", MakeButton("Avatar", form, "รูปการ์ตูน", new Vector2(0f, -255f), new Vector2(270f, 64f), Soft, Ink, controller.ChooseAvatar, 26));
        Bind(so, "noPhotoButton", MakeButton("NoPhoto", form, "ไม่ใส่รูป", new Vector2(285f, -255f), new Vector2(270f, 64f), Soft, Ink, controller.ChooseNoPhoto, 26));

        Bind(so, "errorText", Label("Error", form, "", 24, new Color(0.76f, 0.27f, 0.23f), FontStyle.Bold, new Vector2(0f, -305f), new Vector2(840f, 36f)));
        MakeButton("SignUp", form, "สร้างบัญชี", new Vector2(0f, -350f), new Vector2(840f, 72f), Green, Color.white, controller.SignUp, 30);
    }

    static void Field(Transform form, SerializedObject so, string name, string label, float y, float width,
        InputField.ContentType contentType, int characterLimit, string field)
    {
        Label(name + "Label", form, label, 26, Ink, FontStyle.Bold, new Vector2(0f, y), new Vector2(840f, 38f), TextAnchor.MiddleLeft);
        var input = MakeInput(name + "Input", form, "", new Vector2(-420f + width / 2f, y - 52f), new Vector2(width, 64f), contentType, characterLimit);
        input.image.color = Soft;
        input.textComponent.color = Ink;
        input.textComponent.fontSize = 28;
        Bind(so, field, input);
    }

    /// <summary>The live preview: the profile card other players will see in the game.</summary>
    static void BuildPreview(Transform canvas, SerializedObject so)
    {
        Label("Caption", canvas, "ผู้เล่นคนอื่นจะเห็นโปรไฟล์คุณแบบนี้", 24, Muted, FontStyle.Normal, new Vector2(480f, 315f), new Vector2(560f, 40f));
        var card = Box("Preview", canvas, new Vector2(480f, -80f), new Vector2(540f, 740f), Color.white);
        Box("Banner", card, new Vector2(0f, 300f), new Vector2(500f, 110f), new Color(0.87f, 0.94f, 0.89f));

        var photo = Rect("Photo", card, new Vector2(0f, 210f), new Vector2(210f, 210f)).gameObject.AddComponent<Image>();
        photo.preserveAspect = true;
        Bind(so, "previewPhoto", photo);

        Bind(so, "previewName", Label("Name", card, "", 38, Ink, FontStyle.Bold, new Vector2(0f, 60f), new Vector2(480f, 56f)));
        Label("Level", card, "Lv.1  ·  เพิ่งเริ่มเล่น", 24, Muted, FontStyle.Normal, new Vector2(0f, 15f), new Vector2(480f, 36f));
        Plain("Divider", card, new Vector2(0f, -25f), new Vector2(460f, 2f), Soft);
        var details = Label("Details", card, "", 28, Ink, FontStyle.Normal, new Vector2(0f, -140f), new Vector2(460f, 190f), TextAnchor.UpperLeft);
        details.lineSpacing = 1.3f;
        Bind(so, "previewDetails", details);
    }
}
