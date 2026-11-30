using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The end-of-day screen after the diary: what moved today (followers, savings, friends), who was left without an
/// answer tonight, the clue found, and a one-line cliffhanger for tomorrow. Everything counts up with sounds.
/// v3: no shield and no "how carefully" stars. Grading the day on the spot told the player which choices were right;
/// the verdict now waits for the end of the week.
/// </summary>
public static class DaySummaryUI
{
    static readonly string[] Teasers =
    {
        "",
        "พรุ่งนี้… มีข้อความแจกสกินฟรีเด้งขึ้นมา ดูน่าเชื่อถือซะด้วย",
        "พรุ่งนี้… ไอดีเลเวลสูงคนหนึ่งยื่นมือมาช่วยคุณ",
        "พรุ่งนี้… ครูแอนมีเรื่องจะเตือนทั้งห้อง",
        "พรุ่งนี้… Nova Squad ชวนลงแข่งแรงก์ครั้งแรก",
        "พรุ่งนี้… มีคนโพสต์บางอย่างเกี่ยวกับคุณ",
        "พรุ่งนี้… วันสุดท้าย เอาทุกอย่างกลับมาเป็นของเรา",
    };

    public static IEnumerator Show(int day)
    {
        GameInput.Locked = true;
        var layer = Look.Layer("DaySummary", 322);
        var bg = Look.Paint(Look.Fill("Bg", layer), new Color(0.04f, 0.06f, 0.07f, 0f));
        var card = Look.Box("Card", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100f, 940f), Look.Hex("F6F8F4"), 30f).rectTransform;
        Look.Box("Top", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1100f, 150f), Look.GameGreen, 30f).raycastTarget = false;
        Look.Box("TopFill", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -100f), new Vector2(1100f, 60f), Look.GameGreen).raycastTarget = false;
        Look.Label("Kicker", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -22f), new Vector2(900f, 40f), "สรุปวันที่ " + day, Look.Kanit, 28, new Color(1f, 1f, 1f, 0.8f));
        Look.Label("Title", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -58f), new Vector2(980f, 80f), Story.Title(day), Look.KanitBold, 56, Color.white);

        // Fade in and slide the card up.
        Sfx.Whoosh();
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
        {
            float e = 1f - Mathf.Pow(1f - t / 0.4f, 3f);
            card.anchoredPosition = new Vector2(0f, Mathf.Lerp(-700f, 0f, e));
            bg.color = new Color(0.04f, 0.06f, 0.07f, 0.88f * e);
            yield return null;
        }
        card.anchoredPosition = Vector2.zero;
        yield return new WaitForSecondsRealtime(0.2f);

        // Four rows: start of the day -> now.
        var rows = new (string label, int from, int to, string format, Color color, bool show)[]
        {
            ("ผู้ติดตาม", GameSession.DayStartFollowers, GameSession.Followers, "{0}", new Color(0.95f, 0.72f, 0.1f), true),
            ("เงินเก็บ", GameSession.DayStartSavings, GameSession.Savings, "฿{0}", new Color(0.25f, 0.5f, 0.9f), day >= 3 || GameSession.MoneyEvents.Count > 0),
            ("เพื่อนในวง", GameSession.DayStartFriends, GameSession.Friends, "{0}", new Color(0.9f, 0.45f, 0.4f), GameSession.Friends > 0 || GameSession.DayStartFriends > 0),
        };
        float y = -190f;
        foreach (var row in rows)
        {
            if (!row.show) continue;
            var line = Look.Box("Row", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(50f, y), new Vector2(1000f, 80f), Color.white, 16f);
            line.raycastTarget = false;
            Look.Box("Accent", line.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(8f, 46f), row.color, 4f).raycastTarget = false;
            Look.Label("L", line.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(40f, 0f), new Vector2(360f, 50f), row.label, Look.Kanit, 34, Look.GameText, TextAnchor.MiddleLeft);
            var value = Look.Label("V", line.transform, new Vector2(0.62f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, 0f), new Vector2(240f, 60f), string.Format(row.format, row.from), Look.KanitBold, 48, Look.GameText, TextAnchor.MiddleRight);
            var delta = row.to - row.from;
            string sign = delta > 0 ? "+" : "";
            var change = Look.Label("D", line.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-24f, 0f), new Vector2(240f, 50f), "", Look.KanitBold, 36, delta >= 0 ? Look.Hex("23844F") : Look.Hex("C2453A"), TextAnchor.MiddleRight);
            line.rectTransform.localScale = new Vector3(1f, 0f, 1f);
            for (float t = 0f; t < 0.16f; t += Time.unscaledDeltaTime) { line.rectTransform.localScale = new Vector3(1f, t / 0.16f, 1f); yield return null; }
            line.rectTransform.localScale = Vector3.one;
            yield return Juice.Count(value, row.from, row.to, row.format, 0.7f);
            if (delta != 0)
            {
                change.text = (row.label == "เงินเก็บ" ? (delta > 0 ? "+฿" + delta : "-฿" + (-delta)) : sign + delta);
                Sfx.Pop();
                Juice.Pop(change.text, Juice.PositionOf(change.rectTransform), change.color, 40, 40f, 0.8f);
            }
            y -= 92f;
        }

        // Who was left without an answer tonight. Not a grade: whether that matters shows on a later day.
        var missed = GameSession.DayLog.Where(l => l.day == day && l.text.StartsWith("ไม่ได้ตอบ: ")).Select(l => l.text.Substring("ไม่ได้ตอบ: ".Length)).ToList();
        string waiting = missed.Count > 0 ? "คืนนี้ยังไม่ได้ตอบ: " + string.Join(", ", missed) : "คืนนี้ตอบทุกข้อความแล้ว";
        Look.Label("Missed", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, y - 6f), new Vector2(980f, 50f), waiting, Look.Kanit, 30, Look.GameMuted);
        Look.Label("Later", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, y - 50f), new Vector2(980f, 44f), "ทุกอย่างที่เลือกวันนี้ถูกจดไว้ ผลจะตามมาทีหลัง", Look.Kanit, 26, Look.GameMuted);
        y -= 110f;

        // The clue found today.
        var clue = Clues.All.FirstOrDefault(c => c.day == day && GameSession.HasClue(c.id));
        if (clue != null)
        {
            var strip = Look.Box("Clue", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(50f, y), new Vector2(1000f, 76f), Look.Hex("FFF1C9"), 14f);
            strip.raycastTarget = false;
            Look.Label("T", strip.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(30f, 0f), new Vector2(940f, 56f), "เบาะแสวันนี้  ·  " + clue.title + "  (" + GameSession.ClueCount + "/" + Clues.All.Length + ")", Look.KanitBold, 30, Look.Hex("7A4B00"), TextAnchor.MiddleLeft);
            y -= 90f;
        }

        // The cliffhanger and the way on.
        if (day < Teasers.Length && day < 7)
        {
            var tease = Look.Label("Tease", card, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(980f, 60f), Teasers[day], Look.KanitBold, 34, Look.GameGreen, TextAnchor.MiddleCenter);
            tease.color = new Color(tease.color.r, tease.color.g, tease.color.b, 0f);
            for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime) { tease.color = new Color(Look.GameGreen.r, Look.GameGreen.g, Look.GameGreen.b, t / 0.5f); yield return null; }
            tease.color = Look.GameGreen;
        }
        bool done = false;
        var next = Look.MakeButton("Next", card, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(420f, 76f), day < 7 ? "ไปวันถัดไป ›" : "ต่อไป ›", Look.KanitBold, 34, Look.GameGreen, Color.white, 20f, () => done = true);
        yield return Juice.Slam(next.GetComponent<RectTransform>(), 0.2f, 1.4f);
        while (!done && !GameInput.AdvancePressed) yield return null;
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }
}
