using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Chapter 2 - "Free Legendary Skin" (phishing).
/// Cause: a too-good-to-be-true message with a countdown lands in the player's Nova World inbox.
/// Choice: click the link, inspect the message, ask Mint, or check the official site, then report or not.
/// Consequence: typing a password on the fake page gets the account stolen and used to scam friends.
/// Reflection: which red flags were there, which ones the player noticed, and what they chose.
/// </summary>
public class PhishingController : MonoBehaviour
{
    const int Chapter = 2;
    const float CountdownSeconds = 60f;
    const float RevealDelay = 1.1f;

    enum Outcome { Stolen, Escaped, Reported }

    /// <summary>A part of the scam message the player can tap while inspecting it.</summary>
    struct Spot
    {
        public string name;
        public string explanation;
        public bool redFlag;
    }

    // Order matches the hotspot buttons the scene builder creates.
    static readonly Spot[] Spots =
    {
        new Spot { redFlag = true, name = "ชื่อผู้ส่งแปลก ๆ",
            explanation = "ชื่อผู้ส่ง|ใช้|เลข 0 แทน|ตัว o (NovaW0rld) และ|ไม่มี|เครื่องหมาย|ยืนยัน|บัญชี|ทางการ" },
        new Spot { redFlag = false, name = "เวลาที่ส่ง",
            explanation = "เวลา|ที่ส่ง|ดู|ปกติ|ดี ส่วนนี้|ไม่ได้|บอก|อะไร|มากนัก" },
        new Spot { redFlag = false, name = "เรียกชื่อในเกมของคุณ",
            explanation = "การ|เรียก|ชื่อ|ใน|เกม|ของคุณ|ไม่ได้|แปลว่า|เป็น|ของจริง เพราะ|ใคร|ก็|เห็น|ชื่อ|ใน|เกม|ของคุณ|ได้" },
        new Spot { redFlag = true, name = "ของฟรีที่ดีเกินจริง",
            explanation = "สกิน|ระดับ Legendary ปกติ|ต้อง|ซื้อ|หรือ|เล่น|กิจกรรม|นาน|มาก การ|แจก|ฟรี|ให้|คน|ที่|ถูก|เลือก|เป็น|เหยื่อ|ล่อ|ที่|พบ|บ่อย" },
        new Spot { redFlag = false, name = "รูปสกิน",
            explanation = "รูป|สวย|ไม่ได้|แปลว่า|เป็น|ของจริง ใคร|ก็|คัดลอก|รูป|จาก|เกม|มา|ใช้|ได้" },
        new Spot { redFlag = true, name = "นับถอยหลังเร่งให้รีบ",
            explanation = "การ|เร่ง|เวลา|ทำให้|เรา|ไม่ทัน|คิด ลอง|สังเกต|ดู: พอ|หมด|เวลา ตัว|นับ|ก็|เริ่ม|ใหม่" },
        new Spot { redFlag = true, name = "ขอรหัสผ่าน",
            explanation = "เกม|จริง|ไม่|ขอ|รหัสผ่าน|ผ่าน|ข้อความ|หรือ|ลิงก์ ใส่|รหัสผ่าน|เฉพาะ|ใน|แอป|หรือ|เว็บ|ที่|เรา|เข้า|เอง|เท่านั้น" },
        new Spot { redFlag = true, name = "ลิงก์ไม่ใช่เว็บทางการ",
            explanation = "ลิงก์|คือ nova-w0rld-gift.com ไม่ใช่ novaworld.com และ|ขึ้นต้น|ด้วย http ไม่มี s" },
    };

    static readonly Color FoundTint = new Color(0.86f, 0.22f, 0.26f);
    static readonly Color CheckedTint = new Color(0.55f, 0.55f, 0.65f);

    [Tooltip("Scene loaded after the reflection. Must be added to Build Profiles / Build Settings.")]
    [SerializeField] string nextSceneName = "MainMenu";

    [Header("Lobby")]
    [SerializeField] Image playerPhoto;
    [SerializeField] Text playerName;
    [SerializeField] Text skinCount;
    [SerializeField] GameObject skinIcons;

    [Header("Message")]
    [SerializeField] Text greeting;
    [SerializeField] Text countdown;
    [SerializeField] Button[] spots;
    [SerializeField] GameObject choices;
    [SerializeField] Button inspectButton;
    [SerializeField] Button askFriendButton;
    [SerializeField] Button officialSiteButton;
    [SerializeField] Button reportButton;

    [Header("Inspect")]
    [SerializeField] GameObject inspectBar;
    [SerializeField] Text inspectInfo;
    [SerializeField] Text inspectCounter;

