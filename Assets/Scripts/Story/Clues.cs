using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Clue
{
    public string id;
    public int day;
    public string title, text;
}

public class Badge
{
    public string id, title, text;
    public Color color;
}

/// <summary>
/// The mystery that runs all week: who is behind ZeroX, Shadow_99 and anon_8812? One clue turns up each day, whatever the
/// player chooses; on Day 7 they are laid out on the case file and the player says what they add up to.
/// Collected clues are flags ("clue:id"), so they save and replay with the days.
/// </summary>
public static class Clues
{
    public static readonly Clue[] All =
    {
        new Clue { id = "newacct", day = 3, title = "ไอดีใหม่ เลเวลสูง", text = "ZeroX เปิดบัญชีมาแค่ 2 สัปดาห์ แต่เลเวล 80 ได้ยังไง?" },
        new Clue { id = "habit", day = 4, title = "คำติดปาก", text = "ZeroX เรียกตัวเองว่า “พี่” และขำ 555 ทุกประโยค ทั้งที่เราไม่รู้ว่าเป็นใคร" },
        new Clue { id = "shadow", day = 5, title = "ใครอีกคนที่พิมพ์แบบนี้", text = "Shadow_99 ก็เรียกตัวเองว่า “พี่” และขำ 555 เหมือนกันเป๊ะ" },
        new Clue { id = "leak", day = 6, title = "ข้อมูลมาจากไหน", text = "โพสต์ประจานใช้ของที่เราปล่อยไว้เอง ไม่ใช่แฮ็ก แต่มีคนตามเก็บมาตลอด" },
        new Clue { id = "offer", day = 6, title = "คนที่ลบโพสต์ได้", text = "คนที่เสนอจะลบโพสต์ให้ ต้องคุมบัญชีที่โพสต์อยู่" },
        new Clue { id = "device", day = 7, title = "อุปกรณ์เดียวกัน", text = "สามบัญชี ZeroX, Shadow_99, anon_8812 เข้าสู่ระบบจากเครื่องเดียวกัน" },
    };

    public static Clue Get(string id) => All.First(c => c.id == id);

    public static List<Clue> Found() => All.Where(c => GameSession.HasClue(c.id)).ToList();

    /// <summary>Adds a clue to the case file with a card on screen. Does nothing if it is already there.</summary>
    public static IEnumerator Find(string id)
    {
        if (GameSession.HasClue(id)) yield break;
        GameSession.SetFlag("clue:" + id);
        yield return ClueUI.Card(Get(id));
    }
}

/// <summary>Badges: small rewards for specific moves, kept secret until the last screen.</summary>
public static class Badges
{
    public static readonly Badge[] All =
    {
        new Badge { id = "sharp", title = "ตาไว", text = "แยกข้อความปลอมออกได้เกือบทุกอัน", color = new Color(0.25f, 0.72f, 0.5f) },
        new Badge { id = "nopanic", title = "ไม่หลงกล", text = "ไม่กดลิงก์แจกสกินฟรี", color = new Color(0.3f, 0.6f, 0.95f) },
        new Badge { id = "gambler", title = "รู้ทันตู้สุ่ม", text = "ตอบถูกเรื่องโอกาสของกล่องสุ่ม", color = new Color(0.7f, 0.45f, 0.95f) },
        new Badge { id = "friend", title = "เพื่อนแท้", text = "พูดแทนเพื่อนตอนโดนแซว", color = new Color(1f, 0.55f, 0.5f) },
        new Badge { id = "link", title = "ต่อเชือกครบ", text = "หาแหล่งที่ข้อมูลรั่วได้หมด", color = new Color(0.9f, 0.3f, 0.3f) },
        new Badge { id = "calm", title = "ใจเย็น", text = "รับมือข้อความรัวได้ดี", color = new Color(0.3f, 0.78f, 0.82f) },
        new Badge { id = "detective", title = "นักสืบ", text = "ไขคดีว่าใครอยู่เบื้องหลัง", color = new Color(1f, 0.78f, 0.2f) },
        new Badge { id = "rebuild", title = "เอาคืนมาได้", text = "ตั้งค่าที่ควรแก้ได้เกือบหมด", color = new Color(0.4f, 0.8f, 0.4f) },
    };

    public static Badge Get(string id) => All.First(b => b.id == id);

    /// <summary>
    /// Gives a badge once, silently: a toast right after a choice would tell the player it was the right one.
    /// The badges are revealed on the ending screen.
    /// </summary>
    public static void Award(string id)
    {
        if (GameSession.HasBadge(id)) return;
        GameSession.SetFlag("badge:" + id);
    }
}
