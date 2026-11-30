using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A reply the player can pick in a chat. <see cref="send"/> is posted as their message; null means an action (call, block…).</summary>
public struct Opt
{
    public string label, send;
    public static Opt Say(string text) => new Opt { label = text, send = text };
    public static Opt Say(string label, string text) => new Opt { label = label, send = text };
    public static Opt Act(string label) => new Opt { label = label };
}

/// <summary>
/// The player's phone, held up in front of the screen: a plain messenger (one chat or a group), a call screen,
/// and notification banners at the top of the screen. Built at runtime; directors drive it with coroutines:
/// <c>yield return phone.Open("มิ้นท์", "ออนไลน์", Look.MintFill, Look.MintInk); yield return phone.In("ว่างป่ะ");</c>
/// </summary>
public class PhoneUI : MonoBehaviour
{
    const float ScreenWidth = 512f, HeaderHeight = 124f, InputHeight = 104f, BubbleMax = 352f, Side = 16f;

    static PhoneUI instance;

    RectTransform layer, phone, screen, content, viewport, replies, inputText, callRoot, bannerRoot;
    Image shade, screenFill, header, inputBar, inputField;
    ThaiText title, status, inputLabel;
    Image avatar;
    ThaiText avatarLetter;
    readonly List<RectTransform> items = new List<RectTransform>();
    readonly List<float> gaps = new List<float>();
    RectTransform readRow;
    string lastSender;
    bool night, group, tapped, chatEnded;
    float scroll, scrollTarget;
    Coroutine banner;

    /// <summary>Index of the option picked in the last <see cref="Reply"/>.</summary>
    public int Picked { get; private set; }
    public bool IsOpen => phone != null && phone.gameObject.activeSelf;

    public static PhoneUI Get()
    {
        if (instance != null) return instance;
        instance = new GameObject("PhoneUI").AddComponent<PhoneUI>();
        instance.Build();
        return instance;
    }

    void OnDestroy() { if (instance == this) instance = null; }

    Color Bg => night ? Look.NightBg : Look.PhoneBg;
    Color Bar => night ? Look.NightBar : Look.PhoneBar;
    Color Line => night ? Look.NightLine : Look.PhoneLine;
    Color Ink => night ? Look.NightText : Look.PhoneText;
    Color Muted => night ? Look.NightMuted : Look.PhoneMuted;
    Color InFill => night ? Look.NightIn : Look.PhoneIn;
    Color LinkInk => night ? Look.Hex("8AB4F8") : Look.PhoneOut;

    void Build()
    {
        layer = Look.Layer("PhoneLayer", 300);
        layer.SetParent(transform, false);
        shade = Look.Shade(layer, new Color(0f, 0f, 0f, 0.55f));

        phone = Look.Box("Phone", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(ScreenWidth + 28f, 1010f), Look.Hex("0E0F11"), 58f).rectTransform;
        var screenImage = Look.Paint(Look.Fill("Screen", phone, 14f, 14f, 14f, 14f), Look.PhoneBg, 46f);
        screenImage.gameObject.AddComponent<Mask>();
        screen = screenImage.rectTransform;
        screenFill = screenImage;

        // Header: back arrow, avatar, name, status.
        header = Look.Box("Header", screen, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(ScreenWidth, HeaderHeight), Color.white);
        Look.Box("Line", header.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(ScreenWidth, 2f), Look.PhoneLine);
        Look.Label("Back", header.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 14f), new Vector2(40f, 64f), "‹", Look.Plex, 56, Look.PhoneText, TextAnchor.MiddleLeft).name = "Back";
        avatar = Look.Circle("Avatar", header.transform, new Vector2(0f, 0f), new Vector2(96f, 46f), 58f, Look.MintFill);
        avatarLetter = Look.Write(Look.Fill("Letter", avatar.transform), "", Look.PlexBold, 26, Look.MintInk, TextAnchor.MiddleCenter);
        title = Look.Label("Title", header.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(140f, 46f), new Vector2(340f, 44f), "", Look.PlexBold, 30, Look.PhoneText, TextAnchor.MiddleLeft);
        status = Look.Label("Status", header.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(140f, 14f), new Vector2(340f, 32f), "", Look.Plex, 21, Look.PhoneMuted, TextAnchor.MiddleLeft);

