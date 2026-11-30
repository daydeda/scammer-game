using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// "Nova Feed": scrolling the social feed in bed before sleep (Days 1–5). Four posts a night from friends,
/// scammers, ads and, later in the week, the people picking on ฝน and the player. Every post has its own
/// reactions; none is marked as the right one. What happens shows straight after (a reply, a share count,
/// a charge on the card), the meters move, and the feed scrolls on by itself.
/// </summary>
public static class FeedUI
{
    enum Kind { Good, Okay, Bad }

    class Act
    {
        public string label, result;
        public Kind kind;
        public ProfileAxis axis;
        public int score, followers, spend;
        public string flag;
    }

    class Post
    {
        public string author, handle, text, image, imageKicker, likes;
        public Color fill, ink, tint;
        public Act[] acts;
    }

    static Act A(string label, Kind kind, string result, ProfileAxis axis = ProfileAxis.OnlineInteraction, int score = 0, int followers = 0, int spend = 0, string flag = null)
        => new Act { label = label, kind = kind, result = result, axis = axis, score = score, followers = followers, spend = spend, flag = flag };

    static readonly Color Ads = Look.Hex("E0A100"), Scam = Look.Hex("B8476A"), Official = Look.Hex("3E8E5B"), Meme = Look.Hex("5B6570");

