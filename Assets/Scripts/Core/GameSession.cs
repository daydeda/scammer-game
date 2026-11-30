using System.Collections.Generic;

/// <summary>The four sides of the Digital Profile shown at the end of the game.</summary>
public enum ProfileAxis { AccountSecurity, Privacy, OnlineInteraction, SpendingControl }

/// <summary>One choice that moved a Digital Profile axis, kept so the ending can show why.</summary>
[System.Serializable]
public class Decision
{
    public int chapter;
    public ProfileAxis axis;
    public int change;
    public string note;
}

/// <summary>
/// Carries the player's choices between scenes so later chapters can turn them into consequences.
/// </summary>
public static partial class GameSession
{
    /// <summary>Set when the player posts their profile; null before that.</summary>
    public static PlayerProfile Profile { get; set; }

    /// <summary>Which character model the player picked in the bedroom (index into PlayerMotor's models).</summary>
    public static int Character { get; set; }

    /// <summary>Chapter 2: the player typed their password into the fake skin giveaway page.</summary>
    public static bool AccountStolen { get; set; }

    /// <summary>Chapter 2 aftermath: how many friends got the scam link from the stolen account.</summary>
    public static int ScamSpreadTo { get; set; }

    /// <summary>Chapter 2 aftermath: the player warned their friends not to click the link.</summary>
    public static bool WarnedFriends { get; set; }

    /// <summary>Chapter 3: baht taken from the player's savings by the fake delivery-fee page (0 if none).</summary>
    public static int ScamMoneyLost { get; set; }

    /// <summary>Chapter 3: the player told a parent what happened (asked Mom, or told her during the aftermath).</summary>
    public static bool ToldParent { get; set; }

    /// <summary>
    /// Set before loading a 3D scene that has more than one chapter in it (e.g. 3 = the bedroom on the evening of
    /// Chapter 3). 0 means start the scene from its beginning. The scene's director clears it once read.
    /// </summary>
    public static int ResumeChapter { get; set; }

    public static List<Decision> Decisions { get; } = new List<Decision>();

    public static void Record(int chapter, ProfileAxis axis, int change, string note)
    {
        Decisions.Add(new Decision { chapter = chapter, axis = axis, change = change, note = note });
    }

    public static int Score(ProfileAxis axis)
    {
        int total = 0;
        foreach (var decision in Decisions)
            if (decision.axis == axis) total += decision.change;
        return total;
    }

    /// <summary>Clears an earlier attempt's choices for a chapter, so replaying it doesn't count twice.</summary>
    public static void ForgetChapter(int chapter)
    {
        Decisions.RemoveAll(d => d.chapter == chapter);
    }

    public static string AxisName(ProfileAxis axis) => axis switch
    {
        ProfileAxis.AccountSecurity => "ความปลอดภัยของบัญชี",
        ProfileAxis.Privacy => "ความเป็นส่วนตัว",
        ProfileAxis.OnlineInteraction => "การปฏิสัมพันธ์ออนไลน์",
        _ => "การควบคุมการใช้จ่าย",
    };
}
