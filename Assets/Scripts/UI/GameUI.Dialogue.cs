using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The main conversations in Nova World, shown the way a story game shows them: a wide box across the bottom of the
/// screen with the speaker's name plate, a line that types itself out and a thin bar that drains while it is up.
/// A small marker bobs over the speaker's head so it's clear who is talking. Small talk during play stays in
/// bubbles over heads (<see cref="Chatter"/>).
///
/// Friend requests and link messages are "knocks" in the same box: the camera frames the visitor over the player's
/// shoulder, they say their note, and the player can open their profile before deciding. The answers stack above
/// the box in one colour, so none of them looks like the right one.
///
/// The box stays up between lines that follow each other, and the camera stays on a visitor until someone else
/// speaks or the conversation ends.
/// </summary>
public partial class GameUI
{
    const float BoxWidth = 1480f, BoxMinHeight = 228f, BoxBottom = 34f, BoxInset = 56f;
    const float CharsPerSecond = 42f;
    static readonly Color BoxFill = new Color(0.035f, 0.055f, 0.045f, 0.9f);
    static readonly Color LinkInk = new Color(0.56f, 0.77f, 1f);

    RectTransform dialogue, box, plate, timeFill, options, marker, arrow, card;
    ThaiText plateName, kindText, lineText, linkText;
    Image hint;
    GameObject profileButton, timeTrack;
    int conversation;
    OrbitCamera rig;
    Transform framed, frameView;

    /// <summary>Whether the player opened the profile card during the last Request or Offer.</summary>
    public bool ViewedProfile { get; private set; }

    // ---- Lines ----

    /// <summary>
    /// A line of the main conversation, in the dialogue box. It types itself out (a tap shows it all), then goes on by
    /// itself after its reading time (see <see cref="Pace"/>); a tap skips ahead.
    /// </summary>
    public IEnumerator Say(Transform who, string name, string line)
    {
        GameInput.Locked = true;
        if (framed != null && who != framed) Unframe(); // someone else speaks: give the camera back
        OpenBox(who, name, null, false);
        Sfx.Pop(0.08f);

        yield return null;
        tapped = false;
        float total = Pace.Seconds(line), start = Time.unscaledTime;
        yield return TypeOut(lineText, line, () => SetTime(1f - (Time.unscaledTime - start) / total));
        hint.gameObject.SetActive(Pace.Manual);
        while (!tapped && (Pace.Manual || Time.unscaledTime - start < total))
        {
            SetTime(Pace.Manual ? 1f : 1f - (Time.unscaledTime - start) / total);
            yield return null;
        }
        tapped = false;
        CloseBoxSoon();
        Look.Unlock();
    }

    // ---- Knocks: friend requests and offers ----

    /// <summary>
    /// A friend request: the visitor says their note in the dialogue box; the player can open their profile (which can
    /// also block). Picked: 0 accept, 1 decline, 2 block. <see cref="ViewedProfile"/> tells if the profile was opened.
    /// </summary>
    public IEnumerator Request(Transform who, Visitor visitor)
    {
        yield return Ask(who, visitor, "ส่งคำขอเป็นเพื่อน", visitor.note, null, "รับเป็นเพื่อน", "ไม่รับ");
    }

    /// <summary>A message with a link from an avatar. Picked: 0 open the link, 1 close, 2 block.</summary>
    public IEnumerator Offer(Transform who, Visitor visitor, string link)
    {
        yield return Ask(who, visitor, "ส่งข้อความถึงคุณ", visitor.note, link, "เปิดลิงก์", "ปิด");
    }

    IEnumerator Ask(Transform who, Visitor visitor, string kind, string note, string link, string yes, string no)
    {
        GameInput.Locked = true;
        ViewedProfile = false;
        choice = -1;
        StartCoroutine(Knock());
        Frame(who);
        OpenBox(who, visitor.handle + "  <size=21><color=#CFE8D6>Lv." + visitor.level + "</color></size>", kind, !string.IsNullOrEmpty(link));
        profileButton.SetActive(true);
        Look.Tap(profileButton.GetComponent<Image>(), () => ShowProfile(visitor));
        timeTrack.SetActive(false);

        yield return null;
        tapped = false;
        yield return TypeOut(lineText, note, null);
        if (!string.IsNullOrEmpty(link))
        {
            linkText.text = link;
            linkText.gameObject.SetActive(true);
            Sfx.Tick(0.15f);
        }
        ShowOptions(yes, no);

        yield return new WaitUntil(() => choice >= 0);
        Picked = choice;
        CloseProfile();
        ClearOptions();
        CloseBoxSoon();
        Look.Unlock();
    }

