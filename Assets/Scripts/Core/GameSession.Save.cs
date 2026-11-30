using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Saving. The game keeps one snapshot per day, taken as that day begins, so the menu can continue from the
/// latest day or replay any day already reached (the snapshot holds everything that happened before it).
/// Stored in PlayerPrefs as JSON.
/// </summary>
public static partial class GameSession
{
    const string Prefix = "safequest.day.";
    const string LatestKey = "safequest.latest";

    [System.Serializable]
    class Snapshot
    {
        public int day;
        public string part;
        public int character;
        public bool hasProfile;
        public PlayerProfile profile;
        public int skinsLost, spent;
        public List<Decision> decisions = new List<Decision>();
        public List<CircleEvent> circle = new List<CircleEvent>();
        public List<Pin> pins = new List<Pin>();
        public List<Pin> unpinned = new List<Pin>();
        public List<SignEvent> signs = new List<SignEvent>();
        public List<LogLine> log = new List<LogLine>();
        public List<FlagEvent> flags = new List<FlagEvent>();
        public List<int> spentDays = new List<int>();
        public List<int> spentAmounts = new List<int>();
        public List<FollowerEvent> followers = new List<FollowerEvent>();
        public List<FollowerEvent> money = new List<FollowerEvent>();
    }

    /// <summary>The last day reached (0 = no saved game).</summary>
    public static int LatestSavedDay => PlayerPrefs.GetInt(LatestKey, 0);

    public static bool HasSave(int day) => PlayerPrefs.HasKey(Prefix + day);

    /// <summary>Stores the state at the start of today. Called as each morning begins.</summary>
    public static void SaveDayStart()
    {
        if (Day < 1) return;
        var s = new Snapshot
        {
            day = Day,
            part = "morning",
            character = Character,
            hasProfile = Profile != null,
            profile = Profile,
            skinsLost = SkinsLost,
            spent = Spent,
            decisions = Decisions.ToList(),
            circle = CircleEvents.ToList(),
            pins = Pins.ToList(),
            unpinned = Unpinned.ToList(),
            signs = SignEvents.ToList(),
            log = DayLog.ToList(),
            flags = Flags.ToList(),
            spentDays = SpentByDay.Keys.ToList(),
            spentAmounts = SpentByDay.Values.ToList(),
            followers = FollowerEvents.ToList(),
            money = MoneyEvents.ToList(),
        };
        PlayerPrefs.SetString(Prefix + Day, JsonUtility.ToJson(s));
        // Reaching a day again from an earlier one replaces what came after it.
        for (int d = Day + 1; d <= 7; d++) PlayerPrefs.DeleteKey(Prefix + d);
        PlayerPrefs.SetInt(LatestKey, Day);
        PlayerPrefs.Save();
    }

    /// <summary>Restores the snapshot of the start of <paramref name="day"/>. Returns false if there is none.</summary>
    public static bool LoadDay(int day)
    {
        if (!HasSave(day)) return false;
        var s = JsonUtility.FromJson<Snapshot>(PlayerPrefs.GetString(Prefix + day));
        NewGame();
        Day = s.day;
        Part = "morning";
        Character = s.character;
        Profile = s.hasProfile ? s.profile : null;
        SkinsLost = s.skinsLost;
        Spent = s.spent;
        Decisions.AddRange(s.decisions);
        CircleEvents.AddRange(s.circle);
        Pins.AddRange(s.pins);
        Unpinned.AddRange(s.unpinned);
        SignEvents.AddRange(s.signs);
        DayLog.AddRange(s.log);
        Flags.AddRange(s.flags);
        if (s.followers != null) FollowerEvents.AddRange(s.followers);
        if (s.money != null) MoneyEvents.AddRange(s.money);
        for (int i = 0; i < s.spentDays.Count && i < s.spentAmounts.Count; i++) SpentByDay[s.spentDays[i]] = s.spentAmounts[i];
        return true;
    }

    public static void DeleteSaves()
    {
        for (int d = 1; d <= 7; d++) PlayerPrefs.DeleteKey(Prefix + d);
        PlayerPrefs.DeleteKey(LatestKey);
        PlayerPrefs.Save();
    }
}
