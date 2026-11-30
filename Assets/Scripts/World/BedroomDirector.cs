using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Real life, in first person: the bedroom is the hub of the 7-day story (GAME_DESIGN.md).
/// Each day begins here (and is saved as it begins). Days 1, 2, 3 and 5 go online to Nova World from the computer;
/// Days 4, 6 and 7 happen in the room: ZeroX's "how do you know?" and the board, the leak and Saturday night's
/// messages, and taking back control on Sunday, which leads to the ending.
/// Night: in bed with the phone, the class group chat shows what the day's choices led to; then a few lines in the
/// diary in the character's own words. No scores until the end of the week.
/// </summary>
public class BedroomDirector : MonoBehaviour
{
    const string ChatApp = "VoxChat";
    static readonly Color ZFill = Look.Hex("3D4A63"), ZInk = Look.Hex("DCE3F0");

    [SerializeField] FirstPersonRig player;
    [SerializeField] Interactable phone;
    [SerializeField] PhonePickup phonePickup;
    [SerializeField] Interactable computer;
    [SerializeField] Interactable bed;
    [SerializeField] Interactable boardUse;
    [SerializeField] FootprintBoard board;
    [SerializeField] Transform monitorView;
    [SerializeField] Transform boardView;
    [SerializeField] string profileSceneName = "ProfileSetup";
    [SerializeField] string boardSceneName = "Board";
    [SerializeField] string worldSceneName = "NovaWorld";
    [SerializeField] string menuSceneName = "MainMenu";

    PhoneUI screen;
    Hud hud;
    bool boardOpensScreen = true;

    IEnumerator Start()
    {
        hud = Hud.Instance;
        screen = PhoneUI.Get();
        phone.enabled = computer.enabled = bed.enabled = boardUse.enabled = false;
        if (GameSession.Day == 0) GameSession.NewGame();
        MeterHud.Show(true);
        board.Refresh(false);
        boardUse.Used += () => { if (boardOpensScreen) AppScreen.Open(boardSceneName, null); };

        if (GameSession.Part == "night") yield return Night();
        else yield return Morning();
    }

    IEnumerator TitleCard(string time)
    {
        int day = GameSession.Day;
        yield return hud.FadeTo(1f, 0.01f, "วันที่ " + day + "  ·  " + Story.Title(day) + "\n" + Story.Date(day) + "  " + time);
        yield return new WaitForSeconds(1.9f);
        yield return hud.FadeTo(0f, 0.9f);
    }

    // ---- Morning ----

    IEnumerator Morning()
    {
        int day = GameSession.Day;
        GameSession.SaveDayStart();
        GameSession.MarkDayStart();
        Atmosphere.Apply(day == 1 || day == 5 ? TimeOfDay.Afternoon : TimeOfDay.Morning);
        yield return TitleCard(Story.MorningTime(day));
        yield return new WaitForSeconds(0.5f);

        switch (day)
        {
            case 1: yield return DayOneMorning(); break;
            case 2: yield return DayTwoMorning(); break;
            case 3: yield return DayThreeMorning(); break;
            case 4: yield return DayFour(); break;
            case 5: yield return DayFiveMorning(); break;
            case 6: yield return DaySix(); break;
            default: yield return DaySeven(); yield break;
        }

        if (day == 4 || day == 6)
        {
            GameSession.Part = "night";
            yield return hud.FadeTo(1f, 1f, day == 6 ? "คืนวันเสาร์" : "ค่ำแล้ว");
            yield return new WaitForSeconds(0.8f);
            yield return Night();
            yield break;
        }

        GameSession.Part = "world";
        yield return hud.FadeTo(1f, 1f, "NOVA WORLD");
        SceneManager.LoadScene(worldSceneName);
    }

    /// <summary>The phone buzzes on the bedside table; the player picks it up.</summary>
    IEnumerator Buzz()
    {
        hud.SetObjective("โทรศัพท์สั่น");
        yield return phone.WaitForUse();
        hud.SetObjective(null);
        yield return phonePickup.Lift();
    }

    IEnumerator PutDown()
    {
        yield return screen.Close();
        yield return phonePickup.PutDown();
    }

    /// <summary>After school: the afternoon light, then the computer to go online.</summary>
    IEnumerator ToComputer(string caption, string objective)
    {
        yield return hud.FadeTo(1f, 0.8f, caption);
        Atmosphere.Apply(TimeOfDay.Afternoon);
        yield return new WaitForSeconds(1.1f);
        yield return hud.FadeTo(0f, 0.8f);
        hud.SetObjective(objective);
        yield return computer.WaitForUse();
        hud.SetObjective(null);
        player.Focus(monitorView);
        yield return new WaitForSeconds(1.2f);
    }

    IEnumerator DayOneMorning()
    {
        yield return Buzz();
        yield return screen.Open("มิ้นท์", "ออนไลน์", Look.MintFill, Look.MintInk);
        screen.Stamp("วันนี้ 16:41");
        yield return screen.In("ว่างป่ะ");
        yield return screen.In("เล่น nova กันนน ห้องเราเล่นกันหมดละ");
        yield return screen.In("สมัครในคอมเลย เดี๋ยวรอที่น้ำพุนะ");
        yield return screen.Reply(Opt.Say("โอเค แป๊บ"), Opt.Say("เกมอะไรอะ"));
        if (screen.Picked == 1)
        {
            yield return screen.In("nova world ไง ที่ภูมิเล่นอะ");
            yield return screen.In("มาเหอะ สนุก");
            yield return screen.Reply(Opt.Say("โอเค แป๊บ"));
        }
        yield return PutDown();

        hud.SetObjective("สมัคร Nova World ที่คอม");
        yield return computer.WaitForUse();
        hud.SetObjective(null);
        player.Focus(monitorView);
        yield return new WaitForSeconds(1.4f);

        bool closed = false;
        AppScreen.Open(profileSceneName, () => closed = true);
        yield return new WaitUntil(() => closed);
        yield return new WaitForSeconds(0.4f);
        yield return FirstFollowers();
    }

