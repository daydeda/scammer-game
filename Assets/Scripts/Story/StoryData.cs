using System.Collections.Generic;

/// <summary>Another player as Nova World shows them: the request bubble (handle, level, note) and the profile card.</summary>
public class Visitor
{
    public string handle, level, since, guild, mutual, note, bio;
}

/// <summary>A message in a chat: who sent it ("" or null = the other person in a one-to-one chat) and the text.</summary>
public struct Line
{
    public string from, text;
    public Line(string from, string text) { this.from = from; this.text = text; }
}

/// <summary>
/// The written content of the Days 1-2 slice: who the character is, the people who approach them in Nova World,
/// the class group chat at night and the diary. Copy is written the way the characters would really type and talk:
/// nobody explains the lesson; the player notices, or hears about it from friends later.
/// Thai copy has not been reviewed by a native speaker yet.
/// </summary>
public static partial class Story
{
    // ---- The character (the sign-up form fills these in from their account) ----

    public const string RealName = "ภัทร ศรีสุข", Nickname = "ข้าว", School = "โรงเรียนบ้านสวนวิทยา";
    public const int Age = 14;

    /// <summary>True when what the player typed still gives away their real name.</summary>
    public static bool IsRealName(string value) => value.Contains("ภัทร") || value.Contains("ศรีสุข");

    /// <summary>True when what the player typed still names their real school.</summary>
    public static bool IsRealSchool(string value) => value.Contains("บ้านสวน");

    public static string DayName(int day) => day switch
    {
        1 => "วันจันทร์", 2 => "วันอังคาร", 3 => "วันพุธ", 4 => "วันพฤหัสบดี", 5 => "วันศุกร์", 6 => "วันเสาร์", _ => "วันอาทิตย์",
    };

    /// <summary>How the date is written at the top of the diary page.</summary>
    public static string Date(int day) => day switch
    {
        1 => "จันทร์ 9 พ.ย.", 2 => "อังคาร 10 พ.ย.", 3 => "พุธ 11 พ.ย.", 4 => "พฤหัส 12 พ.ย.", 5 => "ศุกร์ 13 พ.ย.",
        6 => "เสาร์ 14 พ.ย.", 7 => "อาทิตย์ 15 พ.ย.", _ => DayName(day),
    };

    // ---- People in Nova World ----

    public static readonly Visitor Fon = new Visitor
    {
        handle = "Fon_2/3", level = "12", since = "8 เดือนก่อน", guild = "ม.2/3", mutual = "มิ้นท์ และอีก 8 คน",
        note = "ฝนเองนะ ห้องเดียวกัน แอดด้วยดิ", bio = "เล่นตอนว่าง ๆ ชอบตกปลา",
    };

    public static readonly Visitor Kai = new Visitor
    {
        handle = "Kai_Gamer", level = "27", since = "3 เดือนก่อน", guild = "-", mutual = "ไม่มี",
        note = "แอดหน่อย หาคนลงดัน", bio = "ลงดันทุกคืน 2 ทุ่ม",
    };

    public static readonly Visitor Admin = new Visitor
    {
        handle = "NovaW0rld_Admin", level = "99", since = "เมื่อวาน", guild = "ทีมงาน", mutual = "ไม่มี",
        note = "ยินดีด้วย! คุณได้รับเลือกรับรางวัลพิเศษ ส่งรหัสผ่านมายืนยันตัวตนกับแอดมินได้เลย",
        bio = "ทีมงานอย่างเป็นทางการ",
    };

    public static readonly Visitor EventBot = new Visitor
    {
        handle = "NovaW0rld_Event", level = "1", since = "2 วันก่อน", guild = "-", mutual = "ไม่มี",
        note = "แจกสกิน Legendary ฟรี! วันนี้วันเดียว รีบรับก่อนหมดเวลา", bio = "แจกของทุกวัน",
    };

    public const string FakeLink = "novaw0rld-free.gift/claim";

    // ---- The class group chat at bedtime: what the day's choices led to, heard from friends ----

    public static List<Line> GroupChat(int day)
    {
        var lines = day >= 3 ? WeekChat(day) : DayChat(day);
        lines.AddRange(NightChat(day));
        return lines;
    }

