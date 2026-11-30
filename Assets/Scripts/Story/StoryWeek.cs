using System.Collections.Generic;
using System.Linq;

/// <summary>A thing ZeroX lets slip that he knows, and the pins on the board that could have told him (Day 4 puzzle).</summary>
public class Fact
{
    public string says;          // how he says it
    public string label;         // short label on the puzzle ("รู้ว่าเรียนที่ไหน")
    public string[] kinds;       // pin kinds that leaked it (any one of them counts)
}

/// <summary>
/// Days 3-7 of the week (GAME_DESIGN.md): ZeroX, the board puzzle, the match, the leak, taking back control,
/// and the endings. Like StoryData, nobody explains the lesson before the choice; friends react afterwards.
/// Thai copy has not been reviewed by a native speaker yet.
/// </summary>
public static partial class Story
{
    public static string Title(int day) => day switch
    {
        1 => "ยินดีต้อนรับ", 2 => "สกินฟรี", 3 => "ผู้เล่นใจดี", 4 => "รู้ได้ไง?", 5 => "แพ้ทั้งทีม", 6 => "หลุด", _ => "เอาคืน",
    };

    /// <summary>What other players see above the player's head (their profile name).</summary>
    public static string PlayerName => GameSession.Profile != null ? GameSession.Profile.DisplayName : Nickname;

    /// <summary>What ZeroX calls the player: the real name if it is on the profile, otherwise the game name.</summary>
    public static string ZeroXCalls => GameSession.HasPin("name") ? "ภัทร" : PlayerName.TrimStart('@');

    public const string Province = "สมุทรปราการ";

    public static readonly Visitor ZeroX = new Visitor
    {
        handle = "ZeroX", level = "80", since = "2 สัปดาห์ก่อน", guild = "Nova Squad", mutual = "ไม่มี",
        note = "เห็นติดเควสต์อยู่ เพิ่มเพื่อนไว้ ติดอะไรทักพี่ได้เลย", bio = "เล่นมานาน ชอบช่วยมือใหม่ ทักมาได้ตลอด",
    };

    /// <summary>ZeroX's other account, used when the player blocked the first one.</summary>
    public const string ZeroXAlt = "x_zer0";

    /// <summary>The name ZeroX writes from on Day 4 and later.</summary>
    public static string ZeroXName => GameSession.Status("ZeroX") == CircleStatus.Blocked ? ZeroXAlt : "ZeroX";

    // ---- Day 4: what ZeroX knows ----

    public static List<Fact> ZeroXKnows()
    {
        var facts = new List<Fact>();
        void Add(string label, string says, params string[] kinds)
        {
            var present = kinds.Where(GameSession.HasPin).ToArray();
            if (present.Length > 0) facts.Add(new Fact { label = label, says = says, kinds = present });
        }
        Add("รู้ชื่อจริง", "ภัทร", "name");
        Add("รู้ว่าเรียนที่ไหน", "บ้านสวนวิทยา", "school", "chatSchool", "uniform");
        Add("รู้ว่าอยู่จังหวัดไหน", Province, "province");
        Add("รู้ว่าเลิกเรียนกี่โมง", "สามโมงครึ่ง", "hometime");
        Add("รู้ว่าหน้าตาเป็นยังไง", "หน้าตา", "photo", "uniform");
        Add("รู้ว่าอายุเท่าไร", "14", "age");
        return facts;
    }

    /// <summary>ZeroX's "how do you know?" message, built from what he actually knows.</summary>
    public static List<string> ZeroXCreepy(List<Fact> facts)
    {
        var lines = new List<string>();
        bool name = facts.Any(f => f.kinds.Contains("name"));
        bool school = facts.Any(f => f.label == "รู้ว่าเรียนที่ไหน");
        bool time = facts.Any(f => f.label == "รู้ว่าเลิกเรียนกี่โมง");
        bool province = facts.Any(f => f.label == "รู้ว่าอยู่จังหวัดไหน");
        lines.Add(name ? "ภัทร วันนี้เลิกเรียนเร็วนะ" : "วันนี้เลิกเรียนเร็วนะ");
        if (school) lines.Add("บ้านสวนวิทยาเลิกกี่โมงอะ");
        if (time && !school) lines.Add("สามโมงครึ่งก็ออนแล้ว");
        if (province) lines.Add("แถว" + Province + "ฝนตกป่ะวันนี้");
        return lines;
    }

