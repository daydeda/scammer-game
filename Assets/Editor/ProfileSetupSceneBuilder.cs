using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static UiKit;

/// <summary>
/// Generates Assets/Scenes/ProfileSetup.unity (Chapter 1) so the layout can be rebuilt after code changes.
/// Run it from Tools > Cyberbullying Game > Build Profile Setup Scene.
/// Thai copy that may wrap marks word breaks with '|' (see ThaiText).
/// </summary>
static class ProfileSetupSceneBuilder
{
    const string ScenePath = "Assets/Scenes/ProfileSetup.unity";

    [MenuItem("Tools/Cyberbullying Game/Build Profile Setup Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var canvas = NewCanvasScene(out var scene);
        var controller = canvas.gameObject.AddComponent<ProfileSetupController>();
        var so = new SerializedObject(controller);

        TopBar(canvas, "บทที่ 1  ·  สร้างโปรไฟล์");
        Bind(so, "introPanel", BuildIntro(canvas, controller));
        Bind(so, "profilePanel", BuildProfileForm(canvas, controller, so));
        Bind(so, "confirmPanel", BuildConfirm(canvas, controller, so));
        Bind(so, "donePanel", BuildDone(canvas, controller, so));
        so.ApplyModifiedPropertiesWithoutUndo();

        SaveScene(scene, ScenePath, "Assets/Scenes/MainMenu.unity");
    }

    static GameObject BuildIntro(Transform canvas, ProfileSetupController controller)
    {
        var panel = Stretch("IntroPanel", canvas);
        var card = Box("Card", panel, Vector2.zero, new Vector2(1000f, 680f), Card);
        Label("Logo", card, "NOVA WORLD", 84, Brand, FontStyle.Bold, new Vector2(0f, 235f), new Vector2(900f, 110f));
        Label("Heading", card, "มิ้นท์ชวนคุณมาเล่น Nova World!", 42, DarkText, FontStyle.Bold, new Vector2(0f, 130f), new Vector2(900f, 60f));

        var bubble = Box("InviteBubble", card, new Vector2(0f, 5f), new Vector2(760f, 140f), Secondary);
        Label("Invite", bubble, "“มาเล่น|ด้วยกันสิ! ทั้งห้อง|เล่นกัน|หมดแล้ว สร้าง|โปรไฟล์|ให้เพื่อน|หา|เจอ|ด้วยนะ”", 30, DarkText, FontStyle.Normal, Vector2.zero, new Vector2(680f, 120f));

        Label("Activity", card, "เพื่อนร่วมห้อง 27 คนเล่น Nova World แล้ว", 26, Brand, FontStyle.Normal, new Vector2(0f, -115f), new Vector2(800f, 40f));
        MakeButton("CreateProfileButton", card, "สร้างโปรไฟล์", new Vector2(0f, -225f), new Vector2(520f, 90f), Brand, Color.white, controller.StartProfile);
        return panel.gameObject;
    }

    static GameObject BuildProfileForm(Transform canvas, ProfileSetupController controller, SerializedObject so)
    {
        var panel = Stretch("ProfilePanel", canvas);

        // Left: the form.
        var form = Box("FormCard", panel, new Vector2(-340f, -30f), new Vector2(920f, 860f), Card);
        Label("Heading", form, "สร้างโปรไฟล์ผู้เล่น", 46, DarkText, FontStyle.Bold, new Vector2(0f, 365f), new Vector2(840f, 60f), TextAnchor.MiddleLeft);
        Label("Subheading", form, "เลือกว่าจะให้ข้อมูลอะไรแสดงบนโปรไฟล์สาธารณะ", 28, MutedText, FontStyle.Normal, new Vector2(0f, 315f), new Vector2(840f, 40f), TextAnchor.MiddleLeft);

        FieldRow(form, so, "FullName", "ชื่อ-นามสกุลจริง", "เช่น ภูมิ ใจดี", 240f, InputField.ContentType.Standard, 40, "fullNameInput", "fullNamePrivate");
        FieldRow(form, so, "Age", "อายุ", "เช่น 14", 105f, InputField.ContentType.IntegerNumber, 2, "ageInput", "agePrivate");
        FieldRow(form, so, "School", "โรงเรียน / วิทยาลัย / มหาวิทยาลัย", "เช่น โรงเรียนบ้านสวนวิทยา", -30f, InputField.ContentType.Standard, 60, "schoolInput", "schoolPrivate");

        Label("PhotoLabel", form, "รูปโปรไฟล์", 28, DarkText, FontStyle.Bold, new Vector2(0f, -165f), new Vector2(840f, 40f), TextAnchor.MiddleLeft);
        Bind(so, "realPhotoButton", MakeButton("RealPhotoButton", form, "รูปถ่ายจริง", new Vector2(-285f, -225f), new Vector2(270f, 70f), Secondary, DarkText, controller.ChooseRealPhoto));
        Bind(so, "avatarButton", MakeButton("AvatarButton", form, "รูปการ์ตูน", new Vector2(0f, -225f), new Vector2(270f, 70f), Secondary, DarkText, controller.ChooseAvatar));
        Bind(so, "noPhotoButton", MakeButton("NoPhotoButton", form, "ไม่ใส่รูป", new Vector2(285f, -225f), new Vector2(270f, 70f), Secondary, DarkText, controller.ChooseNoPhoto));

        Bind(so, "errorText", Label("ErrorText", form, "", 26, Error, FontStyle.Bold, new Vector2(0f, -295f), new Vector2(840f, 40f)));
        MakeButton("PostButton", form, "โพสต์โปรไฟล์", new Vector2(0f, -365f), new Vector2(840f, 80f), Brand, Color.white, controller.RequestPost);

        // Right: live preview of what other players will see.
        Label("PreviewCaption", panel, "คนอื่นเห็นโปรไฟล์คุณแบบนี้", 24, LightText, FontStyle.Bold, new Vector2(470f, 430f), new Vector2(560f, 40f));
        var preview = Box("PreviewCard", panel, new Vector2(470f, -30f), new Vector2(560f, 860f), Card);
        Box("Banner", preview, new Vector2(0f, 340f), new Vector2(520f, 140f), Brand);

        var photo = Rect("Photo", preview, new Vector2(0f, 250f), new Vector2(230f, 230f)).gameObject.AddComponent<Image>();
        photo.preserveAspect = true;
        Bind(so, "previewPhoto", photo);

        Bind(so, "previewName", Label("Name", preview, "@player0000", 40, DarkText, FontStyle.Bold, new Vector2(0f, 90f), new Vector2(500f, 60f)));
        Bind(so, "previewHandle", Label("Handle", preview, "@player0000", 26, MutedText, FontStyle.Normal, new Vector2(0f, 45f), new Vector2(500f, 40f)));
        Box("DividerTop", preview, new Vector2(0f, 0f), new Vector2(460f, 2f), Divider);

        var details = Label("Details", preview, "อายุ:\nโรงเรียน:", 30, DarkText, FontStyle.Normal, new Vector2(0f, -110f), new Vector2(460f, 180f), TextAnchor.UpperLeft);
        details.lineSpacing = 1.3f;
        Bind(so, "previewDetails", details);

        Box("DividerBottom", preview, new Vector2(0f, -350f), new Vector2(460f, 2f), Divider);
        Label("Visibility", preview, "โปรไฟล์สาธารณะ  ·  ทุกคนมองเห็น", 24, MutedText, FontStyle.Normal, new Vector2(0f, -390f), new Vector2(500f, 40f));

        return panel.gameObject;
    }

    static GameObject BuildConfirm(Transform canvas, ProfileSetupController controller, SerializedObject so)
    {
        var overlay = Overlay("ConfirmPanel", canvas);
        var card = Box("Card", overlay, Vector2.zero, new Vector2(860f, 680f), Card);
        Label("Title", card, "โพสต์โปรไฟล์เลยไหม?", 46, DarkText, FontStyle.Bold, new Vector2(0f, 270f), new Vector2(760f, 60f));
        Bind(so, "confirmBody", Label("Body", card, "", 28, DarkText, FontStyle.Normal, new Vector2(0f, 25f), new Vector2(760f, 390f), TextAnchor.UpperLeft));
        MakeButton("EditButton", card, "กลับไปแก้ไข", new Vector2(-195f, -265f), new Vector2(360f, 80f), Secondary, DarkText, controller.CancelPost);
        MakeButton("PostItButton", card, "โพสต์เลย", new Vector2(195f, -265f), new Vector2(360f, 80f), Brand, Color.white, controller.ConfirmPost);
        return overlay.gameObject;
    }

    static GameObject BuildDone(Transform canvas, ProfileSetupController controller, SerializedObject so)
    {
        var overlay = Overlay("DonePanel", canvas);
        var card = Box("Card", overlay, Vector2.zero, new Vector2(860f, 560f), Card);
        Label("Title", card, "โปรไฟล์ของคุณออนไลน์แล้ว!", 46, Brand, FontStyle.Bold, new Vector2(0f, 200f), new Vector2(760f, 60f));
        Bind(so, "doneBody", Label("Body", card, "", 30, DarkText, FontStyle.Normal, new Vector2(0f, 20f), new Vector2(760f, 260f)));
        MakeButton("ContinueButton", card, "ไปต่อ", new Vector2(0f, -195f), new Vector2(420f, 80f), Brand, Color.white, controller.Continue);
        return overlay.gameObject;
    }

    static void FieldRow(Transform card, SerializedObject so, string name, string label, string placeholder, float y,
        InputField.ContentType contentType, int characterLimit, string inputField, string toggleField)
    {
        Label(name + "Label", card, label, 28, DarkText, FontStyle.Bold, new Vector2(0f, y), new Vector2(840f, 40f), TextAnchor.MiddleLeft);
        Bind(so, inputField, MakeInput(name + "Input", card, placeholder, new Vector2(-140f, y - 55f), new Vector2(560f, 70f), contentType, characterLimit));
        Bind(so, toggleField, MakeToggle(name + "Private", card, "ไม่เปิดเผย", new Vector2(295f, y - 55f), new Vector2(250f, 50f)));
    }
}
