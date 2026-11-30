using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Day 4, "รู้ได้ไง?": the footprint board up close. On the left, a printed screenshot of what ZeroX said, with each
/// thing he knows written underneath on an index card; on the right, the notes pinned to the board. The player picks
/// a line on the card, then the note that leaked it, and a red string joins them. A wrong note just wiggles.
/// </summary>
public static class BoardPuzzleUI
{
    static readonly Color Cork = Look.Hex("B4875A"), CorkDark = Look.Hex("8C643F"), String = Look.Hex("C8322B");

    public static IEnumerator Run(List<Fact> facts, List<string> said)
    {
        GameInput.Locked = true;
        var layer = Look.Layer("BoardPuzzle", 315);
        Look.Paint(Look.Fill("Frame", layer), Look.Hex("5A3E27"));
        var cork = Look.Paint(Look.Fill("Cork", layer, 28f, 28f, 28f, 28f), Cork, 6f).rectTransform;
        // A few darker flecks so it reads as cork, not a flat panel.
        var random = new System.Random(4);
        for (int i = 0; i < 160; i++)
        {
            var fleck = Look.Box("Fleck", cork, new Vector2((float)random.NextDouble(), (float)random.NextDouble()), new Vector2(0.5f, 0.5f), Vector2.zero,
                Vector2.one * (3f + (float)random.NextDouble() * 5f), Look.Alpha(CorkDark, 0.5f), 4f);
            fleck.raycastTarget = false;
        }
        var strings = Look.Fill("Strings", cork);

        // Left: what he said, printed, and the card listing what he knows.
        var print = Paper(cork, new Vector2(60f, -60f), new Vector2(520f, 300f), Color.white, -2f);
        Look.Label("Who", print, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -22f), new Vector2(470f, 34f), Story.ZeroXName, Look.PlexBold, 26, Look.PhoneText);
        Look.Label("Said", print, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -66f), new Vector2(470f, 220f), string.Join("\n", said), Look.Plex, 26, Look.PhoneText);

        var card = Paper(cork, new Vector2(60f, -400f), new Vector2(520f, 120f + facts.Count * 74f), Look.Hex("FFFDF5"), 1.5f);
        Look.Label("Heading", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(26f, -20f), new Vector2(470f, 44f), "เขารู้ได้ไง?", Look.Itim, 36, Look.Hex("B23A32"));
        Look.Label("Hint", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(26f, -64f), new Vector2(470f, 30f), "แตะเรื่องที่เขารู้ แล้วแตะโน้ตที่บอกเขา", Look.Itim, 22, Look.InkBrown);

        int selected = -1;
        var solved = new bool[facts.Count];
        var factRows = new List<ThaiText>();
        var factRects = new List<RectTransform>();
        for (int i = 0; i < facts.Count; i++)
        {
            int index = i;
            var row = Look.Box("Fact" + i, card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -104f - i * 74f), new Vector2(484f, 64f), new Color(1f, 1f, 1f, 0f), 10f);
            var text = Look.Write(Look.Fill("Text", row.transform, 14f, 0f, 14f, 0f), "○  " + facts[i].label, Look.Itim, 30, Look.Ink, TextAnchor.MiddleLeft);
            Look.Tap(row, () => { if (!solved[index]) selected = index; });
            factRows.Add(text);
            factRects.Add(row.rectTransform);
        }

        // Right: every note on the board.
        var pins = GameSession.Pins.ToList();
        var notes = new List<RectTransform>();
        int picked = -1;
        for (int i = 0; i < pins.Count; i++)
        {
            int index = i;
            float x = 700f + (i % 4) * 285f, y = -70f - (i / 4) * 300f;
            var color = pins[i].kind.StartsWith("password") || pins[i].kind == "otp" ? Look.Hex("FFC2B8") : pins[i].kind == "uniform" || pins[i].kind == "photo" ? Look.Hex("D9ECFF") : Look.Hex("FFF1A8");
            var note = Paper(cork, new Vector2(x, y), new Vector2(250f, 230f), color, Mathf.Sin(i * 12.9898f) * 5f);
            Look.Label("Text", note, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -12f), new Vector2(210f, 160f), pins[i].text, Look.Itim, 26, Look.Ink, TextAnchor.MiddleCenter);
            Look.Tap(note.GetComponent<Image>(), () => picked = index).transition = Selectable.Transition.None;
            notes.Add(note);
        }

        int wrongTries = 0;
        var status = Look.Label("Status", cork, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(60f, 40f), new Vector2(1100f, 50f), "", Look.Itim, 30, Color.white);
        status.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.5f);

        while (solved.Any(s => !s))
        {
            for (int i = 0; i < factRows.Count; i++)
                factRects[i].GetComponent<Image>().color = i == selected ? new Color(1f, 0.85f, 0.3f, 0.45f) : new Color(1f, 1f, 1f, 0f);
            if (picked >= 0)
            {
                int note = picked;
                picked = -1;
                if (selected < 0) { status.text = "เลือกเรื่องที่เขารู้ทางซ้ายก่อน"; continue; }
                if (facts[selected].kinds.Contains(pins[note].kind))
                {
                    solved[selected] = true;
                    factRows[selected].text = "●  " + facts[selected].label + "  <color=#B23A32>← " + Short(pins[note].text) + "</color>";
                    DrawString(strings, Centre(factRects[selected], cork, 1f), Centre(notes[note], cork, 0.5f));
                    Sfx.Good();
                    Juice.Burst(Juice.PositionOf(notes[note]), 14, 380f);
                    Juice.Pop("ต่อได้!", Juice.PositionOf(notes[note]) + new Vector2(0f, 120f), Look.Hex("FFF1A8"), 48);
                    status.text = "";
                    selected = solved.ToList().FindIndex(s => !s);
                }
                else
                {
                    status.text = "อันนี้ไม่ได้บอกเรื่องนั้น";
                    wrongTries++;
                    Sfx.Bad(0.4f);
                    yield return Wiggle(notes[note]);
                }
            }
            yield return null;
        }

        status.text = "ทุกอย่างที่เขารู้ มาจากสิ่งที่เราโพสต์หรือบอกเขาเอง";
        Sfx.Win();
        Juice.Shower(40);
        if (wrongTries <= 1) Badges.Award("link");
        bool done = false;
        Look.MakeButton("Done", cork, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-50f, 30f), new Vector2(300f, 70f), "วางโทรศัพท์ไว้ก่อน", Look.KanitBold, 26,
            Look.Hex("FFFDF5"), Look.Ink, 10f, () => done = true);
        yield return new WaitUntil(() => done);
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }

    static string Short(string text) => text.Length > 18 ? text.Substring(0, 18) + "…" : text;

    static RectTransform Paper(RectTransform parent, Vector2 topLeft, Vector2 size, Color color, float tilt)
    {
        var shadow = Look.Box("Shadow", parent, new Vector2(0f, 1f), new Vector2(0f, 1f), topLeft + new Vector2(6f, -8f), size, new Color(0f, 0f, 0f, 0.22f), 4f);
        shadow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, tilt);
        shadow.raycastTarget = false;
        var paper = Look.Box("Paper", parent, new Vector2(0f, 1f), new Vector2(0f, 1f), topLeft, size, color, 4f).rectTransform;
        paper.localRotation = Quaternion.Euler(0f, 0f, tilt);
        Look.Circle("Tack", paper, new Vector2(0.5f, 1f), new Vector2(0f, -18f), 26f, Look.Hex("C8322B")).raycastTarget = false;
        return paper;
    }

    static Vector2 Centre(RectTransform rect, RectTransform space, float xAnchor)
    {
        var world = rect.TransformPoint(new Vector3(rect.rect.xMin + rect.rect.width * xAnchor, rect.rect.center.y, 0f));
        return space.InverseTransformPoint(world);
    }

    static void DrawString(RectTransform parent, Vector2 from, Vector2 to)
    {
        var line = Look.Box("String", parent, new Vector2(0f, 0f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2((to - from).magnitude, 5f), String);
        line.raycastTarget = false;
        var rect = line.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = from;
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg);
        parent.SetAsLastSibling();
    }

    static IEnumerator Wiggle(RectTransform note)
    {
        var start = note.localRotation;
        for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
        {
            note.localRotation = start * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 60f) * 4f);
            yield return null;
        }
        note.localRotation = start;
    }
}
