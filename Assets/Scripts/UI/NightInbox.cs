using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// The evening clock (GAME_DESIGN.md v3). Messages knock on the phone one after another. Checking one costs minutes
/// (shown on each button), answering costs a minute or two, and bedtime doesn't move: the player can't check
/// everything, so they choose what to look into. A knock can be left for later once; whatever is still open at
/// bedtime gets its "ignored" effect, which, like every other effect, only shows on later days.
/// The clock only moves when the player acts: it is never a countdown during a decision.
/// </summary>
public static class NightInbox
{
    /// <summary>Minutes since midnight while an evening runs.</summary>
    public static int Now { get; private set; }
    public static int Bedtime { get; private set; }
    public static int Left => Mathf.Max(0, Bedtime - Now);

    /// <summary>The knocks that bedtime closed tonight, by id.</summary>
    public static readonly List<string> Missed = new List<string>();

    public static string Clock(int minutes) => (minutes / 60 % 24).ToString("00") + ":" + (minutes % 60).ToString("00");

    public static IEnumerator Run(List<Knock> knocks, int start, int bedtime)
    {
        var phone = PhoneUI.Get();
        Now = start;
        Bedtime = bedtime;
        Missed.Clear();

        var queue = knocks.Where(k => k.when == null || k.when()).ToList();
        var deferred = new HashSet<Knock>();
        var open = new List<Knock>(queue);

        while (queue.Count > 0 && Now < Bedtime)
        {
            var knock = queue[0];
            queue.RemoveAt(0);
            bool again = deferred.Contains(knock);
            bool canDefer = !again && queue.Count > 0;
            bool resolved = false;
            Knock follow = null;
            yield return Handle(phone, knock, again, canDefer, r => resolved = r, k => follow = k);
            if (resolved) open.Remove(knock);
            else if (Now < Bedtime) { deferred.Add(knock); queue.Add(knock); }
            if (follow != null) { queue.Insert(0, follow); open.Add(follow); }
        }

        if (phone.IsOpen) yield return phone.Close();

        // Bedtime: what wasn't answered stays unanswered. Nobody says whether that was good.
        if (open.Count > 0)
        {
            yield return Hud.Instance.Say("แม่", Clock(Bedtime) + " แล้ว ปิดไฟนอนได้แล้วลูก");
            foreach (var knock in open)
            {
                Missed.Add(knock.id);
                GameSession.SetFlag("k:" + knock.id + ":missed");
                GameSession.Log("ไม่ได้ตอบ: " + knock.from);
                knock.ignored?.Invoke();
            }
        }
    }

    /// <summary>The line under the chat name: the clock and how long is left (the knock's own status goes in the first note).</summary>
    static string Status(Knock knock) => Clock(Now) + "  ·  อีก " + Left + " นาทีต้องนอน";

    static IEnumerator Handle(PhoneUI phone, Knock knock, bool again, bool canDefer, System.Action<bool> done, System.Action<Knock> follow)
    {
        yield return phone.Banner(knock.app, knock.from, again ? "ยังรอคำตอบอยู่" : knock.preview, 1.6f);
        yield return phone.Open(knock.from, Status(knock), knock.fill, knock.ink, true, knock.group);
        phone.Stamp(knock.app + "  ·  " + knock.status);
        foreach (var line in knock.lines) yield return Play(phone, line, knock.group);
        if (again) phone.Stamp("ยังไม่ได้ตอบ");

        var used = new HashSet<string>();
        while (true)
        {
            var checks = new List<Check>();
            if (knock.capturable && !knock.Checked("shot"))
                checks.Add(new Check { key = "shot", label = "แคปหน้าจอ", minutes = 2, lines = new[] { "· บันทึกภาพหน้าจอแล้ว" }, effect = () => GameSession.SetFlag("evidence") });
            foreach (var check in knock.checks)
                if (!used.Contains(check.key) && (check.available == null || check.available()) && check.minutes <= Left) checks.Add(check);
            var choices = knock.choices.Where(c => (c.available == null || c.available()) && c.minutes <= Mathf.Max(Left, 1)).ToList();

            var options = new List<Opt>();
            foreach (var check in checks) options.Add(Opt.Act(check.label + "  ·  " + check.minutes + " นาที"));
            foreach (var choice in choices)
            {
                string label = choice.minutes >= 5 ? choice.label + "  ·  " + choice.minutes + " นาที" : choice.label;
                options.Add(choice.send != null ? Opt.Say(label, choice.send) : Opt.Act(label));
            }
            if (canDefer) options.Add(Opt.Act("ไว้ค่อยตอบ"));

            yield return phone.Reply(options.ToArray());
            int picked = phone.Picked;

            if (picked < checks.Count)
            {
                var check = checks[picked];
                used.Add(check.key);
                Advance(phone, knock, check.minutes);
                GameSession.SetFlag("k:" + knock.id + ":" + check.key);
                if (check.sign != null) GameSession.SpotSign(check.sign);
                check.effect?.Invoke();
                if (check.call != null)
                {
                    yield return phone.Call(check.call, check.callFill, check.callInk, check.lines);
                    phone.Stamp("โทรหา " + check.call + "  ·  " + check.minutes + " นาที");
                }
                else
                    foreach (var line in check.lines) yield return Play(phone, line, knock.group);
                if (Left <= 0) { done(false); yield break; }
                continue;
            }
            picked -= checks.Count;
            if (picked < choices.Count)
            {
                var choice = choices[picked];
                Advance(phone, knock, choice.minutes);
                GameSession.SetFlag("k:" + knock.id + ":answered");
                choice.effect?.Invoke();
                if (choice.lines != null)
                    foreach (var line in choice.lines) yield return Play(phone, line, knock.group);
                yield return new WaitForSecondsRealtime(0.4f);
                if (choice.next != null) follow(choice.next());
                done(true);
                yield break;
            }
            // Left for later.
            phone.Stamp("ไว้ค่อยตอบ");
            yield return new WaitForSecondsRealtime(0.3f);
            done(false);
            yield break;
        }
    }

    static void Advance(PhoneUI phone, Knock knock, int minutes)
    {
        Now = Mathf.Min(Bedtime, Now + minutes);
        phone.SetStatus(Status(knock));
    }

    static IEnumerator Play(PhoneUI phone, string line, bool group)
    {
        if (string.IsNullOrEmpty(line)) yield break;
        if (line.StartsWith("· ")) { phone.Stamp(line.Substring(2)); yield return new WaitForSecondsRealtime(0.35f); yield break; }
        if (line.StartsWith("> ")) { yield return phone.Out(line.Substring(2)); yield break; }
        if (group)
        {
            int colon = line.IndexOf(": ");
            if (colon > 0 && colon < 20) { yield return phone.From(line.Substring(0, colon), line.Substring(colon + 2)); yield break; }
        }
        yield return phone.In(line);
    }
}
