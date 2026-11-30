using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Day 2 mini-game, "เช็กข้อความ": the phone fills up with messages one after another. For each one the player has a few
/// seconds to say real or fake. Streaks build a combo. It is a drill on the red flags before the real trap arrives
/// that evening; no one is told which is which until after they answer.
/// </summary>
public static class InboxRushUI
{
    class Mail
    {
        public string from, text, link, why;
        public bool fake;
    }

    static readonly Mail[] Mails =
    {
        new Mail { from = "NovaWorld_Official", text = "บัญชีคุณถูกระงับ! ยืนยันรหัสผ่านภายใน 1 ชม. ไม่งั้นลบถาวร", link = "nova-wor1d.support-login.com", fake = true, why = "ชื่อเว็บสะกดผิด และขู่ให้รีบ" },
        new Mail { from = "มิ้นท์", text = "เฮ้ย เมื่อกี้ครูบอกว่าสอบเลื่อนไปวันพฤหัสนะ", fake = false, why = "เพื่อนจริง คุยเรื่องปกติ ไม่มีลิงก์" },
        new Mail { from = "Support_NovaWorld", text = "แอดมินขอรหัส OTP ของคุณเพื่อยืนยันตัวตน อย่าบอกใครนะ", fake = true, why = "แอดมินจริงไม่เคยขอ OTP" },
        new Mail { from = "แม่", text = "เย็นนี้แม่ซื้อไข่กลับไปนะ อยากกินอะไรเพิ่มไหม", fake = false, why = "แม่จริง ถามเรื่องปกติ" },
    };

    public static int Correct { get; private set; }
    public static int Total => Mails.Length;

