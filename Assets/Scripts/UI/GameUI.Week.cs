using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nova World screens for Days 3-5: the team chat box in the corner (as in any online game), the loot-box shop,
/// and the match scoreboard.
/// </summary>
public partial class GameUI
{
    // ---- Team chat (bottom-left, translucent, like a real game's chat) ----

    const float ChatWidth = 620f, ChatHeight = 380f;
    RectTransform chatRoot, chatLines, chatButtons;
    readonly List<RectTransform> chatItems = new List<RectTransform>();

    public bool ChatOpen => chatRoot != null;

    public void OpenChat(string channel)
    {
        CloseChat();
        chatRoot = Look.Box("TeamChat", layer, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(28f, 150f), new Vector2(ChatWidth, ChatHeight),
            new Color(0.04f, 0.06f, 0.05f, 0.72f), 14f).rectTransform;
        var tabs = Look.Node("Tabs", chatRoot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -10f), new Vector2(ChatWidth - 28f, 34f));
        var active = Look.Box("Active", tabs, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(150f, 32f), Look.Alpha(Look.GameGreen, 0.9f), 8f);
        Look.Write(Look.Fill("Label", active.transform), channel, Look.KanitBold, 19, Color.white, TextAnchor.MiddleCenter);
        Look.Label("All", tabs, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(166f, 0f), new Vector2(120f, 32f), "ทั้งหมด", Look.Kanit, 19, new Color(1f, 1f, 1f, 0.5f), TextAnchor.MiddleLeft);
        chatLines = Look.Fill("Lines", chatRoot, 14f, 12f, 14f, 52f);
        chatLines.gameObject.AddComponent<RectMask2D>();
        chatButtons = Look.Node("Buttons", layer, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(28f, 28f), new Vector2(ChatWidth, 110f));
        chatItems.Clear();
    }

    public void CloseChat()
    {
        if (chatRoot != null) Destroy(chatRoot.gameObject);
        if (chatButtons != null) Destroy(chatButtons.gameObject);
        chatRoot = chatButtons = chatLines = null;
        chatItems.Clear();
    }

    /// <summary>One line in the chat: [name] text. <paramref name="tint"/> colours the name (team mates green, others orange).</summary>
    public IEnumerator Chat(string name, string text, Color tint, float delay = 0.9f)
    {
        if (chatLines == null) yield break;
        for (float t = 0f; t < delay && !tapped; t += Time.unscaledDeltaTime) yield return null;
        tapped = false;
        string hex = ColorUtility.ToHtmlStringRGB(tint);
        var label = Look.Label("Line", chatLines, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(ChatWidth - 28f, 30f),
            "<color=#" + hex + ">" + name + "</color>  " + text, Look.Kanit, 24, Color.white);
        var shadow = label.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
        shadow.effectDistance = new Vector2(1f, -1f);
        float h = label.Measure(ChatWidth - 28f).y + 4f;
        label.rectTransform.sizeDelta = new Vector2(ChatWidth - 28f, h);
        chatItems.Add(label.rectTransform);
        // Newest line at the bottom; older lines move up and out of the box.
        float y = 0f;
        for (int i = chatItems.Count - 1; i >= 0; i--)
        {
            chatItems[i].anchoredPosition = new Vector2(0f, y);
            y += chatItems[i].sizeDelta.y + 2f;
        }
        Sfx.Ping(0.08f);
    }

    /// <summary>Answer buttons under the chat box. Picked = index. The answer is not posted; the director does that.</summary>
    public IEnumerator ChatChoose(params string[] options)
    {
        GameInput.Locked = true;
        for (int i = chatButtons.childCount - 1; i >= 0; i--) Destroy(chatButtons.GetChild(i).gameObject);
        choice = -1;
        float x = 0f, y = 0f, rowH = 54f;
        for (int i = 0; i < options.Length; i++)
        {
            int index = i;
            var probe = Look.Label("Probe", layer, Vector2.zero, Vector2.zero, new Vector2(0f, -3000f), new Vector2(600f, 40f), options[i], Look.KanitBold, 23, Color.white);
            float w = Mathf.Min(ChatWidth, probe.Measure(600f).x / 0.97f + 48f);
            Destroy(probe.gameObject);
            if (x + w > ChatWidth + 260f) { x = 0f; y += rowH + 8f; }
            Look.MakeButton("Option" + i, chatButtons, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -y), new Vector2(w, rowH), options[i],
                Look.KanitBold, 23, new Color(1f, 1f, 1f, 0.94f), Look.GameText, 12f, () => choice = index);
            x += w + 8f;
        }
        chatButtons.anchoredPosition = new Vector2(28f, 28f + y + rowH);
        chatRoot.anchoredPosition = new Vector2(28f, 28f + y + rowH + 20f);
        yield return new WaitUntil(() => choice >= 0);
        Picked = choice;
        for (int i = chatButtons.childCount - 1; i >= 0; i--) Destroy(chatButtons.GetChild(i).gameObject);
        chatRoot.anchoredPosition = new Vector2(28f, 150f);
        Look.Unlock();
    }

    // ---- Scoreboard ----

    /// <summary>The end-of-match banner across the top of the screen.</summary>
    public IEnumerator Scoreboard(string result, int us, int them, float hold = 2.6f)
    {
        var bar = Look.Box("Score", layer, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(760f, 150f), new Color(0.05f, 0.07f, 0.06f, 0.85f), 16f).rectTransform;
        Look.Label("Result", bar, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(700f, 50f), result, Look.KanitBold, 40, us < them ? Look.Hex("FF7A6B") : Look.Hex("8FE3A8"), TextAnchor.MiddleCenter);
        Look.Label("Score", bar, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(700f, 60f),
            "ทีมเรา  <size=52>" + us + "  :  " + them + "</size>  ทีมตรงข้าม", Look.KanitBold, 26, Color.white, TextAnchor.MiddleCenter);
        yield return new WaitForSecondsRealtime(hold);
        Destroy(bar.gameObject);
    }

    // ---- Loot boxes ----

    static readonly (string name, string rarity, Color color)[] Drops =
    {
        ("ผ้าพันคอสีเทา", "Common", new Color(0.62f, 0.66f, 0.64f)), ("ไม้เท้าไม้", "Common", new Color(0.62f, 0.66f, 0.64f)),
        ("หมวกใบไม้", "Rare", new Color(0.3f, 0.56f, 0.9f)), ("รองเท้าผ้าใบ", "Common", new Color(0.62f, 0.66f, 0.64f)),
        ("ถุงมือหิน", "Common", new Color(0.62f, 0.66f, 0.64f)), ("ปีกผีเสื้อ", "Epic", new Color(0.66f, 0.38f, 0.9f)),
        ("ผ้าคลุมสีน้ำตาล", "Common", new Color(0.62f, 0.66f, 0.64f)), ("โล่ไม้", "Rare", new Color(0.3f, 0.56f, 0.9f)),
        ("ขนนก", "Common", new Color(0.62f, 0.66f, 0.64f)), ("แว่นกันแดด", "Common", new Color(0.62f, 0.66f, 0.64f)),
    };

    /// <summary>Baht of the player's own money spent in the last <see cref="LootBox"/>.</summary>
    public int LootSpent { get; private set; }

    /// <summary>The player asked themselves the gambler's question and picked "it's still 1%".</summary>
    public bool? LootGuessRight { get; private set; }

    /// <summary>
    /// The Star Box shop: the first box is free, then ฿29 each from the player's savings (after any credit someone
    /// topped up). The odds are printed on the box. After five paid boxes without a Legendary, the player is asked
    /// what they think about the sixth.
    /// </summary>
    public IEnumerator LootBox(int savings, int credit)
    {
        GameInput.Locked = true;
        LootSpent = 0;
        LootGuessRight = null;
        const int price = 29;
        var root = Look.Fill("Shop", layer);
        Look.Paint(root, new Color(0.03f, 0.05f, 0.08f, 0.7f));
        var panel = Look.Box("Panel", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820f, 760f), Look.Hex("1B2140"), 22f).rectTransform;
        var top = Look.Box("Top", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(820f, 110f), Look.Hex("2C3566"), 22f);
        Look.Label("Title", top.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34f, 8f), new Vector2(520f, 50f), "กล่องสุ่มดวงดาว", Look.KanitBold, 38, Look.Hex("FFD45C"), TextAnchor.MiddleLeft);
        Look.Label("Sub", top.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34f, -30f), new Vector2(520f, 30f), "ลุ้นสกิน Legendary “ราชาแห่งดวงดาว”", Look.Kanit, 21, Look.Hex("C9D1F5"), TextAnchor.MiddleLeft);
        var wallet = Look.Label("Wallet", top.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-30f, 0f), new Vector2(300f, 80f), "", Look.Kanit, 22, Color.white, TextAnchor.MiddleRight);

        var box = Look.Box("Box", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -290f), new Vector2(230f, 230f), Look.Hex("6A4FD8"), 26f).rectTransform;
        Look.Box("Lid", box, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 12f), new Vector2(260f, 60f), Look.Hex("8569F0"), 14f);
        Look.Box("Ribbon", box, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(36f, 230f), Look.Hex("FFD45C"));
        var result = Look.Label("Result", panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -440f), new Vector2(760f, 90f), "", Look.KanitBold, 34, Color.white, TextAnchor.MiddleCenter);
        Look.Label("Odds", panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 128f), new Vector2(760f, 30f),
            "อัตราการได้รับ: Legendary 1%  ·  Epic 9%  ·  Rare 30%  ·  Common 60%", Look.Kanit, 19, Look.Hex("8E97C4"), TextAnchor.MiddleCenter);

        int opened = 0, paidFails = 0;
        choice = -1;
        var open = Look.MakeButton("Open", panel, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 36f), new Vector2(440f, 74f), "เปิดกล่อง (ฟรี)",
            Look.KanitBold, 28, Look.Hex("FFD45C"), Look.Hex("1B2140"), 14f, () => choice = 0);
        Look.MakeButton("Stop", panel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 36f), new Vector2(280f, 74f), "พอแล้ว",
            Look.KanitBold, 28, Look.Hex("2C3566"), Color.white, 14f, () => choice = 1);
        var openLabel = open.GetComponentInChildren<Text>();

        while (true)
        {
            int cost = opened == 0 ? 0 : price;
            int fromCredit = Mathf.Min(credit, cost);
            bool canPay = cost - fromCredit <= savings;
            openLabel.text = cost == 0 ? "เปิดกล่อง (ฟรี)" : fromCredit >= cost ? "เปิดอีก (เครดิตจาก ZeroX)" : "เปิดอีก ฿" + price;
            open.interactable = canPay;
            wallet.text = "เงินเก็บ ฿" + savings + (credit > 0 ? "\n<size=19><color=#FFD45C>เครดิตจาก ZeroX ฿" + credit + "</color></size>" : "");
            choice = -1;
            yield return new WaitUntil(() => choice >= 0);
            if (choice == 1) break;

            credit -= fromCredit;
            savings -= cost - fromCredit;
            LootSpent += cost - fromCredit;
            if (cost > 0) GameSession.Spend(cost - fromCredit);
            // Shake, then the item.
            result.text = "";
            for (float t = 0f; t < 0.7f; t += Time.unscaledDeltaTime)
            {
                box.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 50f) * 8f * (1f - t / 0.7f));
                yield return null;
            }
            box.localRotation = Quaternion.identity;
            var drop = Drops[opened % Drops.Length];
            result.text = "<color=#" + ColorUtility.ToHtmlStringRGB(drop.color) + ">" + drop.rarity + "</color>  " + drop.name;
            Sfx.Ping(0.2f);
            opened++;
            if (cost > 0) paidFails++;

            if (paidFails == 5 && LootGuessRight == null)
            {
                yield return new WaitForSecondsRealtime(0.6f);
                yield return Modal("ครั้งที่ 6 ล่ะ?", "เปิดไป 5 กล่องแล้วยังไม่ได้ Legendary สักอัน กล่องต่อไปจะได้ง่ายขึ้นไหม", false, "ง่ายขึ้น ใกล้แล้ว", "ยัง 1% เท่าเดิม");
                GameInput.Locked = true;
                LootGuessRight = Picked == 1;
                Toast("กล่องไม่ได้จำว่าเปิดไปกี่ครั้ง ทุกกล่องยังเป็น 1% เท่าเดิม");
            }
        }
        Destroy(root.gameObject);
        Look.Unlock();
    }
}
