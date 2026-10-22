using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Real life, after school: pick a character, read Mint's invite on the phone, sit at the computer
/// and sign up for Nova World (Chapter 1's profile screen opens on the monitor), then log in to Nova World.
/// </summary>
public class BedroomDirector : MonoBehaviour
{
    [SerializeField] PlayerMotor player;
    [SerializeField] OrbitCamera cameraRig;
    [SerializeField] Interactable phone;
    [SerializeField] Interactable computer;
    [SerializeField] Transform seat;
    [SerializeField] Transform pickerView;
    [SerializeField] Transform monitorView;
    [SerializeField] string screenSceneName = "ProfileSetup";
    [SerializeField] string nextSceneName = "NovaWorld";

    IEnumerator Start()
    {
        var hud = Hud.Instance;
        phone.enabled = false;
        computer.enabled = false;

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
}