    public static IEnumerator Run()
    {
        GameInput.Locked = true;
        Correct = 0;
        var layer = Look.Layer("InboxRush", 305);
        var dim = Look.Paint(Look.Fill("Dim", layer), new Color(0.03f, 0.05f, 0.06f, 0.82f));
        var phone = Look.Box("Phone", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(640f, 1000f), Look.PhoneBg, 40f).rectTransform;
        Look.Box("Bar", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(600f, 88f), Look.PhoneBar, 24f).raycastTarget = false;
        Look.Label("Head", phone, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(46f, -32f), new Vector2(380f, 44f), "กล่องข้อความ", Look.PlexBold, 32, Look.PhoneText);
        var score = Look.Label("Score", phone, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-44f, -32f), new Vector2(200f, 44f), "0 / " + Mails.Length, Look.PlexBold, 32, Look.PhoneOut, TextAnchor.MiddleRight);
        var timerTrack = Look.Box("Track", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -122f), new Vector2(560f, 12f), Look.PhoneLine, 6f);
        var timerFill = Look.Box("Fill", timerTrack.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(560f, 12f), Look.PhoneOut, 6f);
        timerFill.rectTransform.pivot = new Vector2(0f, 0.5f);
        var combo = Look.Label("Combo", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(560f, 44f), "ตอบให้ทัน ใครส่งมา จริงหรือปลอม?", Look.Plex, 24, Look.PhoneMuted, TextAnchor.MiddleCenter);

        int index = 0, streak = 0;
        foreach (var mail in Mails)
        {
            index++;
            var card = Look.Box("Card", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -215f), new Vector2(560f, 440f), Color.white, 22f).rectTransform;
            var shadow = card.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.12f);
            shadow.effectDistance = new Vector2(0f, -4f);
            Look.Circle("Av", card, new Vector2(0f, 1f), new Vector2(56f, -56f), 64f, Look.GreyFill).raycastTarget = false;
            Look.Label("Init", card, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(56f, -56f), new Vector2(64f, 64f), mail.from.Substring(0, 1).ToUpper(), Look.PlexBold, 30, Look.GreyInk, TextAnchor.MiddleCenter);
            Look.Label("From", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(106f, -26f), new Vector2(420f, 40f), mail.from, Look.PlexBold, 30, Look.PhoneText);
            Look.Label("Num", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(106f, -64f), new Vector2(420f, 30f), "ข้อความที่ " + index + " จาก " + Mails.Length, Look.Plex, 22, Look.PhoneMuted);
            var body = Look.Label("Body", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -118f), new Vector2(500f, 180f), mail.text, Look.Plex, 30, Look.PhoneText);
            if (mail.link != null)
            {
                var chip = Look.Box("Link", card, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(30f, 30f), new Vector2(500f, 64f), Look.Hex("E7EEFB"), 14f);
                Look.Label("Url", chip.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(470f, 40f), mail.link, Look.Plex, 26, Look.PhoneOut, TextAnchor.MiddleCenter);
            }
            // Both answers look the same, so neither looks like the "right" one.
            bool answered = false, saidFake = false;
            var real = Look.MakeButton("Real", phone, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 110f), new Vector2(270f, 110f), "ของจริง", Look.PlexBold, 36, Color.white, Look.PhoneText, 24f, () => { answered = true; saidFake = false; });
            var fake = Look.MakeButton("Fake", phone, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 110f), new Vector2(270f, 110f), "ปลอม", Look.PlexBold, 36, Color.white, Look.PhoneText, 24f, () => { answered = true; saidFake = true; });
            Sfx.Pop();

            // The card slides in, then the clock runs.
            for (float t = 0f; t < 0.22f; t += Time.unscaledDeltaTime)
            {
                card.anchoredPosition = new Vector2(Mathf.Lerp(700f, 0f, 1f - Mathf.Pow(1f - t / 0.22f, 3f)), -215f);
                yield return null;
            }
            card.anchoredPosition = new Vector2(0f, -215f);

            const float limit = 7f;
            float elapsed = 0f;
            int lastWhole = -1;
            while (!answered && elapsed < limit)
            {
                elapsed += Time.unscaledDeltaTime;
                timerFill.rectTransform.sizeDelta = new Vector2(560f * (1f - elapsed / limit), 12f);
                timerFill.color = elapsed > limit * 0.7f ? Look.Hex("D8483B") : Look.PhoneOut;
                int whole = Mathf.CeilToInt(limit - elapsed);
                if (elapsed > limit * 0.7f && whole != lastWhole) { lastWhole = whole; Sfx.Tick(0.2f); }
                yield return null;
            }

            real.interactable = fake.interactable = false;
            bool right = answered && saidFake == mail.fake;
            if (right)
            {
                Correct++;
                streak++;
                Sfx.Good();
                var mult = streak >= 3 ? "  ·  COMBO x" + streak : "";
                combo.text = "ถูก! " + mail.why + mult;
                combo.color = Look.Hex("23844F");
                Juice.Pop("+" + (100 + 50 * (streak - 1)), Juice.PositionOf(card), Look.Hex("23844F"), 56);
                Juice.Burst(Juice.PositionOf(card), 14, 380f);
                card.GetComponent<Image>().color = Look.Hex("E5F6EA");
            }
            else
            {
                streak = 0;
                Sfx.Bad();
                combo.text = (answered ? "พลาด " : "หมดเวลา ") + mail.why;
                combo.color = Look.Hex("C2453A");
                Juice.Shake(card, 16f, 0.4f);
                Juice.Pop(mail.fake ? "นี่คือของปลอม" : "อันนี้ของจริง", Juice.PositionOf(card), Look.Hex("C2453A"), 44);
                card.GetComponent<Image>().color = Look.Hex("FBE8E5");
            }
            score.text = Correct + " / " + Mails.Length;
            yield return new WaitForSecondsRealtime(0.9f);
            Object.Destroy(card.gameObject);
            Object.Destroy(real.gameObject);
            Object.Destroy(fake.gameObject);
        }

        // Result.
        timerFill.rectTransform.sizeDelta = Vector2.zero;
        int stars = Correct >= Mails.Length ? 3 : Correct >= Mails.Length - 1 ? 2 : 1;
        var result = Look.Box("Result", phone, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(560f, 560f), Color.white, 28f).rectTransform;
        Look.Label("Head", result, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(520f, 50f), "เช็กข้อความเสร็จแล้ว", Look.PlexBold, 36, Look.PhoneText, TextAnchor.MiddleCenter);
        var big = Look.Label("Big", result, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(520f, 140f), "0", Look.PlexBold, 120, Look.PhoneOut, TextAnchor.MiddleCenter);
        yield return Juice.Count(big, 0, Correct, "{0} / " + Mails.Length, 0.9f);
        for (int i = 0; i < 3; i++)
        {
            var star = Juice.Star(result, new Vector2(0.5f, 0.5f), new Vector2((i - 1) * 110f, -60f), 96f, i < stars ? Look.Hex("F5B800") : Look.PhoneLine);
            if (i < stars)
            {
                yield return Juice.Slam(star, 0.2f, 2.4f);
                Sfx.Coin();
                Juice.Burst(Juice.PositionOf(star), 10, 300f);
            }
        }
        string verdict = stars == 3 ? "ตาไวมาก! รู้ทันเกือบทุกอัน" : stars == 2 ? "ดีเลย ที่พลาดคือแบบที่ดูเหมือนจริง" : "ไม่เป็นไร แบบปลอมหน้าตาเนียนได้ใจ ลองดูตัวสังเกต";
        Look.Label("Verdict", result, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(500f, 80f), verdict, Look.Plex, 28, Look.PhoneMuted, TextAnchor.MiddleCenter);
        bool done = false;
        Look.MakeButton("Done", result, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(320f, 70f), "ต่อไป", Look.PlexBold, 30, Look.PhoneOut, Color.white, 18f, () => done = true);
        yield return new WaitUntil(() => done);
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }
}
