using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Online life, as an avatar in third person. Things happen the way they would in a real game: friends talk in
/// bubbles over their heads, strangers walk up with friend requests, a link opens a browser, and messages from
/// friends arrive on the phone next to the computer. Nobody explains the lesson; it comes back at night through
/// the class group chat and the diary (see Story).
/// Day 1: pick a look, meet Mint and ภูมิ, three friend requests. Day 2: a free-skin link, ภูมิ wants to borrow
/// the account, and "Mint" asks for a code while the real Mint is away.
/// </summary>
public partial class NovaWorldDirector : MonoBehaviour
{
    static readonly int WaveId = Animator.StringToHash("Wave");
    static readonly int SpeedId = Animator.StringToHash("Speed");
    static readonly string[] Skins = { "ดาบเพลิงม่วง", "ปีกนางฟ้า", "หมวกโจรสลัด", "ชุดนินจาทอง", "สัตว์เลี้ยงมังกร" };

    [SerializeField] PlayerMotor player;
    [SerializeField] OrbitCamera cameraRig;
    [SerializeField] Transform pickerView;
    [SerializeField] Text playerNameTag;
    [SerializeField] Interactable mint;
    [SerializeField] Transform mintBody;
    [SerializeField] Transform phumBody;
    [SerializeField] Transform fonBody;
    [SerializeField] Transform kaiBody;
    [SerializeField] Transform adminBody;
    [SerializeField] Transform eventBody;
    [SerializeField] Transform zeroxBody;
    [SerializeField] string bedroomSceneName = "Bedroom";

    GameUI ui;
    PhoneUI phone;
    int side;

    IEnumerator Start()
    {
        var hud = Hud.Instance;
        mint.enabled = false;
        if (GameSession.Day == 0) GameSession.NewGame();
        MeterHud.Show(true);
        var profile = GameSession.Profile;
        playerNameTag.text = profile != null ? profile.DisplayName : Story.Nickname;
        ui = GameUI.Get();
        phone = PhoneUI.Get();

        Atmosphere.Apply(GameSession.Day == 5 ? TimeOfDay.Evening : TimeOfDay.Afternoon);
        if (zeroxBody != null && GameSession.Day >= 3)
        {
            var capsule = zeroxBody.GetComponent<CapsuleCollider>();
            if (capsule != null) Destroy(capsule); // he walks right up to the player
            zeroxBody.gameObject.SetActive(false);
        }
        yield return hud.FadeTo(0f, 1f);
        switch (GameSession.Day)
        {
            case 1: yield return DayOne(hud); break;
            case 2: yield return DayTwo(hud); break;
            case 3: yield return DayThree(hud); break;
            default: yield return DayFive(hud); break;
        }

        GameSession.Part = "night";
        yield return new WaitForSeconds(0.8f);
        yield return hud.FadeTo(1f, 1f, "ออกจากเกม");
        SceneManager.LoadScene(bedroomSceneName);
    }

    // ---- Day 1 ----

