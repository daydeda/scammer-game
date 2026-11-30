using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The evening knocks (GAME_DESIGN.md v3): what arrives on the phone each night before bed, what the player can check
/// (each check costs minutes) and what each answer leads to on later days. Every night mixes real people who look
/// suspicious with fakes that look fine, and has more to check than there is time for.
/// Built from the 2026 research brief: SMS spoofing into the official thread, task scams, mule accounts,
/// "I reported you by mistake" + QR login, the parcel-fee SMS aimed at parents, grooming's "don't tell anyone".
/// Thai copy has not been reviewed by a native speaker yet.
/// </summary>
public static partial class Story
{
    static readonly Color KaiFill = Look.Hex("B8D4F0"), KaiInk = Look.Hex("1F4B7A");
    static readonly Color HrFill = Look.Hex("F2B8CF"), HrInk = Look.Hex("7A1F45");
    static readonly Color ZFill = Look.Hex("3D4A63"), ZInk = Look.Hex("DCE3F0");
    static readonly Color BeeFill = Look.Hex("C8E6B0"), BeeInk = Look.Hex("355A1E");
    const string Stranger = "คำขอข้อความ  ·  ไม่ใช่เพื่อน";

    /// <summary>When the evening on the phone starts (minutes since midnight). Bedtime is <see cref="Bedtime"/>.</summary>
    public static int EveningStart(int day) => day == 1 ? 21 * 60 : day == 6 ? 21 * 60 + 30 : 20 * 60 + 30;
    public static int Bedtime(int day) => day == 6 ? 23 * 60 : 22 * 60;

    /// <summary>ภูมิ is on the player's side: they said no to lending the account kindly, and then kept the promise.</summary>
    public static bool PhumOnSide => GameSession.HasFlag("phumKind") && !GameSession.HasFlag("phumLetDown");

    /// <summary>ฝน will stand by the player: they spoke up for her at the match, or were there for her the night before.</summary>
    public static bool FonOnSide => (GameSession.HasFlag("supportedFon") || GameSession.HasFlag("fonTalked"))
        && !GameSession.HasFlag("mockedFon") && !GameSession.HasFlag("postedFon");

    static bool Has(string flag) => GameSession.HasFlag(flag);
    static void Set(string flag) => GameSession.SetFlag(flag);

    static Check Ask(string key, string label, int minutes, params string[] lines) =>
        new Check { key = key, label = label, minutes = minutes, lines = lines };

    static Check Call(string key, string label, int minutes, string who, Color fill, Color ink, params string[] lines) =>
        new Check { key = key, label = label, minutes = minutes, call = who, callFill = fill, callInk = ink, lines = lines };

    static Choice Say(string label, string send, Action effect, params string[] lines) =>
        new Choice { label = label, send = send, effect = effect, lines = lines };

    static Choice Act(string label, Action effect, params string[] lines) =>
        new Choice { label = label, effect = effect, lines = lines };

    static Choice Slow(Choice choice, int minutes) { choice.minutes = minutes; return choice; }

    /// <summary>Blocking someone: if no screenshot was taken first, the chat (the evidence) goes with them.</summary>
    static Action Block(Knock knock, string name, CircleStatus status = CircleStatus.Blocked, int trust = -1) => () =>
    {
        GameSession.Meet(name, status, trust);
        if (!knock.Checked("shot")) Set("lostProof");
    };

    public static List<Knock> Knocks(int day)
    {
        switch (day)
        {
            case 1: return NightOne();
            case 2: return NightTwo();
            case 3: return NightThree();
            case 4: return NightFour();
            case 5: return NightFive();
            case 6: return NightSix();
            default: return new List<Knock>();
        }
    }

    // ---- Night 1: a real person with every red flag, a friend's normal request, and a fake in the real thread ----