    static List<Post> Posts(int day)
    {
        string me = Story.PlayerName;
        var list = new List<Post>();
        switch (day)
        {
            case 1:
                list.Add(new Post { author = "Kai_Gamer", handle = "Kai_Gamer · 3 ชม.", fill = Look.Hex("B8D4F0"), ink = Look.Hex("1F4B7A"), tint = Scam,
                    text = "แจกไอดีเลเวล 50 ฟรี 10 รางวัล! แค่แชร์โพสต์นี้ แล้วคอมเมนต์อีเมลไว้", image = "GIVEAWAY", imageKicker = "ฟรี!!", likes = "ถูกใจ 2.3K",
                    acts = new[] {
                        A("แชร์", Kind.Bad, "แชร์แล้ว · เพื่อนในวงคุณ 6 คนแชร์ต่อ และคอมเมนต์อีเมลตัวเองไว้", ProfileAxis.AccountSecurity, -1, followers: 15),
                        A("รายงาน", Kind.Good, "รายงานแล้ว · Nova World ซ่อนโพสต์นี้ บัญชี Kai_Gamer เพิ่งเปลี่ยนชื่อเมื่อวาน", ProfileAxis.AccountSecurity, 1),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "ภูมิ", handle = "phum.zz · เมื่อกี้", fill = Look.PhumFill, ink = Look.PhumInk, tint = Look.Hex("7A8FB0"),
                    text = "ทีมใหม่ ม.2/3 ใน Nova World เพิ่ม " + me + " มาแล้ว", image = "รูปหน้าเสาธงโรงเรียน", imageKicker = "แท็ก: คุณ, มิ้นท์", likes = "ถูกใจ 18",
                    acts = new[] {
                        A("ถูกใจ", Kind.Okay, "ภูมิ: 555 ทีมเราปังแน่", followers: 8, flag: "taggedSchool"),
                        A("ขอให้ภูมิลบแท็ก", Kind.Good, "ภูมิ: อ่อ ได้ ลบแท็กให้ละ", ProfileAxis.Privacy, 1),
                        A("เลื่อนผ่าน", Kind.Okay, null, flag: "taggedSchool") } });
                break;

            case 2:
                list.Add(new Post { author = "มิ้นท์", handle = "Mint_07 · 20 นาที", fill = Look.MintFill, ink = Look.MintInk, tint = Look.Hex("C2453A"),
                    text = "ใครได้แชตจากเราตอนหนึ่งทุ่ม ไม่ใช่เรานะ!! ไอดีโดนแฮ็ก ห้ามส่งรหัสให้ใคร", image = "ไอดีโดนแฮ็ก", imageKicker = "เตือน", likes = "ถูกใจ 57",
                    acts = new[] {
                        A("แชร์ต่อ", Kind.Good, "แชร์แล้ว · ฝน: \"ขอบใจ เราเกือบส่งให้ละ\"", ProfileAxis.AccountSecurity, 1, followers: 5),
                        A("ถูกใจ", Kind.Okay, "มิ้นท์: ขอโทษทุกคนนะ"),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "NovaW0rld_Event", handle = "ผู้สนับสนุน · 1 ชม.", fill = Scam, ink = Color.white, tint = Scam,
                    text = "แจกสกินรอบสอง!! สำหรับคนที่พลาดเมื่อเย็น เหลือเวลา 3 ชั่วโมง", image = "สกินฟรี", imageKicker = "รอบสุดท้าย", likes = "ถูกใจ 4.1K",
                    acts = new[] {
                        A("แชร์", Kind.Bad, "แชร์แล้ว · มีคนกดลิงก์จากหน้าคุณ 14 คน", ProfileAxis.AccountSecurity, -1, followers: 12),
                        A("รายงาน", Kind.Good, "รายงานแล้ว · มีคนรายงานแบบเดียวกัน 312 คน โพสต์ถูกลบ", ProfileAxis.AccountSecurity, 1),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "QuizMania", handle = "แบบทดสอบ · 2 ชม.", fill = Look.Hex("F5D58A"), ink = Look.Hex("6B4E12"), tint = Look.Hex("D98B3A"),
                    text = "ชื่อเล่นตัวละครคุณ = ชื่อสัตว์เลี้ยงตัวแรก + เดือนเกิด! คอมเมนต์มาเลย", image = "คุณคือใคร?", imageKicker = "แบบทดสอบ", likes = "คอมเมนต์ 9.8K",
                    acts = new[] {
                        A("เล่นด้วย", Kind.Bad, "คอมเมนต์: \"ถุงทอง ม.ค.\" · สองอย่างนี้คือคำถามกู้รหัสผ่านที่หลายเว็บใช้", ProfileAxis.Privacy, -1, followers: 6, flag: "quizAnswered"),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "Kai_Gamer", handle = "Kai_Gamer · เมื่อกี้", fill = Look.Hex("B8D4F0"), ink = Look.Hex("1F4B7A"), tint = Look.Hex("2F4A6B"),
                    text = "ลงดันเดี่ยวผ่านใน 2 นาที ใครทำได้ไวกว่านี้บ้าง", image = "02:07", imageKicker = "คลิป", likes = "ถูกใจ 133",
                    acts = new[] { A("ถูกใจ", Kind.Okay, "Kai_Gamer: ขอบใจ ไว้ลงด้วยกัน", followers: 2), A("เลื่อนผ่าน", Kind.Okay, null) } });
                break;

            case 3:
                if (GameSession.Status("ZeroX") == CircleStatus.Accepted)
                    list.Add(new Post { author = "ZeroX", handle = "ZeroX · 1 ชม.", fill = Look.Hex("3D4A63"), ink = Look.Hex("DCE3F0"), tint = Look.Hex("3D4A63"),
                        text = "วันนี้พาน้องใหม่ " + me + " เก็บเควสต์ เก่งมาก อนาคตไกล 555", image = "เควสต์สำเร็จ", imageKicker = "แท็ก: คุณ", likes = "ถูกใจ 402",
                        acts = new[] { A("ถูกใจ", Kind.Okay, "ZeroX: พรุ่งนี้คุยกันต่อนะ", followers: 22), A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "มิ้นท์", handle = "Mint_07 · 2 ชม.", fill = Look.MintFill, ink = Look.MintInk, tint = Look.Hex("8C6FC0"),
                    text = "เปิดกล่องสุ่มไป 10 กล่อง ได้ Common หมด หมดไป ฿290 ร้องไห้", image = "Common x10", imageKicker = "กล่องดวงดาว", likes = "ถูกใจ 66",
                    acts = new[] {
                        A("คอมเมนต์: ดูอัตราดรอปก่อนนะ", Kind.Good, "มิ้นท์: Legendary 1%!? ไม่เปิดละ", ProfileAxis.SpendingControl, 1),
                        A("ถูกใจ", Kind.Okay, "มิ้นท์: ใครได้ Legendary บ้าง"),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "Nova Shop", handle = "โฆษณา", fill = Ads, ink = Color.white, tint = Ads,
                    text = "เหรียญ x3 เฉพาะคืนนี้! เหลือเวลา 01:59:59", image = "฿49", imageKicker = "ดีลคืนนี้", likes = "ซื้อแล้ว 12K คน",
                    acts = new[] {
                        A("ซื้อ ฿49", Kind.Bad, "ซื้อแล้ว · ตัดจากบัตรที่ผูกไว้ ฿49 · พรุ่งนี้ดีลก็กลับมาอีก", ProfileAxis.SpendingControl, -1, spend: 49),
                        A("ซ่อนโฆษณา", Kind.Good, "ซ่อนแล้ว · จะเห็นโฆษณาแบบนี้น้อยลง", ProfileAxis.SpendingControl, 1),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "บีม", handle = "beam.m23 · 30 นาที", fill = Look.Hex("C8E6B0"), ink = Look.Hex("355A1E"), tint = Look.Hex("5B6570"),
                    text = "ใครรู้จักบัญชี Shadow_99 ป่ะ เพิ่งสร้างวันนี้ แต่ทักคนในห้องเราทุกคนเลย", image = "Shadow_99", imageKicker = "สร้างบัญชีวันนี้", likes = "คอมเมนต์ 21",
                    acts = new[] {
                        A("คอมเมนต์: โดนทักเหมือนกัน", Kind.Good, "บีม: แปลกมาก ระวังไว้นะทุกคน", flag: "warnedShadow"),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                break;

            case 4:
                list.Add(new Post { author = "ฝน", handle = "fon.draws · 3 ชม.", fill = Look.FonFill, ink = Look.FonInk, tint = Look.Hex("C9B8F0"),
                    text = "ลองวาดตัวละครตัวเองครั้งแรก ยังไม่สวยเท่าไหร่", image = "ภาพวาดตัวละคร", imageKicker = "งานวาด", likes = "ถูกใจ 2",
                    acts = new[] {
                        A("ถูกใจ + ชม", Kind.Good, "ฝน: ขอบคุณ คนแรกที่ชมเลย", ProfileAxis.OnlineInteraction, 1, flag: "likedFon"),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "ใครก็ไม่รู้", handle = "anon_ห้อง2 · 1 ชม.", fill = Meme, ink = Color.white, tint = Meme,
                    text = "ข่าววงใน: มีคนในห้อง 2/3 โกงแรงก์ Nova World ใครรู้บอกที", image = "ข่าวลือ", imageKicker = "ไม่มีที่มา", likes = "แชร์ 47",
                    acts = new[] {
                        A("แชร์ต่อ", Kind.Bad, "แชร์แล้ว · คอมเมนต์เริ่มเดาชื่อคนในห้อง", ProfileAxis.OnlineInteraction, -1, followers: 9),
                        A("ถาม: มีหลักฐานไหม", Kind.Good, "ไม่มีคำตอบ · โพสต์ถูกลบในอีก 10 นาที", ProfileAxis.OnlineInteraction, 1),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "Nova World", handle = "ฟีเจอร์ใหม่", fill = Official, ink = Color.white, tint = Look.Hex("2F7BEA"),
                    text = "แชร์ตำแหน่งให้เพื่อนเห็นแบบเรียลไทม์! เปิดตอนนี้รับกรอบโปรไฟล์ฟรี", image = "แผนที่เพื่อน", imageKicker = "ใหม่", likes = "เปิดแล้ว 50K คน",
                    acts = new[] {
                        A("เปิดเลย", Kind.Bad, "เปิดแล้ว · ทุกคนในรายชื่อเพื่อนเห็นว่าคุณอยู่บ้านตอนนี้", ProfileAxis.Privacy, -1, followers: 5, flag: "liveLocation"),
                        A("ไม่ตอนนี้", Kind.Good, "ปิดไว้ · เลือกแชร์เฉพาะคนที่ไว้ใจทีหลังได้", ProfileAxis.Privacy, 1) } });
                list.Add(new Post { author = "ภูมิ", handle = "phum.zz · เมื่อกี้", fill = Look.PhumFill, ink = Look.PhumInk, tint = Look.Hex("3E8E5B"),
                    text = "พรุ่งนี้แข่ง Nova Squad!! ทีมเรา: ภูมิ ฝน " + me + " และอีกสองคน", image = "แมตช์พรุ่งนี้", imageKicker = "Nova Squad", likes = "ถูกใจ 25",
                    acts = new[] { A("ถูกใจ", Kind.Okay, "ภูมิ: สู้ ๆ", followers: 3), A("เลื่อนผ่าน", Kind.Okay, null) } });
                break;

            case 5:
                list.Add(new Post { author = "Shadow_99", handle = "Shadow_99 · 40 นาที", fill = Meme, ink = Color.white, tint = Meme,
                    text = "ตัวถ่วงทีมประจำสัปดาห์ 555 ใครเห็นด้วยกดหัวเราะ", image = "แคปหน้าจอ: Fon_2/3", imageKicker = "มีม", likes = "หัวเราะ 88",
                    acts = new[] {
                        A("หัวเราะ", Kind.Bad, "กดแล้ว · หัวเราะ 89 · ฝนเห็นชื่อคุณในรายชื่อคนกด", ProfileAxis.OnlineInteraction, -2, followers: 12, flag: "laughedFon"),
                        A("รายงาน", Kind.Good, "รายงานแล้ว · ระบบกำลังตรวจสอบโพสต์นี้", ProfileAxis.OnlineInteraction, 1, flag: "reportedMeme"),
                        A("ทักไปหาฝน", Kind.Good, "ฝน: ขอบใจที่ทักมานะ เราโอเค", ProfileAxis.OnlineInteraction, 1, flag: "checkedFon"),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "มิ้นท์", handle = "Mint_07 · 1 ชม.", fill = Look.MintFill, ink = Look.MintInk, tint = Look.Hex("4FA36B"),
                    text = "แพ้ก็ไม่เป็นไร ทีมเราสนุกที่สุดแล้ว อาทิตย์หน้าเอาใหม่", image = "ทีม ม.2/3", imageKicker = "Nova Squad", likes = "ถูกใจ 30",
                    acts = new[] { A("ถูกใจ", Kind.Okay, "มิ้นท์: พักผ่อนนะ"), A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "Nova Shop", handle = "โฆษณา", fill = Ads, ink = Color.white, tint = Ads,
                    text = "แพ็กนักรบลดเหลือ ฿249! ชั่วโมงสุดท้าย แพ้แล้วไม่อยากแพ้อีกใช่ไหม", image = "฿249", imageKicker = "ลดแรง", likes = "เหลือ 59:59",
                    acts = new[] {
                        A("ซื้อ ฿249", Kind.Bad, "ซื้อแล้ว · ตัดจากบัตรที่ผูกไว้ ฿249", ProfileAxis.SpendingControl, -1, spend: 249),
                        A("ซ่อนโฆษณา", Kind.Good, "ซ่อนแล้ว", ProfileAxis.SpendingControl, 1),
                        A("เลื่อนผ่าน", Kind.Okay, null) } });
                list.Add(new Post { author = "Nova_Kid22", handle = "Nova_Kid22 · เมื่อกี้", fill = Look.Hex("FFB36B"), ink = Look.Hex("5A2E00"), tint = Look.Hex("C2453A"),
                    text = "noob ประจำทีม แท็กให้ดูหน่อย @" + me, image = GameSession.HasFlag("angry") ? "แคป: \"พวกแกนั่นแหละ noob!!\"" : "แคปสกอร์บอร์ด", imageKicker = "แท็ก: คุณ", likes = "หัวเราะ 54",
                    acts = new[] {
                        A("เก็บหลักฐาน", Kind.Good, "บันทึกภาพหน้าจอ พร้อมเวลาและชื่อบัญชีแล้ว", ProfileAxis.OnlineInteraction, 1, flag: "evidence"),
                        A("ลบแท็ก + รายงาน", Kind.Good, "ลบแท็กแล้ว · รายงานแล้ว", ProfileAxis.OnlineInteraction, 1),
                        A("ตอบกลับแรง ๆ", Kind.Bad, "คอมเมนต์คุณถูกแคปต่อ · หัวเราะ 120", ProfileAxis.OnlineInteraction, -1, followers: 6, flag: "angryFeed") } });
                break;
        }
        return list;
    }

    public static bool HasPosts(int day) => day >= 1 && day <= 5;

    /// <summary>Scrolls tonight's feed. Returns once every post has had a reaction.</summary>
    public static IEnumerator Run(int day)
    {
        var posts = Posts(day);
        if (posts.Count == 0) yield break;
        GameInput.Locked = true;
        var layer = Look.Layer("Feed", 302);
        var dim = Look.Paint(Look.Fill("Dim", layer), new Color(0f, 0f, 0f, 0f));
        var phone = Look.Box("Phone", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -1100f), new Vector2(640f, 1010f), Look.NightBg, 40f).rectTransform;
        Look.Box("Bar", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(612f, 90f), Look.NightBar, 28f).raycastTarget = false;
        Look.Label("App", phone, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(46f, -30f), new Vector2(380f, 50f), "Nova Feed", Look.PlexBold, 34, Look.NightText);
        var count = Look.Label("Count", phone, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-44f, -34f), new Vector2(200f, 40f), "", Look.Plex, 24, Look.NightMuted, TextAnchor.MiddleRight);
        var viewport = Look.Node("View", phone, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(600f, 870f));
        viewport.gameObject.AddComponent<RectMask2D>();

        Sfx.Whoosh();
        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
        {
            float e = 1f - Mathf.Pow(1f - t / 0.3f, 3f);
            phone.anchoredPosition = new Vector2(0f, Mathf.Lerp(-1100f, 0f, e));
            dim.color = new Color(0f, 0f, 0f, 0.6f * e);
            yield return null;
        }
        phone.anchoredPosition = Vector2.zero;

        for (int i = 0; i < posts.Count; i++)
        {
            count.text = (i + 1) + " / " + posts.Count;
            var post = posts[i];
            int picked = -1;
            var card = Card(viewport, post, index => picked = index, out var actions, out var result);
            // Scroll in from below.
            for (float t = 0f; t < 0.32f; t += Time.unscaledDeltaTime)
            {
                float e = 1f - Mathf.Pow(1f - t / 0.32f, 3f);
                card.anchoredPosition = new Vector2(0f, Mathf.Lerp(-900f, 0f, e));
                yield return null;
            }
            card.anchoredPosition = Vector2.zero;

            yield return new WaitUntil(() => picked >= 0);
            var act = post.acts[picked];
            foreach (var b in actions) b.interactable = false;
            // The picked reaction stays lit, the others fade.
            for (int k = 0; k < actions.Length; k++)
            {
                var image = actions[k].GetComponent<Image>();
                var colors = actions[k].colors;
                colors.disabledColor = Color.white;
                actions[k].colors = colors;
                image.color = k == picked ? Look.PhoneOut : Look.Alpha(Look.NightLine, 0.45f);
            }
            Apply(act);
            Sfx.Pop(0.25f); // the same sound for every reaction: none is marked right

            if (!string.IsNullOrEmpty(act.result))
            {
                result.text = act.result;
                result.transform.parent.gameObject.SetActive(true);
                bool tapped = false;
                var catcher = Look.Shade(layer, new Color(0f, 0f, 0f, 0f), () => tapped = true);
                yield return null;
                yield return Pace.Wait(act.result, () => tapped || GameInput.AdvancePressed);
                UnityEngine.Object.Destroy(catcher.gameObject);
            }
            else yield return new WaitForSecondsRealtime(0.25f);

            // Scroll away upwards.
            for (float t = 0f; t < 0.28f; t += Time.unscaledDeltaTime)
            {
                float e = t / 0.28f;
                card.anchoredPosition = new Vector2(0f, Mathf.Lerp(0f, 950f, e * e));
                yield return null;
            }
            UnityEngine.Object.Destroy(card.gameObject);
        }

        var end = Look.Label("End", viewport, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 80f), "ดูครบแล้ว · ไม่มีโพสต์ใหม่", Look.Plex, 28, Look.NightMuted, TextAnchor.MiddleCenter);
        yield return new WaitForSecondsRealtime(0.9f);
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            float e = t / 0.25f;
            phone.anchoredPosition = new Vector2(0f, Mathf.Lerp(0f, -1100f, e * e));
            dim.color = new Color(0f, 0f, 0f, 0.6f * (1f - e));
            yield return null;
        }
        UnityEngine.Object.Destroy(layer.gameObject);
        Look.Unlock();
    }

    static void Apply(Act act)
    {
        if (act.score != 0) GameSession.Score(act.axis, act.score, "ฟีด: " + act.label);
        if (act.followers != 0) GameSession.GainFollowers(act.followers, "ฟีด: " + act.label);
        if (act.spend > 0) GameSession.Spend(act.spend);
        if (act.flag != null) GameSession.SetFlag(act.flag);
    }

    static RectTransform Card(RectTransform parent, Post post, Action<int> pick, out Button[] actions, out Text result)
    {
        var card = Look.Box("Post", parent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -900f), new Vector2(600f, 860f), Look.NightBar, 26f).rectTransform;
        Look.Circle("Av", card, new Vector2(0f, 1f), new Vector2(58f, -54f), 64f, post.fill).raycastTarget = false;
        Look.Label("Init", card, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(58f, -54f), new Vector2(64f, 64f), post.author.Substring(0, char.IsSurrogate(post.author[0]) ? 2 : 1).ToUpperInvariant(), Look.PlexBold, 30, post.ink, TextAnchor.MiddleCenter);
        Look.Label("Name", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(104f, -22f), new Vector2(460f, 40f), post.author, Look.PlexBold, 28, Look.NightText);
        Look.Label("Handle", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(104f, -58f), new Vector2(460f, 30f), post.handle, Look.Plex, 20, Look.NightMuted);
        var text = Look.Label("Text", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -104f), new Vector2(544f, 130f), post.text, Look.Plex, 27, Look.NightText);
        text.lineSpacing = 1.1f;

        var image = Look.Box("Image", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -236f), new Vector2(560f, 250f), post.tint, 16f);
        image.raycastTarget = false;
        Look.Label("Kicker", image.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -18f), new Vector2(520f, 32f), post.imageKicker, Look.PlexBold, 22, Look.Alpha(Color.white, 0.8f));
        Look.Label("Big", image.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(520f, 120f), post.image, Look.PlexBold, post.image.Length > 14 ? 34 : 50, Color.white, TextAnchor.MiddleCenter);
        Look.Label("Likes", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -498f), new Vector2(544f, 30f), post.likes, Look.Plex, 21, Look.NightMuted);

        // The reactions, all the same colour; two to a row.
        int n = post.acts.Length;
        actions = new Button[n];
        for (int i = 0; i < n; i++)
        {
            int index = i;
            int row = i / 2, col = i % 2;
            bool alone = n % 2 == 1 && i == n - 1;
            float w = alone ? 544f : 266f;
            float x = alone ? 28f : 28f + col * 278f;
            actions[i] = Look.MakeButton("Act" + i, card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -546f - row * 78f), new Vector2(w, 66f),
                post.acts[i].label, Look.PlexBold, 24, Look.NightLine, Look.NightText, 18f, () => pick(index));
        }

        var strip = Look.Box("Result", card, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(556f, 108f), Look.Alpha(Look.PhoneOut, 0.18f), 16f);
        strip.raycastTarget = false;
        result = Look.Label("Text", strip.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(516f, 96f), "", Look.Plex, 23, Look.NightText, TextAnchor.MiddleLeft);
        strip.gameObject.SetActive(false);
        return card;
    }
}