    IEnumerator DayOne(Hud hud)
    {
        cameraRig.Focus(pickerView);
        yield return hud.PickCharacter(player);
        cameraRig.Release();

        hud.SetObjective("ไปหามิ้นท์ที่น้ำพุ");
        yield return mint.WaitForUse();
        hud.SetObjective(null);
        FaceFriends();
        Wave(mintBody);

        yield return ui.Say(mintBody, "มิ้นท์", "มาแล้ว! นี่ภูมิ ห้องเราเอง");
        yield return GameSession.Pins.Exists(p => p.kind == "name")
            ? ui.Say(phumBody, "ภูมิ", "หวัดดี… เดี๋ยวนะ ทำไมบนหัวแกเป็นชื่อจริงอะ 555")
            : ui.Say(phumBody, "ภูมิ", "หวัดดี เลเวล 1 เลยหรอ 555");
        yield return TownTour(hud);
        yield return ui.Say(mintBody, "มิ้นท์", "เดี๋ยวคนก็แอดมาเยอะ ช่วงนี้บอทเยอะด้วย");

        // Three players come up one after another.
        yield return Approach(fonBody);
        yield return ui.Request(fonBody, Story.Fon);
        if (ui.Picked == 0)
        {
            GameSession.Meet("ฝน", CircleStatus.Accepted, 1);
            GameSession.Score(ProfileAxis.OnlineInteraction, 1, "รับเพื่อนร่วมห้องที่มีเพื่อนร่วมกัน");
            yield return ui.Say(fonBody, "Fon_2/3", "เย้ ขอบคุณ!");
        }
        else
        {
            GameSession.Meet("ฝน", ui.Picked == 2 ? CircleStatus.Blocked : CircleStatus.Declined, -1);
            yield return ui.Say(fonBody, "Fon_2/3", "อ้าว…");
        }
        StartCoroutine(Leave(fonBody));

        yield return Approach(kaiBody);
        yield return ui.Request(kaiBody, Story.Kai);
        Notice(ui.ViewedProfile, "newAcct");
        GameSession.Meet("Kai", ui.Picked == 0 ? CircleStatus.Accepted : ui.Picked == 2 ? CircleStatus.Blocked : CircleStatus.Declined, 0);
        yield return ui.Say(kaiBody, "Kai_Gamer", ui.Picked == 0 ? "ขอบใจ ไว้ลงดันด้วยกัน" : "โอเค ๆ");
        StartCoroutine(Leave(kaiBody));

        yield return Approach(adminBody);
        yield return ui.Request(adminBody, Story.Admin);
        Notice(ui.ViewedProfile, "oddName");
        GameSession.SpotSign("otp"); // the note asks for a password in plain sight
        if (ui.Picked == 0)
        {
            GameSession.Meet("NovaW0rld_Admin", CircleStatus.Accepted, -2);
            GameSession.Score(ProfileAxis.AccountSecurity, -1, "รับบัญชีปลอมที่อ้างว่าเป็นแอดมิน");
            yield return ui.Say(adminBody, "NovaW0rld_Admin", "ขอบคุณครับ ส่งรหัสผ่านมาทางแชตได้เลยนะครับ");
            StartCoroutine(Leave(adminBody));
            yield return ui.Say(mintBody, "มิ้นท์", "เห้ย นั่นเลข 0 ป่ะ NovaW0rld อะ");
        }
        else
        {
            GameSession.Meet("NovaW0rld_Admin", ui.Picked == 2 ? CircleStatus.Blocked : CircleStatus.Declined, 0);
            GameSession.Score(ProfileAxis.AccountSecurity, 1, ui.Picked == 2 ? "บล็อกบัญชีปลอม" : "ไม่รับบัญชีปลอม");
            if (ui.Picked == 2) ui.Toast("บล็อกและรายงาน NovaW0rld_Admin แล้ว");
            StartCoroutine(Leave(adminBody));
        }

        yield return new WaitForSeconds(0.6f);
        yield return ui.Say(mintBody, "มิ้นท์", "ดึกละ เดี๋ยวแม่บ่น ไปก่อนนะ พรุ่งนี้มีอีเวนต์!");
    }

    /// <summary>Signs the player could have seen on a profile: seen if they opened it, missed if not.</summary>
    static void Notice(bool viewed, string sign)
    {
        if (viewed) GameSession.SpotSign(sign);
        else GameSession.MissSign(sign);
    }

    // ---- Day 2 ----