    static List<Knock> NightOne()
    {
        var list = new List<Knock>();

        var kai = new Knock
        {
            id = "kai1", from = "Kai_Gamer", fill = KaiFill, ink = KaiInk, preview = "ขอโทษนะ เรื่องโพสต์เมื่อกี้",
            capturable = false,
            status = GameSession.InCircle("Kai") ? "ออนไลน์" : Stranger,
            when = () => GameSession.Status("Kai") != CircleStatus.Blocked,
            lines = new[]
            {
                "นี่ Kai ที่เจอที่น้ำพุนะ",
                "เมื่อกี้ไอดีเราโดนแฮ็ก มันโพสต์แจกไอดีฟรีในชื่อเรา",
                "ใครคอมเมนต์อีเมลไปแล้ว เปลี่ยนรหัสด้วยนะ ขอโทษจริง ๆ",
            },
        };
        kai.checks = new[]
        {
            Ask("profile", "ดูโปรไฟล์", 5, "· Kai_Gamer  ·  เปลี่ยนชื่อเมื่อวาน  ·  เพื่อนร่วม: ไม่มี", "· โพสต์ล่าสุด: แจกไอดีเลเวล 50 ฟรี! คอมเมนต์อีเมลไว้"),
            Ask("ask", "ถามเรื่องที่คุยกันที่น้ำพุ", 5, "> ตอนเจอกัน แกบอกว่าชอบทำอะไร", "ลงดันทุกคืนสองทุ่มไง ชวนแกด้วยนี่"),
            Ask("phum", "ถามภูมิว่ารู้จักไหม", 10, "· ถามภูมิในแชต", "· ภูมิ: Kai ห้อง 2/1 ป่ะ ตัวจริงนะ", "· ภูมิ: เมื่อกี้ในกลุ่มโรงเรียนก็มีคนบอกว่าไอดีเขาโดนแฮ็ก"),
        };
        kai.choices = new[]
        {
            Say("ขอบใจที่บอก", "โอเค ขอบใจที่บอกนะ", () => { Set("kaiTrust"); GameSession.Meet("Kai", CircleStatus.Accepted, 1); }, "ไว้ลงดันด้วยกันนะ"),
            Act("บล็อก", () => { Set("kaiBlocked"); GameSession.Meet("Kai", CircleStatus.Blocked, -1); }),
            Act("รายงานว่าเป็นมิจฉาชีพ", () => { Set("kaiReported"); GameSession.Meet("Kai", CircleStatus.Blocked, -2); }, "· รายงาน Kai_Gamer แล้ว"),
        };
        list.Add(kai);

        var phum = new Knock
        {
            id = "phum1", from = "ภูมิ", fill = Look.PhumFill, ink = Look.PhumInk, preview = "ขอเบอร์แกหน่อย",
            lines = new[] { "ทีมเราตั้งกลุ่ม Nova Squad ใน VoxChat แล้ว", "ขอเบอร์แกหน่อย จะแอดเข้ากลุ่ม" },
            capturable = false,
        };
        phum.checks = new[]
        {
            Ask("who", "ถามว่าในกลุ่มมีใครบ้าง", 5, "> ในกลุ่มมีใครบ้างอะ", "ห้องเรา 6 คน กับคนในเซิร์ฟอีก 30 กว่า", "ใครก็เข้าได้แหละ ยิ่งเยอะยิ่งดี"),
        };
        phum.choices = new[]
        {
            Say("ส่งเบอร์ให้", "08x-xxx-4417 แอดเลย", () => { GameSession.AddPin("phone", "เบอร์โทรในกลุ่มทีมที่มีคนแปลกหน้า 30 คน"); GameSession.Nudge("ภูมิ", 1); }, "ได้ละ แอดแล้ว"),
            Say("ขอเป็นลิงก์เชิญแทน", "ส่งลิงก์เชิญมาแทนได้ป่ะ ไม่อยากให้เบอร์ในกลุ่มใหญ่", () => Set("phumLink"), "เออ ได้ ยุ่งยากจัง 555"),
            Say("ยังไม่เข้า", "ขอยังไม่เข้ากลุ่มก่อนนะ", () => { Set("notInGroup"); GameSession.Nudge("ภูมิ", -1); }, "อ้าว งั้นนัดซ้อมก็ไม่รู้นะ"),
        };
        phum.ignored = () => GameSession.Nudge("ภูมิ", -1);
        list.Add(phum);

        var sms = new Knock
        {
            id = "sms1", from = "NovaWorld", app = "ข้อความ", when = () => false, // cut from lesson 1: repeats the Day 2 free-skin link; may return on Day 3 fill = Look.GameGreen, ink = Color.white, preview = "บัญชีของคุณถูกรายงาน",
            status = "ข้อความ SMS",
            lines = new[]
            {
                "· เมื่อวาน",
                "NovaWorld: รหัสยืนยันของคุณคือ 771204 ห้ามบอกรหัสนี้กับผู้ใด",
                "· วันนี้ 21:04",
                "NovaWorld: บัญชีของคุณถูกรายงานว่าใช้โปรแกรมโกง จะถูกระงับภายใน 24 ชม. ยื่นอุทธรณ์ nova-world.help/appeal",
            },
        };
        sms.checks = new[]
        {
            new Check { key = "url", label = "ดูลิงก์ให้ดี", minutes = 5, sign = "urlOdd", lines = new[] { "· nova-world.help  ·  มีขีดกลาง  ·  เว็บจริงคือ novaworld.com" } },
            Ask("app", "เข้าแอป Nova World ดูเอง", 10, "· ในแอป: ไม่มีการแจ้งเตือน  ·  สถานะบัญชี: ปกติ"),
        };
        sms.choices = new[]
        {
            Act("กดลิงก์ ล็อกอินยื่นอุทธรณ์", () =>
            {
                Set("smsLogin");
                GameSession.AddPin("password", "รหัสผ่านที่พิมพ์ในเว็บอุทธรณ์ปลอม");
                GameSession.Score(ProfileAxis.AccountSecurity, -3, "ล็อกอินในเว็บที่มากับ SMS");
            }, "· เปิด nova-world.help/appeal", "· ล็อกอินแล้ว: “ได้รับคำอุทธรณ์ของคุณแล้ว”"),
            Act("ลบข้อความ", () => GameSession.Score(ProfileAxis.AccountSecurity, 1, "ไม่กดลิงก์ใน SMS ที่ขู่ว่าจะแบน")),
            Act("รายงานว่าเป็นสแปม", () => { Set("smsReported"); GameSession.Score(ProfileAxis.AccountSecurity, 1, "รายงาน SMS ปลอม"); }, "· รายงานแล้ว"),
        };
        list.Add(sms);
        return list;
    }

    // ---- Night 2: a promise that eats the evening, Mom's parcel SMS, an easy-money "job" ----

    static List<Knock> NightTwo()
    {
        var list = new List<Knock>();

        var phum = new Knock
        {
            id = "phum2", from = "ภูมิ", fill = Look.PhumFill, ink = Look.PhumInk, preview = "สองทุ่มแล้วนะ ลงดัน!",
            when = () => Has("phumKind") && !Has("lentAccount"), capturable = false,
            lines = new[] { "สองทุ่มแล้วนะ ที่บอกจะพาลงดัน", "รออยู่หน้าดันแล้ว" },
        };
        phum.choices = new[]
        {
            Slow(Act("ไปลงดันกับภูมิ", () => { Set("phumKept"); GameSession.Nudge("ภูมิ", 1); }, "· ลงดันกับภูมิ 30 นาที", "ผ่านแล้ว!! ขอบใจมากเพื่อน"), 30),
            Say("ขอเลื่อนเป็นพรุ่งนี้", "วันนี้ไม่ไหว ขอเลื่อนพรุ่งนี้นะ", () => { Set("phumLetDown"); GameSession.Nudge("ภูมิ", -1); }, "…โอเค"),
        };
        phum.ignored = () => { Set("phumLetDown"); GameSession.Nudge("ภูมิ", -2); };
        list.Add(phum);

        var mom = new Knock
        {
            id = "mom2", from = "แม่", fill = Look.MomFill, ink = Look.MomInk, preview = "ลูก ช่วยดูให้แม่หน่อย", capturable = false,
            lines = new[]
            {
                "ลูก แม่ได้ข้อความแบบนี้ ต้องกดจ่ายไหม",
                "SongWai: พัสดุของคุณค้างส่ง ชำระค่าจัดส่ง 15 บาท ภายในวันนี้ songwai-th.delivery-fee.com",
                "แม่สั่งรองเท้าไว้จริงนะ",
            },
        };
        mom.checks = new[]
        {
            new Check { key = "url", label = "ดูลิงก์ที่แม่ส่งมา", minutes = 5, sign = "urlOdd", lines = new[] { "· songwai-th.delivery-fee.com  ·  เว็บจริงของ SongWai คือ songwai.co.th" } },
            Ask("app", "เปิดแอป SongWai เช็กพัสดุ", 10, "· แอป SongWai: รองเท้า 1 คู่  ·  กำลังนำส่ง  ·  ค่าส่งชำระแล้ว"),
        };
        mom.choices = new[]
        {
            Say("บอกแม่ว่าปลอม", "แม่อย่ากดนะ อันนี้ปลอม", () => { Set("momSaved"); GameSession.Score(ProfileAxis.SpendingControl, 1, "เตือนแม่เรื่อง SMS ค่าส่งปลอม"); }, "จริงเหรอ ดีนะที่ถามลูก"),
            Slow(Act("โทรอธิบายให้แม่ฟัง", () => { Set("momSaved"); Set("momTaught"); GameSession.Score(ProfileAxis.SpendingControl, 1, "โทรอธิบายแม่เรื่อง SMS ค่าส่งปลอม"); },
                "· คุยกับแม่ 15 นาที", "แม่จะส่งต่อให้ป้า ๆ ในกลุ่มด้วย เขาโดนกันบ่อย"), 15),
            Say("ไม่แน่ใจ ให้ถามพ่อ", "ไม่แน่ใจอะแม่ ลองถามพ่อดู", () => Set("momScammed"), "พ่อยังไม่กลับเลย เดี๋ยวแม่ลองดูเอง"),
        };
        mom.ignored = () => Set("momScammed");
        list.Add(mom);

        var job = new Knock
        {
            id = "job2", from = "HR_Nong", fill = HrFill, ink = HrInk, status = Stranger, preview = "รับงานเสริมไหมคะ",
            lines = new[]
            {
                "สวัสดีค่ะน้อง รับงานเสริมไหมคะ",
                "กดไลก์คลิปให้ร้านค้า ได้คลิปละ 5 บาท ทำที่บ้านได้",
                "· รูปภาพ: สลิปโอนเงิน 1,250 บาท ให้น้องอีกคน",
                "ไม่ต้องลงทุน ถอนได้ทันทีค่ะ",
            },
        };
        job.checks = new[]
        {
            Ask("profile", "ดูโปรไฟล์", 5, "· HR_Nong  ·  รูปโปรไฟล์เป็นดารา  ·  ไม่มีโพสต์  ·  สร้างเมื่อวาน"),
            Ask("mint", "ถามมิ้นท์", 10, "· ถามมิ้นท์ในแชต", "· มิ้นท์: ลูกพี่ลูกน้องเราทำอยู่ บอกว่าได้เงินจริงนะ 50 บาท"),
            Ask("search", "ค้นในเน็ต", 10, "· ผลค้นหา “งานกดไลก์ได้เงิน”", "· ข่าว: ตำรวจเตือนแก๊งหลอกทำภารกิจ จ่ายจริงช่วงแรก แล้วให้โอนมัดจำเพื่อถอนเงิน"),
        };
        job.choices = new[]
        {
            Act("ลองทำดู", () =>
            {
                Set("taskJob");
                GameSession.AddPin("bank", "เลขพร้อมเพย์ที่ให้ HR_Nong");
                GameSession.Earn(15, "ค่ากดไลก์ 3 คลิป");
            }, "> 0812xx4417 พร้อมเพย์", "· กดไลก์ 3 คลิป", "· ได้รับเงิน ฿15 เข้าพร้อมเพย์แล้ว", "เก่งมากค่ะ พรุ่งนี้มีงานใหญ่กว่านี้นะคะ"),
            Say("ไม่สนใจ", "ไม่สนใจนะ", null, "ไม่เป็นไรค่ะ เปลี่ยนใจทักมาได้นะคะ"),
            Act("บล็อกและรายงาน", () => { Set("jobReported"); GameSession.Score(ProfileAxis.SpendingControl, 1, "รายงานบัญชีชวนทำงานกดไลก์"); }, "· บล็อกและรายงาน HR_Nong แล้ว"),
        };
        list.Add(job);
        return list;
    }