    [Header("Friend chat")]
    [SerializeField] GameObject friendPanel;
    [SerializeField] Text friendReply;
    [SerializeField] Button closeFriendButton;

    [Header("Official site")]
    [SerializeField] GameObject officialSitePanel;

    [Header("Fake site")]
    [SerializeField] GameObject fakeSitePanel;
    [SerializeField] Text fakeCountdown;
    [SerializeField] Text fakeUsername;
    [SerializeField] Text fakePassword;
    [SerializeField] Button fakeLoginButton;
    [SerializeField] Button closeTabButton;
    [SerializeField] Text fakeStatus;

    [Header("Outcome")]
    [SerializeField] GameObject outcomePanel;
    [SerializeField] Text outcomeTitle;
    [SerializeField] Text outcomeBody;
    [SerializeField] GameObject outcomeContinue;

    [Header("Reflection")]
    [SerializeField] GameObject reflectionPanel;
    [SerializeField] Text reflectionChoices;
    [SerializeField] Text reflectionFlags;
    [SerializeField] Text reflectionScore;

    readonly bool[] found = new bool[Spots.Length];
    readonly List<string> choiceLog = new List<string>();
    float timeLeft = CountdownSeconds;
    bool askedFriend;
    bool passwordTyped;
    string handle;

    void Awake()
    {
        var profile = GameSession.Profile;
        handle = profile != null ? profile.handle : "player" + Random.Range(1000, 10000);
        playerPhoto.sprite = ProfilePictureArt.Get(profile != null ? profile.photo : ProfilePhoto.Avatar);
        playerName.text = profile != null ? profile.DisplayName : "@" + handle;
        greeting.text = $"สวัสดี @{handle}!";
        fakeUsername.text = handle;

        for (int i = 0; i < spots.Length; i++)
        {
            int index = i;
            spots[i].onClick.AddListener(() => InspectSpot(index));
        }

        SetInspecting(false);
        reportButton.gameObject.SetActive(false);
        friendPanel.SetActive(false);
        officialSitePanel.SetActive(false);
        fakeSitePanel.SetActive(false);
        outcomePanel.SetActive(false);
        reflectionPanel.SetActive(false);
    }

    void Update()
    {
        // The "limited time" never runs out: it quietly starts again from the top.
        timeLeft -= Time.unscaledDeltaTime;
        if (timeLeft <= 0f) timeLeft += CountdownSeconds;

        int seconds = Mathf.Min(Mathf.FloorToInt(timeLeft), 59);
        string clock = $"00:{seconds:00}";
        countdown.text = clock;
        fakeCountdown.text = "สิทธิ์จะหมดใน " + clock;
    }

    // ---- Choices on the message ----

    public void ClickLink()
    {
        Log("กดลิงก์ในข้อความ");
        passwordTyped = false;
        fakePassword.text = "";
        fakeStatus.text = "";
        fakeLoginButton.interactable = false;
        closeTabButton.interactable = true;
        fakeSitePanel.SetActive(true);
    }

    public void StartInspecting()
    {
        Log("ตรวจสอบข้อความก่อน");
        inspectButton.interactable = false;
        inspectInfo.text = "แตะ|ส่วน|ที่|คุณ|คิดว่า|น่าสงสัย|ใน|ข้อความ";
        SetInspecting(true);
        RefreshCounter();
    }

    public void FinishInspecting()
    {
        int count = FoundCount();
        choiceLog[choiceLog.Count - 1] = $"ตรวจสอบข้อความก่อน (พบจุดน่าสงสัย {count} จุด)";
        SetInspecting(false);
        reportButton.gameObject.SetActive(true);
    }

    public void AskFriend()
    {
        Log("ถามมิ้นท์ก่อน");
        askedFriend = true;
        askFriendButton.interactable = false;
        friendPanel.SetActive(true);
        StartCoroutine(FriendReplies());
    }

    public void CloseFriend()
    {
        friendPanel.SetActive(false);
        reportButton.gameObject.SetActive(true);
    }

    public void OpenOfficialSite()
    {
        Log("เข้าเว็บ Nova World เอง");
        officialSiteButton.interactable = false;
        officialSitePanel.SetActive(true);
    }

    public void CloseOfficialSite()
    {
        officialSitePanel.SetActive(false);
        reportButton.gameObject.SetActive(true);
    }

    public void Report()
    {
        Log("รายงานข้อความหลอกลวง");
        ShowOutcome(Outcome.Reported);
    }

    // ---- Fake login page ----