    IEnumerator DayTwo(Hud hud)
    {
        // Monday night's SMS: whoever got the password from the "appeal" page was already waiting.
        if (GameSession.HasFlag("smsLogin") && !GameSession.HasFlag("stolen"))
        {
            yield return new WaitForSeconds(1f);
            yield return ui.Modal("คุณออกจากระบบแล้ว", "บัญชีนี้เข้าสู่ระบบจากอุปกรณ์อื่นเมื่อคืน 02:14", false, "ตกลง");
            yield return Recover();
        }

        hud.SetObjective("ไปหามิ้นท์ที่น้ำพุ");
        yield return mint.WaitForUse();
        hud.SetObjective(null);
        FaceFriends();
        Wave(mintBody);

        yield return ui.Say(mintBody, "มิ้นท์", "อีเวนต์เริ่มแล้ว! คนเยอะมาก");
        yield return MeteorRace(hud);
        yield return ui.Say(phumBody, "ภูมิ", "แต่ดันอีเวนต์ เลเวลเราไม่ถึงอะ…");
        yield return ui.Say(mintBody, "มิ้นท์", "เราไปกินข้าวแป๊บนึงนะ เดี๋ยวมา");
        yield return Leave(mintBody);
        ui.Toast("Mint_07 ออฟไลน์");
        yield return new WaitForSeconds(1.2f);

        // 1. A stranger with a free-skin link.
        yield return Approach(eventBody);
        yield return ui.Offer(eventBody, Story.EventBot, Story.FakeLink);
        int offer = ui.Picked;
        if (offer == 0)
        {
            GameSession.SetFlag("eventOpened");
            GameSession.MissSign("urlOdd");
            StartCoroutine(Leave(eventBody));
            yield return ui.Browser(Story.FakeLink, GameSession.Profile != null ? GameSession.Profile.DisplayName : Story.Nickname);
            if (ui.Picked == 1)
            {
                GameSession.SetFlag("eventStolen");
                Sfx.Alarm();
                Juice.Flash(new Color(1f, 0.15f, 0.15f, 0.5f), 0.6f);
                GameSession.AddPin("password", "รหัสผ่านที่พิมพ์ในเว็บแจกสกิน");
                GameSession.Score(ProfileAxis.AccountSecurity, -3, "พิมพ์รหัสผ่านในหน้าเว็บปลอม");
                yield return Recover();
            }
            else
            {
                GameSession.Score(ProfileAxis.AccountSecurity, -1, "เปิดลิงก์ที่ไม่รู้จัก แต่ปิดทัน");
            }
        }
        else
        {
            GameSession.SpotSign("freebie");
            Badges.Award("nopanic");
            if (offer == 2)
            {
                GameSession.SetFlag("eventReported");
                GameSession.Score(ProfileAxis.AccountSecurity, 1, "รายงานบัญชีแจกสกินปลอม");
                ui.Toast("บล็อกและรายงาน NovaW0rld_Event แล้ว");
            }
            else GameSession.Score(ProfileAxis.AccountSecurity, 1, "ไม่กดลิงก์แจกสกิน");
            yield return Leave(eventBody);
        }

        // 2. ภูมิ, on the phone: can he borrow the account?
        yield return new WaitForSeconds(1f);
        yield return phone.Banner("Messenger", "ภูมิ", "นี่ ขอไรหน่อยดิ", 2.2f);
        yield return phone.Open("ภูมิ", "ออนไลน์", Look.PhumFill, Look.PhumInk);
        phone.Stamp("วันนี้ 19:12");
        yield return phone.In("นี่ ขอยืมไอดีแกหน่อยดิ");
        yield return phone.In("เลเวลเราไม่ถึง เข้าดันไม่ได้ 555");
        yield return phone.In("เดี๋ยวคืนพรุ่งนี้ สาบาน");
        yield return phone.Reply(Opt.Say("ได้ เดี๋ยวส่งรหัสให้"), Opt.Say("ไม่ให้อะ แต่เดี๋ยวพาลงดันเอง"), Opt.Say("ไม่ให้"));
        int phum = phone.Picked;
        if (phum == 0)
        {
            yield return phone.Out("รหัส khao2553 อย่าบอกใครนะ");
            yield return phone.In("ขอบใจ!! แกดีที่สุด");
            GameSession.SetFlag("lentAccount");
            GameSession.Meet("ภูมิ", CircleStatus.Accepted, 1);
            GameSession.AddPin("password2", "รหัสผ่านที่ให้ภูมิยืม");
            GameSession.Score(ProfileAxis.AccountSecurity, -2, "ให้เพื่อนยืมรหัสผ่าน");
        }
        else if (phum == 1)
        {
            yield return phone.In("จริงดิ งั้นสองทุ่มนะ");
            GameSession.SetFlag("phumKind");
            GameSession.Meet("ภูมิ", CircleStatus.Accepted, 2);
            GameSession.Score(ProfileAxis.AccountSecurity, 1, "ไม่ให้ยืมรหัส แต่ชวนเล่นด้วยกันแทน");
        }
        else
        {
            yield return phone.In("งก 555");
            GameSession.SetFlag("phumSnub");
            GameSession.Meet("ภูมิ", CircleStatus.Accepted, -1);
            GameSession.Score(ProfileAxis.AccountSecurity, 1, "ไม่ให้ยืมรหัสผ่าน");
        }
        yield return new WaitForSeconds(0.6f);
        yield return phone.Close();

        // 3. "Mint" (her account, not her) wants the code that just came by SMS.
        yield return new WaitForSeconds(1.2f);
        yield return MintAsks();

        yield return new WaitForSeconds(0.6f);
        yield return GameSession.HasFlag("lentAccount")
            ? ui.Say(phumBody, "ภูมิ", "ไอดีแกเลเวลสูงจริง 555 ขอบใจนะ")
            : ui.Say(phumBody, "ภูมิ", "ไปละ เดี๋ยวพรุ่งนี้เจอกัน");
    }