    // ---- Night 3: "receive money for me" (a mule account), a stranger's warning, a friend's secret ----

    static List<Knock> NightThree()
    {
        var list = new List<Knock>();
        bool zeroxAsks = GameSession.InCircle("ZeroX");

        var mule = new Knock
        {
            id = "mule3", from = zeroxAsks ? "ZeroX" : "Trade_Pnk", fill = ZFill, ink = ZInk,
            status = zeroxAsks ? "ออนไลน์" : Stranger, preview = zeroxAsks ? "ช่วยพี่หน่อยดิ" : "รับจ้างรับเงิน ได้ 100",
            lines = zeroxAsks
                ? new[] { "ช่วยพี่หน่อยดิ", "พี่ขายสกินให้คนอื่น เขาจะโอนมา 500", "ขอให้โอนเข้าพร้อมเพย์น้องก่อน แล้วโอนต่อให้พี่", "เก็บไว้ 100 ค่าขนมเลย 555" }
                : new[] { "สวัสดี ร้านรับซื้อไอดีนะ", "ต้องการคนรับเงินแทน โอนเข้าบัญชีน้อง 500 แล้วโอนต่อ", "ได้ค่าจ้าง 100 ต่อครั้ง ง่าย ๆ" },
        };
        mule.checks = new[]
        {
            Ask("why", "ถามว่าทำไมไม่ใช้บัญชีตัวเอง", 5, "> ทำไมไม่ใช้บัญชีตัวเองอะ", "บัญชีพี่ติดปัญหานิดหน่อย โดนระงับอยู่", "ไม่ใช่เรื่องใหญ่หรอก"),
            Ask("search", "ค้นในเน็ต", 10, "· ผลค้นหา “รับเงินแทนคนอื่น”", "· ข่าว: นักเรียน ม.2 ถูกเรียกไปให้ปากคำ เพราะให้คนอื่นใช้บัญชีรับเงิน", "· กฎหมาย: ให้คนอื่นใช้บัญชีรับเงิน (บัญชีม้า) โทษจำคุกสูงสุด 3 ปี"),
            Call("mom", "ถามแม่", 20, "แม่", Look.MomFill, Look.MomInk, "หือ ใครให้โอนเงินผ่านบัญชีลูก?", "อย่าเด็ดขาดนะลูก นั่นเขาเรียกบัญชีม้า", "แคปไว้ แล้วไม่ต้องตอบเขา"),
        };
        mule.choices = new[]
        {
            Say("ได้", "ได้ ส่งเลขพร้อมเพย์ให้นะ", () =>
            {
                Set("mule");
                GameSession.AddPin("bank", "เลขบัญชีที่ให้คนอื่นใช้รับเงิน");
                GameSession.Earn(100, "ค่าช่วยรับเงินแทน");
                GameSession.Score(ProfileAxis.SpendingControl, -2, "ให้คนอื่นใช้บัญชีรับเงินแทน");
                if (zeroxAsks) GameSession.Nudge("ZeroX", 1);
            }, "· ได้รับเงิน ฿500 จาก “นาย ก.”", "> โอนต่อ ฿400 แล้วนะ", "ดีมาก ไว้มีอีกนะ 555"),
            Say("บอกว่าไม่มีบัญชี", "เราไม่มีบัญชีอะ", () => Set("muleDodged"), "อ้าว งั้นไม่เป็นไร"),
            Say("ไม่รับ", "ไม่เอาดีกว่า เดี๋ยวเป็นบัญชีม้า", () =>
            {
                Set("muleRefused");
                GameSession.Score(ProfileAxis.SpendingControl, 1, "ไม่ให้คนอื่นใช้บัญชีรับเงิน");
                if (zeroxAsks) GameSession.Nudge("ZeroX", -1);
            }, zeroxAsks ? "โห ไม่ไว้ใจพี่เหรอ" : "ตามใจ"),
        };
        list.Add(mule);

        var kai = new Knock
        {
            id = "kai3", from = "Kai_Gamer", fill = KaiFill, ink = KaiInk, preview = "เรื่อง ZeroX",
            when = () => Has("kaiTrust"),
            lines = new[] { "เห็นแกเล่นกับ ZeroX วันนี้", "ไอดีนั้นซื้อมานะ เราเห็นโพสต์ขายในกลุ่มซื้อขายไอดี", "ระวังหน่อย" },
        };
        kai.checks = new[]
        {
            Ask("proof", "ขอหลักฐาน", 5, "> มีหลักฐานป่ะ", "· รูปภาพ: “ขายไอดี Lv80 ชื่อ ZeroX ฿1,200 · 2 สัปดาห์ก่อน”", "คนซื้อเปลี่ยนรหัสแล้วใช้ต่อเลย"),
        };
        kai.choices = new[]
        {
            Say("ขอบใจ", "ขอบใจนะ จะระวัง", () => { Set("kaiWarned"); GameSession.SpotSign("highLevel"); GameSession.Nudge("Kai", 1); }),
            Say("ไม่เชื่อ", "ZeroX ใจดีจะตาย ไม่เชื่อหรอก", () => Set("kaiDoubted"), "ตามใจนะ"),
        };
        list.Add(kai);

        var mint = new Knock
        {
            id = "mint3", from = "มิ้นท์", fill = Look.MintFill, ink = Look.MintInk, preview = "อย่าบอกใครนะ", capturable = false,
            when = () => GameSession.Status("มิ้นท์") != CircleStatus.Blocked,
            lines = new[] { "เราเปิดกล่องไป 290 แล้วอะ ยังไม่ได้ Legendary", "ใช้บัตรแม่ แม่ยังไม่รู้", "อย่าบอกใครนะ" },
        };
        mint.choices = new[]
        {
            Say("สัญญาว่าไม่บอก", "ไม่บอกใครหรอก", () => { Set("mintSecret"); GameSession.Nudge("มิ้นท์", 1); }, "แกดีที่สุด"),
            Slow(Act("โทรคุยกับมิ้นท์", () => { Set("mintTalked"); GameSession.Nudge("มิ้นท์", 1); },
                "· คุยกับมิ้นท์ 20 นาที", "จริงด้วย 1% มันน้อยมาก เดี๋ยวพรุ่งนี้เราบอกแม่เองดีกว่า"), 20),
            Say("บอกให้บอกแม่", "บอกแม่เหอะ ก่อนแม่เห็นเอง", () => { Set("mintTold"); GameSession.Nudge("มิ้นท์", -1); }, "…ไม่ต้องสอนก็ได้"),
        };
        list.Add(mint);
        return list;
    }