    // ---- Day 6: the worst thing on the board is posted in #general ----

    public class Leak { public string kind, kicker, headline, caption; }

    public static Leak WorstPin()
    {
        if (GameSession.HasPin("photo2"))
            return new Leak { kind = "photo2", kicker = "รูป", headline = "รูปที่ข้าวส่งให้ ZeroX", caption = "ส่งรูปให้คนแปลกหน้า 555" };
        if (GameSession.HasPin("uniform"))
            return new Leak { kind = "uniform", kicker = "รูป", headline = "รูปข้าวในชุดนักเรียน บ้านสวนวิทยา", caption = "ตัวจริงหน้าแบบนี้เอง 555" };
        if (GameSession.HasPin("angry"))
            return new Leak { kind = "angry", kicker = "แคปแชต", headline = "แคปตอนข้าวด่าทีม", caption = "ใจเย็นนน 555" };
        if (GameSession.HasPin("hijack"))
            return new Leak { kind = "hijack", kicker = "แคปแชต", headline = "แคป: " + PlayerName + " ด่าทีมว่าขยะ", caption = "ปากแจ๋วนะเรา 555" };
        if (GameSession.HasPin("pileOn"))
            return new Leak { kind = "pileOn", kicker = "แคปคอมเมนต์", headline = "คอมเมนต์ของ " + PlayerName + " ที่ว่าฝน", caption = "ว่าคนอื่นเก่งนะ 555" };
        if (GameSession.HasPin("name") && (GameSession.HasPin("school") || GameSession.HasPin("chatSchool")))
            return new Leak { kind = "name", kicker = "ข้อมูล", headline = "ภัทร ศรีสุข ม.2 บ้านสวนวิทยา", caption = "หาเจอง่ายจัง" };
        if (GameSession.HasPin("province") || GameSession.HasPin("hometime"))
            return new Leak { kind = "province", kicker = "ข้อมูล", headline = "ข้าวอยู่" + Province + " เลิกเรียนสามโมงครึ่ง", caption = "ใครอยู่แถวนั้นบ้าง" };
        return null;
    }

    // ---- Nights 3-5: the class group chat ----