    IEnumerator MintAsks()
    {
        yield return phone.Banner("Messenger", "มิ้นท์", "ช่วยหน่อย ด่วนมาก!!", 2.2f);
        yield return phone.Open("มิ้นท์", "ออนไลน์", Look.MintFill, Look.MintInk);
        phone.Stamp("วันนี้ 19:20");
        yield return phone.In("ช่วยหน่อย ด่วนมาก!!");
        yield return phone.In("เดี๋ยวจะมีรหัส 6 ตัวส่งเข้าเบอร์แก");
        phone.Notify("ข้อความ", "NovaWorld", "รหัสยืนยันของคุณคือ 483920 ห้ามบอกรหัสนี้กับผู้ใด", 5f);
        yield return phone.In("เราใส่เบอร์แกผิดไป ส่งรหัสมาให้หน่อย");

        bool asked = false;
        while (true)
        {
            var options = asked
                ? new[] { Opt.Say("ส่งรหัสให้", "483920"), Opt.Act("โทรหามิ้นท์"), Opt.Act("ไม่ตอบ"), Opt.Act("บล็อก") }
                : new[] { Opt.Say("ส่งรหัสให้", "483920"), Opt.Say("มิ้นท์จริงป่ะ?", "นี่มิ้นท์จริงป่ะ เมื่อกี้บอกจะไปไหนนะ"), Opt.Act("โทรหามิ้นท์"), Opt.Act("ไม่ตอบ"), Opt.Act("บล็อก") };
            yield return phone.Reply(options);
            int picked = phone.Picked + (asked && phone.Picked >= 1 ? 1 : 0);

            if (picked == 1)
            {
                asked = true;
                GameSession.SpotSign("verify");
                yield return phone.In("อะไรของแก รีบส่งมาเหอะ!!");
                continue;
            }
            if (picked == 0)
            {
                yield return phone.In("ขอบใจ!!");
                GameSession.SetFlag("otpStolen");
                GameSession.MissSign("otp");
                GameSession.AddPin("otp", "รหัสยืนยันที่ส่งให้ “มิ้นท์”");
                GameSession.Score(ProfileAxis.AccountSecurity, -3, "ส่งรหัสยืนยันให้บัญชีที่แอบอ้างเป็นเพื่อน");
                yield return new WaitForSeconds(1f);
                yield return phone.Close();
                yield return Recover();
            }
            else if (picked == 2)
            {
                yield return phone.Call("มิ้นท์", Look.MintFill, Look.MintInk,
                    "ฮัลโหล? ห๊ะ เรากินข้าวอยู่ ไม่ได้ทักไปเลยนะ",
                    "ไอดีเราโดนแฮ็กแน่ ๆ เดี๋ยวรีบเปลี่ยนรหัสก่อน",
                    "ขอบใจที่โทรมานะ!");
                GameSession.SetFlag("mintWarned");
                GameSession.SpotSign("otp");
                GameSession.Meet("มิ้นท์", CircleStatus.Accepted, 2);
                GameSession.Score(ProfileAxis.AccountSecurity, 1, "โทรเช็กกับเพื่อนก่อนส่งรหัส");
                yield return phone.Close();
            }
            else if (picked == 3)
            {
                GameSession.SpotSign("otp");
                yield return phone.Close();
            }
            else
            {
                phone.Stamp("คุณบล็อก มิ้นท์ แล้ว");
                GameSession.SpotSign("otp");
                GameSession.Meet("มิ้นท์", CircleStatus.Blocked, -1);
                yield return new WaitForSeconds(1f);
                yield return phone.Close();
            }
            yield break;
        }
    }