    IEnumerator Knock()
    {
        Sfx.Thud(0.35f);
        yield return new WaitForSecondsRealtime(0.17f);
        Sfx.Thud(0.3f);
        yield return new WaitForSecondsRealtime(0.25f);
        Sfx.Ping(0.25f);
    }

    void ShowOptions(params string[] labels)
    {
        ClearOptions();
        const float width = 440f, height = 70f, gap = 12f;
        for (int i = 0; i < labels.Length; i++)
        {
            int index = i;
            // First option on top, stacked up from the box.
            Look.MakeButton("Option" + i, options, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(0f, (labels.Length - 1 - i) * (height + gap)),
                new Vector2(width, height), labels[i], Look.KanitBold, 27, new Color(1f, 1f, 1f, 0.96f), Look.GameText, 14f, () => choice = index);
        }
        options.anchoredPosition = new Vector2(BoxWidth / 2f, BoxBottom + box.sizeDelta.y + (profileButton.activeSelf ? 56f : 18f));
        Sfx.Pop(0.12f);
    }

    void ClearOptions()
    {
        if (options == null) return;
        for (int i = options.childCount - 1; i >= 0; i--) Destroy(options.GetChild(i).gameObject);
    }

    // ---- The profile card (left side, so the visitor and the answers stay in view) ----

    void ShowProfile(Visitor v)
    {
        ViewedProfile = true;
        CloseProfile();
        const float width = 440f, inner = width - 48f;
        card = Look.Box("ProfileCard", layer, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(48f, 90f), new Vector2(width, 100f), Color.white, 16f).rectTransform;
        var shadow = card.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0.08f, 0.16f, 0.12f, 0.2f);
        shadow.effectDistance = new Vector2(0f, -6f);

