using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nova World's own interface, drawn over the 3D town: the dialogue box for the main conversations and knocks
/// (GameUI.Dialogue.cs), chatter bubbles that float above avatars during play, the game's dialogs and toasts, and the
/// browser a link opens. Built at runtime in the game's look (white and green, Kanit). Directors drive it with coroutines.
/// </summary>
public partial class GameUI : MonoBehaviour
{
    static GameUI instance;

    RectTransform layer, toasts;
    readonly List<(RectTransform rect, Transform target)> follows = new List<(RectTransform, Transform)>();
    bool tapped;
    int choice = -1;

    /// <summary>The answer to the last Request, Offer, Modal or Browser (see each for the values).</summary>
    public int Picked { get; private set; }

    public static GameUI Get()
    {
        if (instance != null) return instance;
        instance = new GameObject("GameUI").AddComponent<GameUI>();
        instance.layer = Look.Layer("GameLayer", 200);
        instance.layer.SetParent(instance.transform, false);
        instance.toasts = Look.Node("Toasts", instance.layer, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(700f, 10f));
        return instance;
    }

    void OnDestroy() { if (instance == this) instance = null; }

    void Update()
    {
        if (GameInput.AdvancePressed) tapped = true;
        BobMarker();
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (cam == null) return;
        var bounds = layer.rect;
        foreach (var (rect, target) in follows)
        {
            if (rect == null || target == null) continue;
            var screen = cam.WorldToScreenPoint(target.position + Vector3.up * 2.55f);
            if (screen.z < 0f) { rect.gameObject.SetActive(false); continue; }
            rect.gameObject.SetActive(true);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(layer, screen, null, out var local);
            var size = rect.sizeDelta;
            float x = Mathf.Clamp(local.x, bounds.xMin + size.x / 2f + 24f, bounds.xMax - size.x / 2f - 24f);
            float y = Mathf.Clamp(local.y, bounds.yMin + 40f, bounds.yMax - size.y - 24f);
            rect.anchoredPosition = new Vector2(x, y);
        }
    }