    // ---- The account is stolen: logged out, items taken, then get it back ----

    int recoveries;

    IEnumerator Recover()
    {
        // A second or third theft in the same lesson gets the short version: no need to replay every screen.
        if (recoveries++ > 0)
        {
            phone.Notify("Nova World", "มีการเข้าสู่ระบบจากอุปกรณ์ใหม่", "Android · สมุทรปราการ · เมื่อสักครู่", 3f);
            yield return new WaitForSeconds(1f);
            bool quick = false;
            StartCoroutine(Drain(() => quick));
            yield return ui.Modal("ตั้งรหัสผ่านใหม่", "ส่งลิงก์ยืนยันไปที่อีเมลของคุณแล้ว ตั้งรหัสผ่านใหม่ได้เลย", true, "บันทึก");
            quick = true;
            ui.Toast("เปลี่ยนรหัสผ่านแล้ว อุปกรณ์อื่นถูกออกจากระบบ");
            yield break;
        }
        GameSession.SetFlag("stolen");
        phone.Notify("Nova World", "มีการเข้าสู่ระบบจากอุปกรณ์ใหม่", "Android · สมุทรปราการ · เมื่อสักครู่", 4f);
        yield return new WaitForSeconds(1.4f);

        bool stopped = false;
        StartCoroutine(Drain(() => stopped));
        while (true)
        {
            yield return ui.Modal("คุณออกจากระบบแล้ว", "บัญชีนี้ถูกเข้าสู่ระบบจากอุปกรณ์อื่น", false, "เข้าสู่ระบบ", "ลืมรหัสผ่าน?");
            if (ui.Picked == 1) break;
            ui.Toast("รหัสผ่านไม่ถูกต้อง", true);
        }
        yield return ui.Modal("ตั้งรหัสผ่านใหม่", "ส่งลิงก์ยืนยันไปที่อีเมลของคุณแล้ว ตั้งรหัสผ่านใหม่ได้เลย", true, "บันทึก");
        stopped = true;
        GameSession.SetFlag("recovered");
        GameSession.Score(ProfileAxis.AccountSecurity, 1, "เปลี่ยนรหัสผ่านหลังบัญชีถูกขโมย");
        ui.Toast("เปลี่ยนรหัสผ่านแล้ว อุปกรณ์อื่นถูกออกจากระบบ");

        yield return ui.Modal("เปิดการยืนยันสองขั้นตอน?", "ถ้ามีคนเข้าบัญชีจากเครื่องอื่น จะต้องใส่รหัสจากโทรศัพท์ของคุณด้วย", false, "เปิดใช้งาน", "ไว้ทีหลัง");
        if (ui.Picked == 0)
        {
            GameSession.SetFlag("twofa");
            GameSession.Score(ProfileAxis.AccountSecurity, 1, "เปิดการยืนยันสองขั้นตอน");
            ui.Toast("เปิดการยืนยันสองขั้นตอนแล้ว");
        }

        // Meanwhile the thief has been messaging the player's friends.
        yield return new WaitForSeconds(1f);
        yield return phone.Banner("Messenger", "ม.2/3 ห้องเรา", "ภูมิ: ใครได้ลิงก์สกินจากไอดีข้าวบ้าง", 2.2f);
        yield return phone.Open("ม.2/3 ห้องเรา", "34 คน", Look.GreyFill, Look.GreyInk, false, true);
        yield return phone.From("ภูมิ", "ใครได้ลิงก์สกินจากไอดีข้าวบ้าง");
        yield return phone.From("ฝน", "เราได้ ยังไม่กด");
        yield return phone.Reply(Opt.Say("ไอดีเราโดนแฮ็ก ใครได้ลิงก์จากเรา อย่ากดนะ"), Opt.Act("ปิดแชต"));
        if (phone.Picked == 0)
        {
            GameSession.SetFlag("warned");
            GameSession.Score(ProfileAxis.OnlineInteraction, 1, "บอกเพื่อนว่าบัญชีโดนขโมย");
            yield return phone.From("ฝน", "โอเค ๆ ไม่กด");
        }
        yield return new WaitForSeconds(0.5f);
        yield return phone.Close();
    }

