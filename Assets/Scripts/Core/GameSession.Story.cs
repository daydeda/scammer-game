using System.Collections.Generic;
using System.Linq;

public enum CircleStatus { Accepted, Declined, Blocked }
public enum SignKind { Learned, Spotted, Missed }

/// <summary>Someone the player let in (or not). Trust moves with what the player did; later days read it.</summary>
[System.Serializable]
public class CircleEvent { public string name; public CircleStatus status; public int trust; public int day; }

/// <summary>One thing the player revealed. It is pinned to the footprint board in the bedroom.</summary>
[System.Serializable]
public class Pin { public string kind; public string text; public int day; public int removedDay; }

[System.Serializable]
public class SignEvent { public string id; public SignKind kind; public int day; }
[System.Serializable]
public class LogLine { public int day; public string text; }
[System.Serializable]
public class FlagEvent { public string key; public int day; }

/// <summary>
/// The connected 7-day story (GAME_DESIGN.md). Everything is kept as events tagged with the day they happened,
/// so replaying a day can remove exactly that day's effects (<see cref="ResetFrom"/>).
/// </summary>
public static partial class GameSession
{
    /// <summary>1..7. 0 means no game has started yet.</summary>
    public static int Day { get; set; }

    /// <summary>Where in the day the next scene starts: "morning", "world" or "night".</summary>
    public static string Part { get; set; } = "morning";

    public static List<CircleEvent> CircleEvents { get; } = new List<CircleEvent>();
    public static List<Pin> Pins { get; } = new List<Pin>();
    /// <summary>Pins the player took down on Day 7 (kept so replaying a day can put them back).</summary>
    public static List<Pin> Unpinned { get; } = new List<Pin>();

    /// <summary>Baht spent on loot boxes and offers (Spending Control).</summary>
    public static int Spent { get; set; }
    public static List<SignEvent> SignEvents { get; } = new List<SignEvent>();
    public static List<LogLine> DayLog { get; } = new List<LogLine>();
    public static List<FlagEvent> Flags { get; } = new List<FlagEvent>();

    /// <summary>Skins taken from the player's inventory while their account was stolen (Day 2).</summary>
    public static int SkinsLost { get; set; }

    public static void NewGame()
    {
        Profile = null;
        AccountStolen = false;
        ScamSpreadTo = 0;
        WarnedFriends = false;
        ScamMoneyLost = 0;
        ToldParent = false;
        ResumeChapter = 0;
        Decisions.Clear();
        CircleEvents.Clear();
        Pins.Clear();
        Unpinned.Clear();
        Spent = 0;
        SpentByDay.Clear();
        SignEvents.Clear();
        DayLog.Clear();
        Flags.Clear();
        FollowerEvents.Clear();
        MoneyEvents.Clear();
        SkinsLost = 0;
        Day = 1;
        Part = "morning";
    }

    /// <summary>Removes everything that happened on <paramref name="day"/> or later, so that day can be played again.</summary>
    public static void ResetFrom(int day)
    {
        Decisions.RemoveAll(d => d.chapter >= day);
        CircleEvents.RemoveAll(e => e.day >= day);
        foreach (var pin in Unpinned.Where(p => p.removedDay >= day).ToList())
        {
            pin.removedDay = 0;
            Unpinned.Remove(pin);
            Pins.Add(pin);
        }
        Pins.RemoveAll(p => p.day >= day);
        Unpinned.RemoveAll(p => p.day >= day);
        foreach (var d in SpentByDay.Keys.Where(k => k >= day).ToList()) SpentByDay.Remove(d);
        Spent = SpentByDay.Values.Sum();
        SignEvents.RemoveAll(s => s.day >= day);
        DayLog.RemoveAll(l => l.day >= day);
        Flags.RemoveAll(f => f.day >= day);
        FollowerEvents.RemoveAll(e => e.day >= day);
        MoneyEvents.RemoveAll(e => e.day >= day);
        if (day <= 2) SkinsLost = 0;
        Day = day;
        Part = "morning";
    }