    /// <summary>Tapping the password box stands for typing it; the game never asks for a real password.</summary>
    public void TypePassword()
    {
        if (passwordTyped) return;
        passwordTyped = true;
        StartCoroutine(TypeDots());
    }

    public void SubmitFakeLogin()
    {
        Log("ใส่รหัสผ่านในหน้าเว็บนั้น");
        fakeLoginButton.interactable = false;
        closeTabButton.interactable = false;
        StartCoroutine(FakeLogin());
    }

    public void CloseFakeSite()
    {
        Log("ปิดหน้าเว็บ");
        fakeSitePanel.SetActive(false);
        ShowOutcome(Outcome.Escaped);
    }

    // ---- Outcome and reflection ----

    public void ShowReflection()
    {
        outcomePanel.SetActive(false);
        reflectionPanel.SetActive(true);

        var chosen = new StringBuilder();
        for (int i = 0; i < choiceLog.Count; i++)
            chosen.Append(i + 1).Append(".  ").Append(choiceLog[i]).Append('\n');
        reflectionChoices.text = chosen.ToString();

        var flags = new StringBuilder();
        for (int i = 0; i < Spots.Length; i++)
        {
            if (!Spots[i].redFlag) continue;
            flags.Append(found[i] ? "<color=#28A86B>● คุณสังเกตเห็น</color>  " : "<color=#9A98AA>○ ยังไม่ได้สังเกต</color>  ")
                 .Append("<b>").Append(Spots[i].name).Append("</b>\n")
                 .Append(Spots[i].explanation).Append("\n\n");
        }
        reflectionFlags.text = flags.ToString().TrimEnd();

        int score = GameSession.Score(ProfileAxis.AccountSecurity);
        reflectionScore.text = $"{GameSession.AxisName(ProfileAxis.AccountSecurity)}  <b>{(score > 0 ? "+" : "")}{score}</b>";
    }

    public void Continue()
    {
        // Opened on the 3D world's computer or game screen: just close. Played on its own: go to the next scene.
        if (!AppScreen.Close()) SceneManager.LoadScene(nextSceneName);
    }

    void ShowOutcome(Outcome outcome)
    {
        GameSession.ForgetChapter(Chapter);
        GameSession.AccountStolen = outcome == Outcome.Stolen;

        string[] lines;
        switch (outcome)
        {
            case Outcome.Stolen:
                GameSession.Record(Chapter, ProfileAxis.AccountSecurity, -3, "ใส่รหัสผ่านในเว็บปลอมที่มาจากข้อความแจกของฟรี");
                outcomeTitle.text = "เกิดอะไรขึ้นกับบัญชีของคุณ?";
                lines = new[]
                {
                    "แจ้งเตือน: มี|การ|เข้า|สู่|ระบบ|บัญชี|ของคุณ|จาก|อุปกรณ์|ใหม่",
                    "รหัสผ่าน|ของคุณ|ถูก|เปลี่ยน คุณ|ล็อกอิน|ไม่ได้|แล้ว",
                    "สกิน|ทั้ง 3 ชิ้น|ถูก|โอน|ไป|ให้|บัญชี|อื่น",
                    "มิ้นท์: “ทำไม|ส่ง|ลิงก์|แจก|สกิน|ฟรี|มา|ให้|ทั้ง|ห้อง|เลย|อะ?”",
                    "คุณ|ต้อง|ติดต่อ|ฝ่าย|ช่วยเหลือ|เพื่อ|กู้|บัญชี|คืน ซึ่ง|ใช้|เวลา|หลาย|วัน",
                };
                skinCount.text = "0 ชิ้น";
                skinIcons.SetActive(false);
                break;

            case Outcome.Escaped:
                GameSession.Record(Chapter, ProfileAxis.AccountSecurity, -1, "กดลิงก์จากข้อความที่ไม่รู้ว่าใครส่งมา");
                outcomeTitle.text = "คุณปิดหน้าเว็บทัน";
                lines = new[]
                {
                    "บัญชี|และ|สกิน|ของคุณ|ยัง|ปลอดภัย",
                    "แต่|ลิงก์|อันตราย|บาง|อัน แค่|กด|เข้าไป|ก็|แอบ|ติดตั้ง|โปรแกรม|แปลก ๆ ได้",
                    "มิ้นท์: “เพื่อน|ใน|ห้อง|โดน|ขโมย|บัญชี|ไป 2 คน|แล้ว เพราะ|ข้อความ|นี้|แหละ”",
                };
                break;

            default:
                GameSession.Record(Chapter, ProfileAxis.AccountSecurity, 2, "ตรวจสอบก่อน แล้วรายงานข้อความหลอกลวง");
                outcomeTitle.text = "คุณรายงานข้อความนี้แล้ว";
                lines = new[]
                {
                    "Nova World ตรวจสอบ|และ|ปิด|บัญชี NovaW0rld_Event แล้ว",
                    "บัญชี|และ|สกิน|ของคุณ|ปลอดภัย",
                    askedFriend
                        ? "มิ้นท์: “ดี|นะ|ที่|ถาม|กัน|ก่อน เพื่อน|ใน|ห้อง|โดน|ขโมย|บัญชี|ไป 2 คน|แล้ว”"
                        : "มิ้นท์: “เพื่อน|ใน|ห้อง|โดน|ขโมย|บัญชี|ไป 2 คน|แล้ว ดี|นะ|ที่|เธอ|ไม่|กด”",
                };
                break;
        }

        Debug.Log($"[Phishing] {outcome}, red flags noticed {FoundCount()}/{RedFlagCount()}: {string.Join(" > ", choiceLog)}");
        friendPanel.SetActive(false);
        officialSitePanel.SetActive(false);
        outcomePanel.SetActive(true);
        StartCoroutine(RevealLines(lines));
    }

