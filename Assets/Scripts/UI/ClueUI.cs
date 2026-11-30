using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The mystery's two screens: the clue card that drops onto the screen when a clue turns up, and the Day 7 case file where
/// all the clues are laid out and the player says who is behind ZeroX, Shadow_99 and anon_8812.
/// </summary>
public static class ClueUI
{
    static readonly Color Red = Look.Hex("C8322B");

    /// <summary>An index card with a stamp: "พบเบาะแส 3/6". Waits for a tap (or a few seconds).</summary>
    public static IEnumerator Card(Clue clue)
    {
        GameInput.Locked = true;
        var layer = Look.Layer("Clue", 325);
        var dim = Look.Paint(Look.Fill("Dim", layer), new Color(0f, 0f, 0f, 0f));
        bool tapped = false;
        Look.Tap(dim, () => tapped = true).transition = Selectable.Transition.None;

        var card = Look.Box("Card", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 470f), Look.Hex("FFFDF5"), 8f).rectTransform;
        var shadow = card.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.4f);
        shadow.effectDistance = new Vector2(0f, -10f);
        for (float y = 150f; y < 440f; y += 52f) Look.Box("Rule", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -y), new Vector2(700f, 2f), Look.PaperLine).raycastTarget = false;
        Look.Box("Tape", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(190f, 42f), Look.Tape).raycastTarget = false;
        Look.Label("Kicker", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(44f, -34f), new Vector2(620f, 40f),
            "เบาะแสที่ " + GameSession.ClueCount + " จาก " + Clues.All.Length + "  ·  คดี anon_8812", Look.Kanit, 26, Look.InkBrown);
        Look.Label("Title", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(44f, -74f), new Vector2(680f, 70f), clue.title, Look.Itim, 56, Look.Ink);
        var body = Look.Label("Body", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(44f, -160f), new Vector2(680f, 200f), clue.text, Look.Itim, 36, Look.Ink);
        body.lineSpacing = 1.25f;
        var hint = Look.Label("Hint", card, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(600f, 36f), "แตะเพื่อเก็บเข้าแฟ้มคดี", Look.Kanit, 24, Look.InkBrown, TextAnchor.MiddleCenter);
        hint.gameObject.SetActive(false);

        // The card drops in, then the stamp lands.
        Sfx.Whoosh();
        for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
        {
            float e = 1f - Mathf.Pow(1f - t / 0.35f, 3f);
            card.anchoredPosition = new Vector2(0f, Mathf.Lerp(900f, 0f, e));
            card.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(12f, -2f, e));
            dim.color = new Color(0f, 0f, 0f, 0.5f * e);
            yield return null;
        }
        card.anchoredPosition = Vector2.zero;
        yield return new WaitForSecondsRealtime(0.25f);

        var stamp = Look.Label("Stamp", card, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-170f, 110f), new Vector2(340f, 90f), "พบเบาะแส", Look.KanitBold, 60, Red, TextAnchor.MiddleCenter);
        stamp.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -12f);
        yield return Juice.Slam(stamp.rectTransform, 0.18f, 3f);
        Sfx.Stamp();
        Juice.Shake(card, 10f, 0.25f);
        Juice.Burst(Juice.PositionOf(stamp.rectTransform), 18, 380f);
        hint.gameObject.SetActive(true);

        tapped = false;
        float wait = 0f;
        while (!tapped && !GameInput.AdvancePressed && wait < 6f) { wait += Time.unscaledDeltaTime; yield return null; }

        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
        {
            float e = t / 0.3f;
            card.anchoredPosition = new Vector2(Mathf.Lerp(0f, -900f, e * e), Mathf.Lerp(0f, -500f, e * e));
            card.localScale = Vector3.one * Mathf.Lerp(1f, 0.3f, e);
            dim.color = new Color(0f, 0f, 0f, 0.5f * (1f - e));
            yield return null;
        }
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }

    public static bool Solved { get; private set; }

    /// <summary>Day 7: the case file. Returns after the player has said what the clues add up to.</summary>
    public static IEnumerator CaseFile()
    {
        Solved = false;
        GameInput.Locked = true;
        var layer = Look.Layer("CaseFile", 316);
        Look.Paint(Look.Fill("Desk", layer), Look.Hex("2A2320"));
        var folder = Look.Box("Folder", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1760f, 960f), Look.Hex("D9B97A"), 14f).rectTransform;
        Look.Label("Title", folder, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -34f), new Vector2(1200f, 70f), "แฟ้มคดี: anon_8812", Look.KanitBold, 54, Look.Hex("4A3320"));
        var question = Look.Label("Question", folder, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -108f), new Vector2(1640f, 50f), "เบาะแสทั้งหมดรวมกัน บอกว่าอะไร?", Look.Kanit, 34, Look.Hex("4A3320"));

        // The six slots: the clues found are paper cards; the others are empty frames.
        var found = Clues.Found();
        for (int i = 0; i < Clues.All.Length; i++)
        {
            var clue = Clues.All[i];
            bool has = found.Contains(clue);
            float x = 60f + (i % 3) * 560f, y = -180f - (i / 3) * 250f;
            var slot = Look.Box("Slot" + i, folder, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, y), new Vector2(520f, 220f), has ? Look.Hex("FFFDF5") : Look.Alpha(Look.Hex("4A3320"), 0.18f), 6f).rectTransform;
            slot.localRotation = Quaternion.Euler(0f, 0f, has ? Mathf.Sin(i * 12.9898f) * 2f : 0f);
            if (has)
            {
                Look.Circle("Tack", slot, new Vector2(0.5f, 1f), new Vector2(0f, -14f), 22f, Red).raycastTarget = false;
                Look.Label("T", slot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -30f), new Vector2(470f, 44f), clue.title, Look.Itim, 34, Red);
                Look.Label("B", slot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -78f), new Vector2(474f, 130f), clue.text, Look.Itim, 26, Look.Ink);
            }
            else Look.Label("Q", slot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(480f, 60f), "เบาะแสที่ยังไม่เจอ", Look.Kanit, 28, Look.Alpha(Look.Hex("4A3320"), 0.5f), TextAnchor.MiddleCenter);
        }
        yield return new WaitForSecondsRealtime(0.6f);

        // The answer.
        string[] options =
        {
            "คนเดียวเปิดหลายบัญชีมาแกล้ง",
            "สามคนที่ไม่รู้จักกัน บังเอิญมาแกล้ง",
            "เพื่อนในห้องเราคนหนึ่ง",
        };
        int picked = -1, wrong = 0;
        var buttons = new Button[options.Length];
        var tips = Look.Label("Tip", folder, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(1500f, 44f), "", Look.Kanit, 28, Red, TextAnchor.MiddleCenter);
        for (int i = 0; i < options.Length; i++)
        {
            int index = i;
            buttons[i] = Look.MakeButton("Option" + i, folder, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(60f + i * 580f, 40f), new Vector2(560f, 90f),
                options[i], Look.KanitBold, 26, Look.Hex("FFFDF5"), Look.Hex("4A3320"), 14f, () => picked = index);
        }

        while (true)
        {
            picked = -1;
            yield return new WaitUntil(() => picked >= 0);
            if (picked == 0) break;
            wrong++;
            Sfx.Bad();
            Juice.Shake(folder, 12f, 0.3f);
            if (wrong >= 2) { tips.text = "ดูคำติดปากกับอุปกรณ์เดียวกันอีกที"; break; }
            tips.text = "ลองดูคำติดปากที่ซ้ำกันอีกที";
        }

        Solved = picked == 0;
        foreach (var b in buttons) b.interactable = false;
        tips.text = "";
        var stamp = Look.Label("Solved", folder, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(1100f, 170f), picked == 0 ? "ไขคดีแล้ว" : "เฉลย", Look.KanitBold, 130, Red, TextAnchor.MiddleCenter);
        stamp.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -8f);
        yield return Juice.Slam(stamp.rectTransform, 0.2f, 3.2f);
        Sfx.Stamp();
        Juice.Shake(folder, 16f, 0.35f);
        if (picked == 0) { Juice.Shower(); Sfx.Win(); }
        question.text = "คนเดียวเปิดได้หลายบัญชี  ดูจากรูปแบบที่ซ้ำ ไม่ใช่ที่ชื่อ";
        yield return new WaitForSecondsRealtime(0.8f);

        bool done = false;
        Look.MakeButton("Done", folder, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-60f, 40f), new Vector2(360f, 90f), "ปิดแฟ้ม ›", Look.KanitBold, 30, Look.Hex("4A3320"), Look.Hex("FFFDF5"), 14f, () => done = true);
        foreach (var b in buttons) b.gameObject.SetActive(false);
        yield return new WaitUntil(() => done);
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }
}