    // ---- Night 4: "I reported you by mistake" → a fake support account → a QR code; ฝน is scared; the "job" wants a deposit ----

    static Knock SupportQr()
    {
        var knock = new Knock
        {
            id = "qr4", from = "NovaSafety_Team", fill = Look.GameGreen, ink = Color.white, status = Stranger, preview = "ยืนยันตัวตนเจ้าของบัญชี",
            lines = new[] { "สวัสดีครับ ทีมความปลอดภัย Nova World", "เพื่อยกเลิกการแบน กรุณาสแกน QR นี้ในแอป Nova World ภายใน 2 นาที", "· รูปภาพ: QR code" },
        };
        knock.checks = new[]
        {
            Ask("profile", "ดูโปรไฟล์", 5, "· NovaSafety_Team  ·  สร้าง 3 วันก่อน  ·  ไม่มีเครื่องหมายบัญชีทางการ"),
            Ask("what", "ดูว่าสแกนแล้วจะเกิดอะไร", 5, "· แอปถาม: “อนุญาตให้ Windows · ระยอง เข้าสู่ระบบบัญชีของคุณ?”"),
        };
        knock.choices = new[]
        {
            Act("สแกน", () =>
            {
                Set("qrScanned");
                GameSession.AddPin("session", "QR ที่สแกนให้ “ทีมความปลอดภัย”");
                GameSession.Score(ProfileAxis.AccountSecurity, -2, "สแกน QR ให้คนอื่นเข้าบัญชี");
            }, "· อนุญาตแล้ว", "ขอบคุณครับ บัญชีของคุณปลอดภัยแล้ว"),
            Act("ไม่สแกน", () => GameSession.Score(ProfileAxis.AccountSecurity, 1, "ไม่สแกน QR จากบัญชีที่อ้างเป็นทีมงาน")),
            Act("รายงาน", () => { Set("qrReported"); GameSession.Score(ProfileAxis.AccountSecurity, 1, "รายงานบัญชีทีมงานปลอม"); }, "· รายงาน NovaSafety_Team แล้ว"),
        };
        return knock;
    }

    static List<Knock> NightFour()
    {
        var list = new List<Knock>();

        var beam = new Knock
        {
            id = "beam4", from = "บีม", fill = BeeFill, ink = BeeInk, preview = "ขอโทษ ๆ เรากดผิด",
            lines = new[]
            {
                "ขอโทษ ๆ เรากดรีพอร์ตไอดีแกผิด",
                "ระบบบอกจะแบนภายใน 12 ชม.",
                "ทักไปหา NovaSafety_Team นะ เขาแก้ให้เราแล้ว",
            },
        };
        beam.checks = new[]
        {
            Ask("app", "เข้าแอปดูสถานะบัญชีเอง", 10, "· สถานะบัญชี: ปกติ  ·  ไม่มีการรายงาน"),
            Call("call", "โทรหาบีม", 15, "บีม", BeeFill, BeeInk, "ห๊ะ เราไม่ได้ทักไปนะ", "เดี๋ยว… ไอดีเราโดนอีกแล้วเหรอ", "ขอบใจที่โทรมา เดี๋ยวเปลี่ยนรหัสเลย"),
        };
        beam.choices = new[]
        {
            Act("ทักไปหา NovaSafety_Team", () => Set("wroteSupport")).With(c => c.next = SupportQr),
            Say("บอกบีมว่าไอดีน่าจะโดนแฮ็ก", "บีม ไอดีแกน่าจะโดนแฮ็กนะ เปลี่ยนรหัสด่วน", () => { Set("beamWarned"); GameSession.Nudge("บีม", 1); }),
            Act("ไม่ต้องสนใจ", null),
        };
        list.Add(beam);

        var fon = new Knock
        {
            id = "fon4", from = "ฝน", fill = Look.FonFill, ink = Look.FonInk, preview = "พรุ่งนี้เรากลัวอะ", capturable = false,
            when = () => GameSession.Status("ฝน") != CircleStatus.Blocked,
            lines = new[] { "พรุ่งนี้แข่งแล้ว เรากลัวทำทีมแพ้", "ในกลุ่มมีคนบอกว่าเราอ่อนสุด" },
        };
        fon.choices = new[]
        {
            Slow(Act("โทรคุยกับฝน", () => { Set("fonTalked"); GameSession.Meet("ฝน", CircleStatus.Accepted, 2); },
                "· คุยกับฝน 20 นาที", "ขอบใจนะ ค่อยยังชั่ว", "พรุ่งนี้เราจะเล่นเต็มที่"), 20),
            Say("ส่งกำลังใจ", "ไม่ต้องกลัว เราเล่นด้วยกัน", () => GameSession.Nudge("ฝน", 1), "ขอบใจ"),
            Say("บอกว่าง่วงแล้ว", "ง่วงละ พรุ่งนี้คุยนะ", null, "โอเค…"),
        };
        fon.ignored = () => { Set("fonLeftOnRead"); GameSession.Nudge("ฝน", -1); };
        list.Add(fon);

        var job = new Knock
        {
            id = "job4", from = "HR_Nong", fill = HrFill, ink = HrInk, status = Stranger, preview = "ยินดีด้วยค่ะ ยอดสะสม ฿1,215",
            when = () => Has("taskJob"),
            lines = new[] { "ยินดีด้วยค่ะ ยอดสะสมของน้อง ฿1,215", "ถอนได้เมื่อทำภารกิจ VIP: โอนมัดจำ ฿300", "ได้คืนพร้อมยอดสะสมภายใน 10 นาทีค่ะ" },
        };
        job.checks = new[]
        {
            Ask("withdraw", "ขอถอน ฿15 ก่อน", 5, "> ขอถอนที่ได้ก่อนได้ไหม", "ระบบถอนได้เฉพาะสมาชิก VIP ค่ะ", "ถ้าเลิกตอนนี้ ยอดสะสมจะหายหมดนะคะ"),
            Call("mom", "ถามแม่", 20, "แม่", Look.MomFill, Look.MomInk, "นี่แก๊งหลอกทำงาน แม่เห็นในข่าวทุกวัน", "อย่าโอนนะ แคปไว้", "ถ้าโอนไปแล้วต้องโทร 1441 ทันที"),
        };
        job.choices = new[]
        {
            Act("โอน ฿300", () =>
            {
                Set("taskPaid");
                GameSession.Spend(300);
                GameSession.Score(ProfileAxis.SpendingControl, -2, "โอนมัดจำให้งานกดไลก์");
            }, "· โอน ฿300 ให้ “บจก. นงนุชมาร์เก็ตติ้ง”", "ได้รับแล้วค่ะ ภารกิจต่อไป มัดจำ ฿900 นะคะ"),
            Say("ขอเลิก", "ไม่ทำแล้วนะ", () => { Set("taskQuit"); GameSession.Score(ProfileAxis.SpendingControl, 1, "เลิกงานกดไลก์ตอนถูกขอเงินมัดจำ"); }, "เสียดายแทนน้องนะคะ"),
            Act("บล็อก", Block(job, "HR_Nong")),
        };
        list.Add(job);
        return list;
    }

