using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// "Game feel": the small rewards that make actions land. Floating numbers, confetti, screen shake, a flash and big
/// banners ("CLUE FOUND"). Everything is drawn on one overlay canvas that sits above every other screen (order 400) and
/// uses unscaled time, so it works over the phone, the notebook and the mini-games alike.
/// </summary>
public static class Juice
{
    static JuiceHost host;
    static RectTransform layer;

    class JuiceHost : MonoBehaviour { }

    static RectTransform Layer
    {
        get
        {
            if (layer != null) return layer;
            layer = Look.Layer("Juice", 400);
            // Nothing here should ever take a tap.
            Object.Destroy(layer.GetComponent<UnityEngine.UI.GraphicRaycaster>());
            Object.DontDestroyOnLoad(layer.gameObject);
            host = layer.gameObject.AddComponent<JuiceHost>();
            return layer;
        }
    }

    /// <summary>Runs a coroutine on the effects host (it keeps going across scene loads).</summary>
    public static Coroutine Run(IEnumerator routine)
    {
        var l = Layer;
        return host.StartCoroutine(routine);
    }

    // ---- Positions ----

    /// <summary>The spot (in the effects canvas) where a UI element is.</summary>
    public static Vector2 PositionOf(RectTransform source)
    {
        var world = source.TransformPoint(source.rect.center);
        var screen = RectTransformUtility.WorldToScreenPoint(null, world);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(Layer, screen, null, out var local);
        return local;
    }