        viewport = Look.Fill("Messages", screen, 0f, InputHeight, 0f, HeaderHeight);
        viewport.gameObject.AddComponent<RectMask2D>();
        content = Look.Node("Content", viewport, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(ScreenWidth, 10f));

        // Bottom: message field. Suggested replies stack above it while the player has to answer.
        inputBar = Look.Box("Input", screen, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(ScreenWidth, InputHeight), Color.white);
        inputField = Look.Box("Field", inputBar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, 8f), new Vector2(ScreenWidth - 104f, 64f), Look.Hex("F5F7F9"), 32f);
        inputLabel = Look.Write(Look.Fill("Text", inputField.transform, 24f, 0f, 16f, 0f), "Aa", Look.Plex, 26, Look.PhoneMuted, TextAnchor.MiddleLeft);
        var send = Look.Circle("Send", inputBar.transform, new Vector2(1f, 0.5f), new Vector2(-48f, 8f), 64f, Look.PhoneOut);
        Look.Write(Look.Fill("Label", send.transform), "ส่ง", Look.PlexBold, 20, Color.white, TextAnchor.MiddleCenter);
        replies = Look.Node("Replies", screen, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-Side, InputHeight + 10f), new Vector2(ScreenWidth - 2f * Side, 10f));

        // Tapping anywhere on the screen hurries things along (used by "tap to go on" waits).
        Look.Tap(screenImage, () => tapped = true).transition = Selectable.Transition.None;

        bannerRoot = Look.Node("Banners", layer, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(660f, 10f));
        phone.gameObject.SetActive(false);
        shade.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!IsOpen) return;
        if (GameInput.AdvancePressed) tapped = true;
        scroll = Mathf.Lerp(scroll, scrollTarget, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
        content.anchoredPosition = new Vector2(0f, scroll);
    }

    // ---- Opening and closing ----

    /// <summary>Raises the phone on a chat. <paramref name="night"/> switches to dark mode; <paramref name="isGroup"/> shows senders.</summary>
    public IEnumerator Open(string chatTitle, string chatStatus, Color fill, Color ink, bool isNight = false, bool isGroup = false)
    {
        GameInput.Locked = true;
        night = isNight;
        group = isGroup;
        chatEnded = false;
        Clear();
        if (callRoot != null) Destroy(callRoot.gameObject);

        screenFill.color = Bg;
        header.color = Bar;
        header.transform.Find("Line").GetComponent<Image>().color = Line;
        header.transform.Find("Back").GetComponent<Text>().color = Ink;
        inputBar.color = Bar;
        inputField.color = night ? Look.NightLine : Look.Hex("F5F7F9");
        title.color = Ink;
        status.color = Muted;
        inputLabel.color = Muted;
        title.text = chatTitle;
        status.text = chatStatus;
        avatar.color = fill;
        avatarLetter.color = ink;
        avatarLetter.text = Initial(chatTitle);
        shade.color = new Color(0f, 0f, 0f, night ? 0.82f : 0.55f);

        // Already up: just switch to the other chat, like tapping another conversation.
        if (phone.gameObject.activeSelf) yield break;
        shade.gameObject.SetActive(true);
        phone.gameObject.SetActive(true);
        yield return Slide(-1100f, 0f, 0.28f);
    }

    /// <summary>Changes the line under the chat name (e.g. to show the clock while the evening runs out).</summary>
    public void SetStatus(string text)
    {
        if (status != null) status.text = text;
    }

    public IEnumerator Close()
    {
        yield return EndPrompt();
        yield return Slide(0f, -1100f, 0.22f);
        phone.gameObject.SetActive(false);
        shade.gameObject.SetActive(false);
        Clear();
        Look.Unlock();
    }

    /// <summary>
    /// Once the last message is in, a "close chat" button tells the player the conversation is over.
    /// Skipped when the player just ended it themselves with a reply such as "ปิดแชต".
    /// </summary>
    IEnumerator EndPrompt()
    {
        if (chatEnded || !IsOpen) yield break;
        ClearReplies();
        var pill = Look.Box("Done", replies, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(230f, 62f), LinkInk, 31f);
        var label = Look.Write(Look.Fill("Label", pill.transform), "ปิดแชต", Look.PlexBold, 26, Color.white, TextAnchor.MiddleCenter);
        bool done = false;
        Look.Tap(pill, () => done = true);
        replies.sizeDelta = new Vector2(ScreenWidth - 2f * Side, 72f);
        viewport.offsetMin = new Vector2(0f, InputHeight + 82f);
        Relayout();
        // The chat closes by itself after a moment (the bar inside the pill drains); a tap closes it sooner.
        var drain = Look.Box("Drain", pill.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(230f, 62f), Look.Alpha(Color.white, 0.22f), 31f);
        drain.raycastTarget = false;
        drain.transform.SetAsFirstSibling();
        yield return null;
        float wait = Pace.Manual ? float.MaxValue : 2.4f;
        for (float t = 0f; !done && !GameInput.AdvancePressed && t < wait; t += Time.unscaledDeltaTime)
        {
            drain.rectTransform.sizeDelta = new Vector2(230f * Mathf.Clamp01(1f - t / 2.4f), 62f);
            yield return null;
        }
        tapped = false;
        ClearReplies();
        chatEnded = true;
    }

    IEnumerator Slide(float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / seconds);
            phone.anchoredPosition = new Vector2(0f, Mathf.Lerp(from, to, k));
            yield return null;
        }
        phone.anchoredPosition = new Vector2(0f, to);
    }

    void Clear()
    {
        foreach (var item in items) Destroy(item.gameObject);
        items.Clear();
        gaps.Clear();
        readRow = null;
        lastSender = null;
        scroll = scrollTarget = 0f;
        ClearReplies();
        inputLabel.text = "Aa";
    }

    static string Initial(string name) => string.IsNullOrEmpty(name) ? "" : name.Substring(0, char.IsSurrogate(name[0]) ? 2 : 1).ToUpperInvariant();

    // ---- Messages ----

    /// <summary>A small centred line: a day, a time, or "มิ้นท์ ออกจากกลุ่ม".</summary>
    public void Stamp(string text)
    {
        var row = Row(40f, 18f);
        var label = Look.Label("Stamp", row, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400f, 34f), text, Look.Plex, 20, Muted, TextAnchor.MiddleCenter);
        var width = label.Measure(400f).x;
        if (!night)
        {
            var pill = Look.Box("Pill", row, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width + 30f, 32f), Look.PhoneLine, 16f);
            pill.transform.SetAsFirstSibling();
        }
        Relayout();
    }

    /// <summary>The other person types, then their message appears.</summary>
    public IEnumerator In(string text) => From(null, text);

    /// <summary>A message from <paramref name="sender"/> (group chats show the name and avatar).</summary>
    public IEnumerator From(string sender, string text, float typing = -1f)
    {
        yield return Typing(sender, typing >= 0f ? typing : Mathf.Clamp(0.45f + text.Length * 0.025f, 0.6f, 1.6f));
        Bubble(text, false, sender, false);
        Sfx.Received(0.3f);
        yield return Pause(0.35f);
    }

    IEnumerator Typing(string sender, float seconds)
    {
        var dots = Bubble("•••", false, sender, true);
        for (float t = 0f; t < seconds && !tapped; t += Time.unscaledDeltaTime)
        {
            dots.GetComponentInChildren<Text>().color = Look.Alpha(Muted, 0.45f + 0.55f * Mathf.PingPong(t * 2.5f, 1f));
            yield return null;
        }
        tapped = false;
        RemoveItem(dots);
    }

    /// <summary>A link preview card (e.g. a news story someone forwards).</summary>
    public IEnumerator Link(string sender, string headline, string site, Color tint, string kicker = "เตือนภัย")
    {
        yield return Typing(sender, 0.8f);
        lastSender = sender;
        var row = Row(0f, 10f);
        float x = group ? 66f : Side;
        var card = Look.Box("Card", row, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, 0f), new Vector2(BubbleMax, 10f), InFill, 22f);
        card.gameObject.AddComponent<Mask>();
        var image = Look.Box("Image", card.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(BubbleMax, 150f), tint);
        Look.Label("Kicker", image.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 14f), new Vector2(BubbleMax - 36f, 60f), kicker, Look.PlexBold, 44, Color.white, TextAnchor.LowerLeft);
        var head = Look.Label("Headline", card.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -162f), new Vector2(BubbleMax - 32f, 10f), headline, Look.PlexBold, 24, Ink);
        head.lineSpacing = 0.88f;
        float h = head.Measure(BubbleMax - 32f).y;
        head.rectTransform.sizeDelta = new Vector2(BubbleMax - 32f, h);
        Look.Label("Site", card.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -170f - h), new Vector2(BubbleMax - 32f, 30f), site, Look.Plex, 19, Muted);
        float height = 170f + h + 44f;
        card.rectTransform.sizeDelta = new Vector2(BubbleMax, height);
        row.sizeDelta = new Vector2(ScreenWidth, height);
        Relayout();
        yield return Pause(0.5f);
    }

    /// <summary>The player's own message (blue, on the right), then "อ่านแล้ว" under it.</summary>
    public IEnumerator Out(string text)
    {
        yield return TypeIntoField(text);
        Bubble(text, true, null, false);
        Sfx.Sent(0.25f);
        yield return Pause(0.6f);
        if (readRow != null) RemoveItem(readRow);
        readRow = Row(26f, 4f);
        Look.Label("Read", readRow, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-Side - 4f, 0f), new Vector2(200f, 26f), "อ่านแล้ว", Look.Plex, 18, Muted, TextAnchor.MiddleRight);
        Relayout();
    }

    IEnumerator TypeIntoField(string text)
    {
        inputLabel.color = Ink;
        string shown = text.Length > 26 ? text.Substring(0, 26) + "…" : text;
        for (int i = 1; i <= shown.Length; i += 2)
        {
            inputLabel.text = shown.Substring(0, Mathf.Min(i, shown.Length));
            yield return new WaitForSecondsRealtime(0.02f);
        }
        inputLabel.text = shown;
        yield return new WaitForSecondsRealtime(0.25f);
        inputLabel.text = "Aa";
        inputLabel.color = Muted;
    }

    RectTransform Bubble(string text, bool outgoing, string sender, bool typing)
    {
        if (!typing) chatEnded = false;
        bool showName = group && !outgoing && sender != null && sender != lastSender;
        float gap = items.Count == 0 ? 16f : (outgoing ? (lastSender == "me" ? 6f : 16f) : (sender == lastSender ? 6f : 16f));
        if (!typing) lastSender = outgoing ? "me" : sender;

        var row = Row(10f, gap);
        float left = group && !outgoing ? 66f : Side;
        float top = 0f;
        if (showName)
        {
            Look.Label("Name", row, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(left + 6f, 0f), new Vector2(300f, 28f), sender, Look.Plex, 19, Muted);
            top = 30f;
        }
        if (group && !outgoing && (showName || typing))
        {
            var (fill, ink) = AvatarColors(sender);
            var face = Look.Circle("Avatar", row, new Vector2(0f, 1f), new Vector2(Side + 22f, -top - 22f), 44f, fill);
            Look.Write(Look.Fill("Letter", face.transform), Initial(sender), Look.PlexBold, 20, ink, TextAnchor.MiddleCenter);
        }

        var fillColor = outgoing ? Look.PhoneOut : InFill;
        var inkColor = outgoing ? Color.white : (typing ? Muted : Ink);
        var anchor = outgoing ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        var bubble = Look.Box("Bubble", row, anchor, anchor, new Vector2(outgoing ? -Side : left, -top), new Vector2(100f, 50f), fillColor, 22f);
        var label = Look.Write(Look.Node("Text", bubble.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -11f), new Vector2(BubbleMax - 32f, 40f)),
            text, Look.Plex, 27, inkColor);
        label.lineSpacing = 0.88f;
        var size = label.Measure(BubbleMax - 32f);
        float width = size.x >= BubbleMax - 32f ? BubbleMax - 32f : size.x / 0.97f + 4f;
        label.rectTransform.sizeDelta = new Vector2(width, size.y);
        bubble.rectTransform.sizeDelta = new Vector2(width + 32f, size.y + 24f);
        row.sizeDelta = new Vector2(ScreenWidth, top + size.y + 24f);
        Relayout();
        return row;
    }

    static (Color, Color) AvatarColors(string sender)
    {
        switch (sender)
        {
            case "มิ้นท์": return (Look.MintFill, Look.MintInk);
            case "ภูมิ": return (Look.PhumFill, Look.PhumInk);
            case "ฝน": return (Look.FonFill, Look.FonInk);
            case "แม่": return (Look.MomFill, Look.MomInk);
            default: return (Look.Hex("B8C4D6"), Look.Hex("2F3B52"));
        }
    }

    RectTransform Row(float height, float gap)
    {
        var row = Look.Node("Row", content, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(ScreenWidth, height));
        items.Add(row);
        gaps.Add(gap);
        return row;
    }

    void RemoveItem(RectTransform row)
    {
        int index = items.IndexOf(row);
        if (index < 0) return;
        items.RemoveAt(index);
        gaps.RemoveAt(index);
        Destroy(row.gameObject);
        Relayout();
    }

    /// <summary>Stacks the rows from the top and scrolls so the newest one sits just above the input bar (or the replies).</summary>
    void Relayout()
    {
        float y = 0f;
        for (int i = 0; i < items.Count; i++)
        {
            y += gaps[i];
            items[i].anchoredPosition = new Vector2(0f, -y);
            y += items[i].sizeDelta.y;
        }
        y += 18f;
        content.sizeDelta = new Vector2(ScreenWidth, y);
        float visible = viewport.rect.height;
        scrollTarget = Mathf.Max(0f, y - visible);
    }

    IEnumerator Pause(float seconds)
    {
        for (float t = 0f; t < seconds && !tapped; t += Time.unscaledDeltaTime) yield return null;
        tapped = false;
    }

    // ---- Answering ----

    /// <summary>Shows the replies above the message field and waits for one. A message reply is then sent as the player's bubble.</summary>
    public IEnumerator Reply(params Opt[] options)
    {
        ClearReplies();
        Picked = -1;
        float y = 0f;
        for (int i = options.Length - 1; i >= 0; i--)
        {
            int index = i;
            var pill = Look.Box("Reply" + i, replies, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(0f, y), new Vector2(200f, 60f),
                night ? Look.NightLine : Color.white, 30f);
            var label = Look.Write(Look.Fill("Label", pill.transform, 24f, 0f, 24f, 0f), options[i].label, Look.PlexBold, 24, LinkInk, TextAnchor.MiddleCenter);
            // Measure against the room left after the one-line padding below, so a label that "just fits" can't
            // end up wider than the pill and wrap inside a one-line pill.
            float room = ScreenWidth - 2f * Side - 48f;
            var size = label.Measure((room - 4f) * 0.97f);
            float width = Mathf.Min(ScreenWidth - 2f * Side, size.x / 0.97f + 4f + 48f);
            float height = Mathf.Max(60f, size.y + 26f);
            pill.rectTransform.sizeDelta = new Vector2(width, height);
            Look.Tap(pill, () => Picked = index);
            y += height + 10f;
        }
        replies.sizeDelta = new Vector2(ScreenWidth - 2f * Side, y);
        viewport.offsetMin = new Vector2(0f, InputHeight + y + 10f);
        Relayout();

        yield return new WaitUntil(() => Picked >= 0);
        var picked = options[Picked];
        ClearReplies();
        if (picked.send != null) yield return Out(picked.send);
        else chatEnded = true;
    }

    void ClearReplies()
    {
        for (int i = replies.childCount - 1; i >= 0; i--) Destroy(replies.GetChild(i).gameObject);
        viewport.offsetMin = new Vector2(0f, InputHeight);
        Relayout();
    }

    /// <summary>Waits for a tap on the phone (or E / Space).</summary>
    public IEnumerator WaitTap()
    {
        tapped = false;
        yield return new WaitUntil(() => tapped);
        tapped = false;
    }

    // ---- Calls ----

    /// <summary>A voice call over the chat: the other person's lines appear as captions, one per tap. Ends with the red button.</summary>
    public IEnumerator Call(string name, Color fill, Color ink, params string[] lines)
    {
        callRoot = Look.Fill("Call", screen);
        Look.Paint(callRoot, Look.Hex("1C1F24"));
        var face = Look.Circle("Avatar", callRoot, new Vector2(0.5f, 1f), new Vector2(0f, -230f), 170f, fill);
        Look.Write(Look.Fill("Letter", face.transform), Initial(name), Look.PlexBold, 64, ink, TextAnchor.MiddleCenter);
        Look.Label("Name", callRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -340f), new Vector2(460f, 50f), name, Look.PlexBold, 38, Look.NightText, TextAnchor.MiddleCenter);
        var timer = Look.Label("Timer", callRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -396f), new Vector2(460f, 34f), "กำลังโทร…", Look.Plex, 24, Look.NightMuted, TextAnchor.MiddleCenter);
        var caption = Look.Label("Caption", callRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 230f), new Vector2(440f, 260f), "", Look.Plex, 28, Look.NightText, TextAnchor.LowerCenter);
        bool hungUp = false;
        var end = Look.Circle("End", callRoot, new Vector2(0.5f, 0f), new Vector2(0f, 120f), 96f, Look.Hex("E5484D"));
        Look.Write(Look.Fill("Label", end.transform), "วางสาย", Look.PlexBold, 20, Color.white, TextAnchor.MiddleCenter);
        var endButton = Look.Tap(end, () => hungUp = true);
        endButton.interactable = false;
        var tap = Look.Paint(Look.Fill("Tap", callRoot, 0f, 200f, 0f, 0f), new Color(0f, 0f, 0f, 0f));
        Look.Tap(tap, () => tapped = true).transition = Selectable.Transition.None;

        yield return new WaitForSecondsRealtime(1.4f);
        float started = Time.unscaledTime;
        foreach (var line in lines)
        {
            caption.text = line;
            timer.text = Clock(Time.unscaledTime - started);
            yield return Pause(0.6f);
            tapped = false;
            while (!tapped)
            {
                timer.text = Clock(Time.unscaledTime - started);
                yield return null;
            }
            tapped = false;
        }
        endButton.interactable = true;
        caption.text = "";
        while (!hungUp && !tapped)
        {
            timer.text = Clock(Time.unscaledTime - started);
            yield return null;
        }
        tapped = false;
        timer.text = "วางสายแล้ว";
        yield return new WaitForSecondsRealtime(0.6f);
        Destroy(callRoot.gameObject);
        callRoot = null;
    }

    static string Clock(float seconds) => $"{(int)seconds / 60:00}:{(int)seconds % 60:00}";

    // ---- Banners (outside the phone, top of the screen) ----

    /// <summary>A notification sliding in at the top of the screen, gone after a few seconds or a tap.</summary>
    public IEnumerator Banner(string app, string heading, string body, float hold = 3.2f)
    {
        layer.gameObject.SetActive(true);
        var card = Look.Box("Banner", bannerRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 140f), new Vector2(660f, 132f), Look.Hex("F7F8FA"), 28f);
        var shadow = card.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.25f);
        shadow.effectDistance = new Vector2(0f, -4f);
        var icon = Look.Box("Icon", card.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -22f), new Vector2(34f, 34f), Look.GameGreen, 9f);
        Look.Write(Look.Fill("Letter", icon.transform), app.Substring(0, 1), Look.PlexBold, 18, Color.white, TextAnchor.MiddleCenter);
        Look.Label("App", card.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(66f, -22f), new Vector2(560f, 34f), app + "  ·  ตอนนี้", Look.Plex, 19, Look.PhoneMuted, TextAnchor.MiddleLeft);
        Look.Label("Heading", card.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -60f), new Vector2(610f, 32f), heading, Look.PlexBold, 24, Look.PhoneText, TextAnchor.MiddleLeft);
        Look.Label("Body", card.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -92f), new Vector2(610f, 32f), body, Look.Plex, 23, Look.PhoneText, TextAnchor.MiddleLeft);
        bool closed = false;
        Look.Tap(card, () => closed = true).transition = Selectable.Transition.None;
        Sfx.Ping(0.3f);

        var rect = card.rectTransform;
        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
        {
            rect.anchoredPosition = new Vector2(0f, Mathf.Lerp(140f, -24f, Mathf.SmoothStep(0f, 1f, t / 0.3f)));
            yield return null;
        }
        rect.anchoredPosition = new Vector2(0f, -24f);
        for (float t = 0f; t < hold && !closed; t += Time.unscaledDeltaTime) yield return null;
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            rect.anchoredPosition = new Vector2(0f, Mathf.Lerp(-24f, 140f, t / 0.25f));
            yield return null;
        }
        Destroy(card.gameObject);
    }

    /// <summary>Starts a banner without waiting for it.</summary>
    public void Notify(string app, string heading, string body, float hold = 3.2f)
    {
        if (banner != null) StopCoroutine(banner);
        for (int i = bannerRoot.childCount - 1; i >= 0; i--) Destroy(bannerRoot.GetChild(i).gameObject);
        banner = StartCoroutine(Banner(app, heading, body, hold));
    }
}