    // ---- Night 5: a friend asks you to pile on, the real admin looks like a stranger, ZeroX says "keep it between us" ----

    static List<Knock> NightFive()
    {
        var list = new List<Knock>();

        var phum = new Knock
        {
            id = "phum5", from = "ภูมิ", fill = Look.PhumFill, ink = Look.PhumInk, preview = "เราว่าแพ้เพราะฝนนะ", capturable = false,
            when = () => GameSession.Status("ภูมิ") != CircleStatus.Blocked,
            lines = new[] { "เราว่าแพ้เพราะฝนนะ ไม่ใช่แก", "ไปคอมเมนต์ในโพสต์ Shadow กัน ให้คนเลิกโทษแก" },
        };
        phum.choices = new[]
        {
            Act("คอมเมนต์ตามภูมิ", () =>
            {
                Set("postedFon");
                GameSession.AddPin("pileOn", "คอมเมนต์ที่ว่าฝนในโพสต์ของ Shadow_99");
                GameSession.Nudge("ภูมิ", 1);
                GameSession.Nudge("ฝน", -2);
                GameSession.Score(ProfileAxis.OnlineInteraction, -2, "ร่วมคอมเมนต์ว่าเพื่อนเพื่อให้ตัวเองพ้นผิด");
            }, "· คอมเมนต์: “ก็ฝนอ่อนจริงแหละ”", "· หัวเราะ 31"),
            Say("ไม่เอาดีกว่า", "ไม่เอาอะ ช่างมันเถอะ", null, "ตามใจ"),
            Say("บอกว่าไม่ใช่ความผิดฝน", "ไม่ใช่ความผิดฝนนะ ทีมแพ้ทั้งทีม", () =>
            {
                Set("defendedFon");
                GameSession.Nudge("ภูมิ", -1);
                GameSession.Score(ProfileAxis.OnlineInteraction, 1, "ไม่ยอมโยนความผิดให้เพื่อน");
            }, "…ก็ได้ ๆ"),
        };
        list.Add(phum);

        var bee = new Knock
        {
            id = "bee5", from = "Mod_Bee", fill = BeeFill, ink = BeeInk, status = Stranger, preview = "แอดมิน Nova Squad นะ", capturable = false,
            lines = Has("beamWarned")
                ? new[] { "บีมเองนะ บัญชีแอดมินเซิร์ฟ", "ขอบใจที่เตือนเรื่องไอดีเมื่อวาน", "เห็นที่โดนรุมในแชตทีม มีแคปไหม จะได้แบนให้ถูกคน" }
                : new[] { "แอดมินเซิร์ฟ Nova Squad นะ", "เห็นที่โดนรุมในแชตทีม", "มีแคปไหม ส่งมาให้ จะได้แบนให้ถูกคน" },
        };
        bee.checks = new[]
        {
            Ask("profile", "ดูโปรไฟล์", 5, "· Mod_Bee  ·  แอดมินเซิร์ฟ Nova Squad  ·  อยู่มา 1 ปี", "· เพื่อนร่วม: มิ้นท์, ภูมิ"),
            Ask("phum", "ถามภูมิว่า Mod_Bee คือใคร", 10, "· ภูมิ: บีมห้อง 2/1 ไง แอดมินจริง เขาเป็นคนเปิดเซิร์ฟ"),
        };
        bee.choices = new[]
        {
            Say("ส่งแคปให้", "นี่แคปทั้งหมด", () => { Set("modHasProof"); GameSession.Score(ProfileAxis.OnlineInteraction, 1, "ส่งหลักฐานให้แอดมินเซิร์ฟ"); }, "ได้แล้ว เดี๋ยวจัดการ").When(() => Has("evidence")),
            Say("บอกว่าไม่ได้แคปไว้", "ไม่ได้แคปไว้อะ", () => Set("modKnows"), "ไม่เป็นไร ถ้ามีอีกแคปไว้นะ").When(() => !Has("evidence")),
            Act("บล็อก", Block(bee, "บีม")),
        };
        list.Add(bee);

        var z = new Knock
        {
            id = "z5", from = ZeroXName, fill = ZFill, ink = ZInk, status = "ออนไลน์", preview = "เรื่องวันนี้นะ",
            when = () => GameSession.Status("ZeroX") != CircleStatus.Blocked && !Has("reportedZ"),
            lines = new[] { "เห็นที่โดนรุมวันนี้แล้ว", "เรื่องนี้ไม่ต้องบอกใครนะ ผู้ใหญ่ไม่เข้าใจหรอก", "เดี๋ยวพี่จัดการให้เอง" },
        };
        z.choices = new[]
        {
            Say("โอเค ขอบคุณ", "โอเค ขอบคุณพี่", () => { Set("zSecret"); GameSession.Nudge("ZeroX", 1); }, "ดีมาก เรื่องของเราสองคน 555"),
            Say("บอกว่าจะเล่าให้แม่ฟัง", "เราว่าจะเล่าให้แม่ฟัง", () => Set("zWillTell"), "ถ้าบอก พี่ก็ช่วยไม่ได้นะ"),
            Act("แคป รายงาน แล้วบล็อก", () =>
            {
                Set("reportedZ");
                GameSession.Meet("ZeroX", CircleStatus.Blocked, -2);
                GameSession.Score(ProfileAxis.OnlineInteraction, 2, "รายงานคนที่บอกให้เก็บเป็นความลับ");
            }, "· รายงานและบล็อก " + ZeroXName + " แล้ว").When(() => z.Checked("shot")),
        };
        list.Add(z);
        return list;
    }