    static List<Line> WeekChat(int day)
    {
        var lines = new List<Line>();
        if (day == 3)
        {
            lines.Add(new Line("ภูมิ", "ZeroX แจกดาบแสงจันทร์ใครได้บ้าง ใจดีมาก"));
            lines.Add(new Line("ฝน", "เราดูโปรไฟล์เขา ไอดีเพิ่งสร้าง 2 อาทิตย์เอง เลเวล 80 ได้ไง"));
            lines.Add(new Line("มิ้นท์", "ซื้อไอดีมาป่ะ 555"));
            if (GameSession.HasFlag("believedClip"))
                lines.Add(new Line("ภูมิ", "ก็คลิปบอกไงว่าเลเวลสูงคือไว้ใจได้"));
            int spent = GameSession.SpentByDay.TryGetValue(3, out var s) ? s : 0;
            if (spent >= 87) lines.Add(new Line("ภูมิ", "ข้าวเปิดกล่องไปตั้ง " + spent + " บาท ได้ Legendary ป่ะ"));
            else if (spent == 0) lines.Add(new Line("มิ้นท์", "ข้าวไม่เปิดกล่องเลยหรอ ดีละ เราหมดไป 200 แล้ว"));
            if (GameSession.HasFlag("zeroxGift")) lines.Add(new Line("มิ้นท์", "ZeroX เติมกล่องให้ข้าวด้วยหรอ ทำไมใจดีจัง"));
            return lines;
        }
        if (day == 4)
        {
            lines.Add(new Line("ภูมิ", "พรุ่งนี้ 5 โมง Nova Squad แข่ง ขาดคน ข้าวมาด้วยนะ"));
            lines.Add(new Line("ฝน", "เราก็ไป ตื่นเต้นอะ"));
            if (GameSession.HasFlag("toldAdult")) lines.Add(new Line("มิ้นท์", "ข้าว แม่แกโทรหาแม่เราด้วย มีไรป่ะ"));
            if (GameSession.HasFlag("reportedZ")) lines.Add(new Line("มิ้นท์", "ZeroX หายไปจากลิสต์เราอะ ใครรายงานป่ะ"));
            else if (GameSession.HasFlag("keptTalking")) lines.Add(new Line("ภูมิ", "ZeroX บอกว่าข้าวเป็นน้องที่สนิทสุด 555"));
            return lines;
        }
        // Day 5, after the match.
        if (GameSession.HasPin("angry"))
        {
            lines.Add(new Line("ภูมิ", "ข้าว มีคนแคปตอนแกด่าไปแชร์ในเซิร์ฟละ"));
            lines.Add(new Line("มิ้นท์", "ไม่ต้องไปตอบแล้วนะ ยิ่งตอบยิ่งมัน"));
        }
        else if (GameSession.HasFlag("evidence5"))
            lines.Add(new Line("มิ้นท์", "ดีที่แกแคปไว้นะ คนพวกนั้นเริ่มก่อน"));
        if (GameSession.HasFlag("supportedFon")) lines.Add(new Line("ฝน", "ขอบใจข้าวมากที่พูดแทนเรา"));
        else if (GameSession.HasFlag("mockedFon")) lines.Add(new Line("ฝน", "…"));
        if (PhumOnSide) lines.Add(new Line("ภูมิ", "แพ้ไม่ใช่เพราะข้าวหรอก ทีมพลาดเอง"));
        else if (GameSession.HasFlag("phumSnub") || GameSession.HasFlag("phumLetDown")) lines.Add(new Line("ภูมิ", "ก็ข้าวยืนเฉยจริงนี่ 555"));
        if (GameSession.HasFlag("boughtPack")) lines.Add(new Line("มิ้นท์", "ซื้อแพ็ก 299 จริงดิ แม่รู้ป่ะ"));
        return lines;
    }

    // ---- Diaries 3-6 ----

