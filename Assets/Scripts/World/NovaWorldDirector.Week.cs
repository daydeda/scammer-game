using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Nova World on Day 3 (a quest, ZeroX's help and gift, the chat that moves to VoxChat, the loot box) and
/// Day 5 (the Nova Squad match: ฝน is mocked first, then the team turns on the player, then a ฿299 offer).
/// </summary>
public partial class NovaWorldDirector
{
    const string ChatApp = "VoxChat";
    static readonly Color ZFill = Look.Hex("3D4A63"), ZInk = Look.Hex("DCE3F0");
    static readonly Color Team = Look.Hex("8FE3A8"), Other = Look.Hex("FFB36B"), Me = Look.Hex("FFD45C");

    // ---- Day 3 ----

    IEnumerator DayThree(Hud hud)
    {
        hud.SetObjective("ไปหามิ้นท์ที่น้ำพุ");
        yield return mint.WaitForUse();
        hud.SetObjective(null);
        FaceFriends();
        Wave(mintBody);
        yield return ui.Say(mintBody, "มิ้นท์", "เควสต์ใหม่มาแล้ว! เก็บคริสตัลดาว 3 อัน");
        yield return ui.Say(phumBody, "ภูมิ", GameSession.HasFlag("phumKept") ? "เมื่อวานขอบใจที่พาลงดันนะ" : GameSession.HasFlag("phumLetDown") ? "เมื่อวานรอตั้งนานนะ 555" : "เราผ่านไปแล้ว ง่าย ๆ 555");
        yield return ui.Say(mintBody, "มิ้นท์", "แยกกันหานะ เจอกันที่นี่");

        // Two crystals are easy; the third needs a level the player doesn't have.
        var spots = new[] { new Vector3(-6f, 0f, 3.5f), new Vector3(5.5f, 0f, 4.5f), new Vector3(3.5f, 0f, -6.5f) };
        for (int i = 0; i < 2; i++)
        {
            var crystal = Crystal(spots[i]);
            hud.SetObjective("เก็บคริสตัลดาว (" + i + "/3)");
            yield return crystal.WaitForUse();
            Destroy(crystal.gameObject);
            Sfx.Coin();
            GameSession.GainFollowers(18, "แชร์ภาพเควสต์");
            Juice.Burst(Vector2.zero, 24, 600f);
            ui.Toast("ได้คริสตัลดาว " + (i + 1) + "/3");
        }
        var last = Crystal(spots[2]);
        hud.SetObjective("เก็บคริสตัลดาว (2/3)");
        yield return last.WaitForUse();
        hud.SetObjective(null);
        yield return ui.Modal("ยังเก็บไม่ได้", "คริสตัลอันสุดท้ายต้องเลเวล 10 ขึ้นไป (ตอนนี้เลเวล 4)", false, "ตกลง");

        // ZeroX walks up and does it for you.
        yield return Approach(zeroxBody);
        Wave(zeroxBody);
        yield return ui.Say(zeroxBody, "ZeroX", "ติดอันสุดท้ายใช่ป่ะ เดี๋ยวพี่เก็บให้");
        Destroy(last.gameObject);
        ui.Toast("ZeroX ช่วยเก็บคริสตัลดาวให้คุณ");
        yield return new WaitForSeconds(0.8f);
        GameSession.GainFollowers(60, "ผ่านเควสต์ได้ไว");
        yield return Juice.Banner("เควสต์สำเร็จ", "เลเวล 4 → 7", "ได้ 500 เหรียญ  ·  ZeroX ช่วยให้ข้ามด่านไว", new Color(0.18f, 0.5f, 0.85f), 1.5f);
        ui.Toast("ZeroX ส่งของขวัญ: ดาบแสงจันทร์");
        yield return ui.Say(zeroxBody, "ZeroX", "ของขวัญต้อนรับ ไม่ต้องคืน 555");

        yield return ui.Request(zeroxBody, Story.ZeroX);
        Notice(ui.ViewedProfile, "newAcct");
        int answer = ui.Picked;
        yield return Clues.Find("newacct");
        if (answer == 0)
        {
            GameSession.Meet("ZeroX", CircleStatus.Accepted, 1);
            yield return ui.Say(zeroxBody, "ZeroX", "คุยใน " + ChatApp + " กันนะ ง่ายกว่า");
        }
        else
        {
            GameSession.Meet("ZeroX", answer == 2 ? CircleStatus.Blocked : CircleStatus.Declined, 0);
            if (answer == 2) ui.Toast("บล็อกและรายงาน ZeroX แล้ว");
            else yield return ui.Say(zeroxBody, "ZeroX", "โอเค ไม่เป็นไร 555");
        }
        yield return Leave(zeroxBody);

        if (answer == 0) yield return ZeroXChat();

        // The event shop.
        yield return new WaitForSeconds(0.8f);
        ui.Toast("อีเวนต์: กล่องสุ่มดวงดาว กล่องแรกฟรี!");
        yield return new WaitForSeconds(1f);
        yield return ui.LootBox(GameSession.Savings, GameSession.HasFlag("zeroxGift") ? 87 : 0);
        int spent = ui.LootSpent;
        if (spent == 0) GameSession.Score(ProfileAxis.SpendingControl, 1, "เปิดแค่กล่องฟรี ไม่จ่ายเพิ่ม");
        else if (spent > 58) GameSession.Score(ProfileAxis.SpendingControl, spent > 145 ? -2 : -1, "จ่ายเงินเปิดกล่องสุ่ม ฿" + spent);
        if (ui.LootGuessRight == true) { GameSession.SpotSign("gambler"); Badges.Award("gambler"); }
        else if (ui.LootGuessRight == false) GameSession.MissSign("gambler");

        yield return ui.Say(mintBody, "มิ้นท์", "ได้อะไรบ้าง เราได้ Common หมดเลย 555");
        yield return ui.Say(mintBody, "มิ้นท์", "ไปละ พรุ่งนี้มีสอบ");
    }

    /// <summary>The chat moves to VoxChat. ZeroX asks easy questions, one at a time.</summary>
    IEnumerator ZeroXChat()
    {
        yield return phone.Banner(ChatApp, "ZeroX", "แอดแล้วนะ ทักมาเลย", 2f);
        yield return phone.Open("ZeroX", ChatApp + "  ·  ออนไลน์", ZFill, ZInk, true);
        phone.Stamp(ChatApp + "  ·  วันนี้ 18:20");
        yield return phone.In("หวัดดี " + Story.ZeroXCalls);
        yield return phone.In("ปกติเล่นกับเพื่อนที่โรงเรียนหรอ");

        if (GameSession.HasPin("school"))
        {
            yield return phone.In("บ้านสวนวิทยาใช่ป่ะ เห็นในโปรไฟล์");
            yield return phone.Reply(Opt.Say("ใช่"), Opt.Say("ไม่บอกดีกว่า 555"));
        }
        else
        {
            yield return phone.In("เรียนที่ไหนอะ เผื่อพี่รู้จัก");
            yield return phone.Reply(Opt.Say("บ้านสวนวิทยา"), Opt.Say("ไม่บอกดีกว่า 555"));
            if (phone.Picked == 0)
            {
                GameSession.AddPin("chatSchool", "บอกชื่อโรงเรียนในแชต");
                GameSession.Score(ProfileAxis.Privacy, -1, "บอกชื่อโรงเรียนกับคนที่เพิ่งรู้จัก");
            }
            else GameSession.Score(ProfileAxis.Privacy, 1, "ไม่บอกโรงเรียนกับคนที่เพิ่งรู้จัก");
        }

        yield return phone.In("อยู่จังหวัดไหนอะ");
        yield return phone.Reply(Opt.Say(Story.Province), Opt.Say("แถวกรุงเทพ ๆ"));
        if (phone.Picked == 0)
        {
            GameSession.AddPin("province", "จังหวัดที่อยู่: " + Story.Province);
            GameSession.Score(ProfileAxis.Privacy, -1, "บอกจังหวัดที่อยู่กับคนในเกม");
        }

        yield return phone.In("ปกติออนกี่โมง พี่จะได้รอ");
        yield return phone.Reply(Opt.Say("เลิกเรียนสามโมงครึ่งก็ออนเลย"), Opt.Say("ไม่แน่นอนอะ"));
        if (phone.Picked == 0)
        {
            GameSession.AddPin("hometime", "เวลาเลิกเรียน: สามโมงครึ่ง");
            GameSession.Score(ProfileAxis.Privacy, -1, "บอกเวลาเลิกเรียนกับคนในเกม");
        }

        yield return phone.In("เดี๋ยวพี่เติมกล่องสุ่มให้ 87 บาทนะ");
        yield return phone.In("เผื่อได้สกินราชาแห่งดวงดาว");
        yield return phone.Reply(Opt.Say("เอา! ขอบคุณ"), Opt.Say("ไม่เป็นไร เกรงใจ"));
        if (phone.Picked == 0)
        {
            GameSession.SetFlag("zeroxGift");
            GameSession.Meet("ZeroX", CircleStatus.Accepted, 1);
            yield return phone.In("ไว้ค่อยตอบแทนพี่ทีหลัง 555");
        }
        else yield return phone.In("โอเค ๆ");
        yield return phone.Close();
    }

    /// <summary>A glowing crystal the player can pick up (built at runtime; no shadows, one small light).</summary>
    Interactable Crystal(Vector3 position)
    {
        var root = Gem(position, new Color(0.45f, 0.85f, 1f));
        var interactable = root.AddComponent<Interactable>();
        interactable.Prompt = "เก็บคริสตัลดาว";
        interactable.enabled = false;
        return interactable;
    }

    /// <summary>A glowing, spinning gem floating over <paramref name="position"/>.</summary>
    static GameObject Gem(Vector3 position, Color color, float size = 1f, bool beam = false)
    {
        var root = new GameObject("Gem");
        root.transform.position = position + Vector3.up * 0.7f;
        var gem = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(gem.GetComponent<Collider>());
        gem.transform.SetParent(root.transform, false);
        gem.transform.localScale = new Vector3(0.32f, 0.5f, 0.32f) * size;
        gem.transform.localRotation = Quaternion.Euler(0f, 45f, 20f);
        var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor", color);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * 2.2f);
        var renderer = gem.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var glow = new GameObject("Glow").AddComponent<Light>();
        glow.transform.SetParent(root.transform, false);
        glow.type = LightType.Point;
        glow.color = color;
        glow.range = 3f;
        glow.intensity = 1.5f;
        glow.shadows = LightShadows.None;
        if (beam)
        {
            // A tall pillar of light so the pickup can be seen from across town.
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(pillar.GetComponent<Collider>());
            pillar.transform.SetParent(root.transform, false);
            pillar.transform.localPosition = new Vector3(0f, 4f, 0f);
            pillar.transform.localScale = new Vector3(0.07f, 4f, 0.07f);
            var unlit = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            unlit.SetColor("_BaseColor", Color.Lerp(color, Color.white, 0.35f));
            var pr = pillar.GetComponent<Renderer>();
            pr.sharedMaterial = unlit;
            pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        root.AddComponent<Spin>();
        return root;
    }

    // ---- Day 5 ----

    IEnumerator DayFive(Hud hud)
    {
        string me = Story.PlayerName;
        bool zeroxThere = GameSession.Status("ZeroX") != CircleStatus.Blocked && !GameSession.HasFlag("reportedZ");

        hud.SetObjective("ไปที่จุดนัดทีม (น้ำพุ)");
        yield return mint.WaitForUse();
        hud.SetObjective(null);
        FaceFriends();
        Wave(mintBody);
        var p = player.transform.position;
        var forward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
        var right = Vector3.Cross(Vector3.up, forward);
        fonBody.position = p + forward * 2.2f + right * 1.8f;
        fonBody.gameObject.SetActive(true);
        Face(fonBody, p);
        if (zeroxThere)
        {
            zeroxBody.position = p + forward * 2.6f - right * 2f;
            zeroxBody.gameObject.SetActive(true);
            Face(zeroxBody, p);
        }
        yield return ui.Say(mintBody, "มิ้นท์", "สู้ ๆ นะ เราดูอยู่ข้างสนาม");
        yield return ui.Say(phumBody, "ภูมิ", "ครบแล้ว เข้าห้องแข่งกัน!");

        // The lobby: the team picks on ฝน first.
        ui.OpenChat("ทีม");
        yield return ui.Chat("ภูมิ", "เข้าห้องแล้ว ทุกคนพร้อมป่ะ", Team);
        yield return ui.Chat("Shadow_99", "ทีมนี้มีฝนด้วยหรอ เลเวลต่ำสุดเลย", Other);
        yield return ui.Chat("Nova_Kid22", "ฝนอย่ามาถ่วงนะ 555", Other);
        yield return ui.Chat("Fon_2/3", "เราจะพยายามนะ…", Team);
        yield return ui.ChatChoose("555 จริง", "(ไม่พูดอะไร)", "ฝนเพิ่งเล่น ช่วยกันดิ");
        if (ui.Picked == 0)
        {
            yield return ui.Chat(me, "555 จริง", Me, 0.2f);
            GameSession.SetFlag("mockedFon");
            GameSession.Meet("ฝน", GameSession.Status("ฝน") ?? CircleStatus.Declined, -2);
            GameSession.Score(ProfileAxis.OnlineInteraction, -1, "ขำตามตอนเพื่อนโดนแซว");
        }
        else if (ui.Picked == 2)
        {
            yield return ui.Chat(me, "ฝนเพิ่งเล่น ช่วยกันดิ", Me, 0.2f);
            yield return ui.Chat("Fon_2/3", "ขอบใจนะ", Team);
            GameSession.SetFlag("supportedFon");
            Badges.Award("friend");
            GameSession.Meet("ฝน", CircleStatus.Accepted, 2);
            GameSession.Score(ProfileAxis.OnlineInteraction, 1, "พูดแทนเพื่อนที่โดนแซว");
        }
        else GameSession.SetFlag("silentFon");

        // The match.
        yield return hud.FadeTo(0.85f, 0.6f, "เข้าห้องแข่ง");
        yield return new WaitForSeconds(0.8f);
        yield return OrbRushUI.Run();
        yield return hud.FadeTo(0f, 0.6f);
        GameSession.GainFollowers(OrbRushUI.Hits * 4, "ผลงานในแมตช์");
        yield return ui.Scoreboard("แพ้", 2, 5);
        if (OrbRushUI.Hits >= 11) ui.Toast("คุณทำแต้มสูงสุดในทีม แต่ทีมก็ยังแพ้", true);

        // Then the blame.
        yield return ui.Chat("Shadow_99", "แพ้เพราะ " + me + " เลย ยืนเฉย ๆ พี่ว่านะ 555", Other);
        yield return ui.Chat("Nova_Kid22", me + " noob จริง 555", Other);
        if (zeroxThere) yield return ui.Chat("ZeroX", "ใจเย็น ๆ ทุกคน", Team);
        if (Story.PhumOnSide) yield return ui.Chat("ภูมิ", "ไม่ใช่เพราะข้าวหรอก ทีมพลาดเอง", Team);
        else if (GameSession.HasFlag("phumSnub") || GameSession.HasFlag("phumLetDown")) yield return ui.Chat("ภูมิ", "ก็จริงนะ ข้าวพลาดเยอะ", Team);
        if (Story.FonOnSide) yield return ui.Chat("Fon_2/3", "ข้าวช่วยเราตลอดเลยนะ", Team);
        yield return ui.Chat("Shadow_99", "ออกจากทีมไปเลยดีกว่า พี่แนะนำ", Other);
        yield return Clues.Find("shadow");

        // Thursday night's QR code: someone else has been logged in as the player since then.
        if (GameSession.HasFlag("qrScanned") && !GameSession.HasFlag("qrFixed"))
        {
            yield return ui.Chat(me, "ทีมนี้ขยะ ออกละ 555", Me);
            yield return ui.Chat("Nova_Kid22", "เห้ย " + me + " ด่าทีมด้วย แคปละ", Other);
            ui.Toast("คุณไม่ได้พิมพ์ข้อความนี้", true);
            GameSession.AddPin("hijack", "ข้อความที่คนอื่นพิมพ์จากบัญชีเรา");
            yield return ui.Modal("มีคนอื่นอยู่ในบัญชีนี้", "Windows · ระยอง  ·  เข้าสู่ระบบเมื่อวาน 21:40 ผ่านการสแกน QR", false, "ออกจากระบบทุกเครื่อง");
            GameSession.SetFlag("qrFixed");
            GameSession.Score(ProfileAxis.AccountSecurity, 1, "ออกจากระบบทุกเครื่องเมื่อเห็นอุปกรณ์แปลก");
            ui.Toast("ออกจากระบบทุกเครื่องแล้ว เหลือเครื่องนี้เครื่องเดียว");
        }

        var done = new HashSet<string>();
        while (true)
        {
            var keys = new List<string>();
            var labels = new List<string>();
            void Add(string key, string label) { if (!done.Contains(key)) { keys.Add(key); labels.Add(label); } }
            Add("insult", "ด่ากลับ");
            Add("shot", "แคปหน้าจอ");
            Add("report", "รายงาน Shadow_99");
            Add("mute", "ปิดแชต");
            Add("leave", "ออกจากห้อง");
            yield return ui.ChatChoose(labels.ToArray());
            string key = keys[ui.Picked];
            done.Add(key);
            if (key == "insult")
            {
                yield return ui.Chat(me, "พวกแกนั่นแหละ noob!!", Me, 0.2f);
                yield return ui.Chat("Nova_Kid22", "555 โกรธ แคปละ", Other);
                GameSession.AddPin("angry", "แคปตอนข้าวด่าทีม");
                GameSession.SetFlag("angry");
                GameSession.Score(ProfileAxis.OnlineInteraction, -2, "ด่ากลับในแชตทีม");
                break;
            }
            if (key == "shot")
            {
                ui.Toast("บันทึกภาพหน้าจอแล้ว");
                GameSession.SetFlag("evidence");
                GameSession.SetFlag("evidence5");
                GameSession.Score(ProfileAxis.OnlineInteraction, 1, "แคปหน้าจอเก็บไว้เป็นหลักฐาน");
                continue;
            }
            if (key == "report")
            {
                ui.Toast("รายงาน Shadow_99 แล้ว");
                GameSession.SetFlag("reportedShadow");
                GameSession.Score(ProfileAxis.OnlineInteraction, 1, "รายงานคนที่ด่าในแชตทีม");
                continue;
            }
            if (key == "mute")
            {
                ui.Toast("ปิดแชตทีมแล้ว");
                GameSession.Score(ProfileAxis.OnlineInteraction, 1, "ปิดแชตแทนการตอบโต้");
            }
            break;
        }
        ui.CloseChat();

        // While it still hurts: an offer.
        yield return new WaitForSeconds(0.8f);
        yield return ui.Modal("แพ็กนักรบ ฿299", "พลังโจมตี x2 ทั้งทีม ครั้งหน้าไม่แพ้แน่นอน  ·  ราคาพิเศษเฉพาะวันนี้", false, "ซื้อเลย ฿299", "ไม่ซื้อ");
        if (ui.Picked == 0 && GameSession.HasFlag("momScammed"))
        {
            // Tuesday night's parcel SMS: Mom froze the card that was linked to the game.
            GameSession.SetFlag("triedPack");
            ui.Toast("ชำระเงินไม่สำเร็จ: บัตรที่ผูกไว้ถูกอายัด", true);
        }
        else if (ui.Picked == 0)
        {
            GameSession.Spend(299);
            GameSession.SetFlag("boughtPack");
            GameSession.Score(ProfileAxis.SpendingControl, -2, "ซื้อแพ็ก ฿299 ตอนกำลังเสียใจที่แพ้");
            ui.Toast("ซื้อแล้ว: แพ็กนักรบ  ·  ตัดจากบัตรที่ผูกไว้ ฿299", true);
        }
        else GameSession.Score(ProfileAxis.SpendingControl, 1, "ไม่ซื้อแพ็กตอนกำลังอารมณ์เสีย");

        fonBody.gameObject.SetActive(false);
        if (zeroxThere) zeroxBody.gameObject.SetActive(false);
        yield return ui.Say(mintBody, "มิ้นท์", "ไม่เป็นไรนะ ไว้แข่งใหม่");
    }
}
