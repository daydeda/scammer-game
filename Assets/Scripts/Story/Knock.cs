using System;
using UnityEngine;

/// <summary>
/// One message that "knocks" on the phone in the evening (GAME_DESIGN.md v3, "the evening clock").
/// The player can spend minutes checking it (look at the profile, ask a question, call someone, take a screenshot)
/// before answering, but the evening is short: whatever is still open at bedtime gets its <see cref="ignored"/> effect.
/// Nothing on screen says which answer is right; the effects are flags and Circle changes that later days read.
///
/// Lines use a tiny markup so the copy stays readable as data:
///   "text"          a message from the other person
///   "> text"        the player's own message
///   "· text"        a small grey note in the middle of the chat (a profile detail, "บันทึกภาพหน้าจอแล้ว")
///   "name: text"    in a group chat, a message from that member (only when <see cref="group"/> is true)
/// </summary>
public class Knock
{
    public string id;
    public string from;
    public string status = "ออนไลน์";
    public string app = "VoxChat";
    public string preview;
    public Color fill = Look.Hex("4A4F57"), ink = Look.Hex("E8EAED");
    public bool group;

    /// <summary>Whether this knock comes tonight at all (null = always).</summary>
    public Func<bool> when;

    public string[] lines;
    public Check[] checks = new Check[0];
    public Choice[] choices = new Choice[0];

    /// <summary>Adds the "take a screenshot" check (2 minutes). Choices can then ask whether it was taken.</summary>
    public bool capturable = true;

    /// <summary>What happens if bedtime comes before the player answers (often nothing visible tonight).</summary>
    public Action ignored;

    public bool Checked(string key) => GameSession.HasFlag("k:" + id + ":" + key);
}

/// <summary>Something the player can do to learn more before answering. It costs evening minutes.</summary>
public class Check
{
    public string key, label;
    public int minutes;
    public string[] lines;

    /// <summary>If set, the check is a voice call to this person (lines are what they say).</summary>
    public string call;
    public Color callFill = Look.Hex("B8C4D6"), callInk = Look.Hex("2F3B52");

    /// <summary>A notebook sign the player has now seen (optional).</summary>
    public string sign;

    public Action effect;
    public Func<bool> available;
}

/// <summary>An answer. It closes the knock. <see cref="send"/> null = an action (block, put down…), nothing is sent.</summary>
public class Choice
{
    public string label, send;
    public int minutes = 1;
    public string[] lines;
    public Action effect;
    public Func<bool> available;

    /// <summary>A knock that comes straight after this answer (e.g. the "support" account the message pointed to).</summary>
    public Func<Knock> next;
}
