using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Inside Nova World as an avatar: meet Mint and ภูมิ at the fountain, then the "free skin" message arrives
/// (Chapter 2's phishing screen opens over the game). Friends react to what the player did.
/// The name tag above the avatar shows the real name if the player made it public in Chapter 1.
/// </summary>
public class NovaWorldDirector : MonoBehaviour
{
    static readonly int WaveId = Animator.StringToHash("Wave");

    [SerializeField] PlayerMotor player;
    [SerializeField] Text playerNameTag;
    [SerializeField] Interactable mint;
    [SerializeField] Transform mintBody;
    [SerializeField] Transform phumBody;
    [SerializeField] string phishingSceneName = "Phishing";
    [SerializeField] string menuSceneName = "MainMenu";

    IEnumerator Start()
    {
        var hud = Hud.Instance;
        mint.enabled = false;
        var profile = GameSession.Profile;
        playerNameTag.text = profile != null ? profile.DisplayName : "player";

        yield return hud.FadeTo(0f, 1f);
        hud.SetObjective("ไป|หา|มิ้นท์|ที่|น้ำพุ|กลาง|เมือง");
        yield return mint.WaitForUse();
        hud.SetObjective(null);

        Face(mintBody, player.transform.position);
        Face(phumBody, player.transform.position);
        Wave(mintBody);
        yield return hud.Say("มิ้นท์", "มา|แล้ว! ยินดี|ต้อน|รับ|สู่ Nova World");
        if (profile != null && profile.shareFullName)
            yield return hud.Say("ภูมิ", "เห็น|ชื่อ|จริง|เธอ|ลอย|อยู่|บน|หัว|เลย ใคร ๆ ก็|เห็น|นะ");
        yield return hud.Say("ภูมิ", "คืน|นี้|ได้|ยิน|ว่า|มี|อีเวนต์|แจก|สกิน|ด้วย");
        yield return hud.Say("มิ้นท์", "จริง|ดิ? ถ้า|ได้|สกิน Legendary คง|เท่|มาก");

        yield return new WaitForSeconds(1.2f);
        yield return hud.Notice("ข้อความ|ใหม่", "จาก NovaW0rld_Event\n“รับ|สกิน Legendary ฟรี!”", "เปิด|อ่าน");
        yield return PlayInbox(hud);

        // The story stops here for now. Mint stays available so the player always has a next step:
        // replay the inbox (different choices lead elsewhere, e.g. the stolen-account aftermath) or leave.
        yield return hud.Choose("", "จบ|บท|ที่ 2 บท|ต่อ|ไป (พบ ZeroX) กำลัง|สร้าง|อยู่", "เดิน|เล่น|ต่อ", "กลับ|เมนู|หลัก");
        bool leave = hud.LastChoice == 1;
        while (!leave)
        {
            hud.SetObjective("เดิน|เล่น|ได้|ตาม|สบาย หรือ|คุย|กับ|มิ้นท์|เพื่อ|เล่น|บท|ที่ 2 ซ้ำ");
            yield return mint.WaitForUse();
            hud.SetObjective(null);
            Face(mintBody, player.transform.position);

            yield return hud.Say("มิ้นท์", "บาง|คน|ใน|ห้อง|โดน|ขโมย|บัญชี|ไป|แล้ว ต้อง|รีบ|กู้|คืน|กัน|วุ่น|เลย");
            yield return hud.Choose("มิ้นท์", "อยาก|ลอง|เปิด|กล่อง|ข้อความ|อีก|รอบ|ไหม? ลอง|เลือก|ต่าง|จาก|เดิม ผล|ก็|จะ|ต่าง|ไป",
                "เปิด|กล่อง|ข้อความ|อีก|รอบ", "กลับ|เมนู|หลัก", "ไว้|ก่อน");
            leave = hud.LastChoice == 1;
            if (hud.LastChoice == 0) yield return PlayInbox(hud);
        }

        yield return hud.FadeTo(1f, 0.8f);
        SceneManager.LoadScene(menuSceneName);
    }

    /// <summary>Opens Chapter 2's inbox over the world, waits for it to close, then lets the friends react.</summary>
    IEnumerator PlayInbox(Hud hud)
    {
        bool closed = false;
        AppScreen.Open(phishingSceneName, () => closed = true);
        yield return new WaitUntil(() => closed);
        yield return new WaitForSeconds(0.5f);

        int result = GameSession.Decisions.Where(d => d.chapter == 2).Sum(d => d.change);
        if (GameSession.AccountStolen)
        {
            if (GameSession.ScamSpreadTo > 0)
                yield return hud.Say("ภูมิ", "เฮ้ย เมื่อ|กี้|บัญชี|เธอ|ส่ง|ลิงก์|แปลก ๆ มา|หา|เรา|ด้วย");
            if (GameSession.WarnedFriends)
                yield return hud.Say("มิ้นท์", "ดี|ที่|รีบ|บอก|ทุก|คน|นะ ฉัน|เลย|ไม่|กด|ลิงก์|นั้น");
            else if (GameSession.ScamSpreadTo > 0)
                yield return hud.Say("มิ้นท์", "ฉัน|เกือบ|กด|แล้ว นึก|ว่า|เธอ|ส่ง|มา|เอง|จริง ๆ");
            else
                yield return hud.Say("มิ้นท์", "กู้|บัญชี|คืน|ทัน|เลย|นะ ยัง|ไม่|มี|ใคร|ได้|ลิงก์|นั้น");
        }
        else if (result > 0)
        {
            yield return hud.Say("มิ้นท์", "ดี|ที่|รี|พอร์ต|นะ ฉัน|ก็|ได้|ข้อความ|นั้น|เหมือน|กัน");
        }
        else
        {
            yield return hud.Say("ภูมิ", "ฉัน|ก็|ได้|ข้อความ|นั้น เกือบ|กด|แล้ว…");
        }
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
