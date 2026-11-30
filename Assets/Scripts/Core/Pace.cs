using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// How long a line of dialogue stays up. Lines go on by themselves after a reading time worked out from their
/// length, so the player never has to click "next" to keep a conversation going; a tap (or E / Space) still
/// skips ahead. The speed is a setting (Main menu → Settings), and "manual" brings back tap-to-continue.
/// </summary>
public static class Pace
{
    const string Key = "textSpeed";
    public static readonly string[] Names = { "ช้า", "ปกติ", "เร็ว", "กดเอง" };
    static readonly float[] Factors = { 1.45f, 1f, 0.7f, 0f };

    /// <summary>0 slow, 1 normal, 2 fast, 3 manual (wait for a tap).</summary>
    public static int Speed
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(Key, 1), 0, Names.Length - 1);
        set => PlayerPrefs.SetInt(Key, Mathf.Clamp(value, 0, Names.Length - 1));
    }

    public static bool Manual => Speed == 3;

    /// <summary>
    /// Reading time for a line: about 12 Thai characters a second, plus a moment to look up.
    /// (v3: slowed from ~15/s after "too fast"; 13–15-year-olds reading Thai on a screen need the extra beat.)
    /// </summary>
    public static float Seconds(string line)
    {
        int length = string.IsNullOrEmpty(line) ? 0 : line.Length;
        return Mathf.Clamp(1.4f + length * 0.08f, 1.6f, 8f) * Factors[Speed];
    }

    /// <summary>
    /// Waits for the reading time of <paramref name="line"/> or a tap, whichever comes first.
    /// <paramref name="progress"/> gets the time left (1 → 0) each frame, for a draining bar; it stays at 1 in manual mode.
    /// </summary>
    public static IEnumerator Wait(string line, Func<bool> tapped, Action<float> progress = null)
    {
        float total = Seconds(line);
        for (float t = 0f; ; t += Time.unscaledDeltaTime)
        {
            if (tapped()) break;
            if (!Manual && t >= total) break;
            progress?.Invoke(Manual ? 1f : 1f - t / total);
            yield return null;
        }
        progress?.Invoke(0f);
    }
}
