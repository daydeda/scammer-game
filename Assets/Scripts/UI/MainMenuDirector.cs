using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The title screen: the bedroom at golden hour behind the menu, the camera drifting slowly between two views.
/// The menu is built in code like a console game's title screen (no cards): the name, then a column of text items,
/// the hovered one marked by a short bar. Continue / New game / Choose a day / Settings / Quit.
/// </summary>
public class MainMenuDirector : MonoBehaviour
{
    const string VolumeKey = "MasterVolume";
    static readonly Color Warm = Look.Hex("FFD9A0"), Soft = new Color(1f, 1f, 1f, 0.62f);

    [SerializeField] Transform cameraTransform;
    [SerializeField] Transform viewA;
    [SerializeField] Transform viewB;
    [SerializeField] string gameSceneName = "Bedroom";

    RectTransform layer, column, items;
    Image black;
    bool busy;

    void Start()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        GameInput.Locked = false;
        MeterHud.Show(false);
        Atmosphere.Apply(TimeOfDay.Evening);
        Build();
        ShowMain();
        StartCoroutine(Fade(1f, 0f, 1.2f));
    }

    void Update()
    {
        if (cameraTransform == null || viewA == null || viewB == null) return;
        // A slow back-and-forth between the two views, eased at the ends.
        float t = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.time / 22f, 1f));
        cameraTransform.SetPositionAndRotation(Vector3.Lerp(viewA.position, viewB.position, t), Quaternion.Slerp(viewA.rotation, viewB.rotation, t));
    }

    // ---- Layout ----

    void Build()
    {
        layer = Look.Layer("Menu", 100);
        layer.SetParent(transform, false);

        // A soft dark gradient on the left so the text reads over the room.
        var scrimRect = new GameObject("Scrim", typeof(RectTransform)).GetComponent<RectTransform>();
        scrimRect.SetParent(layer, false);
        scrimRect.anchorMin = new Vector2(0f, 0f);
        scrimRect.anchorMax = new Vector2(0f, 1f);
        scrimRect.pivot = new Vector2(0f, 0.5f);
        scrimRect.sizeDelta = new Vector2(1150f, 0f);
        scrimRect.anchoredPosition = Vector2.zero;
        var scrim = scrimRect.gameObject.AddComponent<RawImage>();
        scrim.texture = Gradient();
        scrim.raycastTarget = false;

        column = Look.Node("Column", layer, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(140f, 0f), new Vector2(760f, 900f));
        var kicker = Look.Label("Kicker", column, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f, -40f), new Vector2(700f, 40f), "เกมเรียนรู้ความปลอดภัยออนไลน์", Look.Kanit, 26, Soft);
        Shade(kicker);
        var title = Look.Label("Title", column, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -84f), new Vector2(760f, 170f), "SAFE QUEST", Look.KanitBold, 128, Color.white);
        Shade(title);
        var sub = Look.Label("Sub", column, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6f, -250f), new Vector2(700f, 60f), "7 วันใน Nova World", Look.Kanit, 40, Warm);
        Shade(sub);
        items = Look.Node("Items", column, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -380f), new Vector2(760f, 500f));

        var hint = Look.Label("Hint", layer, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(144f, 46f), new Vector2(1200f, 34f),
            "เดิน WASD / จอยสติ๊ก   ·   มองรอบ ๆ ลากเมาส์ / ลากจอ   ·   ใช้ของ E / แตะ", Look.Kanit, 22, new Color(1f, 1f, 1f, 0.5f));
        Shade(hint);

        black = Look.Paint(Look.Fill("Black", layer), Color.black);
        black.raycastTarget = false;
    }

    static void Shade(Text label)
    {
        var shadow = label.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
        shadow.effectDistance = new Vector2(0f, -3f);
    }

    static Texture2D Gradient()
    {
        var texture = new Texture2D(256, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 256; x++)
        {
            float a = Mathf.Pow(1f - x / 255f, 1.6f) * 0.82f;
            texture.SetPixel(x, 0, new Color(0.04f, 0.03f, 0.05f, a));
        }
        texture.Apply();
        return texture;
    }

    void Clear()
    {
        for (int i = items.childCount - 1; i >= 0; i--) Destroy(items.GetChild(i).gameObject);
    }

    /// <summary>One menu line: text, a short bar at the left when hovered or selected.</summary>
    Button Item(int index, string text, System.Action onClick, bool enabled = true, string note = null, int size = 44)
    {
        float y = -index * 78f;
        var row = Look.Box("Item" + index, items, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, y), new Vector2(640f, 70f), new Color(1f, 1f, 1f, 0f));
        var bar = Look.Box("Bar", row.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0f), new Vector2(6f, 40f), Warm, 3f);
        var label = Look.Label("Label", row.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(26f, 0f), new Vector2(600f, 64f), text, Look.KanitBold, size,
            enabled ? new Color(1f, 1f, 1f, 0.86f) : new Color(1f, 1f, 1f, 0.3f), TextAnchor.MiddleLeft);
        Shade(label);
        if (note != null)
        {
            var n = Look.Label("Note", row.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(26f + label.Measure(600f).x + 18f, -2f), new Vector2(300f, 40f), note, Look.Kanit, 24, enabled ? Warm : new Color(1f, 1f, 1f, 0.3f), TextAnchor.MiddleLeft);
            Shade(n);
        }
        var button = Look.Tap(row, () => { if (!busy) { Sfx.Ping(0.15f); onClick(); } });
        button.transition = Selectable.Transition.None;
        button.interactable = enabled;
        var hover = row.gameObject.AddComponent<MenuHover>();
        hover.bar = bar.rectTransform;
        hover.label = label;
        return button;
    }

    void Select(Button first)
    {
        if (EventSystem.current != null && first != null) EventSystem.current.SetSelectedGameObject(first.gameObject);
    }

    // ---- Pages ----

    void ShowMain()
    {
        Clear();
        int latest = GameSession.LatestSavedDay;
        int i = 0;
        Button first = null;
        if (latest > 0)
            first = Item(i++, "เล่นต่อ", () => StartCoroutine(Go(latest)), true, "วันที่ " + latest + "  ·  " + Story.Title(latest));
        var start = Item(i++, "เริ่มเกมใหม่", () => { if (latest > 0) ConfirmNew(); else StartCoroutine(Go(0)); });
        first ??= start;
        Item(i++, "เลือกวัน", ShowDays, latest > 0);
        Item(i++, "ตั้งค่า", ShowSettings);
        Item(i++, "ออกจากเกม", Quit);
        Select(first);
    }

    void ConfirmNew()
    {
        Clear();
        Look.Label("Ask", items, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(26f, 0f), new Vector2(640f, 60f), "เริ่มใหม่ ความคืบหน้าเดิมจะหายไป", Look.Kanit, 30, Warm);
        Select(Item(1, "เริ่มใหม่เลย", () => StartCoroutine(Go(0))));
        Item(2, "ยกเลิก", ShowMain);
    }

    void ShowDays()
    {
        Clear();
        int latest = GameSession.LatestSavedDay;
        Button first = null;
        for (int d = 1; d <= 7; d++)
        {
            int day = d;
            bool open = GameSession.HasSave(d);
            var b = Item(d - 1, "วันที่ " + d, () => StartCoroutine(Go(day)), open, open ? Story.Title(d) : "ยังไม่ถึง", 34);
            ((RectTransform)b.transform).anchoredPosition = new Vector2(0f, -(d - 1) * 62f);
            if (day == latest) first = b;
        }
        var back = Item(8, "‹ กลับ", ShowMain, true, null, 34);
        ((RectTransform)back.transform).anchoredPosition = new Vector2(0f, -7 * 62f - 20f);
        Select(first ?? back);
    }

    void ShowSettings()
    {
        Clear();
        float volume = AudioListener.volume;
        Select(Item(0, "เสียง  " + Bars(volume), () =>
        {
            float next = volume >= 0.99f ? 0f : Mathf.Min(1f, volume + 0.25f);
            AudioListener.volume = next;
            PlayerPrefs.SetFloat(VolumeKey, next);
            ShowSettings();
        }, true, "แตะเพื่อปรับ", 38));
        Item(1, "กราฟิก  " + (Atmosphere.Pretty ? "สวย" : "ประหยัดพลังงาน"), () =>
        {
            Atmosphere.SetQuality(!Atmosphere.Pretty);
            Atmosphere.Apply(TimeOfDay.Evening);
            ShowSettings();
        }, true, Atmosphere.Pretty ? "เงา AO แสงฟุ้ง" : "เครื่องไม่ร้อน แบตอยู่นาน", 38);
        Item(2, "บทสนทนา  " + Pace.Names[Pace.Speed], () =>
        {
            Pace.Speed = (Pace.Speed + 1) % Pace.Names.Length;
            ShowSettings();
        }, true, Pace.Manual ? "แตะเพื่อไปประโยคถัดไปเอง" : "เลื่อนเองตามความยาว แตะเพื่อข้ามได้", 38);
        Item(3, "‹ กลับ", ShowMain, true, null, 38);
    }

    static string Bars(float volume) => Mathf.RoundToInt(volume * 100f) + "%";

    // ---- Leaving ----

    IEnumerator Go(int day)
    {
        busy = true;
        if (day == 0)
        {
            GameSession.DeleteSaves();
            GameSession.NewGame();
        }
        else if (!GameSession.LoadDay(day)) GameSession.NewGame();
        yield return Fade(0f, 1f, 0.8f);
        SceneManager.LoadScene(gameSceneName);
    }

    IEnumerator Fade(float from, float to, float seconds)
    {
        black.raycastTarget = true;
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            black.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, t / seconds));
            yield return null;
        }
        black.color = new Color(0f, 0f, 0f, to);
        black.raycastTarget = to > 0.5f;
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
