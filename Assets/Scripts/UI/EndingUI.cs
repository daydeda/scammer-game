using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The end of the week: the ending's title, Monday morning (one short scene per person in the Circle), then the
/// Digital Profile on 4 axes with the choices behind each one. Picked: 0 back to the menu, 1 play again.
/// </summary>
public static class EndingUI
{
    public static int Picked { get; private set; }

    public static IEnumerator Show()
    {
        GameInput.Locked = true;
        var layer = Look.Layer("Ending", 330);
        var bg = Look.Paint(Look.Fill("Bg", layer), Look.Hex("101418"));
        var group = layer.gameObject.AddComponent<CanvasGroup>();

        // 1. The ending's title.
        var ending = Story.PickEnding();
        var page = Look.Fill("Title", layer);
        Look.Label("Kicker", page, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(1400f, 40f), "ตอนจบ", Look.Kanit, 30, Look.Hex("9AA0A6"), TextAnchor.MiddleCenter);
        Look.Label("Name", page, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(1400f, 110f), ending.title, Look.KanitBold, 86, Color.white, TextAnchor.MiddleCenter);
        Look.Label("Line", page, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(1200f, 60f), ending.line, Look.Kanit, 32, Look.Hex("C9CED6"), TextAnchor.MiddleCenter);
        yield return FadeIn(group);
        yield return Next(layer, "ต่อไป ›", true);
        Object.Destroy(page.gameObject);

        // 2. Monday morning.
        bg.color = Look.Hex("EDE6D6");
        page = Look.Fill("Epilogue", layer);
        Look.Label("When", page, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(1300f, 60f), "เช้าวันจันทร์", Look.Itim, 52, Look.InkBrown, TextAnchor.MiddleCenter);
        float y = -230f;
        foreach (var line in Story.Epilogue())
        {
            Look.Label("Who", page, new Vector2(0.5f, 1f), new Vector2(1f, 1f), new Vector2(-420f, y), new Vector2(220f, 50f), line.from, Look.KanitBold, 32, Look.Ink, TextAnchor.UpperRight);
            var text = Look.Label("Text", page, new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(-380f, y), new Vector2(940f, 50f), line.text, Look.Itim, 34, Look.Ink);
            float h = text.Measure(940f).y;
            text.rectTransform.sizeDelta = new Vector2(940f, h);
            y -= Mathf.Max(h, 50f) + 40f;
            yield return new WaitForSecondsRealtime(0.5f);
        }
        yield return Next(layer, "ต่อไป ›", false);
        Object.Destroy(page.gameObject);

        // 2a. What came back: each choice and the day its price arrived (v3: no answer key until now).
        var echoes = Story.Echoes();
        if (echoes.Count > 0)
        {
            bg.color = Look.Hex("EDE6D6");
            page = Look.Fill("Echoes", layer);
            Look.Label("When", page, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(1300f, 60f), "สิ่งที่ย้อนกลับมา", Look.Itim, 52, Look.InkBrown, TextAnchor.MiddleCenter);
            y = -200f;
            foreach (var line in echoes.Take(8))
            {
                Look.Label("Days", page, new Vector2(0.5f, 1f), new Vector2(1f, 1f), new Vector2(-470f, y), new Vector2(260f, 50f), line.from, Look.KanitBold, 28, Look.InkBrown, TextAnchor.UpperRight);
                var text = Look.Label("Text", page, new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(-430f, y), new Vector2(1060f, 50f), line.text, Look.Itim, 32, Look.Ink);
                float h = text.Measure(1060f).y;
                text.rectTransform.sizeDelta = new Vector2(1060f, h);
                y -= Mathf.Max(h, 46f) + 22f;
                yield return new WaitForSecondsRealtime(0.4f);
            }
            yield return Next(layer, "ต่อไป ›", false);
            Object.Destroy(page.gameObject);
        }

        // 2b. The week in numbers: badges, the case, followers.
        bg.color = Look.Hex("14201A");
        page = Look.Fill("Badges", layer);
        Look.Label("Title", page, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(1400f, 80f), "ตราที่ได้ตลอดสัปดาห์  " + GameSession.BadgeCount + "/" + Badges.All.Length, Look.KanitBold, 54, Color.white, TextAnchor.MiddleCenter);
        Look.Label("Sub", page, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1500f, 44f),
            "เบาะแสในแฟ้มคดี " + GameSession.ClueCount + "/" + Clues.All.Length + "  ·  ผู้ติดตามตอนนี้ " + GameSession.Followers + "  ·  เพื่อนในวง " + GameSession.Friends, Look.Kanit, 28, Look.Hex("B9C6BE"), TextAnchor.MiddleCenter);
        for (int i = 0; i < Badges.All.Length; i++)
        {
            var badge = Badges.All[i];
            bool has = GameSession.HasBadge(badge.id);
            float bx = (i % 4 - 1.5f) * 420f, by = 110f - (i / 4) * 330f;
            var tile = Look.Box("Badge", page, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(bx, by), new Vector2(380f, 290f), has ? Look.Hex("22352B") : Look.Hex("1B2A22"), 24f).rectTransform;
            Look.Circle("Medal", tile, new Vector2(0.5f, 1f), new Vector2(0f, -92f), 130f, has ? badge.color : Look.Hex("34443B")).raycastTarget = false;
            if (has) Juice.Star(tile, new Vector2(0.5f, 1f), new Vector2(0f, -92f), 84f, Color.white);
            Look.Label("Name", tile, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 76f), new Vector2(350f, 46f), has ? badge.title : "???", Look.KanitBold, 32, has ? Color.white : Look.Hex("6C7D73"), TextAnchor.MiddleCenter);
            Look.Label("Text", tile, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(350f, 50f), has ? badge.text : "ยังไม่ได้ตรานี้", Look.Kanit, 20, Look.Hex("B9C6BE"), TextAnchor.MiddleCenter);
            if (has) { Sfx.Pop(0.3f); yield return new WaitForSecondsRealtime(0.18f); }
        }
        yield return Next(layer, "ดูโปรไฟล์ดิจิทัล ›", true);
        Object.Destroy(page.gameObject);

        // 3. The Digital Profile.
        bg.color = Look.Hex("F4F1EA");
        page = Look.Fill("Profile", layer);
        Look.Label("Title", page, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(120f, -70f), new Vector2(1000f, 70f), "โปรไฟล์ดิจิทัลของ" + Story.Nickname, Look.KanitBold, 48, Look.GameText);
        Look.Label("Sub", page, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(120f, -140f), new Vector2(1500f, 40f),
            "ร่องรอยที่ยังอยู่บนกระดาน " + GameSession.Pins.Count + " อย่าง  ·  ใช้เงินในเกมไป ฿" + GameSession.Spent + "  ·  ตอนจบ: " + ending.title,
            Look.Kanit, 26, Look.GameMuted);

        var axes = new[] { ProfileAxis.AccountSecurity, ProfileAxis.Privacy, ProfileAxis.OnlineInteraction, ProfileAxis.SpendingControl };
        for (int i = 0; i < axes.Length; i++)
        {
            var axis = axes[i];
            int score = GameSession.Score(axis);
            float x = 120f + (i % 2) * 860f, top = -220f - (i / 2) * 380f;
            var block = Look.Node("Axis", page, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, top), new Vector2(800f, 350f));
            Look.Label("Name", block, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(520f, 46f), GameSession.AxisName(axis), Look.KanitBold, 32, Look.GameText);
            Look.Label("Level", block, new Vector2(1f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(260f, 46f), Level(score), Look.Kanit, 28, LevelColor(score), TextAnchor.UpperRight);
            Look.Box("Track", block, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -62f), new Vector2(800f, 14f), Look.Hex("DDD8CC"), 7f);
            float fill = Mathf.Clamp01(0.5f + score / 10f);
            Look.Box("Fill", block, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -62f), new Vector2(800f * fill, 14f), LevelColor(score), 7f);

            var reasons = GameSession.Decisions.Where(d => d.axis == axis).OrderByDescending(d => Mathf.Abs(d.change)).ThenByDescending(d => d.chapter).Take(3).ToList();
            float ry = -100f;
            if (reasons.Count == 0)
                Look.Label("None", block, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, ry), new Vector2(800f, 36f), "สัปดาห์นี้ไม่มีเรื่องที่เกี่ยวกับด้านนี้", Look.Kanit, 24, Look.GameMuted);
            foreach (var d in reasons)
            {
                string sign = d.change > 0 ? "<color=#3E8E5B>+</color>" : "<color=#C2453A>−</color>";
                var text = Look.Label("Why", block, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, ry), new Vector2(800f, 36f),
                    sign + "  " + d.note + "  <color=#8A918B><size=20>" + Story.DayName(d.chapter) + "</size></color>", Look.Kanit, 24, Look.GameText);
                ry -= text.Measure(800f).y + 10f;
            }
        }

        Picked = -1;
        Look.MakeButton("Menu", page, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-120f, 50f), new Vector2(300f, 70f), "กลับเมนูหลัก", Look.KanitBold, 26, Look.GameGreen, Color.white, 12f, () => Picked = 0);
        Look.MakeButton("Again", page, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-440f, 50f), new Vector2(300f, 70f), "เล่นใหม่ตั้งแต่ต้น", Look.KanitBold, 26, Look.GameGrey, Look.GameText, 12f, () => Picked = 1);
        yield return new WaitUntil(() => Picked >= 0);
    }

    static string Level(int score) => score >= 4 ? "ดีมาก" : score >= 1 ? "ดี" : score >= -2 ? "พอใช้" : "ต้องระวัง";

    static Color LevelColor(int score) => score >= 1 ? Look.GameGreen : score >= -2 ? Look.Hex("C9902E") : Look.GameRed;

    static IEnumerator FadeIn(CanvasGroup group)
    {
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime)
        {
            group.alpha = t;
            yield return null;
        }
        group.alpha = 1f;
    }

    static IEnumerator Next(RectTransform layer, string label, bool dark)
    {
        bool go = false;
        var button = Look.MakeButton("Next", layer, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 70f), new Vector2(360f, 70f), label, Look.KanitBold, 28,
            dark ? Color.white : Look.GameGreen, dark ? Look.Hex("101418") : Color.white, 35f, () => go = true);
        yield return null;
        yield return new WaitUntil(() => go || GameInput.AdvancePressed);
        Object.Destroy(button.gameObject);
    }
}