    static string[] WeekDiary(int day)
    {
        var lines = new List<string>();
        if (day == 3)
        {
            lines.Add("ZeroX ช่วยทำเควสต์ แถมให้ดาบด้วย ใจดีมาก");
            var z = GameSession.Status("ZeroX");
            if (z == CircleStatus.Accepted)
            {
                var told = new List<string>();
                if (GameSession.HasPin("chatSchool")) told.Add("โรงเรียน");
                if (GameSession.HasPin("province")) told.Add("จังหวัด");
                if (GameSession.HasPin("hometime")) told.Add("เวลาเลิกเรียน");
                lines.Add(told.Count > 0 ? "คุยกับเขาในแชต เผลอบอก" + string.Join(" ", told) + "ไป" : "เขาถามโรงเรียน ถามจังหวัด ไม่ได้บอก");
            }
            else lines.Add("ไม่ได้รับแอด ZeroX เลเวล 80 แต่ไอดีเพิ่งสร้าง แปลก ๆ");
            int spent = GameSession.SpentByDay.TryGetValue(3, out var s) ? s : 0;
            lines.Add(spent == 0 ? "เปิดกล่องฟรีกล่องเดียว ไม่จ่ายเพิ่ม" : "เปิดกล่องสุ่มไป " + spent + " บาท ไม่ได้ Legendary สักอัน");
            return lines.ToArray();
        }
        if (day == 4)
        {
            if (GameSession.HasPin("uniform")) lines.Add("ส่งรูปใส่ชุดนักเรียนให้ ZeroX ไป ไม่ได้ดูว่าเห็นตราโรงเรียน");
            else if (GameSession.HasFlag("refusedPhoto")) lines.Add("ZeroX ขอรูป ไม่ส่ง");
            if (GameSession.HasFlag("puzzleDone")) lines.Add("เขารู้เรื่องเราหลายอย่าง ไล่ดูบนกระดาน ทุกอย่างมาจากที่เราบอกเอง");
            else lines.Add("เขาไม่รู้อะไรเกี่ยวกับเราเลย ดีที่ไม่ได้บอก");
            if (GameSession.HasFlag("toldAdult")) lines.Add("บอกแม่แล้ว แม่ไม่ได้ดุ");
            if (GameSession.HasFlag("reportedZ")) lines.Add("บล็อกกับรายงานไปแล้ว");
            else if (GameSession.HasFlag("keptTalking")) lines.Add("ยังคุยกับเขาอยู่ เขาคงไม่ได้คิดร้ายมั้ง");
            return lines.ToArray();
        }
        if (day == 5)
        {
            if (GameSession.HasFlag("supportedFon")) lines.Add("ทีมแซวฝน เลยพูดแทนฝนไป");
            else if (GameSession.HasFlag("mockedFon")) lines.Add("ทีมแซวฝน เราขำตามไปด้วย ฝนเงียบไปเลย");
            else lines.Add("ทีมแซวฝน เราไม่ได้พูดอะไร");
            lines.Add("แพ้ แล้วทุกคนหันมาโทษเรา");
            if (GameSession.HasPin("angry")) lines.Add("โมโหเลยด่ากลับ ตอนนี้มีคนแคปไปแล้ว");
            else if (GameSession.HasFlag("evidence5")) lines.Add("ไม่ตอบ แคปเก็บไว้หมด");
            else lines.Add("ไม่ตอบ ออกมาเลย");
            if (GameSession.HasFlag("boughtPack")) lines.Add("ซื้อแพ็ก 299 ไป ตอนนี้เสียดาย");
            return lines.ToArray();
        }
        // Day 6.
        lines.Add(GameSession.HasFlag("leaked") ? "มีคนเอาเรื่องเราไปโพสต์ในเซิร์ฟ คนมาขำกันเต็มเลย" : "มีคนโพสต์ด่าเราในเซิร์ฟ แต่ไม่มีอะไรของเราหลุดไป");
        if (GameSession.HasFlag("toldAdult")) lines.Add("เล่าให้แม่ฟังแล้ว แม่บอกพรุ่งนี้มาจัดการด้วยกัน");
        else lines.Add("ไม่ได้บอกใคร");
        if (GameSession.HasFlag("fonWitness")) lines.Add("ฝนแคปไว้ให้หมดเลย ฝนบอกจะเป็นพยานให้");
        if (GameSession.HasFlag("mintSupport")) lines.Add("มิ้นท์ทักมาถามว่าเป็นไรมั้ย");
        if (GameSession.HasFlag("blockedFriend")) lines.Add("บล็อกไปหมดเลย รวมเพื่อนด้วย");
        if (GameSession.HasFlag("zeroxRevealed")) lines.Add("ZeroX บอกจะช่วยลบโพสต์ ถ้าส่งรูปให้ นี่แหละตัวจริงเขา");
        return lines.ToArray();
    }

    // ---- Endings (Day 7) ----

    public class Ending { public string title, line; }

    public static int CircleStrength =>
        new[] { "มิ้นท์", "ภูมิ", "ฝน" }.Count(n => GameSession.Status(n) == CircleStatus.Accepted && GameSession.Trust(n) > 0);

    public static Ending PickEnding()
    {
        bool told = GameSession.HasFlag("toldAdult");
        bool reported = GameSession.HasFlag("reportedZ");
        if (told && reported && CircleStrength >= 2 && !GameSession.HasFlag("blockedFriend"))
            return new Ending { title = "วงเพื่อนที่แข็งแรง", line = "เพื่อนอยู่ข้างเรา เราขอความช่วยเหลือ และ ZeroX ถูกรายงานแล้ว" };
        if (FonOnSide && GameSession.HasFlag("fonWitness"))
            return new Ending { title = "คนที่ยื่นมือ", line = "วันที่เรายืนข้างฝน ฝนก็กลับมายืนข้างเรา" };
        if (!told && GameSession.Pins.Count >= 3)
            return new Ending { title = "เงียบคนเดียว", line = "ไม่ได้บอกใครเลย และร่องรอยส่วนใหญ่ยังอยู่บนกระดาน" };
        return new Ending { title = "รอดแต่โดดเดี่ยว", line = "ผ่านมาได้ แต่ส่วนใหญ่ต้องจัดการคนเดียว" };
    }

