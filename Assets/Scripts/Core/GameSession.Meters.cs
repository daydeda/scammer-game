using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class FollowerEvent { public int day; public int amount; public string note; }

/// <summary>
/// The numbers the player can watch move (shown by <see cref="MeterHud"/>), all worked out from what happened so far:
/// - Followers: the temptation. Sharing more makes it jump at once; the cost only arrives days later.
/// - Savings: pocket money, plus money the player was paid (a "job", a favour), minus what they spent. Frozen at 0 once
///   the bank freezes an account that was lent out (v3: the mule-account thread).
/// (The v2 "Shield" is still computed for old code paths but no longer shown: it told the player which answer was right.)
/// - Friends: how many people the player let into their circle.
/// Nothing here punishes a choice on the spot; it just makes the trade visible.
/// </summary>
public static partial class GameSession
{
    public const int StartingSavings = 350;

    public static List<FollowerEvent> FollowerEvents { get; } = new List<FollowerEvent>();

    public static int Followers => 3 + FollowerEvents.Sum(e => e.amount);

    public static void GainFollowers(int amount, string note)
    {
        FollowerEvents.Add(new FollowerEvent { day = Day, amount = amount, note = note });
    }

    /// <summary>0..100. Every protective decision adds to it; nothing takes it away.</summary>
    public static int Shield => Mathf.Clamp(Decisions.Where(d => d.change > 0).Sum(d => d.change) * 7, 0, 100);

    /// <summary>Money paid to the player (positive). Kept apart from <see cref="Spent"/> so the shop totals stay honest.</summary>
    public static List<FollowerEvent> MoneyEvents { get; } = new List<FollowerEvent>();
    public static int Earned => MoneyEvents.Sum(e => e.amount);

    public static void Earn(int baht, string note)
    {
        MoneyEvents.Add(new FollowerEvent { day = Day, amount = baht, note = note });
    }

    /// <summary>The bank froze the account (it was used to pass on someone else's money).</summary>
    public static bool Frozen => HasFlag("frozen");

    public static int Savings => Frozen ? 0 : Mathf.Max(0, StartingSavings - Spent + Earned);

    public static int Friends => CircleEvents.Select(e => e.name).Distinct().Count(n => Status(n) == CircleStatus.Accepted);

    // ---- Clues (the week-long mystery) and badges: kept as flags so they save and replay with the days ----

    public static bool HasClue(string id) => HasFlag("clue:" + id);
    public static int ClueCount => Flags.Count(f => f.key.StartsWith("clue:"));
    public static bool HasBadge(string id) => HasFlag("badge:" + id);
    public static int BadgeCount => Flags.Count(f => f.key.StartsWith("badge:"));

    // ---- What changed today, for the end-of-day summary ----

    public static int DayStartFollowers, DayStartShield, DayStartSavings, DayStartFriends, DayStartClues;

    public static void MarkDayStart()
    {
        DayStartFollowers = Followers;
        DayStartShield = Shield;
        DayStartSavings = Savings;
        DayStartFriends = Friends;
        DayStartClues = ClueCount;
    }
}
