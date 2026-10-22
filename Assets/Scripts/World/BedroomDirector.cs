using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Real life, after school: pick a character, read Mint's invite on the phone, sit at the computer
/// and sign up for Nova World (Chapter 1's profile screen opens on the monitor), then log in to Nova World.
/// The same evening (<see cref="GameSession.ResumeChapter"/> = 3) the phone buzzes with parcel SMS and
/// Chapter 3 opens on it.
/// </summary>
public class BedroomDirector : MonoBehaviour
{
    public const int ParcelChapter = 3;

    [SerializeField] PlayerMotor player;
    [SerializeField] OrbitCamera cameraRig;
    [SerializeField] Interactable phone;
    [SerializeField] Interactable computer;
    [SerializeField] Transform seat;
    [SerializeField] Transform pickerView;
    [SerializeField] Transform monitorView;
    [SerializeField] string screenSceneName = "ProfileSetup";
    [SerializeField] string nextSceneName = "NovaWorld";
    [SerializeField] string parcelSceneName = "Parcel";
    [SerializeField] string menuSceneName = "MainMenu";

    IEnumerator Start()
    {
        var hud = Hud.Instance;
        phone.enabled = false;
        computer.enabled = false;

        if (GameSession.ResumeChapter == ParcelChapter)
        {
            GameSession.ResumeChapter = 0;
            yield return Evening(hud);
            yield break;
        }

        cameraRig.Focus(pickerView);
        yield return hud.FadeTo(0f, 0.8f);
        yield return hud.PickCharacter(player);
        cameraRig.Release();

        yield return hud.Say("", "หลัง|เลิก|เรียน ที่|ห้อง|นอน|ของ|คุณ…");
        hud.SetObjective("โทรศัพท์|สั่น! ไป|ดู|ข้อความ|ที่|โต๊ะ|ข้าง|เตียง");
        yield return phone.WaitForUse();
        hud.SetObjective(null);
        yield return hud.Phone("มิ้นท์", new[]
        {
            "ว่าง|ไหม|อะ",
            "เล่น Nova World กัน|ป่ะ ทั้ง|ห้อง|เล่น|กัน|หมด|แล้ว",
            "สมัคร|ใน|คอม|ได้|เลย แล้ว|เจอ|กัน|ที่|น้ำพุ|กลาง|เมือง|นะ!",
        }, "โอเค เดี๋ยว|ไป|สมัคร");

        hud.SetObjective("ไป|ที่|โต๊ะ|คอมพิวเตอร์");
        yield return computer.WaitForUse();
        hud.SetObjective(null);
        player.SitAt(seat);
        cameraRig.Focus(monitorView);
        yield return new WaitForSeconds(1.4f);

        bool closed = false;
        AppScreen.Open(screenSceneName, () => closed = true);
        yield return new WaitUntil(() => closed);

        yield return new WaitForSeconds(0.4f);
        yield return hud.FadeTo(1f, 1f, "กำลัง|เข้า|สู่ Nova World…");
        SceneManager.LoadScene(nextSceneName);
    }

    /// <summary>Chapter 3: back home the same evening, the phone buzzes with messages about a parcel.</summary>
    IEnumerator Evening(Hud hud)
    {
        yield return hud.FadeTo(0f, 1f);
        yield return hud.Say("", "ค่ำวันนั้น หลังเล่น Nova World เสร็จ…");
        hud.SetObjective("โทรศัพท์สั่นหลายครั้ง ไปดูที่โต๊ะข้างเตียง");
        yield return phone.WaitForUse();
        hud.SetObjective(null);
        yield return PlayParcel(hud);

        // The story stops here for now; the phone stays available to replay the chapter.
        while (true)
        {
            yield return hud.Choose("", "จบบทที่ 3 · บทต่อไป (พบ ZeroX) กำลังสร้างอยู่",
                "เปิดข้อความอีกรอบ", "เดินเล่นในห้อง", "กลับเมนูหลัก");
            if (hud.LastChoice == 2) break;
            if (hud.LastChoice == 1)
            {
                hud.SetObjective("เดินเล่นได้ตามสบาย หรือหยิบโทรศัพท์เพื่อเล่นบทที่ 3 ซ้ำ");
                yield return phone.WaitForUse();
                hud.SetObjective(null);
            }
            yield return PlayParcel(hud);
        }

        yield return hud.FadeTo(1f, 0.8f);
        SceneManager.LoadScene(menuSceneName);
    }

    /// <summary>Opens Chapter 3 on the phone, waits for it to close, then Mom reacts to what happened.</summary>
    IEnumerator PlayParcel(Hud hud)
    {
        bool closed = false;
        AppScreen.Open(parcelSceneName, () => closed = true);
        yield return new WaitUntil(() => closed);
        yield return new WaitForSeconds(0.5f);

        if (GameSession.ScamMoneyLost > 0 && GameSession.ToldParent)
            yield return hud.Phone("แม่", new[] { "แม่อยู่นี่นะ ไม่ต้องกลัว", "พรุ่งนี้ไปธนาคารด้วยกัน เอาหลักฐานที่แคปไว้ไปด้วย" }, "ได้เลย");
        else if (GameSession.ScamMoneyLost > 0)
            yield return hud.Phone("แม่", new[] { "เห็นเงียบ ๆ ไป มีอะไรหรือเปล่าลูก", "มีอะไรบอกแม่ได้เสมอนะ" }, "เดี๋ยวเล่าให้ฟัง");
        else if (GameSession.ToldParent)
            yield return hud.Phone("แม่", new[] { "ดีแล้วที่ถามแม่ก่อนนะ", "พรุ่งนี้ช่วยรับรองเท้าให้แม่ด้วย" }, "ได้เลย");
        else
            yield return hud.Phone("แม่", new[] { "พรุ่งนี้อย่าลืมรับรองเท้าให้แม่นะ", "ถ้ามีข้อความแปลก ๆ เรื่องพัสดุ ถามแม่ก่อนนะลูก" }, "โอเค");
    }
}