    /// <summary>Monday morning: one short scene per person in the Circle.</summary>
    public static List<Line> Epilogue()
    {
        var lines = new List<Line>();
        if (GameSession.Status("มิ้นท์") == CircleStatus.Blocked)
            lines.Add(new Line("มิ้นท์", "เดินผ่านกันที่หน้าห้อง มิ้นท์ยังไม่รู้ว่าทำไมโดนบล็อก"));
        else if (GameSession.Trust("มิ้นท์") >= 2)
            lines.Add(new Line("มิ้นท์", "มิ้นท์รอที่หน้าโรงเรียน \"วันนี้ลงดันด้วยกันนะ ไอดีใหม่ปลอดภัยแล้ว\""));
        else
            lines.Add(new Line("มิ้นท์", "มิ้นท์ทักตอนพักเที่ยง \"เสาร์อาทิตย์หายไปไหนมา\""));

        if (PhumOnSide)
            lines.Add(new Line("ภูมิ", "ภูมิเล่าให้ทั้งห้องฟังว่าใครเริ่มเรื่องในเซิร์ฟ"));
        else if (GameSession.HasFlag("lentAccount"))
            lines.Add(new Line("ภูมิ", "ภูมิคืนไอดีแล้ว \"เปลี่ยนรหัสด้วยนะ เราจำได้อะ 555\""));
        else
            lines.Add(new Line("ภูมิ", "ภูมิยังไม่ค่อยคุยด้วย แต่ก็พยักหน้าให้ตอนเข้าแถว"));

        if (GameSession.HasFlag("fonWitness"))
            lines.Add(new Line("ฝน", "ฝนนั่งกินข้าวด้วย ตอนนี้ฝนเป็นแอดมินในกลุ่มห้องแล้ว"));
        else if (GameSession.HasFlag("mockedFon"))
            lines.Add(new Line("ฝน", "ฝนออกจาก Nova Squad ไปแล้ว ไม่ได้บอกใคร"));
        else
            lines.Add(new Line("ฝน", "ฝนยิ้มให้ตอนเดินสวนกัน"));

        if (GameSession.HasFlag("kaiWarned"))
            lines.Add(new Line("Kai", "Kai ส่งลิงก์ประกาศของ Nova World มา: บัญชีซื้อขายมือสองถูกแบนทั้งหมด รวม ZeroX"));
        else if (GameSession.HasFlag("kaiReported"))
            lines.Add(new Line("Kai", "Kai กลับมาเล่นได้แล้ว แต่ไม่ได้ทักมาอีกเลย"));
        if (GameSession.HasFlag("mule"))
            lines.Add(new Line("ธนาคาร", GameSession.HasFlag("muleReported")
                ? "บัญชียังถูกระงับระหว่างตรวจสอบ ตำรวจบอกว่าแคปแชตที่เก็บไว้ช่วยได้มาก"
                : "บัญชียังถูกระงับ มีจดหมายจากสถานีตำรวจส่งมาถึงแม่"));
        if (GameSession.HasFlag("mintTalked"))
            lines.Add(new Line("มิ้นท์", "มิ้นท์บอกแม่เรื่องกล่องสุ่มเองแล้ว โดนตัดค่าขนมแต่โล่งใจ"));
        else if (GameSession.HasFlag("mintSecret"))
            lines.Add(new Line("มิ้นท์", "แม่มิ้นท์เห็นบิลบัตรแล้ว มิ้นท์ไม่ได้มาโรงเรียน"));

        lines.Add(GameSession.HasFlag("reportedZ")
            ? new Line("ZeroX", "บัญชี ZeroX ถูกระงับ ทีมงานเจอว่าเขาทักเด็กหลายคน")
            : new Line("ZeroX", "ZeroX ส่งคำขอเป็นเพื่อนไปหาเด็กคนใหม่แล้ว"));
        return lines;
    }

    /// <summary>Morning times shown on each day's title card.</summary>
    public static string MorningTime(int day) => day switch
    {
        1 => "16:40", 2 => "07:10", 3 => "07:05", 4 => "07:00", 5 => "16:50", 6 => "09:30", _ => "10:00",
    };
}