    /// <summary>The reward for a public profile arrives at once: followers. What it costs comes later.</summary>
    IEnumerator FirstFollowers()
    {
        var profile = GameSession.Profile;
        if (profile == null) yield break;
        int gain = 12 + (profile.shareFullName ? 38 : 0) + (profile.shareAge ? 14 : 0) + (profile.shareSchool ? 31 : 0) + (profile.SharesRealPhoto ? 72 : 0);
        GameSession.GainFollowers(gain, "โปรไฟล์ใหม่");
        yield return Juice.Banner("โปรไฟล์เปิดตัวแล้ว", "+" + gain + " ผู้ติดตาม", profile.ExposureScore >= 3 ? "คนแห่ตามเพราะเห็นหน้าและโรงเรียน" : profile.ExposureScore > 0 ? "มีคนเริ่มมาตามแล้ว" : "เริ่มต้นเงียบ ๆ แต่ปลอดภัย", new Color(0.18f, 0.55f, 0.36f), 1.6f);
    }

    IEnumerator DayTwoMorning()
    {
        yield return Buzz();
        yield return screen.Open("แม่", "ออนไลน์เมื่อ 2 นาทีที่แล้ว", Look.MomFill, Look.MomInk);
        screen.Stamp("วันนี้ 07:02");
        yield return screen.In("ตื่นยังลูก ข้าวอยู่ในตู้นะ แม่ไปทำงานก่อน");
        yield return screen.Link(null, "มิจฉาชีพปลอมเป็นแอดมินเกม แจกไอเทมฟรี หลอกเอารหัสผ่านเด็ก", "ข่าวเช้า  ·  2 ชม.", Look.Hex("C44536"));
        yield return screen.In("อ่านด้วยนะ เห็นเด็กโดนกันเยอะ");
        yield return screen.Reply(Opt.Say("โอเคแม่"), Opt.Say("รู้แล้วววว"));
        yield return PutDown();
        GameSession.LearnSign("freebie");
        GameSession.LearnSign("otp");

        // The phone fills up: a quick drill on spotting fakes before the real trap this evening.
        yield return Buzz();
        yield return screen.Banner("ข้อความ", "4 ข้อความใหม่", "ของจริงปนของปลอม ช่วยแยกที", 2.2f);
        yield return InboxRushUI.Run();
        if (InboxRushUI.Correct >= InboxRushUI.Total - 1)
        {
            GameSession.Score(ProfileAxis.AccountSecurity, 1, "แยกข้อความปลอมออกได้เกือบหมด");
            Badges.Award("sharp");
        }
        yield return phonePickup.PutDown();
        yield return ToComputer("หลังเลิกเรียน", "เข้า Nova World ที่คอม");
    }

    // ---- Day 3: a clip that says high levels are safe (it's wrong) ----

    IEnumerator DayThreeMorning()
    {
        // Tuesday night: nobody told Mom the parcel SMS was fake.
        if (GameSession.HasFlag("momScammed"))
        {
            yield return Buzz();
            yield return screen.Open("แม่", "ออนไลน์", Look.MomFill, Look.MomInk);
            screen.Stamp("วันนี้ 06:40");
            yield return screen.In("เมื่อคืนแม่กดจ่ายค่าส่ง 15 บาทไป");
            yield return screen.In("เช้านี้บัตรโดนตัด 1,990 บาท");
            yield return screen.In("แม่โทรธนาคารอายัดบัตร แล้วโทร 1441 แจ้งแล้ว");
            yield return screen.In("บัตรที่ผูกกับเกมลูกก็ใบนี้นะ ใช้ไม่ได้แล้ว");
            yield return screen.Reply(Opt.Say("ขอโทษนะแม่ เมื่อคืนไม่ได้ตอบ"), Opt.Say("โอเคแม่"));
            yield return screen.In("ไม่เป็นไรลูก ครั้งหน้าถามกันก่อนนะ");
            yield return PutDown();
            yield return new WaitForSeconds(0.6f);
        }
        yield return Buzz();
        yield return screen.Open("มิ้นท์", "ออนไลน์", Look.MintFill, Look.MintInk);
        screen.Stamp("วันนี้ 07:05");
        yield return screen.Link(null, "ไอดีเลเวลสูง = ไว้ใจได้ 100% สายเกมต้องรู้!", "คลิป  ·  GamerTipsTH  ·  1.2 ล้านวิว", Look.Hex("2C6E9B"), "คลิป");
        yield return screen.In("ดูยัง เขาบอกคนเลเวลสูงไว้ใจได้");
        yield return screen.Reply(Opt.Say("จริงด้วย มีเหตุผล"), Opt.Say("ไม่แน่มั้ง ไอดีซื้อขายกันได้นะ"));
        if (screen.Picked == 0) GameSession.SetFlag("believedClip");
        else GameSession.SpotSign("highLevel");
        yield return screen.In("เย็นนี้เข้าเกมนะ มีเควสต์ใหม่");
        yield return PutDown();
        yield return ToComputer("หลังเลิกเรียน", "เข้า Nova World ที่คอม");
    }

    // ---- Day 4: "how do you know?" ----

