using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Day 5 mini-game, the Nova Squad match. Glowing targets pop up around the arena and shrink; tap each before its ring
/// closes. Streaks build a combo. The team loses the match whatever the player does (the story needs the blame), so the
/// better the player plays, the more unfair the blame feels, which is the point.
/// </summary>
public static class OrbRushUI
{
    public static int Hits { get; private set; }
    public static int Score { get; private set; }
    public const int Orbs = 22;

    public static IEnumerator Run()
    {
        GameInput.Locked = true;
        Hits = Score = 0;
        var layer = Look.Layer("OrbRush", 305);
        var arena = Look.Paint(Look.Fill("Arena", layer), Look.Hex("0E1A2B"));
        // A faint grid, so it reads as an arena rather than a flat colour.
        for (int i = -9; i <= 9; i++)
        {
            Look.Box("Gx", arena.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(i * 110f, 0f), new Vector2(2f, 1200f), new Color(0.3f, 0.6f, 0.9f, 0.08f)).raycastTarget = false;
            Look.Box("Gy", arena.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, i * 110f), new Vector2(2100f, 2f), new Color(0.3f, 0.6f, 0.9f, 0.08f)).raycastTarget = false;
        }
        var root = arena.rectTransform;
        Look.Label("Title", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(1200f, 60f), "Nova Squad  ·  แรงก์", Look.KanitBold, 44, Color.white, TextAnchor.MiddleCenter);
        var scoreText = Look.Label("Score", root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -36f), new Vector2(500f, 70f), "0", Look.KanitBold, 64, Look.Hex("FFD45C"));
        var comboText = Look.Label("Combo", root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -110f), new Vector2(500f, 44f), "", Look.KanitBold, 34, Look.Hex("8FE3A8"));
        var left = Look.Label("Left", root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-60f, -36f), new Vector2(500f, 60f), "", Look.KanitBold, 44, Color.white, TextAnchor.MiddleRight);

        // The brief.
        var brief = Look.Label("Brief", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1300f, 220f), "แตะเป้าหมายให้ทันก่อนวงแหวนปิด!\nแตะต่อเนื่องเพื่อทำคอมโบ", Look.KanitBold, 56, Color.white, TextAnchor.MiddleCenter);
        bool go = false;
        var skip = Look.Paint(Look.Fill("Tap", root), new Color(0f, 0f, 0f, 0f));
        Look.Tap(skip, () => go = true).transition = Selectable.Transition.None;
        for (float t = 0f; t < 1.8f && !go; t += Time.unscaledDeltaTime) yield return null;
        Object.Destroy(skip.gameObject);
        Object.Destroy(brief.gameObject);
        foreach (var word in new[] { "3", "2", "1", "ลุย!" })
        {
            var n = Look.Label("Count", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800f, 220f), word, Look.KanitBold, 180, Color.white, TextAnchor.MiddleCenter);
            Sfx.Tick(0.4f);
            yield return Juice.Slam(n.rectTransform, 0.3f, 1.8f);
            yield return new WaitForSecondsRealtime(0.25f);
            Object.Destroy(n.gameObject);
        }

        var random = new System.Random(11);
        int combo = 0;
        float gap = 0.95f, life = 1.5f;
        for (int i = 0; i < Orbs; i++)
        {
            left.text = (Orbs - i) + " เป้า";
            var position = new Vector2(random.Next(-780, 781), random.Next(-330, 301));
            bool hit = false, gone = false;
            var orb = Look.Circle("Orb", root, new Vector2(0.5f, 0.5f), position, 130f, Look.Hex("39C4FF"));
            Look.Circle("Core", orb.transform, new Vector2(0.5f, 0.5f), Vector2.zero, 70f, Color.white).raycastTarget = false;
            var ring = Look.Box("Ring", orb.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f, 300f), new Color(1f, 1f, 1f, 0.9f), 150f);
            ring.raycastTarget = false;
            var ringHole = Look.Box("Hole", ring.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(290f, 290f), Look.Hex("0E1A2B"), 145f);
            ringHole.raycastTarget = false;
            var button = Look.Tap(orb, () => hit = true);
            button.transition = Selectable.Transition.None;
            Sfx.Pop(0.3f);

            for (float t = 0f; t < life && !hit; t += Time.unscaledDeltaTime)
            {
                float k = t / life;
                float size = Mathf.Lerp(300f, 132f, k);
                ring.rectTransform.sizeDelta = new Vector2(size, size);
                ringHole.rectTransform.sizeDelta = new Vector2(size - 10f, size - 10f);
                yield return null;
            }
            gone = true;
            if (hit)
            {
                combo++;
                Hits++;
                int points = 100 + 25 * Mathf.Min(combo - 1, 8);
                Score += points;
                scoreText.text = Score.ToString();
                comboText.text = combo >= 3 ? "COMBO x" + combo : "";
                Sfx.Good(0.35f);
                Juice.Pop("+" + points, Juice.PositionOf(orb.rectTransform), Look.Hex("FFD45C"), 44, 70f, 0.7f);
                Juice.Burst(Juice.PositionOf(orb.rectTransform), 10, 320f);
            }
            else
            {
                combo = 0;
                comboText.text = "";
                Sfx.Bad(0.3f);
                Juice.Pop("พลาด", Juice.PositionOf(orb.rectTransform), Look.Hex("FF7A6B"), 40, 40f, 0.6f);
            }
            Object.Destroy(orb.gameObject);
            life = Mathf.Max(0.95f, life - 0.025f);
            if (gone) yield return new WaitForSecondsRealtime(Mathf.Max(0.35f, gap - i * 0.02f));
        }

        // The result: always a good score for someone who played, then the match ends.
        left.text = "";
        comboText.text = "";
        var done = Look.Label("Done", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(1300f, 130f), "จบเกม", Look.KanitBold, 110, Color.white, TextAnchor.MiddleCenter);
        yield return Juice.Slam(done.rectTransform, 0.3f, 2f);
        var line = Look.Label("Line", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(1300f, 70f), "ยิงโดน " + Hits + " จาก " + Orbs + "  ·  " + Score + " แต้ม", Look.Kanit, 48, Look.Hex("FFD45C"), TextAnchor.MiddleCenter);
        string rank = Hits >= 17 ? "คุณทำแต้มสูงสุดในทีม" : Hits >= 11 ? "คุณทำแต้มอันดับ 2 ของทีม" : "คุณเล่นเต็มที่แล้ว";
        yield return new WaitForSecondsRealtime(0.5f);
        Look.Label("Rank", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -120f), new Vector2(1300f, 60f), rank, Look.KanitBold, 40, Color.white, TextAnchor.MiddleCenter);
        Sfx.Win();
        yield return new WaitForSecondsRealtime(1.6f);
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }
}
