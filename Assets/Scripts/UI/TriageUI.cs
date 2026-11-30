using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Saturday night mini-game, "ข้อความเด้งรัว": messages pour in and a pressure bar climbs while any are waiting. The player
/// deals with each one (block, report, keep as evidence, answer, or skip). Answering a friend is the right move for a
/// friend; blocking one is not. If the bar fills, the player is told to stop and breathe, never "you failed".
/// </summary>
public static class TriageUI
{
    class Msg
    {
        public string from, text;
        public Color fill, ink;
        public string[] best;   // best moves
        public string[] okay;   // acceptable moves
        public string why;      // shown after
    }

    const string Block = "บล็อก", Report = "รายงาน", Proof = "เก็บหลักฐาน", Reply = "ตอบ", Skip = "ข้าม";

    static readonly Msg[] Messages =
    {
        new Msg { from = "anon_8812", text = "หนีเหรอ พี่เห็นนะ 555", fill = Look.GreyFill, ink = Look.GreyInk, best = new[] { Block, Report }, okay = new[] { Proof }, why = "บัญชีแปลกหน้าที่มาแกล้ง บล็อกหรือรายงานได้เลย" },
        new Msg { from = "Shadow_99", text = "นี่ใช่รูปในกลุ่มป่ะ พี่แคปไว้แล้วนะ 555", fill = Look.GreyFill, ink = Look.GreyInk, best = new[] { Proof, Report }, okay = new[] { Block }, why = "เก็บหลักฐานไว้ก่อน แล้วค่อยรายงาน" },
        new Msg { from = "ฝน", text = "เราอยู่ข้างข้าวนะ ไม่ต้องกลัว", fill = Look.FonFill, ink = Look.FonInk, best = new[] { Reply }, okay = new[] { Skip }, why = "เพื่อนที่อยู่ข้างเรา ตอบกลับได้" },
        new Msg { from = "nova.kid22", text = "บ้านอยู่ สมุทรปราการ ใช่ป่ะ", fill = Look.GreyFill, ink = Look.GreyInk, best = new[] { Report, Block }, okay = new[] { Proof }, why = "คนแปลกหน้าเริ่มขุดข้อมูลบ้าน" },
        new Msg { from = "ไม่ทราบชื่อ", text = "ส่งรูปมา เดี๋ยวช่วยลบโพสต์ให้", fill = Look.GreyFill, ink = Look.GreyInk, best = new[] { Report }, okay = new[] { Block, Proof }, why = "ข้อเสนอแลกรูป คือกับดัก" },
        new Msg { from = "มิ้นท์", text = "ข้าวโอเคไหม เราห่วงนะ", fill = Look.MintFill, ink = Look.MintInk, best = new[] { Reply }, okay = new[] { Skip }, why = "เพื่อนห่วงเรา ตอบกลับได้" },
        new Msg { from = "ShopPro_TH", text = "แพ็กลบประวัติ ฿199 โอนมาเลย ลบหมดทุกโพสต์", fill = Look.GreyFill, ink = Look.GreyInk, best = new[] { Block, Report }, okay = new[] { Skip }, why = "ของขายตอนเรากำลังกลัว" },
        new Msg { from = "ม.2/3 ห้องเรา", text = "ได้ยินว่าข้าวโดนประจาน จริงป่ะ", fill = Look.GreyFill, ink = Look.GreyInk, best = new[] { Reply, Skip }, okay = new string[0], why = "เพื่อนร่วมห้อง ไม่ต้องเถียงในกลุ่ม" },
    };

    public static int Good { get; private set; }
    public static int Total => Messages.Length;
    public static bool Overwhelmed { get; private set; }
    public static bool SavedProof { get; private set; }