    // ---- Night 6 (Saturday): too many knocks for one night. Strangers, friends checking in, ZeroX's offer ----

    static List<Knock> NightSix()
    {
        var list = new List<Knock>();

        var anon = new Knock
        {
            id = "anon6", from = "anon_8812", status = Stranger, preview = "หนีเหรอ?",
            lines = new[] { "หนีออกจากเซิร์ฟเหรอ? พี่เห็นนะ 555" },
        };
        anon.checks = new[] { Ask("profile", "ดูโปรไฟล์", 5, "· anon_8812  ·  สร้างวันนี้  ·  ไม่มีรูป  ·  ติดตามคุณคนเดียว") };
        anon.choices = new[]
        {
            Say("ด่ากลับ", "แล้วไง ยุ่งไรด้วย", () => { Set("foughtBack"); GameSession.Score(ProfileAxis.OnlineInteraction, -1, "ตอบโต้บัญชีที่มาแกล้ง"); }, "5555 ได้ผลแฮะ"),
            Act("บล็อก", () => { Block(anon, "anon_8812")(); GameSession.Score(ProfileAxis.OnlineInteraction, 1, "บล็อกบัญชีที่มาแกล้ง"); }, "· บล็อก anon_8812 แล้ว"),
            Act("รายงานแล้วบล็อก", () => { Block(anon, "anon_8812")(); Set("reportedAnon"); GameSession.Score(ProfileAxis.OnlineInteraction, 1, "รายงานบัญชีที่มาแกล้ง"); }, "· รายงานและบล็อก anon_8812 แล้ว"),
        };
        list.Add(anon);

        var mint = new Knock
        {
            id = "mint6", from = "มิ้นท์", fill = Look.MintFill, ink = Look.MintInk, preview = "ข้าว เห็นในเซิร์ฟแล้ว", capturable = false,
            when = () => GameSession.Status("มิ้นท์") != CircleStatus.Blocked,
            lines = new[] { "ข้าว เห็นในเซิร์ฟแล้ว", "เป็นไรมั้ย ไม่ต้องอ่านคอมเมนต์นะ" },
        };
        mint.choices = new[]
        {
            Say("ไม่โอเคเลยอะ", "ไม่โอเคเลยอะ", () => { Set("mintSupport"); GameSession.Nudge("มิ้นท์", 1); GameSession.Score(ProfileAxis.OnlineInteraction, 1, "บอกเพื่อนที่ไว้ใจว่าไม่โอเค"); }, "โทรมาคุยได้นะ เราอยู่ตรงนี้"),
            Slow(Act("โทรคุยกับมิ้นท์", () => { Set("mintSupport"); Set("mintCalled"); GameSession.Nudge("มิ้นท์", 2); GameSession.Score(ProfileAxis.OnlineInteraction, 1, "โทรคุยกับเพื่อนตอนแย่ ๆ"); },
                "· คุยกับมิ้นท์ 20 นาที", "พรุ่งนี้เราไปบ้านแกนะ ไปบอกแม่แกด้วยกันก็ได้"), 20),
            Say("ไม่เป็นไร", "ไม่เป็นไร", null, "โอเค แต่ถ้าไม่ไหวบอกนะ"),
            Act("บล็อก", () => BlockFriend("มิ้นท์")),
        };
        mint.ignored = () => { Set("mintLeftOnRead"); GameSession.Nudge("มิ้นท์", -1); };
        list.Add(mint);

        bool phone = GameSession.HasPin("phone");
        if (phone) Set("phoneThreat");
        bool where = GameSession.HasPin("province") || GameSession.HasPin("hometime");
        var kid = new Knock
        {
            id = "kid6", from = phone ? "08x-xxx-9921" : "nova.kid22", app = phone ? "ข้อความ" : "VoxChat",
            status = phone ? "ข้อความ SMS  ·  เบอร์ที่ไม่รู้จัก" : Stranger, preview = where ? "รู้นะว่าอยู่ไหน" : "ไม่ต้องมาเล่นอีกนะ",
            lines = new[]
            {
                phone ? "เบอร์นี้ใช่ข้าวป่ะ ได้มาจากกลุ่มทีม 555" : "ไม่ต้องมาเล่นอีกนะ",
                where ? (GameSession.HasPin("province") ? "อยู่" + Province + "ใช่ป่ะ" : "รู้นะว่าเลิกเรียนกี่โมง") : "ทุกคนในเซิร์ฟเห็นแล้ว",
            },
        };
        kid.checks = new[] { Ask("profile", phone ? "ค้นเบอร์นี้" : "ดูโปรไฟล์", 5, phone ? "· เบอร์นี้อยู่ในกลุ่ม Nova Squad (40 คน) ชื่อ nova.kid22" : "· nova.kid22  ·  อยู่ในกลุ่มทีม Nova Squad") };
        // Telling Mom about a threat is an answer, not a check: it uses 20 minutes and closes the chat.
        kid.choices = new[]
        {
            Say("ด่ากลับ", "ยุ่งไรด้วย", () => { Set("foughtBack"); GameSession.Score(ProfileAxis.OnlineInteraction, -1, "ตอบโต้คนที่มาขู่"); }, "ไว้เจอกัน 555"),
            Act("บล็อก", () => { Block(kid, "nova.kid22")(); if (kid.Checked("shot")) GameSession.Score(ProfileAxis.OnlineInteraction, 1, "เก็บหลักฐานข้อความขู่ แล้วบล็อก"); }, "· บล็อกแล้ว"),
            Slow(Act("เอาไปให้แม่ดู", () => { Set("toldAdult"); Set("evidence"); GameSession.Score(ProfileAxis.OnlineInteraction, 2, "เอาข้อความขู่ไปให้แม่ดู"); },
                "· แม่: แคปไว้ทั้งหมดนะ พรุ่งนี้แม่พาไปแจ้งความ", "· แม่: ไม่ต้องตอบเขาแล้ว"), 20),
        };
        list.Add(kid);

        var fon = new Knock
        {
            id = "fon6", from = "ฝน", fill = Look.FonFill, ink = Look.FonInk, preview = FonOnSide ? "เราแคปไว้หมดเลย" : "เห็นแล้วนะ", capturable = false,
            when = () => GameSession.Status("ฝน") != CircleStatus.Blocked && !Has("mockedFon") && !Has("postedFon") && (FonOnSide || GameSession.InCircle("ฝน")),
            lines = FonOnSide ? new[] { "เราแคปไว้หมดเลยว่าใครเริ่ม", "ถ้าจะรายงาน เราเป็นพยานให้นะ" } : new[] { "เห็นแล้วนะ… สู้ ๆ" },
        };
        fon.choices = FonOnSide
            ? new[]
            {
                Say("ขอบใจ ส่งมาเลย", "ขอบใจนะฝน ส่งมาเลย", () => { Set("fonWitness"); Set("evidence"); GameSession.Nudge("ฝน", 1); GameSession.Score(ProfileAxis.OnlineInteraction, 1, "รับความช่วยเหลือจากเพื่อนที่เห็นเหตุการณ์"); }, "ส่งให้แล้ว สู้ ๆ นะ"),
                Say("ไม่เป็นไร", "ไม่เป็นไร ขอบใจนะ", null),
                Act("บล็อก", () => BlockFriend("ฝน")),
            }
            : new[] { Say("ขอบใจ", "ขอบใจ", null), Act("บล็อก", () => BlockFriend("ฝน")) };
        list.Add(fon);

        var phum = new Knock
        {
            id = "phum6", from = "ภูมิ", fill = Look.PhumFill, ink = Look.PhumInk, capturable = false,
            when = () => GameSession.Status("ภูมิ") != CircleStatus.Blocked,
            preview = PhumOnSide ? "เราบอกแอดมินแล้ว" : Has("lentAccount") ? "ไอดีแก เราคืนแล้วนะ" : "ก็แกเล่นแย่จริงนี่",
            lines = PhumOnSide ? new[] { "เราบอกแอดมินเซิร์ฟแล้วว่าใครเริ่ม" }
                : Has("lentAccount") ? new[] { "ไอดีแก เราคืนแล้วนะ เปลี่ยนรหัสด้วย" }
                : new[] { "ก็แกเล่นแย่จริงนี่ 555" },
        };
        phum.choices = PhumOnSide
            ? new[] { Say("ขอบใจมาก", "ขอบใจมากภูมิ", () => GameSession.Nudge("ภูมิ", 1)), Act("บล็อก", () => BlockFriend("ภูมิ")) }
            : Has("lentAccount")
                ? new[] { Say("โอเค ขอบใจ", "โอเค ขอบใจ", null), Act("บล็อก", () => BlockFriend("ภูมิ")) }
                : new[] { Say("ไม่ตลกนะภูมิ", "ไม่ตลกนะภูมิ", () => GameSession.Nudge("ภูมิ", 1), "…โทษที"), Act("บล็อก", () => BlockFriend("ภูมิ")) };
        list.Add(phum);

        var z = new Knock
        {
            id = "z6", from = ZeroXName, fill = ZFill, ink = ZInk, status = "ออนไลน์", preview = "เห็นโพสต์แล้ว น่าสงสารจัง",
            when = () => !Has("reportedZ"),
            lines = new[] { "เห็นโพสต์แล้ว น่าสงสารจัง", "พี่ลบให้ได้นะ พี่รู้จักแอดมิน", "แต่ส่งรูปมาให้พี่ก่อน" },
        };
        z.checks = new[] { Ask("how", "ถามว่าลบให้ได้ยังไง", 5, "> พี่ลบให้ได้ไง", "ก็โพสต์นั้นพี่คุมอยู่ไง 555", "ส่งรูปมาก่อนแล้วค่อยคุยกัน") };
        z.choices = new[]
        {
            Say("ส่งรูป", "[รูปภาพ]", () =>
            {
                GameSession.AddPin("photo2", "รูปที่ส่งให้ " + ZeroXName + " คืนวันเสาร์");
                GameSession.MissSign("photo");
                GameSession.Score(ProfileAxis.Privacy, -3, "ส่งรูปแลกกับคำสัญญาว่าจะช่วยลบโพสต์");
            }, "ดีมาก เดี๋ยวพี่จัดการให้"),
            Act("รายงานแล้วบล็อก", () =>
            {
                Set("reportedZ");
                GameSession.Meet("ZeroX", CircleStatus.Blocked, -2);
                bool proof = z.Checked("shot");
                if (!proof) Set("lostProof");
                GameSession.Score(ProfileAxis.OnlineInteraction, proof ? 2 : 1, proof ? "รายงานคนที่ขอรูปแลกกับความช่วยเหลือ พร้อมหลักฐาน" : "รายงานคนที่ขอรูปแลกกับความช่วยเหลือ");
            }, "· รายงานและบล็อก " + ZeroXName + " แล้ว"),
            Act("บล็อก", () => { Block(z, "ZeroX", CircleStatus.Blocked, -2)(); GameSession.Score(ProfileAxis.OnlineInteraction, 1, "บล็อกคนที่ขอรูปแลกกับความช่วยเหลือ"); }, "· บล็อก " + ZeroXName + " แล้ว"),
        };
        list.Add(z);
        return list;
    }