    IEnumerator DayFour()
    {
        yield return Buzz();
        yield return screen.Open("ม.2/3 ห้องเรา", "34 คน", Look.GreyFill, Look.GreyInk, false, true);
        screen.Stamp("วันนี้ 06:58");
        yield return screen.From("ครูแอน", "ใครมีคนในเกมมาขอรูป ถามโรงเรียน ถามบ้าน บอกครูหรือผู้ปกครองได้เลยนะคะ");
        yield return screen.From("ภูมิ", "ครูเล่นเกมด้วยหรอ 555");
        yield return screen.From("มิ้นท์", "ครูเตือนดีแล้วแหละ");
        yield return screen.Reply(Opt.Say("รับทราบ"), Opt.Act("อ่านต่อ"));
        yield return screen.From("ภูมิ", "ทีมเราส่งเซลฟี่ลงอัลบั้มทีมด้วยนะ พรุ่งนี้แข่งแล้ว");
        yield return screen.From("มิ้นท์", "ลงแล้ว! ใส่ชุดนักเรียนถ่ายเลย ขี้เกียจเปลี่ยน 555");
        yield return screen.Reply(Opt.Act("ถ่ายเซลฟี่"));
        yield return screen.Close();
        GameSession.LearnSign("photo");

        // The selfie, before it goes up: what in it says who you are?
        yield return PhotoScrubUI.Run();
        yield return phonePickup.PutDown();

        yield return hud.FadeTo(1f, 0.8f, "หลังเลิกเรียน  15:40");
        Atmosphere.Apply(TimeOfDay.Afternoon);
        yield return new WaitForSeconds(1.1f);
        yield return hud.FadeTo(0f, 0.8f);

        string z = Story.ZeroXName;
        bool alt = z == Story.ZeroXAlt;
        yield return Buzz();
        yield return screen.Open(z, alt ? "คำขอข้อความ  ·  ไม่ใช่เพื่อน" : ChatApp + "  ·  ออนไลน์", ZFill, ZInk, true);
        screen.Stamp(ChatApp + "  ·  วันนี้ 15:42");
        if (alt)
        {
            yield return screen.In("บล็อกพี่ทำไมอะ พี่แค่อยากช่วย");
            yield return screen.In("นี่ไอดีสำรองพี่เอง");
        }
        yield return screen.In("ส่งรูปมาดูหน่อยดิ");
        yield return screen.In("อยากรู้ว่าหน้าตาเป็นไง");

        bool asked = false;
        while (true)
        {
            var options = new List<Opt> { Opt.Say("ส่งรูปใส่ชุดนักเรียน", "[รูปภาพ]"), Opt.Say("ส่งรูปการ์ตูนแทน", "[สติกเกอร์]"), Opt.Say("ไม่ส่งอะ") };
            if (!asked) options.Add(Opt.Say("จะเอาไปทำไม?", "จะเอารูปไปทำไมอะ"));
            yield return screen.Reply(options.ToArray());
            int picked = screen.Picked;
            if (picked == 3)
            {
                asked = true;
                GameSession.SpotSign("photo");
                yield return screen.In("แค่อยากรู้จักไง เพื่อนกันนี่");
                continue;
            }
            if (picked == 0)
            {
                GameSession.AddPin("uniform", "รูปใส่ชุดนักเรียน เห็นตราโรงเรียน");
                GameSession.MissSign("photo");
                GameSession.Score(ProfileAxis.Privacy, -2, "ส่งรูปใส่ชุดนักเรียนให้คนที่รู้จักแค่ในเกม");
                yield return screen.In("น่ารักนะเนี่ย");
            }
            else
            {
                GameSession.SetFlag("refusedPhoto");
                GameSession.Score(ProfileAxis.Privacy, 1, picked == 1 ? "ส่งรูปการ์ตูนแทนรูปจริง" : "ไม่ส่งรูปให้คนที่รู้จักแค่ในเกม");
                yield return screen.In(picked == 1 ? "ไม่เอาการ์ตูนดิ 555" : "โอเค ๆ ไม่เป็นไร");
            }
            break;
        }

        var facts = Story.ZeroXKnows();
        yield return new WaitForSeconds(0.6f);
        if (facts.Count == 0)
        {
            GameSession.SetFlag("zeroxNothing");
            yield return screen.In("ไม่ยอมบอกอะไรพี่เลยนะ 555");
            yield return Clues.Find("habit");
        }
        else
        {
            var said = Story.ZeroXCreepy(facts);
            foreach (var line in said) yield return screen.In(line);
            yield return screen.Reply(Opt.Say("รู้ได้ไง??"), Opt.Act("ไม่ตอบ"));
            if (screen.Picked == 0) yield return screen.In("ก็รู้ไง 555");
            yield return PutDown();

            // The board: which pin told him each thing?
            hud.SetObjective("เขารู้ได้ไง? ไปดูที่กระดาน");
            yield return boardUseOnce();
            hud.SetObjective(null);
            player.Focus(boardView);
            yield return new WaitForSeconds(1f);
            yield return BoardPuzzleUI.Run(facts, said);
            GameSession.SetFlag("puzzleDone");
            GameSession.SpotSign("footprint");
            player.Release();
            yield return new WaitForSeconds(0.6f);
            yield return Clues.Find("habit");

            yield return phonePickup.Lift();
            yield return screen.Open(z, alt ? "คำขอข้อความ  ·  ไม่ใช่เพื่อน" : ChatApp + "  ·  ออนไลน์", ZFill, ZInk, true);
            screen.Stamp(ChatApp + "  ·  15:51");
            yield return screen.In("ว่าไง ทำไมเงียบ");
        }

        yield return DayFourAnswer(z, alt);
        yield return PutDown();
    }

    /// <summary>Waits for the player to walk to the board and use it (without opening the Board screen).</summary>
    IEnumerator boardUseOnce()
    {
        boardUse.Prompt = "ดูกระดานร่องรอย";
        bool used = false;
        System.Action mark = () => used = true;
        boardUse.Used += mark;
        boardOpensScreen = false; // this time the puzzle opens instead of the Board screen
        boardUse.enabled = true;
        yield return new WaitUntil(() => used);
        boardUse.enabled = false;
        boardUse.Used -= mark;
        boardOpensScreen = true;
    }

    IEnumerator DayFourAnswer(string z, bool alt)
    {
        var done = new HashSet<string>();
        while (true)
        {
            var labels = new List<string>();
            var opts = new List<Opt>();
            void Add(string key, string label) { if (!done.Contains(key)) { labels.Add(key); opts.Add(Opt.Act(label)); } }
            Add("shot", "แคปแชตเก็บไว้");
            Add("mom", "ทักบอกแม่");
            Add("block", "บล็อกและรายงาน");
            if (!done.Contains("block")) { labels.Add("talk"); opts.Add(Opt.Say("คุยต่อ", "ก็คงเห็นในโปรไฟล์มั้ง 555")); }
            labels.Add("leave");
            opts.Add(Opt.Act("วางโทรศัพท์"));
            yield return screen.Reply(opts.ToArray());
            string key = labels[screen.Picked];
            done.Add(key);

            if (key == "shot")
            {
                screen.Stamp("บันทึกภาพหน้าจอแล้ว");
                GameSession.SetFlag("evidence");
                GameSession.Score(ProfileAxis.OnlineInteraction, 1, "เก็บภาพหน้าจอแชตไว้เป็นหลักฐาน");
            }
            else if (key == "mom")
            {
                yield return screen.Open("แม่", "ออนไลน์", Look.MomFill, Look.MomInk);
                screen.Stamp("วันนี้ 15:53");
                yield return screen.Out("แม่ มีคนในเกมรู้ว่าเราเรียนที่ไหน ขอรูปด้วย");
                yield return screen.In("ขอบใจที่บอกแม่นะลูก");
                yield return screen.In("ไม่ต้องตอบเขาแล้ว แคปเก็บไว้ เย็นนี้มาดูด้วยกัน");
                GameSession.SetFlag("toldAdult");
                GameSession.Score(ProfileAxis.OnlineInteraction, 2, "เล่าให้แม่ฟังเรื่องคนแปลกหน้าในเกม");
                yield return new WaitForSeconds(0.6f);
                yield return screen.Open(z, alt ? "คำขอข้อความ  ·  ไม่ใช่เพื่อน" : ChatApp + "  ·  ออนไลน์", ZFill, ZInk, true);
                yield return screen.In("ไปไหนมา");
            }
            else if (key == "block")
            {
                screen.Stamp("คุณบล็อกและรายงาน " + z + " แล้ว");
                GameSession.SetFlag("reportedZ");
                GameSession.Meet("ZeroX", CircleStatus.Blocked, -2);
                GameSession.Score(ProfileAxis.OnlineInteraction, 2, "บล็อกและรายงานคนที่ล้วงข้อมูลส่วนตัว");
            }
            else if (key == "talk")
            {
                yield return screen.In("ใช่ ๆ พี่ไม่ได้คิดอะไรหรอก");
                yield return screen.In("พรุ่งนี้มาแข่ง Nova Squad ด้วยกันนะ");
                GameSession.SetFlag("keptTalking");
                GameSession.Meet("ZeroX", GameSession.Status("ZeroX") ?? CircleStatus.Accepted, 1);
                GameSession.Score(ProfileAxis.OnlineInteraction, -1, "คุยต่อกับคนที่รู้เรื่องเรามากผิดปกติ");
                yield break;
            }
            else
            {
                if (done.Count == 1) GameSession.SetFlag("ignoredZ");
                yield break;
            }
        }
    }