        Look.Label("Caption", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(inner, 26f), "โปรไฟล์", Look.Kanit, 20, Look.GameMuted);
        Look.Label("Handle", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -48f), new Vector2(inner, 44f), v.handle, Look.KanitBold, 32, Look.GameText);
        float y = 108f;
        foreach (var (label, value) in new[] { ("เริ่มเล่น", v.since), ("เลเวล", v.level), ("กิลด์", v.guild), ("เพื่อนร่วมกัน", v.mutual) })
        {
            if (string.IsNullOrEmpty(value)) continue;
            Look.Label(label, card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -y), new Vector2(170f, 32f), label, Look.Kanit, 23, Look.GameMuted);
            Look.Label(label + "Value", card, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -y), new Vector2(inner - 170f, 32f), value, Look.Kanit, 23, Look.GameText, TextAnchor.UpperRight);
            y += 40f;
        }
        if (!string.IsNullOrEmpty(v.bio))
        {
            var quote = Look.Box("Bio", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -y - 6f), new Vector2(inner, 60f), Look.GameSoft, 10f);
            var text = Look.Write(Look.Node("Text", quote.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -12f), new Vector2(inner - 32f, 40f)), v.bio, Look.Kanit, 22, Look.GameText);
            float h = text.Measure(inner - 32f).y;
            text.rectTransform.sizeDelta = new Vector2(inner - 32f, h);
            quote.rectTransform.sizeDelta = new Vector2(inner, h + 24f);
            y += h + 24f + 18f;
        }
        y += 6f;
        Look.MakeButton("Block", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -y), new Vector2(inner / 2f - 5f, 52f), "บล็อก / รายงาน", Look.Kanit, 22, Look.GameSoft, Look.GameRed, 10f, () => choice = 2);
        Look.MakeButton("Close", card, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -y), new Vector2(inner / 2f - 5f, 52f), "ปิด", Look.Kanit, 22, Look.GameSoft, Look.GameText, 10f, CloseProfile);
        card.sizeDelta = new Vector2(width, y + 52f + 22f);
        Sfx.Pop(0.12f);
    }

    void CloseProfile()
    {
        if (card != null) Destroy(card.gameObject);
        card = null;
    }

    // ---- The box ----

    void BuildBox()
    {
        dialogue = Look.Fill("Dialogue", layer);
        // Taps anywhere count as "go on" (or "show the whole line" while it types).
        Look.Shade(dialogue, new Color(0f, 0f, 0f, 0f), () => tapped = true);

        box = Look.Box("Box", dialogue, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, BoxBottom), new Vector2(BoxWidth, BoxMinHeight), BoxFill, 20f).rectTransform;
        var shadow = box.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
        shadow.effectDistance = new Vector2(0f, -6f);

        // Name plate straddling the top edge, like a story game.
        plate = Look.Box("Plate", box, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(BoxInset - 18f, 0f), new Vector2(200f, 54f), Look.GameGreen, 27f).rectTransform;
        plateName = Look.Write(Look.Fill("Name", plate), "", Look.KanitBold, 27, Color.white, TextAnchor.MiddleCenter);

        profileButton = Look.Box("Profile", box, new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-BoxInset + 18f, 0f), new Vector2(170f, 50f), Color.white, 25f).gameObject;
        Look.Write(Look.Fill("Label", (RectTransform)profileButton.transform), "ดูโปรไฟล์", Look.KanitBold, 23, Look.GameGreen, TextAnchor.MiddleCenter);

        kindText = Look.Label("Kind", box, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(BoxInset, -42f), new Vector2(BoxWidth - 2f * BoxInset, 32f), "", Look.Kanit, 22, new Color(1f, 1f, 1f, 0.55f));
        lineText = Look.Label("Line", box, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(BoxInset, -48f), new Vector2(BoxWidth - 2f * BoxInset, 60f), "", Look.Kanit, 33, Color.white);
        linkText = Look.Label("Link", box, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(BoxInset, -100f), new Vector2(BoxWidth - 2f * BoxInset, 40f), "", Look.Kanit, 27, LinkInk);

        var track = Look.Box("TimeTrack", box, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(BoxWidth - 2f * BoxInset, 4f), new Color(1f, 1f, 1f, 0.1f), 2f);
        track.raycastTarget = false;
        timeTrack = track.gameObject;
        var fill = Look.Box("Fill", track.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(BoxWidth - 2f * BoxInset, 4f), new Color(1f, 1f, 1f, 0.5f), 2f);
        fill.raycastTarget = false;
        timeFill = fill.rectTransform;

        // "Tap to go on" (manual pace only): a small turned square in the corner.
        hint = Look.Box("Hint", box, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-BoxInset + 8f, 40f), new Vector2(16f, 16f), new Color(1f, 1f, 1f, 0.7f), 3f);
        hint.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        hint.raycastTarget = false;

        options = Look.Node("Options", dialogue, new Vector2(0.5f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(440f, 10f));

        // The marker over the speaker's head (placed by LateUpdate like the bubbles).
        marker = Look.Node("Speaker", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(0f, -2000f), new Vector2(30f, 30f));
        var tip = Look.Box("Tip", marker, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(20f, 20f), Look.GameGreen, 3f);
        tip.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        tip.raycastTarget = false;
        var outline = tip.gameObject.AddComponent<Outline>();
        outline.effectColor = Color.white;
        outline.effectDistance = new Vector2(2f, -2f);
        arrow = tip.rectTransform;
        marker.gameObject.SetActive(false);

        dialogue.gameObject.SetActive(false);
    }

    void OpenBox(Transform who, string name, string kind, bool withLink)
    {
        if (dialogue == null) BuildBox();
        conversation++;
        dialogue.gameObject.SetActive(true);
        dialogue.SetAsLastSibling();
        if (card != null) card.SetAsLastSibling();

        plateName.text = name;
        float plateWidth = Mathf.Max(plateName.Measure(900f).x / 0.97f + 52f, 140f);
        plate.sizeDelta = new Vector2(plateWidth, plate.sizeDelta.y);

        bool knock = !string.IsNullOrEmpty(kind);
        kindText.gameObject.SetActive(knock);
        kindText.text = kind ?? "";
        profileButton.SetActive(false);
        var oldTap = profileButton.GetComponent<Button>();
        if (oldTap != null) DestroyImmediate(oldTap);
        linkText.gameObject.SetActive(false);
        linkText.text = "";
        timeTrack.SetActive(true);
        SetTime(1f);
        hint.gameObject.SetActive(false);
        ClearOptions();

        float top = knock ? 82f : 50f;
        lineText.rectTransform.anchoredPosition = new Vector2(BoxInset, -top);
        lineText.text = "";
        box.sizeDelta = new Vector2(BoxWidth, BoxMinHeight);

        SetSpeaker(who != framed ? who : null);
        withLinkSpace = withLink;
    }

    bool withLinkSpace;

    /// <summary>Sizes the box to the full line (before it types out, so the box doesn't grow letter by letter).</summary>
    void FitBox(string line)
    {
        float inner = BoxWidth - 2f * BoxInset;
        float top = -lineText.rectTransform.anchoredPosition.y;
        lineText.text = line;
        float h = Mathf.Max(lineText.Measure(inner).y, 50f);
        lineText.rectTransform.sizeDelta = new Vector2(inner, h);
        float bottom = top + h + 10f;
        if (withLinkSpace)
        {
            linkText.rectTransform.anchoredPosition = new Vector2(BoxInset, -bottom);
            bottom += 44f;
        }
        box.sizeDelta = new Vector2(BoxWidth, Mathf.Max(BoxMinHeight, bottom + 44f));
    }

    /// <summary>
    /// Types <paramref name="line"/> out a letter cluster at a time; the hidden rest is already laid out (transparent),
    /// so words never jump to the next line mid-way. A tap shows the whole line at once.
    /// </summary>
    IEnumerator TypeOut(ThaiText text, string line, System.Action eachFrame)
    {
        line ??= "";
        FitBox(line);
        if (line.Length == 0 || line.IndexOf('<') >= 0) yield break;
        text.text = "<color=#00000000>" + line + "</color>";
        float shown = 0f;
        int at = 0, ticks = 0;
        while (at < line.Length)
        {
            if (tapped) { tapped = false; break; }
            shown += Time.unscaledDeltaTime * CharsPerSecond;
            int next = Mathf.Min(line.Length, Mathf.FloorToInt(shown));
            if (next > at)
            {
                at = next;
                while (at < line.Length && !Thai.IsClusterBoundary(line, at)) at++;
                text.text = at >= line.Length ? line : line.Substring(0, at) + "<color=#00000000>" + line.Substring(at) + "</color>";
                if (++ticks % 3 == 0) Sfx.Tick(0.05f);
            }
            eachFrame?.Invoke();
            yield return null;
        }
        text.text = line;
    }

    void SetTime(float left)
    {
        if (timeFill == null) return;
        timeFill.sizeDelta = new Vector2((BoxWidth - 2f * BoxInset) * Mathf.Clamp01(left), timeFill.sizeDelta.y);
    }

    /// <summary>Hides the box unless another line or knock opens it right away, so a conversation doesn't flicker.</summary>
    void CloseBoxSoon() => StartCoroutine(CloseAfter(conversation));

    IEnumerator CloseAfter(int which)
    {
        yield return new WaitForSecondsRealtime(0.18f);
        if (which != conversation || dialogue == null) yield break;
        dialogue.gameObject.SetActive(false);
        SetSpeaker(null);
        Unframe();
    }

    void SetSpeaker(Transform who)
    {
        if (marker == null) return;
        follows.RemoveAll(f => f.rect == marker);
        marker.gameObject.SetActive(false);
        if (who == null) return;
        follows.Add((marker, who));
    }

    /// <summary>Bobs the speaker marker; called from Update.</summary>
    void BobMarker()
    {
        if (arrow != null && marker.gameObject.activeSelf)
            arrow.anchoredPosition = new Vector2(0f, Mathf.Sin(Time.unscaledTime * 5f) * 5f);
    }

    // ---- Camera ----

    /// <summary>Frames the visitor over the player's shoulder, on the side the camera is already on.</summary>
    void Frame(Transform who)
    {
        var cam = Camera.main;
        if (cam == null || who == null) return;
        rig = cam.GetComponent<OrbitCamera>();
        var player = FindAnyObjectByType<PlayerMotor>();
        if (rig == null || player == null) return;

        var toPlayer = Vector3.ProjectOnPlane(player.transform.position - who.position, Vector3.up);
        float distance = toPlayer.magnitude;
        if (distance < 0.5f) return;
        toPlayer /= distance;
        var side = Vector3.Cross(Vector3.up, toPlayer);
        if (Vector3.Dot(cam.transform.position - who.position, side) < 0f) side = -side;

        var head = who.position + Vector3.up * 1.2f;
        var position = who.position + toPlayer * (distance + 1f) + side * 0.9f + Vector3.up * 1.7f;
        if (Physics.Linecast(head, position, out var hit, ~(1 << 2), QueryTriggerInteraction.Ignore))
            position = hit.point + (head - position).normalized * 0.3f;
        // Aim a little below the head, so the face sits above the dialogue box.
        var look = who.position + Vector3.up * 1.0f - position;

        if (frameView == null) frameView = new GameObject("DialogueView").transform;
        frameView.SetPositionAndRotation(position, Quaternion.LookRotation(look));
        rig.Focus(frameView);
        framed = who;
    }

    void Unframe()
    {
        if (framed == null) return;
        framed = null;
        if (rig != null) rig.Release();
    }
}