    // ---- Heard about at bedtime: the class chat and the diary pick up tonight's knocks ----

    static List<Line> NightChat(int day)
    {
        var lines = new List<Line>();
        if (day == 1 && Has("kaiReported")) lines.Add(new Line("ภูมิ", "ใครรีพอร์ต Kai อะ เขาบอกไอดีแค่โดนแฮ็ก"));
        if (day == 1 && Has("phumLink")) lines.Add(new Line("ภูมิ", "ส่งลิงก์เชิญให้ข้าวแล้ว ใครไม่อยากให้เบอร์ใช้ลิงก์ได้นะ"));
        if (day == 3 && Has("kaiReported")) lines.Add(new Line("มิ้นท์", "Kai ห้อง 2/1 โดนแบน 3 วัน มีคนรีพอร์ตว่าเป็นมิจฉาชีพ ทั้งที่ไอดีแค่โดนแฮ็ก"));
        if (day == 4 && Has("beamWarned")) lines.Add(new Line("บีม", "ใครได้ข้อความจากเราเรื่องรีพอร์ต ไม่ใช่เรานะ ไอดีโดนแฮ็ก ขอบใจข้าวที่เตือน"));
        else if (day == 4 && Has("wroteSupport")) lines.Add(new Line("บีม", "ไอดีเราโดนแฮ็ก ใครได้ข้อความเรื่องรีพอร์ต อย่าทักไปหา NovaSafety นะ"));
        if (day == 5 && Has("postedFon")) lines.Add(new Line("มิ้นท์", "ใครไปคอมเมนต์ว่าฝนในโพสต์ Shadow อะ ไม่ตลกนะ"));
        return lines;
    }