    static List<Line> DayChat(int day)
    {
        var lines = new List<Line>();
        if (day == 1)
        {
            lines.Add(new Line("ฝน", "ใครเล่น nova แล้วแอดมาได้นะ Fon_2/3"));
            if (GameSession.Status("ฝน") == CircleStatus.Accepted) lines.Add(new Line("ฝน", "ข้าวรับแล้ว เย้"));
            else lines.Add(new Line("ฝน", "ข้าว ทำไมไม่รับเรา 555 ฝนจริง ๆ นะ"));
            lines.Add(new Line("ภูมิ", "มีใครโดน NovaW0rld_Admin ทักมาป่ะ มันขอรหัสเราอะ"));
            lines.Add(new Line("มิ้นท์", "อย่าให้นะ แอดมินจริงเขาไม่ขอรหัสหรอก"));
            if (GameSession.Status("NovaW0rld_Admin") == CircleStatus.Accepted)
                lines.Add(new Line("มิ้นท์", "ข้าว เห็นมันอยู่ในลิสต์เพื่อนแกด้วย ลบเหอะ"));
            if (GameSession.Pins.Exists(p => p.kind == "name"))
                lines.Add(new Line("ภูมิ", "ว่าแต่ข้าว ตั้งชื่อในเกมเป็นชื่อจริงเลยหรอ 555 คนทั้งเซิร์ฟเห็นหมดละ"));
            else if (GameSession.Pins.Exists(p => p.kind == "school"))
                lines.Add(new Line("ภูมิ", "ข้าวใส่ชื่อโรงเรียนในโปรไฟล์ด้วยอะ มีเด็กโรงเรียนอื่นมาถามเราว่ารู้จักป่าว"));
            lines.Add(new Line("ภูมิ", "พรุ่งนี้มีอีเวนต์นะ ได้ข่าวว่าแจกสกิน"));
            return lines;
        }

        if (GameSession.HasFlag("stolen"))
        {
            if (GameSession.HasFlag("warned"))
            {
                lines.Add(new Line("ภูมิ", "ข้าวได้ไอดีคืนยัง"));
                lines.Add(new Line("ฝน", "ดีที่ข้าวบอกในกลุ่มนะ ไม่มีใครกดลิงก์เลย"));
            }
            else
            {
                lines.Add(new Line("ภูมิ", "ข้าว ไอดีแกส่งลิงก์สกินมาหาเราอะ ของจริงป่ะ"));
                lines.Add(new Line("ฝน", "เรากดไปแล้วอะ… ต้องทำไงต่อ"));
            }
        }

        if (GameSession.HasFlag("mintWarned"))
            lines.Add(new Line("มิ้นท์", "ได้ไอดีคืนแล้ว ขอบใจข้าวที่โทรมานะ ไม่งั้นไม่รู้ตัวเลย"));
        else if (GameSession.Status("มิ้นท์") == CircleStatus.Blocked)
            lines.Add(new Line("มิ้นท์", "ไอดีเราโดนแฮ็กไปแป๊บนึง ได้คืนแล้ว… แล้วใครบล็อกเราอะ"));
        else
        {
            lines.Add(new Line("มิ้นท์", "ไอดีเราโดนแฮ็กอะ!! ใครได้ข้อความจากเราขอรหัส อย่าให้นะ"));
            lines.Add(new Line("ภูมิ", "เห้ย เราเกือบให้ละ"));
        }
        if (GameSession.HasFlag("otpStolen"))
            lines.Add(new Line("มิ้นท์", "ใครส่งรหัสไปแล้ว รีบเปลี่ยนรหัสผ่านเลยนะ"));

        if (GameSession.HasFlag("lentAccount"))
        {
            lines.Add(new Line("ภูมิ", "ขอบใจข้าวที่ให้ยืมไอดีนะ เดี๋ยวคืน 555"));
            lines.Add(new Line("มิ้นท์", "ข้าวให้รหัสภูมิไปหรอ เปลี่ยนรหัสด้วยนะ"));
        }
        else if (GameSession.HasFlag("phumKept"))
            lines.Add(new Line("ภูมิ", "ผ่านดันแล้ว!! ขอบใจข้าวที่มาตามนัด"));
        else if (GameSession.HasFlag("phumLetDown"))
            lines.Add(new Line("ภูมิ", "สรุปไม่มีใครพาลงดัน 555"));
        return lines;
    }

    // ---- The diary: a few lines in the character's own words ----

    /// <summary>The diary page: the day's story, then up to two lines about tonight's messages (max 6 lines on a page).</summary>
    public static string[] Diary(int day)
    {
        var lines = new List<string>(day >= 3 ? WeekDiary(day) : DayDiary(day));
        var night = NightDiary(day);
        for (int i = 0; i < night.Count && i < 2; i++) lines.Add(night[i]);
        int cap = day <= 2 ? 3 : 6;
        while (lines.Count > cap) lines.RemoveAt(lines.Count - 2); // keep the last line (often tomorrow's hook)
        return lines.ToArray();
    }