    IEnumerator RevealLines(string[] lines)
    {
        outcomeContinue.SetActive(false);
        outcomeBody.text = "";
        var shown = new StringBuilder();
        foreach (string line in lines)
        {
            yield return new WaitForSecondsRealtime(RevealDelay);
            shown.Append("•  ").Append(line).Append("\n\n");
            outcomeBody.text = shown.ToString();
        }
        yield return new WaitForSecondsRealtime(RevealDelay * 0.5f);
        outcomeContinue.SetActive(true);
    }

    IEnumerator FriendReplies()
    {
        closeFriendButton.interactable = false;
        friendReply.text = "มิ้นท์กำลังพิมพ์...";
        yield return new WaitForSecondsRealtime(1.5f);
        friendReply.text = "อย่า|เพิ่ง|กด|นะ! พี่|เรา|เคย|โดน|แบบ|นี้ บัญชี|หาย|เลย ลอง|เข้า|เว็บ Nova World เอง|ดู|ว่า|มี|ประกาศ|จริง|ไหม";
        closeFriendButton.interactable = true;
    }

    IEnumerator TypeDots()
    {
        for (int i = 1; i <= 8; i++)
        {
            fakePassword.text = new string('•', i);
            yield return new WaitForSecondsRealtime(0.08f);
        }
        fakeLoginButton.interactable = true;
    }

    IEnumerator FakeLogin()
    {
        fakeStatus.text = "กำลังยืนยันสิทธิ์...";
        yield return new WaitForSecondsRealtime(1.6f);
        fakeStatus.text = "<color=#DB3842>เกิดข้อผิดพลาด กรุณาลองใหม่ภายหลัง</color>";
        yield return new WaitForSecondsRealtime(1.6f);
        fakeSitePanel.SetActive(false);
        ShowOutcome(Outcome.Stolen);
    }

    // ---- Inspect mode ----

    void InspectSpot(int index)
    {
        var spot = Spots[index];
        found[index] = true;

        var button = spots[index];
        button.image.color = spot.redFlag ? FoundTint : CheckedTint;
        var colors = button.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 0.18f);
        colors.highlightedColor = new Color(1f, 1f, 1f, 0.26f);
        colors.selectedColor = colors.normalColor;
        button.colors = colors;

        inspectInfo.text = spot.redFlag
            ? $"<color=#DB3842><b>น่าสงสัย: {spot.name}</b></color>\n{spot.explanation}"
            : $"<b>ส่วนนี้ยังไม่น่าสงสัย</b>\n{spot.explanation}";
        RefreshCounter();
    }

    void SetInspecting(bool inspecting)
    {
        choices.SetActive(!inspecting);
        inspectBar.SetActive(inspecting);
        foreach (var spot in spots)
            spot.interactable = inspecting;
    }

    void RefreshCounter()
    {
        inspectCounter.text = $"พบจุดน่าสงสัย {FoundCount()}/{RedFlagCount()}";
    }

    int FoundCount()
    {
        int count = 0;
        for (int i = 0; i < Spots.Length; i++)
            if (found[i] && Spots[i].redFlag) count++;
        return count;
    }

    static int RedFlagCount()
    {
        int count = 0;
        foreach (var spot in Spots)
            if (spot.redFlag) count++;
        return count;
    }

    void Log(string choice) => choiceLog.Add(choice);
}