    /// <summary>While the thief is in, a skin leaves the inventory every few seconds.</summary>
    IEnumerator Drain(System.Func<bool> stopped)
    {
        yield return new WaitForSeconds(2f);
        while (!stopped() && GameSession.SkinsLost < Skins.Length)
        {
            ui.Toast("“" + Skins[GameSession.SkinsLost] + "” ถูกส่งให้ Zz_trade99", true);
            GameSession.SkinsLost++;
            for (float t = 0f; t < 3.5f && !stopped(); t += Time.deltaTime) yield return null;
        }
    }

    // ---- People moving around ----

    /// <summary>Brings a player in from the side to stand in front of the camera, facing the player.</summary>
    IEnumerator Approach(Transform who)
    {
        var cam = Camera.main.transform;
        var forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        var right = Vector3.Cross(Vector3.up, forward);
        side = side == 1 ? -1 : 1;
        GameInput.Locked = true; // the visitor walks up to where the player stands
        var target = player.transform.position + forward * 2.4f + right * (0.5f * side);
        who.position = target + right * (7f * side) + forward * 2f;
        who.gameObject.SetActive(true);
        yield return Walk(who, target);
        Face(who, player.transform.position);
    }

    IEnumerator Leave(Transform who)
    {
        var away = who.position + (who.position - player.transform.position).normalized * 4f + Random.insideUnitSphere.WithY(0f) * 3f;
        yield return Walk(who, away + Vector3.ProjectOnPlane(who.right, Vector3.up) * 6f);
        who.gameObject.SetActive(false);
    }

    static IEnumerator Walk(Transform who, Vector3 target)
    {
        const float speed = 2.4f;
        var animator = who.GetComponentInChildren<Animator>();
        target.y = who.position.y;
        while ((target - who.position).sqrMagnitude > 0.04f)
        {
            var step = target - who.position;
            who.rotation = Quaternion.RotateTowards(who.rotation, Quaternion.LookRotation(step), 540f * Time.deltaTime);
            who.position = Vector3.MoveTowards(who.position, target, speed * Time.deltaTime);
            if (animator != null) animator.SetFloat(SpeedId, speed / 2.2f, 0.1f, Time.deltaTime);
            yield return null;
        }
        if (animator != null) animator.SetFloat(SpeedId, 0f);
    }

    void FaceFriends()
    {
        Face(mintBody, player.transform.position);
        Face(phumBody, player.transform.position);
    }

    static void Face(Transform who, Vector3 point)
    {
        var offset = point - who.position;
        offset.y = 0f;
        if (offset.sqrMagnitude > 0.01f) who.rotation = Quaternion.LookRotation(offset);
    }

    static void Wave(Transform who)
    {
        var animator = who.GetComponentInChildren<Animator>();
        if (animator != null) animator.SetTrigger(WaveId);
    }
}

static class VectorExtensions
{
    public static Vector3 WithY(this Vector3 v, float y) => new Vector3(v.x, y, v.z);
}