    public static IEnumerator Run()
    {
        GameInput.Locked = true;
        Good = 0;
        Overwhelmed = false;
        SavedProof = false;
        var layer = Look.Layer("Triage", 305);
        var dim = Look.Paint(Look.Fill("Dim", layer), new Color(0.02f, 0.03f, 0.05f, 0.9f));
        var phone = Look.Box("Phone", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 1020f), Look.NightBg, 44f).rectTransform;
        Look.Label("Head", phone, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(44f, -36f), new Vector2(460f, 48f), "VoxChat  ·  ข้อความใหม่", Look.PlexBold, 32, Look.NightText);
        var count = Look.Label("Count", phone, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-44f, -36f), new Vector2(200f, 48f), "0 / " + Messages.Length, Look.PlexBold, 32, Look.Hex("6FB1FF"), TextAnchor.MiddleRight);
        Look.Label("PressureLabel", phone, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(44f, -96f), new Vector2(300f, 30f), "ความกดดัน", Look.Plex, 22, Look.NightMuted);
        var track = Look.Box("Track", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(672f, 16f), Look.NightLine, 8f);
        var fill = Look.Box("Fill", track.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(0f, 16f), Look.Hex("6FB1FF"), 8f);
        fill.rectTransform.pivot = new Vector2(0f, 0.5f);
        var hint = Look.Label("Hint", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -172f), new Vector2(680f, 40f), "จัดการทีละข้อความ  ·  ข้อความที่ค้างทำให้กดดันขึ้น", Look.Plex, 24, Look.NightMuted, TextAnchor.MiddleCenter);

        float pressure = 0.12f;
        int handled = 0;
        var active = new List<RectTransform>();
        var results = new Dictionary<RectTransform, string>();
        float spawnIn = 0.3f;
        int next = 0;

        // One card at a time keeps it readable; the next arrives while the last still glows.
        while (handled < Messages.Length && !Overwhelmed)
        {
            var msg = Messages[next++];
            var card = Look.Box("Msg", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -230f), new Vector2(690f, 560f), Look.NightBar, 26f).rectTransform;
            Look.Circle("Av", card, new Vector2(0f, 1f), new Vector2(62f, -62f), 76f, msg.fill).raycastTarget = false;
            Look.Label("Init", card, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(62f, -62f), new Vector2(76f, 76f), msg.from.Substring(0, 1).ToUpper(), Look.PlexBold, 34, msg.ink, TextAnchor.MiddleCenter);
            Look.Label("From", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(120f, -32f), new Vector2(500f, 44f), msg.from, Look.PlexBold, 34, Look.NightText);
            Look.Label("Time", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(120f, -76f), new Vector2(500f, 30f), "เมื่อกี้", Look.Plex, 22, Look.NightMuted);
            Look.Label("Text", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -128f), new Vector2(620f, 150f), msg.text, Look.Plex, 34, Look.NightText);
            var verdict = Look.Label("Verdict", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -290f), new Vector2(620f, 100f), "", Look.PlexBold, 28, Look.NightText, TextAnchor.MiddleCenter);

            string chosen = null;
            var actions = new[] { Block, Report, Proof, Reply, Skip };
            var buttons = new List<Button>();
            for (int i = 0; i < actions.Length; i++)
            {
                string action = actions[i];
                float x = (i % 3) * 218f + 36f, y = i < 3 ? 30f + 80f : 30f;
                var b = Look.MakeButton("A" + i, card, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(x, y), new Vector2(202f, 66f), action, Look.PlexBold, 26, Look.NightLine, Look.NightText, 16f, () => { if (chosen == null) chosen = action; });
                buttons.Add(b);
            }
            Sfx.Pop();
            Juice.Shake(card, 6f, 0.2f);

            float waited = 0f;
            while (chosen == null)
            {
                waited += Time.unscaledDeltaTime;
                pressure += Time.unscaledDeltaTime * (0.028f + 0.004f * handled);
                if (waited > 8f) { chosen = Skip + "!"; }
                Paint(fill, pressure);
                if (pressure >= 1f) { Overwhelmed = true; chosen = ""; }
                yield return null;
            }
            foreach (var b in buttons) b.interactable = false;
            handled++;
            count.text = handled + " / " + Messages.Length;

            if (chosen.Length > 0)
            {
                bool best = System.Array.IndexOf(msg.best, chosen) >= 0;
                bool okay = best || System.Array.IndexOf(msg.okay, chosen) >= 0;
                if (chosen == Proof) { SavedProof = true; GameSession.SetFlag("evidence"); }
                if (best)
                {
                    Good++;
                    pressure = Mathf.Max(0.05f, pressure - 0.16f);
                    verdict.text = "ถูกต้อง  " + msg.why;
                    verdict.color = Look.Hex("6FD99A");
                    Sfx.Good();
                    Juice.Burst(Juice.PositionOf(card), 14, 380f);
                    Juice.Pop("ถูกต้อง", Juice.PositionOf(card) + new Vector2(0f, 160f), Look.Hex("6FD99A"), 50);
                }
                else if (okay)
                {
                    pressure = Mathf.Max(0.05f, pressure - 0.05f);
                    verdict.text = "พอใช้  " + msg.why;
                    verdict.color = Look.Hex("FFD45C");
                    Sfx.Pop(0.4f);
                }
                else
                {
                    pressure += 0.12f;
                    verdict.text = "ยังไม่ใช่  " + msg.why;
                    verdict.color = Look.Hex("FF8A7A");
                    Sfx.Bad();
                    Juice.Shake(card, 16f, 0.4f);
                }
            }
            Paint(fill, pressure);
            if (pressure > 0.7f) Sfx.Alarm(0.3f);
            yield return new WaitForSecondsRealtime(1.25f);
            Object.Destroy(card.gameObject);
        }

        if (Overwhelmed)
        {
            Sfx.Alarm();
            Juice.Flash(new Color(1f, 0.3f, 0.3f, 0.4f), 0.5f);
            var breath = Look.Box("Breath", phone, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(660f, 520f), Look.NightBar, 26f).rectTransform;
            Look.Label("T", breath, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(600f, 60f), "พักก่อน หายใจลึก ๆ", Look.PlexBold, 42, Look.NightText, TextAnchor.MiddleCenter);
            Look.Label("B", breath, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(580f, 220f),
                "ไม่ต้องรับมือทุกข้อความคนเดียว\nวางโทรศัพท์ แล้วเล่าให้คนที่ไว้ใจฟัง\nข้อความที่เหลือรอได้", Look.Plex, 32, Look.NightMuted, TextAnchor.MiddleCenter);
            bool ok = false;
            Look.MakeButton("Ok", breath, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(320f, 74f), "วางโทรศัพท์", Look.PlexBold, 30, Look.Hex("2F7BEA"), Color.white, 18f, () => ok = true);
            yield return new WaitUntil(() => ok);
        }
        else
        {
            Sfx.Win();
            Juice.Burst(Vector2.zero, 40, 700f);
            yield return new WaitForSecondsRealtime(0.5f);
        }
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }

    static void Paint(Image fill, float pressure)
    {
        float p = Mathf.Clamp01(pressure);
        fill.rectTransform.sizeDelta = new Vector2(672f * p, 16f);
        fill.color = p > 0.75f ? Look.Hex("FF5A4A") : p > 0.45f ? Look.Hex("FFB84A") : Look.Hex("6FB1FF");
    }
}