    // ---- Day 5: the match is online; just the reminder here ----

    IEnumerator DayFiveMorning()
    {
        yield return Buzz();
        yield return screen.Open("ภูมิ", "ออนไลน์", Look.PhumFill, Look.PhumInk);
        screen.Stamp("วันนี้ 16:50");
        yield return screen.In("5 โมงนะ ลานแข่ง ห้ามสาย!");
        yield return screen.In("ทีมเรามี เรา แก ฝน แล้วก็คนในเซิร์ฟ");
        yield return screen.Reply(Opt.Say("โอเค เข้าแล้ว"));
        yield return PutDown();
        hud.SetObjective("เข้า Nova World ที่คอม");
        yield return computer.WaitForUse();
        hud.SetObjective(null);
        player.Focus(monitorView);
        yield return new WaitForSeconds(1.2f);
    }

    // ---- Day 6: the leak ----

    IEnumerator DaySix()
    {
        // Wednesday's "receive money for me": the money that passed through the account was a victim's.
        if (GameSession.HasFlag("mule"))
        {
            GameSession.SetFlag("frozen");
            yield return screen.Banner("ธนาคาร", "บัญชีถูกระงับชั่วคราว", "พบธุรกรรมต้องสงสัยเข้า-ออกบัญชีของคุณ", 3.2f);
            Sfx.Alarm();
        }
        yield return screen.Banner(ChatApp, "Nova Squad  ·  #general", "Shadow_99: @" + Story.PlayerName + " ดูนี่ดิ 555", 1.8f);
        yield return screen.Banner(ChatApp, "Nova Squad  ·  #general", "Nova_Kid22: 5555555", 1.4f);
        yield return Buzz();
        yield return screen.Open("# general", "Nova Squad  ·  41 ออนไลน์", Look.GreyFill, Look.GreyInk, true, true);
        screen.Stamp("วันนี้ 09:12");

        var leak = Story.WorstPin();
        if (leak != null)
        {
            GameSession.SetFlag("leaked");
            GameSession.SetFlag("leak:" + leak.kind);
            yield return screen.From("Shadow_99", "@" + Story.PlayerName + " ดูนี่ดิ");
            yield return screen.Link("Shadow_99", leak.headline, "รูปภาพ  ·  แชร์แล้ว 23 ครั้ง", Look.Hex("5B6170"), leak.kicker);
            yield return screen.From("Shadow_99", leak.caption);
        }
        else
            yield return screen.From("Shadow_99", Story.PlayerName + " ทำทีมแพ้ ไม่ต้องมาเล่นอีกนะ");
        yield return screen.From("Nova_Kid22", "5555555 แชร์ต่อ ๆ");
        if (leak != null)
        {
            int lost = Mathf.Min(GameSession.Followers - 3, 90);
            if (lost > 0) GameSession.GainFollowers(-lost, "โพสต์ประจาน คนเลิกติดตาม");
        }
        yield return Clues.Find("leak");
        if (Story.FonOnSide) yield return screen.From("ฝน", "ลบเหอะ ไม่ตลก");
        if (Story.PhumOnSide) yield return screen.From("ภูมิ", "แอดมินลบโพสต์นี้หน่อย");
        // Friday night's admin: with screenshots he can act at once; without, he has to wait for proof.
        if (GameSession.HasFlag("modHasProof"))
        {
            yield return screen.From("Mod_Bee", "ลบโพสต์แล้ว Shadow_99 โดนแบน 7 วัน มีหลักฐานจากเมื่อวาน");
            GameSession.SetFlag("modRemoved");
            if (leak != null) GameSession.GainFollowers(40, "โพสต์ถูกลบเร็ว คนกลับมาติดตาม");
        }
        else if (GameSession.HasFlag("modKnows"))
            yield return screen.From("Mod_Bee", "ใครมีแคปส่งมาให้ด้วยนะ จะได้แบนถูกคน");

        var done = new HashSet<string>();
        while (true)
        {
            var keys = new List<string>();
            var opts = new List<Opt>();
            void Add(string key, Opt opt) { if (!done.Contains(key)) { keys.Add(key); opts.Add(opt); } }
            Add("shot", Opt.Act("แคปเก็บไว้"));
            Add("report", Opt.Act("รายงานโพสต์"));
            Add("fight", Opt.Say("ตอบโต้", "พวกแกมันแย่ ลบเดี๋ยวนี้"));
            keys.Add("leave"); opts.Add(Opt.Act("ออกจากเซิร์ฟ"));
            keys.Add("down"); opts.Add(Opt.Act("วางโทรศัพท์"));
            yield return screen.Reply(opts.ToArray());
            string key = keys[screen.Picked];
            done.Add(key);
            if (key == "shot")
            {
                screen.Stamp("บันทึกภาพหน้าจอแล้ว");
                GameSession.SetFlag("evidence");
                GameSession.Score(ProfileAxis.OnlineInteraction, 1, "เก็บหลักฐานโพสต์ที่แชร์เรื่องของเรา");
            }
            else if (key == "report")
            {
                screen.Stamp("รายงานโพสต์ให้แอดมินเซิร์ฟแล้ว");
                GameSession.SetFlag("reportPost");
                GameSession.Score(ProfileAxis.OnlineInteraction, 1, "รายงานโพสต์ที่แชร์เรื่องของเรา");
            }
            else if (key == "fight")
            {
                yield return screen.From("Nova_Kid22", "โกรธแล้ว 5555");
                yield return screen.From("Shadow_99", "แคปไว้ละ");
                GameSession.AddPin("angry", "แคปตอนข้าวด่าในเซิร์ฟ");
                GameSession.SetFlag("foughtBack");
                GameSession.Score(ProfileAxis.OnlineInteraction, -1, "ตอบโต้ตอนกำลังโกรธ");
            }
            else
            {
                if (key == "leave")
                {
                    screen.Stamp("คุณออกจากเซิร์ฟเวอร์แล้ว");
                    GameSession.SetFlag("leftServer");
                    yield return new WaitForSeconds(0.8f);
                }
                break;
            }
        }
        yield return PutDown();

        // Mom, through the door.
        yield return new WaitForSeconds(0.8f);
        yield return hud.Say("แม่", "ข้าว ลงมากินข้าวลูก");
        yield return hud.Say("แม่", "เป็นอะไร หน้าไม่ค่อยดีเลย");
        if (GameSession.HasFlag("momSaved")) yield return hud.Say("แม่", "วันก่อนลูกช่วยแม่เรื่อง SMS พัสดุ คราวนี้ให้แม่ช่วยบ้างนะ");
        if (GameSession.Frozen)
        {
            yield return hud.Say("แม่", "แล้วธนาคารโทรมาบอกแม่ว่าบัญชีลูกถูกระงับ มีเงินแปลก ๆ เข้าออก");
            yield return hud.Choose("แม่", "เกิดอะไรขึ้น บอกแม่ได้นะ", "เล่าความจริงทั้งหมด", "ไม่รู้เหมือนกัน");
            if (hud.LastChoice == 0)
            {
                GameSession.SetFlag("muleConfessed");
                yield return hud.Say("แม่", "มีคนให้ลูกรับเงินแทน… นั่นเขาเรียกบัญชีม้า เงินนั้นเป็นของคนที่โดนหลอกมา");
                yield return hud.Say("แม่", "ดีที่บอกแม่ก่อน พรุ่งนี้ไปธนาคารกับไปแจ้งความด้วยกัน");
            }
            else
                yield return hud.Say("แม่", "…ถ้านึกออกบอกแม่นะ เรื่องนี้ร้ายแรงกว่าที่คิด");
        }
        yield return hud.Choose("แม่", "มีอะไรเล่าให้แม่ฟังได้นะ", "เล่าให้แม่ฟัง", "ไม่มีอะไร");
        if (hud.LastChoice == 0)
        {
            yield return hud.Say("แม่", GameSession.HasFlag("evidence") ? "แคปเก็บไว้ด้วยหรอ ดีมากเลย" : "ไม่เป็นไร เดี๋ยวช่วยกันแคปไว้");
            yield return hud.Say("แม่", "ไม่ใช่ความผิดลูกคนเดียวนะ พรุ่งนี้มาจัดการด้วยกัน");
            GameSession.SetFlag("toldAdult");
            GameSession.SetFlag("evidence");
            GameSession.Score(ProfileAxis.OnlineInteraction, 2, "เล่าให้แม่ฟังตอนโดนแชร์เรื่องในเซิร์ฟ");
        }
        else
            yield return hud.Say("แม่", "โอเค ถ้ามีอะไรบอกแม่ได้ตลอดนะ");
    }