    /// <summary>A screen point (pixels) in the canvas units Pop and Burst use.</summary>
    public static Vector2 FromScreen(Vector2 screen)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(Layer, screen, null, out var local);
        return local;
    }

    // ---- Floating text ----

    /// <summary>A number or word that floats up from a point (canvas units from the centre) and fades.</summary>
    public static void Pop(string text, Vector2 position, Color color, int size = 48, float rise = 90f, float seconds = 1.1f)
    {
        var rect = Look.Node("Pop", Layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(700f, 90f));
        var label = Look.Write(rect, text, Look.KanitBold, size, color, TextAnchor.MiddleCenter);
        var shadow = rect.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
        shadow.effectDistance = new Vector2(0f, -3f);
        Run(PopRoutine(rect, label, position, color, rise, seconds));
    }

    public static void PopAt(RectTransform source, string text, Color color, int size = 44)
        => Pop(text, PositionOf(source) + new Vector2(0f, 30f), color, size);

    static IEnumerator PopRoutine(RectTransform rect, Text label, Vector2 start, Color color, float rise, float seconds)
    {
        for (float t = 0f; t < seconds && rect != null; t += Time.unscaledDeltaTime)
        {
            float k = t / seconds;
            float punch = k < 0.15f ? Mathf.Lerp(0.6f, 1.25f, k / 0.15f) : Mathf.Lerp(1.25f, 1f, Mathf.Min(1f, (k - 0.15f) / 0.15f));
            rect.localScale = Vector3.one * punch;
            rect.anchoredPosition = start + new Vector2(0f, rise * (1f - Mathf.Pow(1f - k, 2f)));
            label.color = new Color(color.r, color.g, color.b, k < 0.7f ? 1f : 1f - (k - 0.7f) / 0.3f);
            yield return null;
        }
        if (rect != null) Object.Destroy(rect.gameObject);
    }

    // ---- Confetti ----

    static readonly Color[] Party =
    {
        new Color(1f, 0.82f, 0.2f), new Color(0.3f, 0.82f, 0.55f), new Color(0.35f, 0.62f, 1f), new Color(1f, 0.45f, 0.5f), new Color(0.75f, 0.5f, 1f),
    };

    /// <summary>A burst of coloured confetti from a point (canvas units from the centre).</summary>
    public static void Burst(Vector2 position, int count = 30, float power = 520f)
    {
        var pieces = new List<RectTransform>();
        var velocity = new List<Vector2>();
        var spin = new List<float>();
        var images = new List<Image>();
        for (int i = 0; i < count; i++)
        {
            float size = Random.Range(10f, 20f);
            var piece = Look.Box("Bit", Layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(size, size * Random.Range(0.5f, 1f)), Party[i % Party.Length], i % 3 == 0 ? size / 2f : 0f);
            piece.raycastTarget = false;
            float angle = Random.Range(0f, Mathf.PI * 2f);
            velocity.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.9f + 0.5f) * Random.Range(0.35f, 1f) * power);
            spin.Add(Random.Range(-540f, 540f));
            pieces.Add(piece.rectTransform);
            images.Add(piece);
        }
        Run(BurstRoutine(pieces, velocity, spin, images));
    }

    /// <summary>Confetti falling from the top of the screen, for the big moments.</summary>
    public static void Shower(int count = 60)
    {
        var pieces = new List<RectTransform>();
        var velocity = new List<Vector2>();
        var spin = new List<float>();
        var images = new List<Image>();
        for (int i = 0; i < count; i++)
        {
            float size = Random.Range(10f, 22f);
            var piece = Look.Box("Bit", Layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(Random.Range(-960f, 960f), Random.Range(560f, 760f)), new Vector2(size, size * 0.6f), Party[i % Party.Length]);
            piece.raycastTarget = false;
            velocity.Add(new Vector2(Random.Range(-80f, 80f), Random.Range(-120f, 0f)));
            spin.Add(Random.Range(-360f, 360f));
            pieces.Add(piece.rectTransform);
            images.Add(piece);
        }
        Run(BurstRoutine(pieces, velocity, spin, images, 1400f * 0.25f, 2.4f));
    }

    static IEnumerator BurstRoutine(List<RectTransform> pieces, List<Vector2> velocity, List<float> spin, List<Image> images, float gravity = 1100f, float seconds = 1.4f)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            float dt = Time.unscaledDeltaTime;
            float fade = 1f - Mathf.Clamp01((t - seconds * 0.6f) / (seconds * 0.4f));
            for (int i = 0; i < pieces.Count; i++)
            {
                if (pieces[i] == null) continue;
                velocity[i] += new Vector2(0f, -gravity * dt);
                velocity[i] *= 1f - 0.8f * dt;
                pieces[i].anchoredPosition += velocity[i] * dt;
                pieces[i].localRotation = Quaternion.Euler(0f, 0f, spin[i] * t);
                var c = images[i].color;
                images[i].color = new Color(c.r, c.g, c.b, fade);
            }
            yield return null;
        }
        foreach (var p in pieces) if (p != null) Object.Destroy(p.gameObject);
    }

    // ---- Shake and flash ----

    /// <summary>Shakes a UI element for a moment (a wrong answer, a blow).</summary>
    public static void Shake(RectTransform target, float amount = 14f, float seconds = 0.35f)
    {
        if (target != null) Run(ShakeRoutine(target, amount, seconds));
    }

    static IEnumerator ShakeRoutine(RectTransform target, float amount, float seconds)
    {
        var home = target.anchoredPosition;
        for (float t = 0f; t < seconds && target != null; t += Time.unscaledDeltaTime)
        {
            float k = 1f - t / seconds;
            target.anchoredPosition = home + new Vector2(Mathf.Sin(t * 70f), Mathf.Cos(t * 83f)) * amount * k;
            yield return null;
        }
        if (target != null) target.anchoredPosition = home;
    }

    /// <summary>A quick full-screen colour wash.</summary>
    public static void Flash(Color color, float seconds = 0.35f)
    {
        var image = Look.Paint(Look.Fill("Flash", Layer), color);
        image.raycastTarget = false;
        Run(FlashRoutine(image, color, seconds));
    }

    static IEnumerator FlashRoutine(Image image, Color color, float seconds)
    {
        for (float t = 0f; t < seconds && image != null; t += Time.unscaledDeltaTime)
        {
            image.color = new Color(color.r, color.g, color.b, color.a * (1f - t / seconds));
            yield return null;
        }
        if (image != null) Object.Destroy(image.gameObject);
    }

    // ---- Banner ----

    /// <summary>
    /// A colour band that sweeps across the middle of the screen: a small kicker, a big title and a line under it.
    /// Yield it to wait for it to finish.
    /// </summary>
    public static IEnumerator Banner(string kicker, string title, string line, Color color, float hold = 1.5f, bool confetti = true)
    {
        var band = Look.Box("Banner", Layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(2200f, 250f), Look.Alpha(color, 0.96f));
        band.raycastTarget = false;
        var rect = band.rectTransform;
        Look.Box("Edge", rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(2200f, 8f), Color.white).raycastTarget = false;
        Look.Box("Edge2", rect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(2200f, 8f), Color.white).raycastTarget = false;
        var k = Look.Label("Kicker", rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -26f), new Vector2(1400f, 44f), kicker, Look.KanitBold, 30, new Color(1f, 1f, 1f, 0.85f), TextAnchor.MiddleCenter);
        var t = Look.Label("Title", rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(1500f, 110f), title, Look.KanitBold, 84, Color.white, TextAnchor.MiddleCenter);
        var l = Look.Label("Line", rect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(1500f, 50f), line, Look.Kanit, 32, new Color(1f, 1f, 1f, 0.92f), TextAnchor.MiddleCenter);
        foreach (var text in new[] { k, t, l }) { var sh = text.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0f, 0f, 0f, 0.3f); sh.effectDistance = new Vector2(0f, -3f); }

        Sfx.Whoosh();
        const float inTime = 0.28f;
        for (float time = 0f; time < inTime; time += Time.unscaledDeltaTime)
        {
            float e = 1f - Mathf.Pow(1f - time / inTime, 3f);
            rect.anchoredPosition = new Vector2(Mathf.Lerp(-2400f, 0f, e), 40f);
            rect.localScale = new Vector3(1f, Mathf.Lerp(0.3f, 1f, e), 1f);
            yield return null;
        }
        rect.anchoredPosition = new Vector2(0f, 40f);
        rect.localScale = Vector3.one;
        Sfx.Win();
        if (confetti) Burst(new Vector2(0f, 40f), 40, 760f);
        yield return new WaitForSecondsRealtime(hold);
        for (float time = 0f; time < 0.25f; time += Time.unscaledDeltaTime)
        {
            float e = time / 0.25f;
            rect.anchoredPosition = new Vector2(Mathf.Lerp(0f, 2400f, e * e), 40f);
            yield return null;
        }
        Object.Destroy(band.gameObject);
    }

    // ---- Stars (the fonts have no star glyph, so it is drawn: two squares, one turned) ----

    public static RectTransform Star(Transform parent, Vector2 anchor, Vector2 position, float size, Color color)
    {
        var node = Look.Node("Star", parent, anchor, new Vector2(0.5f, 0.5f), position, new Vector2(size, size));
        var a = Look.Box("A", node, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size * 0.72f, size * 0.72f), color, size * 0.02f);
        var b = Look.Box("B", node, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size * 0.72f, size * 0.72f), color, size * 0.02f);
        b.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        a.raycastTarget = b.raycastTarget = false;
        return node;
    }

    // ---- Counting numbers ----

    /// <summary>Counts a number up or down on a label, with ticks.</summary>
    public static IEnumerator Count(Text label, int from, int to, string format = "{0}", float seconds = 0.8f)
    {
        if (from == to) { label.text = string.Format(format, to); yield break; }
        int last = from;
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            float k = 1f - Mathf.Pow(1f - t / seconds, 3f);
            int value = Mathf.RoundToInt(Mathf.Lerp(from, to, k));
            if (value != last) { label.text = string.Format(format, value); if (Mathf.Abs(value - last) > 0 && (value % 3 == 0)) Sfx.Tick(0.12f); last = value; }
            yield return null;
        }
        label.text = string.Format(format, to);
    }

    /// <summary>Scales a rect from small to full with a little overshoot, then stays.</summary>
    public static IEnumerator Slam(RectTransform rect, float seconds = 0.3f, float from = 2.4f)
    {
        for (float t = 0f; t < seconds && rect != null; t += Time.unscaledDeltaTime)
        {
            float k = t / seconds;
            float e = 1f - Mathf.Pow(1f - k, 3f);
            rect.localScale = Vector3.one * Mathf.Lerp(from, 1f, e);
            yield return null;
        }
        if (rect != null) rect.localScale = Vector3.one;
    }

    /// <summary>A small rounded toast along the bottom of the screen ("Badge unlocked").</summary>
    public static IEnumerator Toast(string title, string body, Color color, float hold = 2.4f)
    {
        var card = Look.Box("Toast", Layer, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, -140f), new Vector2(760f, 120f), new Color(0.07f, 0.09f, 0.08f, 0.94f), 22f);
        card.raycastTarget = false;
        var rect = card.rectTransform;
        Look.Circle("Dot", rect, new Vector2(0f, 0.5f), new Vector2(66f, 0f), 64f, color).raycastTarget = false;
        Look.Label("Title", rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(120f, -18f), new Vector2(600f, 44f), title, Look.KanitBold, 32, Color.white);
        Look.Label("Body", rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(120f, -62f), new Vector2(620f, 40f), body, Look.Kanit, 24, new Color(1f, 1f, 1f, 0.7f));
        Sfx.Coin();
        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
        {
            rect.anchoredPosition = new Vector2(0f, Mathf.Lerp(-140f, 90f, 1f - Mathf.Pow(1f - t / 0.3f, 3f)));
            yield return null;
        }
        rect.anchoredPosition = new Vector2(0f, 90f);
        yield return new WaitForSecondsRealtime(hold);
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            rect.anchoredPosition = new Vector2(0f, Mathf.Lerp(90f, -140f, t / 0.25f));
            yield return null;
        }
        Object.Destroy(card.gameObject);
    }

    /// <summary>Fire-and-forget toast (does not block the story).</summary>
    public static void ToastNow(string title, string body, Color color) => Run(Toast(title, body, color));
}
