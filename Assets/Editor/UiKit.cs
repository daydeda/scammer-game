using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Shared helpers for the editor scripts that generate the chapter scenes: the Nova World colours,
/// a 1920x1080 canvas, rounded boxes, and Thai-ready labels, buttons, inputs and toggles.
/// </summary>
static class UiKit
{
    const string RoundedSpritePath = "Assets/Art/UI/RoundedRect.png";
    const string CircleSpritePath = "Assets/Art/UI/Circle.png";
    const string RegularFontPath = "Assets/Resources/Fonts/Kanit-Regular.ttf";
    const string BoldFontPath = "Assets/Resources/Fonts/Kanit-Bold.ttf";
    const int CornerRadius = 24;

    public static readonly Color Background = new Color(0.07f, 0.06f, 0.16f);
    public static readonly Color Panel = new Color(0.13f, 0.12f, 0.26f);
    public static readonly Color Card = new Color(0.98f, 0.98f, 1f);
    public static readonly Color Brand = new Color(0.45f, 0.32f, 0.95f);
    public static readonly Color Accent = new Color(0.25f, 0.82f, 0.95f);
    public static readonly Color Gold = new Color(1f, 0.76f, 0.22f);
    public static readonly Color DarkText = new Color(0.12f, 0.11f, 0.2f);
    public static readonly Color MutedText = new Color(0.43f, 0.42f, 0.52f);
    public static readonly Color LightText = new Color(0.74f, 0.72f, 0.88f);
    public static readonly Color Secondary = new Color(0.92f, 0.91f, 0.96f);
    public static readonly Color Divider = new Color(0.87f, 0.86f, 0.92f);
    public static readonly Color Error = new Color(0.86f, 0.22f, 0.26f);
    public static readonly Color Success = new Color(0.16f, 0.66f, 0.42f);
    public static readonly Color Dim = new Color(0.02f, 0.01f, 0.06f, 0.75f);

    static DefaultControls.Resources resources;
    static Sprite rounded, circle;
    static Font regular, bold;

    public static Sprite CircleSprite => circle;

    /// <summary>Starts an empty scene with a camera, an Input System event system and a scaled overlay canvas.</summary>
    public static Transform NewCanvasScene(out Scene scene)
    {
        LoadResources();
        scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Background;
        camera.transform.position = new Vector3(0f, 0f, -10f);

        NewEventSystem();
        return NewCanvas("Canvas", 0);
    }