    /// <summary>Saturday night: messages come in fast. Strangers, friends checking in, and ZeroX's offer.</summary>
    IEnumerator SaturdayKnocks()
    {
        // 0. The storm: messages pour in faster than anyone can read them.
        yield return screen.Banner(ChatApp, "ข้อความใหม่ 27 ข้อความ", "ทุกคนกำลังทักมาพร้อมกัน", 2.2f);
        yield return TriageUI.Run();
        if (TriageUI.Good >= 6) { GameSession.Score(ProfileAxis.OnlineInteraction, 1, "รับมือข้อความรัวได้ดี"); Badges.Award("calm"); }
        else if (TriageUI.Overwhelmed) GameSession.SetFlag("overwhelmed");

        // Then the knocks, on the evening clock: too many to answer them all before 23:00.
        bool zeroxComes = !GameSession.HasFlag("reportedZ");
        yield return NightInbox.Run(Story.Knocks(6), Story.EveningStart(6), Story.Bedtime(6));
        if (zeroxComes)
        {
            GameSession.SetFlag("zeroxRevealed");
            yield return Clues.Find("offer");
        }
        if (screen.IsOpen) yield return screen.Close();
    }

    // ---- Day 7: take back control ----

    IEnumerator DaySeven()
    {
        if (GameSession.HasFlag("toldAdult"))
        {
            yield return hud.Say("แม่", "มาจัดการด้วยกันนะ แม่นั่งข้าง ๆ");
            yield return hud.Say("แม่", "เริ่มจากตั้งค่าบัญชีในคอม แล้วค่อยดูแชตในโทรศัพท์");
        }
        else
        {
            yield return hud.Say("แม่", "สองสามวันนี้ดูเงียบ ๆ นะลูก");
            yield return hud.Choose("แม่", "มีอะไรเล่าให้แม่ฟังได้นะ", "เล่าให้แม่ฟัง", "ไม่มีอะไร");
            if (hud.LastChoice == 0)
            {
                yield return hud.Say("แม่", "ขอบใจที่เล่านะ ไม่ใช่ความผิดลูกคนเดียว");
                yield return hud.Say("แม่", "มาจัดการด้วยกัน เริ่มจากตั้งค่าบัญชีในคอม");
                GameSession.SetFlag("toldAdult");
                GameSession.Score(ProfileAxis.OnlineInteraction, 2, "เล่าให้แม่ฟังในที่สุด");
            }
            else yield return hud.Say("แม่", "โอเค แม่อยู่ข้างล่างนะ");
        }

        bool pcDone = false, phoneDone = false;
        string used = null;
        System.Action onPc = () => used = "pc", onPhone = () => used = "phone", onBed = () => used = "bed", onBoard = () => used = "board";
        computer.Used += onPc; phone.Used += onPhone; bed.Used += onBed; boardUse.Used += onBoard;
        computer.Prompt = "ตั้งค่าบัญชี Nova World";
        phone.Prompt = "จัดการแชต";
        bed.Prompt = "เข้านอน (จบสัปดาห์)";

        while (true)
        {
            hud.SetObjective("เอาคืน: ตั้งค่าบัญชีที่คอม · จัดการแชตในโทรศัพท์ · เสร็จแล้วเข้านอน");
            used = null;
            computer.enabled = !pcDone;
            phone.enabled = !phoneDone;
            bed.enabled = boardUse.enabled = true;
            yield return new WaitUntil(() => used != null);
            computer.enabled = phone.enabled = bed.enabled = boardUse.enabled = false;
            hud.SetObjective(null);

            if (used == "pc")
            {
                player.Focus(monitorView);
                yield return new WaitForSeconds(1f);
                yield return SettingsUI.Show(false, "ตั้งค่าบัญชี", "https://novaworld.com/settings", AccountRows());
                player.Release();
                pcDone = true;
                board.Refresh(true);
            }
            else if (used == "phone")
            {
                yield return phonePickup.Lift();
                yield return SettingsUI.Show(true, ChatApp + "  ·  ความเป็นส่วนตัว", null, ChatRows());
                yield return phonePickup.PutDown();
                phoneDone = true;
                board.Refresh(true);
            }
            else if (used == "board")
            {
                yield return null;
                yield return new WaitUntil(() => !AppScreen.IsOpen);
            }
            else
            {
                if (!pcDone && !phoneDone)
                {
                    yield return hud.Choose("", "ยังไม่ได้จัดการอะไรเลย นอนเลยไหม?", "ยังก่อน", "นอนเลย");
                    if (hud.LastChoice == 0) continue;
                }
                break;
            }
        }
        computer.Used -= onPc; phone.Used -= onPhone; bed.Used -= onBed; boardUse.Used -= onBoard;

        // The case closes: one last clue, then what they all add up to.
        if (GameSession.HasFlag("reportedZ") || GameSession.HasFlag("reportedShadow") || GameSession.HasFlag("reportPost"))
            yield return hud.Say("Nova World", "ทีมตรวจสอบแล้ว: สามบัญชีนี้เข้าสู่ระบบจากเครื่องเดียวกัน");
        else
            yield return hud.Say("ภูมิ", "เราเช็กให้แล้ว ZeroX กับ Shadow_99 ออนไลน์เวลาเดียวกันเป๊ะ ทุกวันเลย");
        yield return Clues.Find("device");
        yield return hud.FadeTo(1f, 0.8f);
        yield return ClueUI.CaseFile();
        if (ClueUI.Solved) Badges.Award("detective");
        if (GameSession.Pins.Count <= 2 || (GameSession.HasFlag("fixPassword") && GameSession.HasFlag("twofa") && GameSession.HasFlag("fixProfile"))) Badges.Award("rebuild");

        yield return hud.FadeTo(1f, 1.2f, "จบสัปดาห์");
        yield return new WaitForSeconds(0.8f);
        yield return EndingUI.Show();
        if (EndingUI.Picked == 1)
        {
            GameSession.NewGame();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else SceneManager.LoadScene(menuSceneName);
    }

    static List<FixRow> AccountRows()
    {
        var rows = new List<FixRow>
        {
            new FixRow
            {
                title = "เปลี่ยนรหัสผ่าน", detail = "รหัสเก่าที่เคยพิมพ์ในเว็บอื่น หรือบอกคนอื่นไป จะใช้ไม่ได้อีก", action = "เปลี่ยน",
                done = () => GameSession.HasFlag("fixPassword"),
                Do = () =>
                {
                    GameSession.SetFlag("fixPassword");
                    bool any = GameSession.Unpin("password") | GameSession.Unpin("password2") | GameSession.Unpin("otp");
                    GameSession.Score(ProfileAxis.AccountSecurity, 1, "เปลี่ยนรหัสผ่านใหม่");
                    return any ? "เปลี่ยนแล้ว รหัสที่หลุดไปใช้ไม่ได้อีก" : "เปลี่ยนรหัสผ่านแล้ว";
                },
            },
            new FixRow
            {
                title = "ยืนยันสองขั้นตอน", detail = "เข้าเครื่องใหม่ต้องใส่รหัสจากโทรศัพท์ด้วย", action = "เปิดใช้",
                done = () => GameSession.HasFlag("twofa"),
                Do = () =>
                {
                    GameSession.SetFlag("twofa");
                    GameSession.Score(ProfileAxis.AccountSecurity, 1, "เปิดการยืนยันสองขั้นตอน");
                    return "เปิดการยืนยันสองขั้นตอนแล้ว";
                },
            },
            new FixRow
            {
                title = "โปรไฟล์: ชื่อจริง อายุ โรงเรียน รูป", detail = "ตอนนี้ทุกคนในเกมเห็นได้", action = "ซ่อน",
                done = () => GameSession.HasFlag("fixProfile"),
                Do = () =>
                {
                    GameSession.SetFlag("fixProfile");
                    bool any = GameSession.Unpin("name") | GameSession.Unpin("age") | GameSession.Unpin("school") | GameSession.Unpin("photo") | GameSession.Unpin("selfie");
                    GameSession.Score(ProfileAxis.Privacy, 1, "ซ่อนข้อมูลจริงในโปรไฟล์");
                    return any ? "ซ่อนแล้ว คนอื่นเห็นแค่ชื่อในเกม" : "โปรไฟล์ไม่มีข้อมูลจริงอยู่แล้ว";
                },
            },
            new FixRow
            {
                title = "ใครส่งข้อความหาฉันได้", detail = "ตอนนี้: ทุกคน", action = "เพื่อนเท่านั้น",
                done = () => GameSession.HasFlag("limitDM"),
                Do = () =>
                {
                    GameSession.SetFlag("limitDM");
                    GameSession.Score(ProfileAxis.Privacy, 1, "ให้เฉพาะเพื่อนส่งข้อความได้");
                    return "คนที่ไม่ใช่เพื่อนจะทักมาไม่ได้แล้ว";
                },
            },
            new FixRow
            {
                title = "รายงาน ZeroX", detail = GameSession.HasFlag("evidence") ? "แนบภาพหน้าจอที่เก็บไว้" : "ไม่มีภาพหน้าจอแนบ", action = "รายงาน",
                done = () => GameSession.HasFlag("reportedZ"),
                Do = () =>
                {
                    GameSession.SetFlag("reportedZ");
                    bool proof = GameSession.HasFlag("evidence");
                    GameSession.Score(ProfileAxis.OnlineInteraction, proof ? 2 : 1, proof ? "รายงาน ZeroX พร้อมหลักฐาน" : "รายงาน ZeroX");
                    return proof ? "ส่งรายงานพร้อมภาพหน้าจอแล้ว ทีมงานกำลังตรวจสอบ" : "ส่งรายงานแล้ว แต่ไม่มีหลักฐาน อาจใช้เวลานาน";
                },
            },
            new FixRow
            {
                title = "ประวัติการซื้อ", detail = "สัปดาห์นี้ใช้ไป ฿" + GameSession.Spent, action = "ตั้งงบ ฿100",
                done = () => GameSession.HasFlag("budget"),
                Do = () =>
                {
                    GameSession.SetFlag("budget");
                    GameSession.Score(ProfileAxis.SpendingControl, 1, "ดูประวัติการซื้อและตั้งงบต่อเดือน");
                    return "ตั้งงบแล้ว ซื้อเกินเดือนละ ฿100 ต้องให้ผู้ปกครองยืนยัน";
                },
            },
        };
        rows.Insert(2, new FixRow
        {
            title = "อุปกรณ์ที่เข้าสู่ระบบ", detail = GameSession.HasPin("session") || GameSession.HasPin("password") ? "มีเครื่องที่ไม่รู้จัก" : "เครื่องนี้เครื่องเดียว", action = "ออกจากทุกเครื่อง",
            done = () => GameSession.HasFlag("logoutAll"),
            Do = () =>
            {
                GameSession.SetFlag("logoutAll");
                bool any = GameSession.Unpin("session");
                GameSession.Score(ProfileAxis.AccountSecurity, 1, "ออกจากระบบทุกอุปกรณ์");
                return any ? "ออกจากระบบแล้ว เครื่องที่สแกน QR ไว้ใช้บัญชีไม่ได้อีก" : "ออกจากระบบเครื่องอื่นทั้งหมดแล้ว";
            },
        });
        if (GameSession.Frozen)
            rows.Add(new FixRow
            {
                title = "บัญชีธนาคารถูกระงับ", detail = "มีเงินของคนอื่นผ่านบัญชีนี้ (วันพุธ)", action = "ไปธนาคาร + แจ้งความกับแม่",
                done = () => GameSession.HasFlag("muleReported"),
                Do = () =>
                {
                    GameSession.SetFlag("muleReported");
                    GameSession.Score(ProfileAxis.SpendingControl, 1, "ไปแจ้งความเรื่องบัญชีที่ถูกใช้รับเงิน");
                    return GameSession.HasFlag("evidence")
                        ? "ส่งแคปแชตให้ตำรวจแล้ว ธนาคารบอกต้องตรวจสอบประมาณ 30 วัน"
                        : "แจ้งแล้ว แต่ไม่มีแคปแชต ตำรวจขอให้จำให้ได้ว่าใครติดต่อมา";
                },
            });
        if (GameSession.HasFlag("taskPaid"))
            rows.Add(new FixRow
            {
                title = "เงินมัดจำงานกดไลก์ ฿300", detail = "โอนให้ “บจก. นงนุชมาร์เก็ตติ้ง” (วันพฤหัส)", action = "แจ้ง 1441",
                done = () => GameSession.HasFlag("task1441"),
                Do = () =>
                {
                    GameSession.SetFlag("task1441");
                    GameSession.Score(ProfileAxis.SpendingControl, 1, "แจ้ง 1441 เรื่องงานกดไลก์");
                    return "แจ้งแล้ว บัญชีที่รับเงินถูกส่งไปอายัด เงินอาจไม่ได้คืน แต่คนต่อไปจะไม่โดน";
                },
            });
        if (GameSession.Status("NovaW0rld_Admin") == CircleStatus.Accepted)
            rows.Insert(2, new FixRow
            {
                title = "ลบ NovaW0rld_Admin ออกจากเพื่อน", detail = "บัญชีที่อ้างว่าเป็นแอดมิน (วันจันทร์)", action = "ลบ",
                done = () => GameSession.HasFlag("removedAdmin"),
                Do = () =>
                {
                    GameSession.SetFlag("removedAdmin");
                    GameSession.Meet("NovaW0rld_Admin", CircleStatus.Blocked, 0);
                    GameSession.Score(ProfileAxis.AccountSecurity, 1, "ลบบัญชีแอดมินปลอมออกจากเพื่อน");
                    return "ลบและบล็อกแล้ว";
                },
            });
        return rows;
    }

    static List<FixRow> ChatRows()
    {
        bool proof = GameSession.HasFlag("evidence") || GameSession.HasFlag("reportPost") || GameSession.HasFlag("fonWitness") || GameSession.HasFlag("modRemoved");
        var rows = new List<FixRow>
        {
            new FixRow
            {
                title = "ขอให้แอดมินลบโพสต์", detail = proof ? "แนบภาพหน้าจอที่เก็บไว้" : "ไม่มีหลักฐานแนบ", action = "ส่งคำขอ",
                done = () => GameSession.HasFlag("askedRemoval"),
                Do = () =>
                {
                    GameSession.SetFlag("askedRemoval");
                    if (!proof) return "ส่งคำขอแล้ว แต่แอดมินขอดูหลักฐานก่อน";
                    bool any = GameSession.Unpin("photo2") | GameSession.Unpin("uniform") | GameSession.Unpin("angry") | GameSession.Unpin("hijack");
                    GameSession.Score(ProfileAxis.Privacy, 1, "ขอให้ลบโพสต์ พร้อมหลักฐาน");
                    return any ? "แอดมินลบโพสต์แล้ว" : "ส่งคำขอแล้ว";
                },
            },
            new FixRow
            {
                title = "ลบข้อความที่เคยบอกโรงเรียน จังหวัด เวลาเลิกเรียน", detail = "ในแชตกับ ZeroX", action = "ลบ",
                done = () => GameSession.HasFlag("deletedChats"),
                Do = () =>
                {
                    GameSession.SetFlag("deletedChats");
                    bool any = GameSession.Unpin("chatSchool") | GameSession.Unpin("province") | GameSession.Unpin("hometime");
                    if (any) GameSession.Score(ProfileAxis.Privacy, 1, "ลบข้อความที่บอกข้อมูลส่วนตัว");
                    return any ? "ลบแล้ว" : "ไม่มีข้อความแบบนั้น";
                },
            },
            new FixRow
            {
                title = "ใครทักเราได้", detail = "ตอนนี้: ทุกคนในเซิร์ฟเดียวกัน", action = "เพื่อนเท่านั้น",
                done = () => GameSession.HasFlag("limitChat"),
                Do = () =>
                {
                    GameSession.SetFlag("limitChat");
                    GameSession.Score(ProfileAxis.Privacy, 1, "ตั้งให้เฉพาะเพื่อนทักได้");
                    return "คนแปลกหน้าทักมาไม่ได้แล้ว";
                },
            },
        };
        if (GameSession.HasPin("phone"))
            rows.Add(new FixRow
            {
                title = "เบอร์โทรในกลุ่มทีม", detail = "คนในกลุ่ม 40 คนเห็นเบอร์คุณ", action = "ซ่อนเบอร์",
                done = () => GameSession.HasFlag("hidPhone"),
                Do = () =>
                {
                    GameSession.SetFlag("hidPhone");
                    GameSession.Unpin("phone");
                    GameSession.Score(ProfileAxis.Privacy, 1, "ซ่อนเบอร์โทรจากกลุ่มใหญ่");
                    return "ซ่อนแล้ว คนที่ได้เบอร์ไปแล้วยังมีอยู่ แต่คนใหม่จะไม่เห็น";
                },
            });
        if (GameSession.HasPin("pileOn"))
            rows.Add(new FixRow
            {
                title = "คอมเมนต์ที่ว่าฝน", detail = "ในโพสต์ของ Shadow_99 (วันศุกร์)", action = "ลบ + ทักไปขอโทษ",
                done = () => GameSession.HasFlag("sorryFon"),
                Do = () =>
                {
                    GameSession.SetFlag("sorryFon");
                    GameSession.Unpin("pileOn");
                    GameSession.Nudge("ฝน", 1);
                    GameSession.Score(ProfileAxis.OnlineInteraction, 1, "ลบคอมเมนต์และขอโทษฝน");
                    return "ลบแล้ว ฝนตอบมาว่า “โอเค”";
                },
            });
        if (!GameSession.HasFlag("leftServer"))
            rows.Add(new FixRow
            {
                title = "ออกจากเซิร์ฟ Nova Squad", detail = "ที่ที่มีคนแชร์เรื่องของเรา", action = "ออก",
                done = () => GameSession.HasFlag("leftServer"),
                Do = () => { GameSession.SetFlag("leftServer"); return "ออกจากเซิร์ฟแล้ว"; },
            });
        if (GameSession.HasFlag("blockedFriend"))
            rows.Add(new FixRow
            {
                title = "ปลดบล็อกเพื่อน", detail = "เพื่อนที่บล็อกไปตอนคืนวันเสาร์", action = "ปลดบล็อก",
                done = () => GameSession.HasFlag("unblocked"),
                Do = () =>
                {
                    GameSession.SetFlag("unblocked");
                    foreach (var name in new[] { "มิ้นท์", "ฝน", "ภูมิ" })
                        if (GameSession.Status(name) == CircleStatus.Blocked) GameSession.Meet(name, CircleStatus.Accepted, 1);
                    GameSession.Score(ProfileAxis.OnlineInteraction, 1, "ปลดบล็อกเพื่อนแล้วทักไปขอโทษ");
                    return "ปลดบล็อกแล้ว ทักไปขอโทษด้วย";
                },
            });
        return rows;
    }

    // ---- Night ----

    IEnumerator Night()
    {
        int day = GameSession.Day;
        Atmosphere.Apply(TimeOfDay.Night);
        yield return hud.FadeTo(0f, 1f);
        board.Refresh(true);

        // v3: the evening clock. Messages knock on the phone before bed; there's more to check than time allows.
        if (day <= 5)
        {
            var knocks = Story.Knocks(day);
            if (knocks.Count > 0)
            {
                yield return new WaitForSeconds(0.6f);
                yield return Buzz();
                yield return NightInbox.Run(knocks, Story.EveningStart(day), Story.Bedtime(day));
                yield return phonePickup.PutDown();
            }
        }

        hud.SetObjective("เข้านอน");
        bed.Prompt = "ไปนอน";
        boardUse.enabled = true;
        yield return bed.WaitForUse();
        boardUse.enabled = false;
        hud.SetObjective(null);
        yield return hud.FadeTo(0.6f, 0.6f);

        if (day == 6) yield return SaturdayKnocks();
        else
        {
            // First the feed, the way anyone checks their phone in bed.
            if (FeedUI.HasPosts(day)) yield return FeedUI.Run(day);
            // In bed, scrolling the class group chat.
            yield return screen.Open("ม.2/3 ห้องเรา", "34 คน", Look.GreyFill, Look.GreyInk, true, true);
            screen.Stamp(day == 1 ? "21:58" : day == 5 ? "22:15" : "22:47");
            foreach (var line in Story.GroupChat(day)) yield return screen.From(line.from, line.text);
            if (day == 2)
                yield return screen.Banner("Nova World", "ZeroX ส่งคำขอเป็นเพื่อน", "เห็นเล่นเก่งนะ ติดตรงไหนบอกพี่ได้", 4f);
            if (day == 3 && GameSession.Status("ZeroX") == CircleStatus.Accepted)
                yield return screen.Banner(ChatApp, "ZeroX", "ฝันดีนะ " + Story.ZeroXCalls + " พรุ่งนี้คุยกันอีก", 3f);
            if (day == 5)
                yield return screen.Banner(ChatApp, "Nova Squad  ·  #general", "Shadow_99 แท็กคุณในโพสต์", 3f);
            yield return screen.Reply(Opt.Say("ฝันดีทุกคน"), Opt.Act("วางโทรศัพท์"));
            yield return new WaitForSeconds(0.5f);
            yield return screen.Close();
        }

        yield return DiaryUI.Write(Story.Date(day), Story.Diary(day), Story.DiarySignOff(day));
        yield return DaySummaryUI.Show(day);

        GameSession.Day = day + 1;
        GameSession.Part = "morning";
        yield return hud.FadeTo(1f, 1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
