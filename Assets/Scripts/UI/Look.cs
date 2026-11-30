using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runtime building blocks for the story screens. Each place in the game has its own look, taken from the real thing
/// it stands for, never one shared app theme:
/// - the phone: a plain messenger (IBM Plex Sans Thai; light by day, dark at night);
/// - Nova World: game UI in white and green over the 3D town (Kanit);
/// - the diary: a lined school notebook in handwriting (Itim).
/// Layout units are those of a 1920x1080 canvas.
/// </summary>
public static class Look
{
    // Phone, day.
    public static readonly Color PhoneBg = Hex("EEF1F4"), PhoneBar = Color.white, PhoneLine = Hex("DDE2E7");
    public static readonly Color PhoneText = Hex("1B1F24"), PhoneMuted = Hex("5B6570"), PhoneIn = Color.white, PhoneOut = Hex("2F7BEA");
    // Phone, night (dark mode).
    public static readonly Color NightBg = Hex("121417"), NightBar = Hex("1C1F24"), NightLine = Hex("2B2F36");
    public static readonly Color NightText = Hex("E8EAED"), NightMuted = Hex("9AA0A6"), NightIn = Hex("2B2F36");
    // Nova World game UI.
    public static readonly Color GameText = Hex("2B3A2E"), GameMuted = Hex("5B6B5E"), GameGreen = Hex("3E8E5B");
    public static readonly Color GameGrey = Hex("E9EEE9"), GameSoft = Hex("F3F6F3"), GameRed = Hex("C2453A");
    // The diary.
    public static readonly Color Paper = Hex("FBF7EC"), Ink = Hex("2C3A55"), InkBrown = Hex("7A5C3E"), PaperLine = Hex("C9D8E6");
    public static readonly Color Margin = Hex("E8A0A0"), Desk = Hex("5B4636"), Tape = new Color(0.94f, 0.77f, 0.47f, 0.75f);

    // Avatar colours for people in chats (fill, initial).
    public static readonly Color MintFill = Hex("F3B6A3"), MintInk = Hex("7A3B26");
    public static readonly Color PhumFill = Hex("9FD3C7"), PhumInk = Hex("23574B");
    public static readonly Color FonFill = Hex("C9B8F0"), FonInk = Hex("45307A");
    public static readonly Color MomFill = Hex("F5D58A"), MomInk = Hex("6B4E12");
    public static readonly Color GreyFill = Hex("3A3F47"), GreyInk = Hex("E8EAED");

    static Font plex, plexBold, kanit, kanitBold, itim;
    static Sprite round;
    const int SpriteRadius = 32;

    public static Font Plex => plex != null ? plex : plex = Resources.Load<Font>("Fonts/IBMPlexSansThai-Regular");
    public static Font PlexBold => plexBold != null ? plexBold : plexBold = Resources.Load<Font>("Fonts/IBMPlexSansThai-SemiBold");
    public static Font Kanit => kanit != null ? kanit : kanit = Resources.Load<Font>("Fonts/Kanit-Regular");
    public static Font KanitBold => kanitBold != null ? kanitBold : kanitBold = Resources.Load<Font>("Fonts/Kanit-Bold");
    public static Font Itim => itim != null ? itim : itim = Resources.Load<Font>("Fonts/Itim-Regular");

    public static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out var color);
        return color;
    }

    public static Color Alpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);

    /// <summary>A white rounded square drawn once at runtime; sliced, it gives any corner radius (and circles).</summary>
    static Sprite Round
    {
        get
        {
            if (round != null) return round;
            const int size = SpriteRadius * 2 + 2;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color32[size * size];
            float center = size / 2f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // Distance from the nearest corner circle centre, anti-aliased over one pixel.
                float dx = Mathf.Max(0f, Mathf.Abs(x + 0.5f - center) - (center - SpriteRadius));
                float dy = Mathf.Max(0f, Mathf.Abs(y + 0.5f - center) - (center - SpriteRadius));
                float alpha = Mathf.Clamp01(SpriteRadius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            round = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(SpriteRadius, SpriteRadius, SpriteRadius, SpriteRadius));
            return round;
        }
    }

    // ---- Layout ----

    /// <summary>A screen-space canvas scaled from 1920x1080, drawn above the HUD.</summary>
    public static RectTransform Layer(string name, int order)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return (RectTransform)go.transform;
    }

    /// <summary>An empty rect anchored at one point of its parent (0..1), placed by its pivot.</summary>
    public static RectTransform Node(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    /// <summary>An empty rect filling its parent, inset by the given margins (left, bottom, right, top).</summary>
    public static RectTransform Fill(string name, Transform parent, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
        return rect;
    }

    /// <summary>Gives a rect a flat fill with rounded corners (radius 0 = square).</summary>
    public static Image Paint(RectTransform rect, Color color, float radius = 0f)
    {
        var image = rect.gameObject.GetComponent<Image>();
        if (image == null) image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        if (radius > 0f)
        {
            image.sprite = Round;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = SpriteRadius / radius;
        }
        return image;
    }

    public static Image Box(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, Color color, float radius = 0f)
        => Paint(Node(name, parent, anchor, pivot, position, size), color, radius);

    public static Image Circle(string name, Transform parent, Vector2 anchor, Vector2 position, float diameter, Color color)
        => Box(name, parent, anchor, new Vector2(0.5f, 0.5f), position, new Vector2(diameter, diameter), color, diameter / 2f);

    /// <summary>A Thai-ready label filling <paramref name="rect"/>.</summary>
    public static ThaiText Write(RectTransform rect, string content, Font font, int size, Color color, TextAnchor align = TextAnchor.UpperLeft)
    {
        var text = rect.gameObject.AddComponent<ThaiText>();
        text.font = font;
        text.fontSize = size;
        text.color = color;
        text.alignment = align;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.lineSpacing = 1.05f;
        text.supportRichText = true;
        text.raycastTarget = false;
        text.text = content;
        return text;
    }

    public static ThaiText Label(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size,
        string content, Font font, int fontSize, Color color, TextAnchor align = TextAnchor.UpperLeft)
        => Write(Node(name, parent, anchor, pivot, position, size), content, font, fontSize, color, align);

    /// <summary>Makes a painted rect clickable, with a slight darkening on press.</summary>
    public static Button Tap(Image image, Action onClick)
    {
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.highlightedColor = new Color(0.96f, 0.96f, 0.96f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
        colors.disabledColor = new Color(1f, 1f, 1f, 0.45f);
        colors.fadeDuration = 0.06f;
        button.colors = colors;
        button.onClick.AddListener(() => onClick?.Invoke());
        return button;
    }

    /// <summary>A rounded button with a centred label.</summary>
    public static Button MakeButton(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size,
        string label, Font font, int fontSize, Color fill, Color ink, float radius, Action onClick)
    {
        var image = Box(name, parent, anchor, pivot, position, size, fill, radius);
        Write(Fill("Label", image.transform, 12f, 0f, 12f, 0f), label, font, fontSize, ink, TextAnchor.MiddleCenter);
        return Tap(image, onClick);
    }

    /// <summary>An invisible full-screen catcher behind a panel (taps on it count as "go on").</summary>
    public static Image Shade(Transform parent, Color color, Action onTap = null)
    {
        var image = Paint(Fill("Shade", parent), color);
        if (onTap != null) Tap(image, onTap).transition = Selectable.Transition.None;
        return image;
    }

    /// <summary>Releases game input after an overlay, unless a 2D screen still holds it.</summary>
    public static void Unlock()
    {
        if (!AppScreen.IsOpen) GameInput.Locked = false;
    }
}