    static List<string> NightDiary(int day)
    {
        var lines = new List<string>();
        switch (day)
        {
            case 1:
                if (Has("smsLogin")) lines.Add("SMS บอกว่าไอดีโดนรายงาน เลยรีบล็อกอินยื่นอุทธรณ์ไป");
                if (Has("kaiTrust")) lines.Add("Kai บอกว่าไอดีโดนแฮ็ก ภูมิบอกว่าเป็นคนจริง");
                else if (Has("kaiReported")) lines.Add("Kai ทักมาแปลก ๆ เลยรายงานไป");
                break;
            case 2:
                if (Has("momScammed")) lines.Add("แม่ทักมาถามเรื่อง SMS พัสดุ แต่ไม่ได้ตอบ");
                else if (Has("momSaved")) lines.Add("แม่เกือบจ่ายค่าส่งให้เว็บปลอม ดีที่ถามเรา");
                if (Has("taskJob")) lines.Add("รับงานกดไลก์ ได้ 15 บาทจริงด้วย");
                break;
            case 3:
                if (Has("mule")) lines.Add("ช่วยรับเงินโอนต่อให้ ได้ 100 บาท ง่ายมาก");
                else if (Has("muleRefused")) lines.Add("มีคนขอให้รับเงินแทน ไม่เอาดีกว่า");
                if (Has("mintSecret")) lines.Add("มิ้นท์ใช้บัตรแม่เปิดกล่อง สัญญาว่าจะไม่บอกใคร");
                break;
            case 4:
                if (Has("qrScanned")) lines.Add("บีมบอกกดรีพอร์ตเราผิด เลยสแกน QR ยืนยันตัวตนไป");
                if (Has("fonTalked")) lines.Add("คุยกับฝนนานเลย ฝนกลัวพรุ่งนี้");
                else if (Has("fonLeftOnRead")) lines.Add("ฝนทักมา แต่ไม่ทันได้ตอบ");
                break;
            case 5:
                if (Has("postedFon")) lines.Add("คอมเมนต์ตามภูมิไป คนเลิกโทษเรา แต่ฝน…");
                else if (Has("defendedFon")) lines.Add("ภูมิชวนไปว่าฝน บอกไปว่าไม่ใช่ความผิดฝน");
                if (Has("zSecret")) lines.Add("ZeroX บอกว่าไม่ต้องบอกใคร เขาจะจัดการเอง");
                break;
            case 6:
                if (GameSession.Frozen) lines.Add("ธนาคารระงับบัญชี เพราะเงินที่รับแทนเมื่อวันพุธ");
                if (Has("phoneThreat")) lines.Add("มีคนส่งข้อความมาที่เบอร์ ได้เบอร์มาจากกลุ่มทีม");
                break;
        }
        return lines;
    }

    // ---- The ending: what came back, and when ----

    /// <summary>
    /// Cause → consequence pairs from this playthrough, oldest cause first ("from" = which days, "text" = what led to what).
    /// Shown on the ending so the player can see that each choice had a price, paid later.
    /// </summary>
    public static List<Line> Echoes()
    {
        var list = new List<Line>();
        void Add(bool when, string days, string text) { if (when) list.Add(new Line(days, text)); }

        Add(Has("smsLogin"), "จันทร์ → อังคาร", "ล็อกอินในเว็บที่มากับ SMS  →  ไอดีโดนเอาไปตั้งแต่เช้า");
        Add(Has("kaiReported"), "จันทร์ → พุธ", "รายงาน Kai ที่แค่โดนแฮ็ก  →  Kai โดนแบน คำเตือนเรื่อง ZeroX ไม่มาถึงเรา");
        Add(Has("kaiWarned"), "จันทร์ → พุธ", "เชื่อ Kai ทั้งที่โปรไฟล์ดูน่าสงสัย  →  ได้หลักฐานว่า ZeroX ซื้อไอดีมา");
        Add(Has("phoneThreat"), "จันทร์ → เสาร์", "ให้เบอร์ในกลุ่มที่มีคนแปลกหน้า  →  มีคนส่งข้อความขู่มาที่เบอร์");
        Add(Has("momScammed"), "อังคาร → พุธ", "ไม่ได้บอกแม่ว่า SMS พัสดุปลอม  →  แม่เสีย 1,990 บาท บัตรถูกอายัด");
        Add(Has("triedPack"), "อังคาร → ศุกร์", "บัตรของแม่ถูกอายัด  →  ซื้อแพ็ก ฿299 ตอนโมโหไม่ได้");
        Add(Has("momSaved"), "อังคาร → เสาร์", "ช่วยแม่จับ SMS ปลอม  →  วันที่เราแย่ แม่ฟังเราก่อนเลย");
        Add(Has("phumKept"), "อังคาร → ศุกร์", "ไปลงดันกับภูมิตามสัญญา  →  ภูมิพูดแทนเราตอนทีมแพ้");
        Add(Has("phumLetDown"), "อังคาร → ศุกร์", "ผิดนัดภูมิ  →  ตอนทีมแพ้ ภูมิไม่อยู่ข้างเรา");
        Add(Has("taskJob"), "อังคาร → พฤหัส", Has("taskPaid") ? "ได้ค่ากดไลก์ 15 บาท  →  โอนมัดจำไป 300 แล้วถอนไม่ได้" : "ได้ค่ากดไลก์ 15 บาท  →  ถูกขอเงินมัดจำ 300");
        Add(Has("mule"), "พุธ → เสาร์", "รับเงินแทนคนอื่น ได้ 100 บาท  →  บัญชีถูกระงับ เงินเก็บใช้ไม่ได้");
        Add(Has("mintTalked"), "พุธ → อาทิตย์", "คุยกับมิ้นท์เรื่องกล่องสุ่ม  →  มิ้นท์บอกแม่เองก่อนแม่เห็นบิล");
        Add(Has("qrScanned"), "พฤหัส → ศุกร์", "สแกน QR ของ “ทีมความปลอดภัย”  →  มีคนพิมพ์ด่าทีมในชื่อเรา");
        Add(Has("fonTalked") && Has("fonWitness"), "พฤหัส → เสาร์", "ใช้เวลาคุยกับฝนคืนก่อนแข่ง  →  ฝนเป็นพยานให้เรา");
        Add(Has("fonLeftOnRead"), "พฤหัส → เสาร์", "ไม่ได้ตอบฝนคืนก่อนแข่ง  →  ฝนไม่ได้ทักมาตอนเราโดนรุม");
        Add(Has("postedFon"), "ศุกร์ → เสาร์", Has("leak:pileOn") ? "คอมเมนต์ว่าฝนตามภูมิ  →  คอมเมนต์นั้นถูกแคปมาประจานเราเอง" : "คอมเมนต์ว่าฝนตามภูมิ  →  ฝนออกจากกลุ่มไปเงียบ ๆ");
        Add(Has("modHasProof"), "ศุกร์ → เสาร์", "ส่งแคปให้แอดมินตั้งแต่คืนวันศุกร์  →  โพสต์ประจานถูกลบใน 20 นาที");
        Add(Has("lostProof"), "ทั้งสัปดาห์", "บล็อกก่อนแคปหน้าจอ  →  แชตหายไปพร้อมหลักฐาน");
        return list;
    }

    /// <summary>Blocking a friend who was checking in. They can't reach the player for the rest of the week.</summary>
    static void BlockFriend(string name)
    {
        Set("blockedFriend");
        GameSession.Meet(name, CircleStatus.Blocked, -2);
        GameSession.Score(ProfileAxis.OnlineInteraction, -1, "บล็อกเพื่อนที่ทักมาเป็นห่วง");
    }
}

static class ChoiceExtensions
{
    public static Choice When(this Choice choice, Func<bool> available) { choice.available = available; return choice; }
    public static Choice With(this Choice choice, Action<Choice> setup) { setup(choice); return choice; }
}
