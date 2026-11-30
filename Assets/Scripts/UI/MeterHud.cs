using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The small gauges in the top-right corner of the 3D scenes: Followers, Shield, Savings, Friends and the case file.
/// Values come from <see cref="GameSession"/>; whenever one changes the chip counts to the new number, bounces, and a
/// "+40" floats up, so every choice is felt at once. Kept across scene loads.
/// </summary>
public class MeterHud : MonoBehaviour
{
    static MeterHud instance;
    static readonly Color Ink = new Color(0.07f, 0.09f, 0.08f, 0.82f);

    class Chip
    {
        public string key, label;
        public Color accent;
        public System.Func<int> value;
        public System.Func<bool> visible;
        public string format = "{0}";
        public RectTransform root;
        public Text number;
        public Image fill;
        public int shown, target;
        public bool seen;
    }

    readonly List<Chip> chips = new List<Chip>();
    RectTransform layer, stack;
    CanvasGroup group;
    bool visible = true;

    /// <summary>Makes sure the gauges exist and shows or hides them. Call from each 3D scene's director.</summary>
    public static void Show(bool on)
    {
        if (instance == null)
        {
            var layer = Look.Layer("Meters", 12);
            var raycaster = layer.GetComponent<GraphicRaycaster>();
            if (raycaster != null) Destroy(raycaster);
            DontDestroyOnLoad(layer.gameObject);
            instance = layer.gameObject.AddComponent<MeterHud>();
            instance.Build(layer);
        }
        instance.visible = on;
        instance.group.alpha = on ? 1f : 0f;
        instance.Sync();
    }

    void Build(RectTransform root)
    {
        layer = root;
        group = root.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
        stack = Look.Node("Stack", layer, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-28f, -24f), new Vector2(300f, 600f));

        Add("followers", "ผู้ติดตาม", new Color(1f, 0.82f, 0.25f), () => GameSession.Followers, () => GameSession.Profile != null);
        // No "shield" chip any more (v3): a meter that only rose on safe moves told the player which answer was right.
        Add("savings", "เงินเก็บ", new Color(0.45f, 0.7f, 1f), () => GameSession.Savings, () => GameSession.Day >= 3 || GameSession.MoneyEvents.Count > 0, "฿{0}");
        Add("friends", "เพื่อนในวง", new Color(1f, 0.6f, 0.55f), () => GameSession.Friends, () => GameSession.Friends > 0);
        Add("case", "แฟ้มคดี", new Color(0.9f, 0.45f, 0.4f), () => GameSession.ClueCount, () => GameSession.ClueCount > 0, "{0}/" + Clues.All.Length);
    }

    void Add(string key, string label, Color accent, System.Func<int> value, System.Func<bool> visibleWhen, string format = "{0}", bool bar = false)
    {
        var chip = new Chip { key = key, label = label, accent = accent, value = value, visible = visibleWhen, format = format };
        var root = Look.Box(key, stack, new Vector2(1f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(270f, bar ? 74f : 60f), Ink, 16f);
        root.raycastTarget = false;
        chip.root = root.rectTransform;
        Look.Box("Accent", chip.root, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(6f, 34f), accent, 3f).raycastTarget = false;
        Look.Label("Label", chip.root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -9f), new Vector2(150f, 26f), label, Look.Kanit, 20, new Color(1f, 1f, 1f, 0.7f));
        var number = Look.Label("Value", chip.root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-16f, -4f), new Vector2(150f, 44f), "0", Look.KanitBold, 34, Color.white, TextAnchor.MiddleRight);
        chip.number = number;
        if (bar)
        {
            var track = Look.Box("Track", chip.root, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(28f, 10f), new Vector2(214f, 8f), new Color(1f, 1f, 1f, 0.15f), 4f);
            track.raycastTarget = false;
            chip.fill = Look.Box("Fill", track.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(0f, 8f), accent, 4f);
            chip.fill.raycastTarget = false;
            chip.fill.rectTransform.pivot = new Vector2(0f, 0.5f);
        }
        chips.Add(chip);
    }

    /// <summary>Jump to the current numbers without any animation (a scene or a saved day was just loaded).</summary>
    void Sync()
    {
        foreach (var chip in chips)
        {
            chip.target = chip.shown = chip.value();
            chip.seen = chip.visible();
            Paint(chip);
        }
        Layout(true);
    }

    void Update()
    {
        if (!visible) return;
        bool relayout = false;
        foreach (var chip in chips)
        {
            bool show = chip.visible();
            if (show != chip.seen) { chip.seen = show; relayout = true; if (show) { chip.shown = chip.target = chip.value(); Paint(chip); Bounce(chip); } }
            if (!show) continue;
            int now = chip.value();
            if (now != chip.target)
            {
                int delta = now - chip.target;
                chip.target = now;
                Changed(chip, delta);
            }
            if (chip.shown != chip.target)
            {
                int step = Mathf.Max(1, Mathf.Abs(chip.target - chip.shown) / 12);
                chip.shown += chip.shown < chip.target ? Mathf.Min(step, chip.target - chip.shown) : -Mathf.Min(step, chip.shown - chip.target);
                Paint(chip);
            }
        }
        if (relayout) Layout(false);
    }

    void Changed(Chip chip, int delta)
    {
        string sign = delta > 0 ? "+" : "";
        string text = chip.key == "savings" ? (delta > 0 ? "+฿" + delta : "-฿" + (-delta)) : chip.key == "shield" ? sign + delta + "%" : chip.key == "case" ? "เบาะแสใหม่" : sign + delta;
        var good = chip.key == "savings" ? delta > 0 : delta > 0;
        var color = good ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.5f, 0.45f);
        Juice.Pop(text, Juice.PositionOf(chip.root) + new Vector2(-170f, -10f), color, 40, 60f, 1.2f);
        Bounce(chip);
        if (chip.key == "followers" && delta > 0) Sfx.Coin(0.35f);
        else if (chip.key == "savings" && delta < 0) Sfx.Bad(0.3f);
        else if (chip.key == "friends" && delta > 0) Sfx.Pop(0.3f);
    }

    void Bounce(Chip chip)
    {
        StartCoroutine(Bounce(chip.root));
        StartCoroutine(Flash(chip));
    }

    static System.Collections.IEnumerator Bounce(RectTransform rect)
    {
        for (float t = 0f; t < 0.35f && rect != null; t += Time.unscaledDeltaTime)
        {
            rect.localScale = Vector3.one * (1f + 0.18f * Mathf.Sin(t / 0.35f * Mathf.PI));
            yield return null;
        }
        if (rect != null) rect.localScale = Vector3.one;
    }

    static System.Collections.IEnumerator Flash(Chip chip)
    {
        for (float t = 0f; t < 0.6f; t += Time.unscaledDeltaTime)
        {
            chip.number.color = Color.Lerp(chip.accent, Color.white, t / 0.6f);
            yield return null;
        }
        chip.number.color = Color.white;
    }

    void Paint(Chip chip)
    {
        chip.number.text = string.Format(chip.format, chip.shown);
        if (chip.fill != null) chip.fill.rectTransform.sizeDelta = new Vector2(214f * Mathf.Clamp01(chip.shown / 100f), 8f);
    }

    void Layout(bool instant)
    {
        float y = 0f;
        foreach (var chip in chips)
        {
            chip.root.gameObject.SetActive(chip.seen);
            if (!chip.seen) continue;
            chip.root.anchoredPosition = new Vector2(0f, y);
            y -= chip.root.sizeDelta.y + 10f;
        }
    }
}