    RectTransform Bubble(Transform target, float width)
    {
        var rect = Look.Node("Bubble", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(0f, -2000f), new Vector2(width, 100f));
        var body = Look.Paint(Look.Fill("Body", rect, 0f, 14f, 0f, 0f), Color.white, 18f);
        var shadow = body.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0.17f, 0.23f, 0.18f, 0.25f);
        shadow.effectDistance = new Vector2(0f, -4f);
        var tail = Look.Box("Tail", rect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 16f), new Vector2(22f, 22f), Color.white);
        tail.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        tail.transform.SetAsFirstSibling();
        follows.Add((rect, target));
        return body.rectTransform;
    }

    void Drop(RectTransform bubble)
    {
        follows.RemoveAll(f => f.rect == bubble || f.rect == null);
        if (bubble != null) Destroy(bubble.gameObject);
    }

    // ---- Chatter bubbles ----

    /// <summary>
    /// Talk that doesn't stop the game: a bubble over someone's head while the player keeps walking.
    /// It fades out after its reading time. Used for friends chatting during a quest. The main conversation
    /// goes in the dialogue box instead (<see cref="Say"/>).
    /// </summary>
    public void Chatter(Transform who, string name, string line, float delay = 0f)
    {
        StartCoroutine(ChatterRoutine(who, name, line, delay));
    }

    IEnumerator ChatterRoutine(Transform who, string name, string line, float delay)
    {
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
        if (who == null || !who.gameObject.activeInHierarchy) yield break;
        var rect = SpeechBubble(who, name, line, out var bar, out float barWidth);
        var group = rect.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        float total = Mathf.Max(Pace.Manual ? 4f : Pace.Seconds(line), 2.5f) + 0.6f;
        for (float t = 0f; t < total && rect != null; t += Time.unscaledDeltaTime)
        {
            if (bar != null) bar.sizeDelta = new Vector2(barWidth * (1f - t / total), bar.sizeDelta.y);
            group.alpha = Mathf.Min(1f, t / 0.15f, (total - t) / 0.35f);
            yield return null;
        }
        Drop(rect);
    }

    RectTransform SpeechBubble(Transform who, string name, string line, out RectTransform bar, out float barWidth)
    {
        var probe = Look.Label("Probe", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -3000f), new Vector2(460f, 40f), line, Look.Kanit, 28, Look.GameText);
        var size = probe.Measure(460f);
        Destroy(probe.gameObject);
        float textWidth = size.x >= 460f ? 460f : size.x / 0.97f + 4f;
        float width = Mathf.Max(textWidth + 44f, 180f);
        var body = Bubble(who, width);
        var rect = (RectTransform)body.parent;
        rect.sizeDelta = new Vector2(width, size.y + 72f + 16f);
        Look.Label("Name", body, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -12f), new Vector2(width - 44f, 28f), name, Look.KanitBold, 21, Look.GameGreen);
        Look.Label("Line", body, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -42f), new Vector2(textWidth, size.y), line, Look.Kanit, 28, Look.GameText);
        barWidth = width - 36f;
        var track = Look.Box("Track", body, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 10f), new Vector2(barWidth, 4f), Look.Alpha(Look.GameGreen, 0.15f), 2f);
        track.raycastTarget = false;
        var fill = Look.Box("Time", track.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(barWidth, 4f), Look.Alpha(Look.GameGreen, 0.7f), 2f);
        fill.raycastTarget = false;
        bar = fill.rectTransform;
        return rect;
    }

    // ---- Game dialogs and toasts ----

    /// <summary>
    /// A Nova World dialog in the middle of the screen. With <paramref name="password"/>, it has a password field the player
    /// taps to type into, and the first button only works once something is typed. Picked = the button index.
    /// </summary>
    public IEnumerator Modal(string heading, string body, bool password, params string[] buttons)
    {
        GameInput.Locked = true;
        var root = Look.Fill("Modal", layer);
        Look.Paint(root, new Color(0.05f, 0.09f, 0.07f, 0.55f));
        const float width = 660f, inner = width - 64f;
        var panel = Look.Box("Panel", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, 100f), Color.white, 18f).rectTransform;
        Look.Label("Heading", panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -28f), new Vector2(inner, 48f), heading, Look.KanitBold, 34, Look.GameText);
        var text = Look.Label("Body", panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -84f), new Vector2(inner, 40f), body, Look.Kanit, 25, Look.GameMuted);
        float y = 84f + text.Measure(inner).y + 22f;
        text.rectTransform.sizeDelta = new Vector2(inner, y - 84f);

        bool typed = !password;
        if (password)
        {
            var field = Look.Box("Field", panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -y), new Vector2(inner, 60f), Look.GameSoft, 10f);
            var dots = Look.Write(Look.Fill("Text", field.transform, 18f, 0f, 18f, 0f), "<color=#5B6B5E>รหัสผ่านใหม่</color>", Look.Kanit, 26, Look.GameText, TextAnchor.MiddleLeft);
            Look.Tap(field, () => { if (!typed) StartCoroutine(TypeDots(dots, () => typed = true)); });
            y += 60f + 22f;
        }

        choice = -1;
        float buttonWidth = (inner - (buttons.Length - 1) * 12f) / buttons.Length;
        var first = default(Button);
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            var button = Look.MakeButton("Button" + i, panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f + i * (buttonWidth + 12f), -y),
                new Vector2(buttonWidth, 60f), buttons[i], Look.KanitBold, 25, i == 0 ? Look.GameGreen : Look.GameGrey, i == 0 ? Color.white : Look.GameText, 12f,
                () => choice = index);
            if (i == 0) first = button;
        }
        panel.sizeDelta = new Vector2(width, y + 60f + 30f);

        while (choice < 0)
        {
            if (first != null) first.interactable = typed;
            yield return null;
        }
        Picked = choice;
        Destroy(root.gameObject);
        Look.Unlock();
    }

    IEnumerator TypeDots(Text label, System.Action done)
    {
        for (int i = 1; i <= 10; i++)
        {
            label.text = new string('•', i);
            yield return new WaitForSecondsRealtime(0.07f);
        }
        done();
    }

    /// <summary>A short game message under the top of the screen; it fades by itself.</summary>
    public void Toast(string text, bool bad = false)
    {
        StartCoroutine(ShowToast(text, bad));
    }

    IEnumerator ShowToast(string text, bool bad)
    {
        var pill = Look.Box("Toast", toasts, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -toasts.childCount * 66f), new Vector2(660f, 56f),
            bad ? new Color(0.45f, 0.1f, 0.08f, 0.85f) : new Color(0.08f, 0.12f, 0.1f, 0.78f), 28f);
        Look.Write(Look.Fill("Text", pill.transform, 24f, 0f, 24f, 0f), text, Look.Kanit, 24, Color.white, TextAnchor.MiddleCenter);
        var group = pill.gameObject.AddComponent<CanvasGroup>();
        yield return new WaitForSecondsRealtime(3f);
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
        {
            group.alpha = 1f - t / 0.4f;
            yield return null;
        }
        Destroy(pill.gameObject);
        yield return null;
        for (int i = 0; i < toasts.childCount; i++)
            ((RectTransform)toasts.GetChild(i)).anchoredPosition = new Vector2(0f, -i * 66f);
    }

    // ---- The browser a link opens ----

    /// <summary>
    /// Opens the free-skin link in a browser window. The only giveaways are the address and the small print.
    /// Picked: 0 closed the tab, 1 typed the password and pressed the button.
    /// </summary>
    public IEnumerator Browser(string address, string userName)
    {
        GameInput.Locked = true;
        var root = Look.Fill("Browser", layer);
        Look.Paint(root, new Color(0f, 0f, 0f, 0.45f));
        var window = Look.Box("Window", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1180f, 940f), Look.Hex("DEE1E6"), 14f);
        window.gameObject.AddComponent<Mask>();
        var w = window.rectTransform;

        // Tab strip and address bar (system font, like a real browser).
        var tab = Look.Box("Tab", w, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -8f), new Vector2(380f, 48f), Color.white, 12f);
        Look.Label("Title", tab.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(300f, 34f), "Nova World - รับของรางวัล", Look.Plex, 20, Look.PhoneText, TextAnchor.MiddleLeft);
        choice = -1;
        Look.MakeButton("CloseTab", tab.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, 0f), new Vector2(36f, 36f), "×", Look.Plex, 26, Look.PhoneMuted, Look.PhoneMuted, 18f, () => choice = 0)
            .GetComponent<Image>().color = Color.white;
        var bar = Look.Box("Toolbar", w, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(1180f, 64f), Color.white);
        Look.Label("Nav", bar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(110f, 40f), "‹   ›   ↻", Look.Plex, 26, Look.PhoneMuted, TextAnchor.MiddleLeft);
        var url = Look.Box("Address", bar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(140f, 0f), new Vector2(1010f, 44f), Look.Hex("F1F3F4"), 22f);
        Look.Label("Url", url.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(22f, 0f), new Vector2(960f, 34f), address, Look.Plex, 22, Look.PhoneText, TextAnchor.MiddleLeft);

        // The page: a copy of the game's look, made in a hurry.
        var page = Look.Paint(Look.Fill("Page", w, 0f, 0f, 0f, 116f), Look.Hex("2A1E4A")).rectTransform;
        var banner = Look.Box("Banner", page, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1180f, 200f), Look.Hex("4B2F86"));
        Look.Label("Logo", banner.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(900f, 80f), "NOVA WORLD", Look.KanitBold, 64, Look.Hex("FFD45C"), TextAnchor.MiddleCenter);
        Look.Label("Tagline", banner.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -124f), new Vector2(900f, 36f), "กิจกรรมพิเศษ แจกฟรีวันนี้วันเดียว", Look.Kanit, 25, Look.Hex("E9DDFF"), TextAnchor.MiddleCenter);

        var column = Look.Node("Column", page, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -224f), new Vector2(600f, 560f));
        Look.Label("Offer", column, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(430f, 46f), "รับสกิน Legendary “ราชาแห่งดวงดาว”", Look.KanitBold, 30, Color.white);
        Look.Label("Left", column, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(0f, 4f), new Vector2(160f, 26f), "เหลือเวลาอีก", Look.Kanit, 19, Look.Hex("CFC3EE"), TextAnchor.UpperRight);
        var countdown = Look.Label("Countdown", column, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(0f, -20f), new Vector2(160f, 56f), "04:59", Look.KanitBold, 44, Look.Hex("FF6B6B"), TextAnchor.UpperRight);

        bool userTyped = false, passTyped = false, submitting = false;
        var userField = PageField(column, "ชื่อผู้ใช้ Nova World", 96f, out var userText);
        var passField = PageField(column, "รหัสผ่าน", 204f, out var passText);
        Look.Tap(userField, () => { if (!userTyped) StartCoroutine(TypeText(userText, userName, () => userTyped = true)); });
        Look.Tap(passField, () => { if (!passTyped) StartCoroutine(TypeDots(passText, () => passTyped = true)); });
        var claim = Look.MakeButton("Claim", column, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -330f), new Vector2(600f, 66f), "รับสกินเลย",
            Look.KanitBold, 28, Look.Hex("FFD45C"), Look.Hex("2A1E4A"), 10f, () => { if (passTyped) choice = 1; });
        Look.Label("Small", column, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -420f), new Vector2(600f, 28f), "© 2026 N0va World Corp. สงวนลิขสิทธิ์", Look.Plex, 18, Look.Hex("9D90C4"), TextAnchor.MiddleCenter);

        float left = 299f;
        while (choice < 0)
        {
            left -= Time.unscaledDeltaTime;
            if (left < 280f) left = 299f; // the "deadline" quietly starts over
            countdown.text = $"{(int)left / 60:00}:{(int)left % 60:00}";
            claim.interactable = passTyped && !submitting;
            yield return null;
        }

        Picked = choice;
        if (choice == 1)
        {
            claim.GetComponentInChildren<Text>().text = "กำลังตรวจสอบ…";
            yield return new WaitForSecondsRealtime(1.6f);
        }
        Destroy(root.gameObject);
        Look.Unlock();
    }

    static Image PageField(RectTransform column, string label, float top, out ThaiText text)
    {
        Look.Label(label, column, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -top), new Vector2(600f, 28f), label, Look.Kanit, 20, Look.Hex("CFC3EE"));
        var field = Look.Box(label + "Field", column, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -top - 34f), new Vector2(600f, 58f), Color.white, 8f);
        text = Look.Write(Look.Fill("Text", field.transform, 18f, 0f, 18f, 0f), "", Look.Plex, 25, Look.PhoneText, TextAnchor.MiddleLeft);
        return field;
    }

    IEnumerator TypeText(Text label, string value, System.Action done)
    {
        for (int i = 1; i <= value.Length; i++)
        {
            label.text = value.Substring(0, i);
            yield return new WaitForSecondsRealtime(0.05f);
        }
        done();
    }
}