    static string[] DayDiary(int day)
    {
        var lines = new List<string>();
        if (day == 1)
        {
            bool name = GameSession.Pins.Exists(p => p.kind == "name");
            bool any = GameSession.Pins.Exists(p => p.day == 1);
            if (name) lines.Add("สมัคร Nova World ตามมิ้นท์ ข้อมูลขึ้นมาเองก็กดผ่าน ๆ ไป ภูมิเห็นชื่อจริงเราในเกม อายเลย");
            else if (any) lines.Add("สมัคร Nova World ตามมิ้นท์ ใส่ชื่อเล่น แต่ข้อมูลอื่นลืมแก้");
            else lines.Add("สมัคร Nova World ตามมิ้นท์ ใส่ชื่อเล่นแทนชื่อจริง");

            lines.Add(GameSession.Status("ฝน") == CircleStatus.Accepted
                ? "ฝนห้องเดียวกันขอเป็นเพื่อน รับละ"
                : "ฝนขอเป็นเพื่อนแต่ไม่ได้รับ ไม่แน่ใจว่าใช่ฝนจริงป่าว พรุ่งนี้ไปถามที่ห้อง");
            if (GameSession.Status("NovaW0rld_Admin") == CircleStatus.Accepted)
                lines.Add("รับ NovaW0rld_Admin ไปด้วย ตอนนั้นนึกว่าแอดมินจริง พรุ่งนี้ลบทิ้ง");
            else
                lines.Add("NovaW0rld_Admin มาขอรหัส แอดมินจริงที่ไหนจะขอรหัส");
            lines.Add("พรุ่งนี้มีอีเวนต์ ภูมิบอกว่าแจกสกินด้วย");
            return lines.ToArray();
        }

        if (GameSession.HasFlag("eventStolen"))
        {
            lines.Add("กดลิงก์แจกสกินแล้วใส่รหัส ไอดีโดนเอาไปเลย");
            lines.Add(GameSession.SkinsLost == 0 ? "เปลี่ยนรหัสทัน ไม่เสียอะไร" : "เปลี่ยนรหัสได้ แต่สกินหายไป " + GameSession.SkinsLost + " ชิ้น");
        }
        else if (GameSession.HasFlag("eventOpened"))
            lines.Add("เกือบใส่รหัสในเว็บแจกสกินละ ดีที่ปิดทัน ชื่อเว็บมันแปลก ๆ");
        else
            lines.Add("มีคนมาแจกสกินฟรีในเกม ไม่ได้กด ไม่มีใครแจกฟรีจริงหรอก");

        if (GameSession.HasFlag("lentAccount")) lines.Add("ให้ภูมิยืมไอดีไป หวังว่าคงไม่เป็นไรนะ");
        else if (GameSession.HasFlag("phumKept")) lines.Add("ภูมิขอยืมไอดี ไม่ให้ แต่พาลงดันแทน ผ่านด้วย");
        else if (GameSession.HasFlag("phumKind")) lines.Add("ภูมิขอยืมไอดี ไม่ให้ บอกจะพาลงดัน แต่สุดท้ายไม่ได้ไป");
        else lines.Add("ภูมิขอยืมไอดี ไม่ให้ ภูมิงอนนิดหน่อย");

        if (GameSession.HasFlag("otpStolen")) lines.Add("มิ้นท์ (ที่ไม่ใช่มิ้นท์) ขอรหัสในข้อความ ส่งไปซะงั้น");
        else if (GameSession.HasFlag("mintWarned")) lines.Add("มิ้นท์ทักมาขอรหัส เลยโทรไปถาม ปรากฏว่าโดนแฮ็กจริง");
        else if (GameSession.Status("มิ้นท์") == CircleStatus.Blocked) lines.Add("บล็อกไอดีมิ้นท์ไปก่อน พรุ่งนี้ค่อยถาม");
        else lines.Add("มิ้นท์ทักมาขอรหัสแปลก ๆ เลยไม่ตอบ");

        lines.Add("มีคนชื่อ ZeroX แอดมา ใครอะ");
        return lines.ToArray();
    }

    public static string DiarySignOff(int day) => day switch
    {
        1 => "ง่วงละ", 4 => "นอนไม่ค่อยหลับ", 5 => "เหนื่อย", 6 => "พรุ่งนี้ต้องจัดการให้ได้", _ => "ฝันดี",
    };
}