    // ---- Circle ----

    public static void Meet(string name, CircleStatus status, int trustChange)
    {
        CircleEvents.Add(new CircleEvent { name = name, status = status, trust = trustChange, day = Day });
    }

    public static bool InCircle(string name) => Status(name) == CircleStatus.Accepted;

    public static CircleStatus? Status(string name)
    {
        for (int i = CircleEvents.Count - 1; i >= 0; i--)
            if (CircleEvents[i].name == name) return CircleEvents[i].status;
        return null;
    }

    public static int Trust(string name) => CircleEvents.Where(e => e.name == name).Sum(e => e.trust);

    /// <summary>Changes how much someone trusts the player without changing whether they're in the Circle.</summary>
    public static void Nudge(string name, int trustChange)
    {
        Meet(name, Status(name) ?? CircleStatus.Declined, trustChange);
    }

    public static List<string> CircleNames() => CircleEvents.Select(e => e.name).Distinct().ToList();

    // ---- Footprint board ----

    public static void AddPin(string kind, string text)
    {
        if (Pins.Any(p => p.kind == kind)) return;
        Pins.Add(new Pin { kind = kind, text = text, day = Day });
    }

    public static bool HasPin(string kind) => Pins.Any(p => p.kind == kind);

    /// <summary>Takes a pin off the board (Day 7: fixing a setting removes what it exposed). Returns true if it was there.</summary>
    public static bool Unpin(string kind)
    {
        var pin = Pins.FirstOrDefault(p => p.kind == kind);
        if (pin == null) return false;
        Pins.Remove(pin);
        pin.removedDay = Day;
        Unpinned.Add(pin);
        return true;
    }

    // ---- Money ----

    public static Dictionary<int, int> SpentByDay { get; } = new Dictionary<int, int>();

    public static void Spend(int baht)
    {
        Spent += baht;
        SpentByDay[Day] = (SpentByDay.TryGetValue(Day, out var v) ? v : 0) + baht;
    }

    // ---- Notebook ----

    public static bool Knows(string sign) => SignEvents.Any(s => s.id == sign && s.kind == SignKind.Learned);

    public static void LearnSign(string sign)
    {
        if (!Knows(sign)) SignEvents.Add(new SignEvent { id = sign, kind = SignKind.Learned, day = Day });
    }

    /// <summary>The player noticed a red flag. Returns true when it was not in the notebook yet.</summary>
    public static bool SpotSign(string sign)
    {
        bool isNew = !Knows(sign);
        LearnSign(sign);
        if (!SignEvents.Any(s => s.id == sign && s.kind == SignKind.Spotted && s.day == Day))
            SignEvents.Add(new SignEvent { id = sign, kind = SignKind.Spotted, day = Day });
        return isNew;
    }

    public static void MissSign(string sign)
    {
        if (!SignEvents.Any(s => s.id == sign && s.day == Day && s.kind != SignKind.Learned))
            SignEvents.Add(new SignEvent { id = sign, kind = SignKind.Missed, day = Day });
    }

    public static List<string> SignsOnDay(int day, SignKind kind) =>
        SignEvents.Where(s => s.day == day && s.kind == kind).Select(s => s.id).Distinct().ToList();

    public static List<string> LearnedSigns() =>
        SignEvents.Where(s => s.kind == SignKind.Learned).Select(s => s.id).Distinct().ToList();

    // ---- Flags and log ----

    public static void SetFlag(string key)
    {
        if (!HasFlag(key)) Flags.Add(new FlagEvent { key = key, day = Day });
    }

    public static bool HasFlag(string key) => Flags.Any(f => f.key == key);

    public static void Log(string text) => DayLog.Add(new LogLine { day = Day, text = text });

    /// <summary>Convenience: a decision recorded under today's number.</summary>
    public static void Score(ProfileAxis axis, int change, string note) => Record(Day, axis, change, note);
}
