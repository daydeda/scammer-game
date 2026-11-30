using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One thing the player can fix on Day 7. <see cref="Do"/> runs the fix and returns the toast to show.</summary>
public class FixRow
{
    public string title, detail, action;
    public Func<bool> done;
    public Func<string> Do;
}

/// <summary>
/// The real settings pages the player works through on Day 7 ("เอาคืน"): Nova World's account settings in the
/// browser on the computer (novaworld.com, the real address this time), or the chat app's settings on the phone.
/// Each row is a real setting with its own button; doing it shows what changed. No quiz and no score on screen.
/// </summary>
public static class SettingsUI
{
    public static IEnumerator Show(bool phone, string heading, string address, List<FixRow> rows)
    {
        GameInput.Locked = true;
        var layer = Look.Layer("Settings", 310);
        Look.Paint(Look.Fill("Shade", layer), new Color(0f, 0f, 0f, 0.5f));
        float width = phone ? 540f : 1120f, height = phone ? 1000f : 900f;
        var frame = Look.Box("Frame", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width + (phone ? 28f : 0f), height + (phone ? 28f : 0f)),
            phone ? Look.Hex("0E0F11") : Look.Hex("DEE1E6"), phone ? 58f : 14f).rectTransform;
        var window = Look.Paint(Look.Fill("Window", frame, phone ? 14f : 0f, phone ? 14f : 0f, phone ? 14f : 0f, phone ? 14f : 0f), Color.white, phone ? 46f : 14f).rectTransform;
        window.gameObject.AddComponent<Mask>();

        bool closed = false;
        float top;
        if (phone)
        {
            var bar = Look.Box("Header", window, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(width, 124f), Look.PhoneBar);
            Look.Box("Line", bar.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(width, 2f), Look.PhoneLine);
            Look.MakeButton("Back", bar.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(10f, 12f), new Vector2(64f, 64f), "‹", Look.Plex, 56, Look.PhoneBar, Look.PhoneText, 32f, () => closed = true);
            Look.Label("Title", bar.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(84f, 20f), new Vector2(width - 100f, 48f), heading, Look.PlexBold, 30, Look.PhoneText, TextAnchor.MiddleLeft);
            Look.MakeButton("Done", window, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(width - 32f, 64f), "เสร็จแล้ว", Look.PlexBold, 26, Look.PhoneOut, Color.white, 32f, () => closed = true);
            top = 140f;
        }
        else
        {
            var tab = Look.Box("Tab", window, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -8f), new Vector2(380f, 48f), Look.Hex("F7F8FA"), 12f);
            Look.Label("Title", tab.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(300f, 34f), "Nova World - ตั้งค่าบัญชี", Look.Plex, 20, Look.PhoneText, TextAnchor.MiddleLeft);
            var toolbar = Look.Box("Toolbar", window, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -56f), new Vector2(width, 64f), Look.Hex("F7F8FA"));
            var url = Look.Box("Address", toolbar.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(24f, 0f), new Vector2(width - 48f, 44f), Look.Hex("ECEEF1"), 22f);
            Look.Label("Url", url.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(22f, 0f), new Vector2(width - 100f, 34f), address, Look.Plex, 22, Look.PhoneText, TextAnchor.MiddleLeft);
            var head = Look.Box("SiteHeader", window, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(width, 86f), Look.GameGreen);
            Look.Label("Logo", head.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(40f, 0f), new Vector2(400f, 50f), "NOVA WORLD", Look.KanitBold, 34, Color.white, TextAnchor.MiddleLeft);
            Look.Label("Heading", head.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-40f, 0f), new Vector2(500f, 40f), heading, Look.Kanit, 26, Color.white, TextAnchor.MiddleRight);
            Look.MakeButton("Done", window, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 30f), new Vector2(260f, 64f), "เสร็จแล้ว", Look.KanitBold, 26, Look.GameGreen, Color.white, 12f, () => closed = true);
            top = 236f;
        }

        // Rows: title, a line of detail, and the button on the right (or "เรียบร้อย" once done).
        float rowWidth = width - (phone ? 32f : 96f);
        float y = top;
        var font = phone ? Look.Plex : Look.Kanit;
        var bold = phone ? Look.PlexBold : Look.KanitBold;
        var toast = Look.Label("Toast", window, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(rowWidth, 60f), "", font, 22, Look.GameGreen, TextAnchor.MiddleCenter);
        foreach (var row in rows)
        {
            var r = row;
            var item = Look.Node("Row", window, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -y), new Vector2(rowWidth, 10f));
            float buttonW = phone ? 150f : 220f;
            var title = Look.Label("Title", item, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -10f), new Vector2(rowWidth - buttonW - 20f, 36f), r.title, bold, phone ? 25 : 27, Look.PhoneText);
            float th = title.Measure(rowWidth - buttonW - 20f).y;
            title.rectTransform.sizeDelta = new Vector2(rowWidth - buttonW - 20f, th);
            var detail = Look.Label("Detail", item, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -14f - th), new Vector2(rowWidth - buttonW - 20f, 30f), r.detail, font, phone ? 20 : 22, Look.PhoneMuted);
            float dh = detail.Measure(rowWidth - buttonW - 20f).y;
            detail.rectTransform.sizeDelta = new Vector2(rowWidth - buttonW - 20f, dh);
            float h = Mathf.Max(20f + th + dh + 14f, 80f);
            item.sizeDelta = new Vector2(rowWidth, h);
            Look.Box("Rule", item, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(rowWidth, 2f), Look.PhoneLine);

            Button button = null;
            button = Look.MakeButton("Do", item, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, 0f), new Vector2(buttonW, 54f), r.action, bold, phone ? 21 : 23,
                Look.GameGreen, Color.white, 27f, () =>
                {
                    if (r.done != null && r.done()) return;
                    toast.text = r.Do();
                    Sfx.Good(0.45f);
                    Juice.Burst(Juice.PositionOf((RectTransform)button.transform), 14, 380f);
                    Juice.Pop("ปลอดภัยขึ้น", Juice.PositionOf((RectTransform)button.transform) + new Vector2(0f, 60f), Look.Hex("6FD99A"), 40);
                    MarkDone(button);
                });
            if (r.done != null && r.done()) MarkDone(button);
            y += h + 10f;
        }

        yield return null;
        yield return new WaitUntil(() => closed);
        UnityEngine.Object.Destroy(layer.gameObject);
        Look.Unlock();
    }

    static void MarkDone(Button button)
    {
        button.interactable = false;
        var image = button.GetComponent<Image>();
        image.color = Look.GameSoft;
        var colors = button.colors;
        colors.disabledColor = Color.white;
        button.colors = colors;
        var label = button.GetComponentInChildren<Text>();
        label.text = "เรียบร้อย";
        label.color = Look.GameGreen;
    }
}