    /// <summary>Loads the sprites, fonts and DefaultControls skin the helpers below use. Call before building UI.</summary>
    public static void LoadResources()
    {
        resources = new DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
        };
        rounded = LoadOrCreateSprite(RoundedSpritePath, 64, CornerRadius, CornerRadius);
        circle = LoadOrCreateSprite(CircleSpritePath, 128, 64, 0);
        regular = AssetDatabase.LoadAssetAtPath<Font>(RegularFontPath);
        bold = AssetDatabase.LoadAssetAtPath<Font>(BoldFontPath);
    }

    public static void NewEventSystem()
    {
        var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    /// <summary>A screen-space overlay canvas scaled from 1920x1080.</summary>
    public static Transform NewCanvas(string name, int sortingOrder)
    {
        var canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvasObject.transform;
    }

    /// <summary>Saves the scene and puts it in the build right after <paramref name="afterPath"/>.</summary>
    public static void SaveScene(Scene scene, string path, string afterPath)
    {
        EditorSceneManager.SaveScene(scene, path);

        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!scenes.Exists(s => s.path == path))
        {
            int after = scenes.FindIndex(s => s.path == afterPath);
            scenes.Insert(after < 0 ? scenes.Count : after + 1, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
        Debug.Log("Built " + path);
    }

    /// <summary>Header shown on every chapter: game logo on the left, chapter name on the right.</summary>
    public static void TopBar(Transform canvas, string chapter)
    {
        var bar = Rect("TopBar", canvas, new Vector2(0f, 490f), new Vector2(1840f, 60f));
        Label("Logo", bar, "NOVA WORLD", 40, Color.white, FontStyle.Bold, new Vector2(-620f, 0f), new Vector2(600f, 60f), TextAnchor.MiddleLeft);
        Label("Chapter", bar, chapter, 26, LightText, FontStyle.Normal, new Vector2(620f, 0f), new Vector2(600f, 60f), TextAnchor.MiddleRight);
    }

    public static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    public static RectTransform Stretch(string name, Transform parent)
    {
        var rect = Rect(name, parent, Vector2.zero, Vector2.zero);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        return rect;
    }

    /// <summary>A full-screen dimmed layer for dialogs; it also blocks clicks on what's behind it.</summary>
    public static RectTransform Overlay(string name, Transform parent)
    {
        var rect = Stretch(name, parent);
        rect.gameObject.AddComponent<Image>().color = Dim;
        return rect;
    }

    public static RectTransform Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var rect = Rect(name, parent, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        Rounded(image);
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    public static Image Circle(string name, Transform parent, Vector2 position, float diameter, Color color)
    {
        var image = Rect(name, parent, position, new Vector2(diameter, diameter)).gameObject.AddComponent<Image>();
        image.sprite = circle;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static void Rounded(Image image)
    {
        image.sprite = rounded;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 1.4f;
    }

    public static Text Label(string name, Transform parent, string content, int fontSize, Color color, FontStyle style,
        Vector2 position, Vector2 size, TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        var rect = Rect(name, parent, position, size);
        var text = rect.gameObject.AddComponent<ThaiText>();
        Style(text, content, fontSize, color, style, alignment);
        text.raycastTarget = false;
        return text;
    }

    public static Button MakeButton(string name, Transform parent, string label, Vector2 position, Vector2 size,
        Color color, Color textColor, UnityAction onClick, int fontSize = 30)
    {
        var go = DefaultControls.CreateButton(resources);
        go.name = name;
        Place(go, parent, position, size);

        var button = go.GetComponent<Button>();
        Rounded(button.image);
        button.image.color = color;

        var text = ToThai(go.GetComponentInChildren<Text>());
        Style(text, label, fontSize, textColor, FontStyle.Bold, TextAnchor.MiddleCenter);
        text.rectTransform.offsetMin = new Vector2(16f, 0f);
        text.rectTransform.offsetMax = new Vector2(-16f, 0f);

        if (onClick != null) UnityEventTools.AddPersistentListener(button.onClick, onClick);
        return button;
    }

    public static InputField MakeInput(string name, Transform parent, string placeholder, Vector2 position, Vector2 size,
        InputField.ContentType contentType, int characterLimit)
    {
        var go = DefaultControls.CreateInputField(resources);
        go.name = name;
        Place(go, parent, position, size);

        var input = go.GetComponent<InputField>();
        Rounded(input.image);
        input.image.color = Secondary;
        input.contentType = contentType;
        input.characterLimit = characterLimit;

        var value = ToThai(input.textComponent);
        var hint = ToThai((Text)input.placeholder);
        input.textComponent = value;
        input.placeholder = hint;
        foreach (var text in new[] { value, hint })
        {
            ((ThaiText)text).WrapThai = false;
            Style(text, "", 30, DarkText, FontStyle.Normal, TextAnchor.MiddleLeft);
            text.rectTransform.offsetMin = new Vector2(20f, 6f);
            text.rectTransform.offsetMax = new Vector2(-20f, -6f);
        }
        hint.text = placeholder;
        hint.color = new Color(DarkText.r, DarkText.g, DarkText.b, 0.45f);
        return input;
    }

    public static Toggle MakeToggle(string name, Transform parent, string label, Vector2 position, Vector2 size)
    {
        var go = DefaultControls.CreateToggle(resources);
        go.name = name;
        Place(go, parent, position, size);

        var toggle = go.GetComponent<Toggle>();
        toggle.isOn = false;

        var box = toggle.targetGraphic.rectTransform;
        box.anchorMin = box.anchorMax = box.pivot = new Vector2(0f, 0.5f);
        box.anchoredPosition = Vector2.zero;
        box.sizeDelta = new Vector2(40f, 40f);
        Rounded((Image)toggle.targetGraphic);
        toggle.targetGraphic.color = Secondary;

        var check = toggle.graphic.rectTransform;
        check.anchorMin = Vector2.zero;
        check.anchorMax = Vector2.one;
        check.offsetMin = new Vector2(4f, 4f);
        check.offsetMax = new Vector2(-4f, -4f);
        toggle.graphic.color = Brand;

        var text = ToThai(go.GetComponentInChildren<Text>());
        Style(text, label, 26, DarkText, FontStyle.Normal, TextAnchor.MiddleLeft);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(54f, 0f);
        text.rectTransform.offsetMax = Vector2.zero;
        return toggle;
    }

    public static void Place(GameObject go, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    public static void Bind(SerializedObject so, string field, Object value)
    {
        so.FindProperty(field).objectReferenceValue = value;
    }

    public static void BindArray(SerializedObject so, string field, Object[] values)
    {
        var property = so.FindProperty(field);
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    /// <summary>Bold uses the real Kanit Bold face rather than Unity's synthesised bold.</summary>
    static void Style(Text text, string content, int fontSize, Color color, FontStyle style, TextAnchor alignment)
    {
        bool isBold = style == FontStyle.Bold;
        text.font = isBold ? bold : regular;
        text.fontStyle = isBold ? FontStyle.Normal : style;
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.supportRichText = true;
        // Kanit's line height is about 1.5x its size; without this, a line taller than its box isn't drawn at all.
        text.verticalOverflow = VerticalWrapMode.Overflow;
    }

    /// <summary>Replaces a DefaultControls Text with a ThaiText on the same object.</summary>
    static Text ToThai(Text old)
    {
        var go = old.gameObject;
        Object.DestroyImmediate(old);
        var text = go.AddComponent<ThaiText>();
        text.raycastTarget = false;
        return text;
    }

    /// <summary>A white rounded rectangle (or circle), 9-sliced when it has a border so corners keep their shape.</summary>
    static Sprite LoadOrCreateSprite(string path, int size, int radius, int border)
    {
        if (!System.IO.File.Exists(path))
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // Distance outside the rounded rectangle, in pixels.
                    float cx = Mathf.Max(Mathf.Abs(x + 0.5f - size * 0.5f) - (size * 0.5f - radius), 0f);
                    float cy = Mathf.Max(Mathf.Abs(y + 0.5f - size * 0.5f) - (size * 0.5f - radius), 0f);
                    float distance = Mathf.Sqrt(cx * cx + cy * cy) - radius;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - distance)));
                }
            }

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            System.IO.File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
        }

        var borders = new Vector4(border, border, border, border);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer.textureType != TextureImporterType.Sprite ||
            importer.spriteImportMode != SpriteImportMode.Single ||
            importer.spriteBorder != borders)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = borders;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
