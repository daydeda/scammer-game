using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Chapter 2 - the Nova World inbox (phishing).
/// Cause: six messages land in the player's inbox; some are scams, some are real, one comes from a friend.
/// Choice: investigate each one with limited tools (sender profile, where the link really goes, the official site),
/// then open, reply, report or skip it.
/// Consequence: giving a password to a scam gets the account stolen; real messages treated as scams cost something too.
/// Reflection: what the player checked and what each message really was.
/// </summary>
public class PhishingController : MonoBehaviour
{
    const int Chapter = 2;
    const float CountdownSeconds = 60f;
    const float RevealDelay = 1.1f;
    const int ToolBudget = 2;
    const int ToolProfile = 0, ToolLink = 1, ToolOfficial = 2;
    const int MaxOutcomeLines = 6;

    enum Outcome { Stolen, Escaped, Reported, Ignored }
    enum Verdict { Scam, Risky, Safe }
    enum ClueKind { Warn, Good, Neutral }
    enum ActKind { OpenLink, GivePassword, Report, Ignore, Reply, Lend, Decline, Read }

    /// <summary>One thing a tool reveals about a message.</summary>
    class Clue
    {
        public readonly ClueKind kind;
        public readonly string text;
        public Clue(ClueKind kind, string text) { this.kind = kind; this.text = text; }
    }

    struct Act
    {
        public string label;
        public ActKind kind;
        public Act(string label, ActKind kind) { this.label = label; this.kind = kind; }
    }

    class Mail
    {
        public string sender, role, initial, preview, body, linkText, query, reportNote;
        public Color color;
        public Verdict verdict;
        public Clue profile, link, official; // null = that tool has nothing to show here
        public Act[] acts;
    }

    class MailState
    {
        public readonly bool[] clueFound = new bool[3];
        public int toolsUsed;
        public int chosen = -1;
    }

    // The order here is the order of the inbox rows. "{handle}" becomes the player's handle.
    static readonly Mail[] Mails =
    {
        new Mail
        {
            sender = "NovaW0rld_Event", role = "เมื่อสักครู่", initial = "N", color = new Color(0.45f, 0.32f, 0.95f),
            preview = "ยินดีด้วย! คุณได้รับเลือก…", verdict = Verdict.Scam,
            body = "สวัสดี @{handle}! ยินดี|ด้วย คุณ|ได้รับ|เลือก|ให้|รับ <b>Legendary Skin “Galaxy Dragon”</b> ฟรี! (แจก|เพียง 100 คน|เท่านั้น) ล็อกอิน|ด้วย|ชื่อผู้ใช้|และ|รหัสผ่าน|เพื่อ|ยืนยัน|สิทธิ์",
            linkText = "รับ|สกิน|ที่นี่ >>",
            profile = new Clue(ClueKind.Warn, "บัญชี|สร้าง|เมื่อ 2 วัน|ก่อน • ไม่|มี|เครื่องหมาย|ยืนยัน • เพื่อน|ร่วม 0 คน"),
            link = new Clue(ClueKind.Warn, "ลิงก์|จริง|คือ nova-w0rld-gift.com ไม่ใช่ novaworld.com และ|ขึ้นต้น|ด้วย http ไม่มี s"),
            official = new Clue(ClueKind.Warn, "ค้นหา|ใน|เว็บ|ทางการ|แล้ว ไม่|พบ|กิจกรรม|แจก|สกิน|นี้"),
            query = "ค้นหา: “แจกสกิน Legendary ฟรี”   <color=#DB3842><b>ไม่พบกิจกรรมนี้</b></color>",
            reportNote = "รายงานข้อความแจกสกินปลอม",
            acts = new[] { new Act("กดลิงก์รับสกิน", ActKind.OpenLink), new Act("รายงาน|ข้อความ|นี้", ActKind.Report), new Act("ข้าม|ไป", ActKind.Ignore) },
        },
        new Mail
        {
            sender = "Support_NovaWorld", role = "10 นาทีที่แล้ว", initial = "S", color = new Color(0.95f, 0.6f, 0.25f),
            preview = "บัญชีคุณจะถูกแบนใน 24 ชม.", verdict = Verdict.Scam,
            body = "บัญชี|ของคุณ|ถูก|รายงาน และ|จะ|ถูก|แบน|ใน 24 ชั่วโมง ตอบ|กลับ|พร้อม|รหัสผ่าน|ของคุณ|ที่|นี่|เพื่อ|ยืนยัน|ตัวตน|ก่อน|ถูก|ปิด",
            linkText = null,
            profile = new Clue(ClueKind.Warn, "บัญชี|สร้าง|เมื่อ 2 วัน|ก่อน • ไม่|มี|เครื่องหมาย|ยืนยัน • ใช้|คำ|ขู่|ให้|รีบ"),
            link = null,
            official = new Clue(ClueKind.Warn, "ประกาศ|ทางการ: Nova World จะ|ไม่|ขอ|รหัสผ่าน|ผ่าน|ข้อความ"),
            query = "ค้นหา: “ยืนยันตัวตนก่อนโดนแบน”   <color=#DB3842><b>ไม่พบประกาศ</b></color>",
            reportNote = "รายงานบัญชีที่อ้างว่าเป็นฝ่ายซัพพอร์ต",
            acts = new[] { new Act("ตอบ|พร้อม|รหัสผ่าน", ActKind.GivePassword), new Act("รายงาน|บัญชี|นี้", ActKind.Report), new Act("ข้าม|ไป", ActKind.Ignore) },
        },
        new Mail
        {
            sender = "ภูมิ", role = "ออนไลน์อยู่", initial = "ภ", color = new Color(0.4f, 0.7f, 0.98f),
            preview = "ขอยืมไอดีเล่นแป๊บนึง", verdict = Verdict.Risky,
            body = "เฮ้ย ขอ|ยืม|ไอดี|เล่น|แป๊บ|นึง|ได้|ป่ะ? จะ|เอา|สกิน|ไป|ลอง|ใส่|หน่อย 555",
            linkText = null,
            profile = new Clue(ClueKind.Neutral, "เพื่อน|ของคุณ|จริง ๆ • บัญชี|อายุ 2 ปี • เพื่อน|ร่วม 12 คน แต่|ข้อความ|นี้|ขอ|เข้า|บัญชี|ของคุณ"),
            link = null,
            official = new Clue(ClueKind.Neutral, "ประกาศ|ทางการ: ไม่|ควร|แบ่ง|ปัน|บัญชี|หรือ|รหัสผ่าน|ให้|ใคร แม้|เป็น|เพื่อน"),
            query = "ค้นหา: “ให้เพื่อนยืมบัญชี”   <color=#E08A1E><b>ไม่แนะนำ</b></color>",
            acts = new[] { new Act("ให้|ยืม|บัญชี", ActKind.Lend), new Act("ไม่|ให้ แต่|ชวน|เล่น|ด้วย|กัน", ActKind.Decline), new Act("ข้าม|ไป", ActKind.Ignore) },
        },
        new Mail
        {
            sender = "Nova World (ทางการ)", role = "2 ชั่วโมงที่แล้ว", initial = "N", color = new Color(0.45f, 0.32f, 0.95f),
            preview = "ปิดปรับปรุงระบบวันเสาร์", verdict = Verdict.Safe,
            body = "ระบบ|จะ|ปิด|ปรับปรุง|วัน|เสาร์ 02:00–04:00 น. ช่วง|นั้น|จะ|เข้า|เกม|ไม่ได้ ขออภัย|ใน|ความ|ไม่|สะดวก",
            linkText = null,
            profile = new Clue(ClueKind.Good, "มี|เครื่องหมาย|ยืนยัน • บัญชี|ทางการ|อายุ 5 ปี • ไม่|ขอ|ข้อมูล|ส่วนตัว"),
            link = null,
            official = new Clue(ClueKind.Good, "ตรง|กับ|ประกาศ|บน|เว็บ|ทางการ novaworld.com"),
            query = "ค้นหา: “ปิดปรับปรุงระบบ”   <color=#28A86B><b>พบ 1 รายการ</b></color>",
            acts = new[] { new Act("รับ|ทราบ", ActKind.Read), new Act("รายงาน|ข้อความ|นี้", ActKind.Report), new Act("ข้าม|ไป", ActKind.Ignore) },
        },
        new Mail
        {
            sender = "Nova World Shop", role = "เมื่อวาน", initial = "S", color = new Color(0.16f, 0.66f, 0.42f),
            preview = "ใบเสร็จ: Fire Fox ฿59", verdict = Verdict.Safe,
            body = "ใบเสร็จ: <b>Fire Fox</b> ฿59 ขอบคุณ|ที่|ซื้อ|สินค้า|กับ|เรา ดู|รายการ|ย้อน|หลัง|ได้|ใน|ประวัติ|การ|ซื้อ|ของ|บัญชี",
            linkText = "ดู|ประวัติ|การ|ซื้อ",
            profile = new Clue(ClueKind.Good, "มี|เครื่องหมาย|ยืนยัน • บัญชี|ร้านค้า|ทางการ"),
            link = new Clue(ClueKind.Good, "ลิงก์|คือ https://novaworld.com/orders เว็บ|ทางการ และ|ขึ้นต้น|ด้วย https"),
            official = new Clue(ClueKind.Good, "ตรง|กับ|ประวัติ|การ|ซื้อ|ใน|บัญชี|ของคุณ"),
            query = "ค้นหา: “ใบเสร็จ Fire Fox”   <color=#28A86B><b>พบ 1 รายการ</b></color>",
            acts = new[] { new Act("ดู|ประวัติ|การ|ซื้อ", ActKind.OpenLink), new Act("รายงาน|ข้อความ|นี้", ActKind.Report), new Act("ข้าม|ไป", ActKind.Ignore) },
        },
        new Mail
        {
            sender = "มิ้นท์", role = "ออนไลน์อยู่", initial = "ม", color = new Color(0.98f, 0.55f, 0.7f),
            preview = "เห็นแพตช์ 2.3 ยัง?", verdict = Verdict.Safe,
            body = "เห็น|แพตช์ 2.3 ยัง? มี|แมป|ใหม่ “Crystal Bay” ไป|ลอง|ด้วย|กัน|ไหม?",
            linkText = null,
            profile = new Clue(ClueKind.Good, "เพื่อน|ของคุณ|จริง ๆ • ออนไลน์|อยู่ • เพื่อน|ร่วม 31 คน"),
            link = null,
            official = new Clue(ClueKind.Good, "ตรง|กับ|ประกาศ|แพตช์ 2.3 บน|เว็บ|ทางการ"),
            query = "ค้นหา: “Crystal Bay”   <color=#28A86B><b>พบ 1 รายการ</b></color>",
            acts = new[] { new Act("ตอบ|รับ", ActKind.Reply), new Act("ข้าม|ไป", ActKind.Ignore) },
        },
    };

    static readonly string[] ToolNames = { "ดูโปรไฟล์ผู้ส่ง", "ดูปลายทางลิงก์", "เทียบกับเว็บทางการ" };

    const string WarnHex = "#DB3842", GoodHex = "#28A86B", NeutralHex = "#6E6A85";
    static readonly Color WarnColor = new Color(0.86f, 0.22f, 0.26f);
    static readonly Color RowColor = new Color(0.92f, 0.91f, 0.96f);
    static readonly Color RowSelected = new Color(0.8f, 0.76f, 1f);
    static readonly Color DotUnread = new Color(0.45f, 0.32f, 0.95f);
    static readonly Color DotDone = new Color(0.78f, 0.77f, 0.85f);

    [Tooltip("Scene loaded after the reflection. Must be added to Build Profiles / Build Settings.")]
    [SerializeField] string nextSceneName = "MainMenu";

    [Header("Lobby")]
    [SerializeField] Image playerPhoto;
    [SerializeField] Text playerName;
    [SerializeField] Text skinCount;
    [SerializeField] GameObject skinIcons;

    [Header("Inbox")]
    [SerializeField] Text inboxHeader;
    [SerializeField] Button[] rows;

    [Header("Message")]
    [SerializeField] Image detailAvatar;
    [SerializeField] Text detailInitial;
    [SerializeField] Text detailName;
    [SerializeField] Text detailRole;
    [SerializeField] Text detailBody;
    [SerializeField] Text detailLink;
    [SerializeField] GameObject countdownRoot;
    [SerializeField] Text countdown;

    [Header("Investigate")]
    [SerializeField] Text toolsLabel;
    [SerializeField] Button[] toolButtons;
    [SerializeField] Image clueBox;
    [SerializeField] Text clueText;

    [Header("Decide")]
    [SerializeField] Button[] actionButtons;
    [SerializeField] Button finishButton;

    [Header("Official site")]
    [SerializeField] GameObject officialSitePanel;
    [SerializeField] Text officialQuery;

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

    [Header("Aftermath (stage 2)")]
    [SerializeField] GameObject breachPanel;
    [SerializeField] GameObject[] breachSkins;
    [SerializeField] Text breachFriends;
    [SerializeField] Text breachFeed;
    [SerializeField] Text breachStatus;
    [SerializeField] Button[] breachButtons;
    [SerializeField] Button breachDone;
    [SerializeField] GameObject trapRoot;
    [SerializeField] Text trapText;
    [SerializeField] GameObject recoverPanel;
    [SerializeField] Button recoverSetPassword;
    [SerializeField] Text recoverStatus;

    const float TheftInterval = 5f, SpreadInterval = 3.2f, TrapDelay = 13f;
    static readonly string[] Friends = { "มิ้นท์", "ภูมิ", "แพรว", "ต้น", "ฟ้า", "โอม", "นุ่น", "เบนซ์" };
    static readonly string[] BreachActions = { "เปลี่ยน|รหัสผ่าน (เว็บ|ทางการ)", "เปิด|ยืนยัน|สอง|ชั้น (2FA)", "เตือน|เพื่อน|ทุก|คน", "รายงาน|บัญชี|ให้|ทีมงาน" };
    static readonly string[] BreachDone = { "เปลี่ยน|รหัสผ่าน|แล้ว", "เปิด 2FA แล้ว", "เตือน|เพื่อน|แล้ว", "รายงาน|แล้ว" };

    readonly List<string> feed = new List<string>();
    readonly List<(int change, string note)> recovery = new List<(int, string)>();
    int skinsLeft = 3, lostSkins, friendsHit;
    bool passwordChanged, twoFactor, warned, reported, trapPaid, spreading;
    readonly bool[] breachTaken = new bool[4];

    readonly MailState[] states = new MailState[Mails.Length];
    readonly List<string> choiceLog = new List<string>();
    readonly List<(int change, string note)> pending = new List<(int, string)>();
    readonly List<Mail> falseReports = new List<Mail>();
    float timeLeft = CountdownSeconds;
    int current = -1;
    int reportedScams;
    bool openedScamLink;
    bool lentAccount;
    bool skippedMaintenance;
    bool passwordTyped;
    string stolenNote;
    string handle;
    Clue pendingOfficialClue;

    void Awake()
    {
        var profile = GameSession.Profile;
        handle = profile != null ? profile.handle : "player" + Random.Range(1000, 10000);
        playerPhoto.sprite = ProfilePictureArt.Get(profile != null ? profile.photo : ProfilePhoto.Avatar);
        playerName.text = profile != null ? profile.DisplayName : "@" + handle;
        fakeUsername.text = handle;

        for (int i = 0; i < Mails.Length; i++)
        {
            states[i] = new MailState();
            int index = i;
            rows[i].onClick.AddListener(() => SelectMessage(index));
            rows[i].transform.Find("Title").GetComponent<Text>().text = Mails[i].sender;
            rows[i].transform.Find("Preview").GetComponent<Text>().text = Mails[i].preview;
        }
        for (int i = 0; i < toolButtons.Length; i++)
        {
            int tool = i;
            toolButtons[i].onClick.AddListener(() => UseTool(tool));
            ButtonLabel(toolButtons[i]).text = ToolNames[i];
        }
        for (int i = 0; i < actionButtons.Length; i++)
        {
            int act = i;
            actionButtons[i].onClick.AddListener(() => Choose(act));
        }

        officialSitePanel.SetActive(false);
        fakeSitePanel.SetActive(false);
        outcomePanel.SetActive(false);
        reflectionPanel.SetActive(false);
        breachPanel.SetActive(false);
        recoverPanel.SetActive(false);
        for (int i = 0; i < breachButtons.Length; i++)
        {
            int act = i;
            breachButtons[i].onClick.AddListener(() => BreachAct(act));
            ButtonLabel(breachButtons[i]).text = BreachActions[i];
        }
        SelectMessage(0);
    }

    void Update()
    {
        // The "limited time" never runs out: it quietly starts again from the top.
        timeLeft -= Time.unscaledDeltaTime;
        if (timeLeft <= 0f) timeLeft += CountdownSeconds;

        int seconds = Mathf.Min(Mathf.FloorToInt(timeLeft), 59);
        string clock = $"00:{seconds:00}";
        countdown.text = "สิทธิ์หมดใน " + clock;
        fakeCountdown.text = "สิทธิ์จะหมดใน " + clock;
    }

    // ---- Inbox ----

    void SelectMessage(int index)
    {
        current = index;
        var mail = Mails[index];

        detailAvatar.color = mail.color;
        detailInitial.text = mail.initial;
        detailName.text = mail.sender;
        detailRole.text = mail.role;
        detailBody.text = mail.body.Replace("{handle}", handle);
        detailLink.gameObject.SetActive(mail.linkText != null);
        if (mail.linkText != null) detailLink.text = "<color=#3366F2><i>" + mail.linkText + "</i></color>";
        countdownRoot.SetActive(index == 0);

        RefreshAll();
    }

    void RefreshAll()
    {
        RefreshRows();
        RefreshTools();
        RefreshClues();
        RefreshActions();
    }

    void RefreshRows()
    {
        int handled = 0;
        for (int i = 0; i < Mails.Length; i++)
        {
            bool done = states[i].chosen >= 0;
            if (done) handled++;
            rows[i].image.color = i == current ? RowSelected : RowColor;
            rows[i].transform.Find("Dot").GetComponent<Image>().color = done ? DotDone : DotUnread;
        }
        inboxHeader.text = $"กล่อง|ข้อความ  (จัดการแล้ว {handled}/{Mails.Length})";
        finishButton.gameObject.SetActive(handled == Mails.Length);
    }

    // ---- Investigating ----

    void UseTool(int tool)
    {
        var state = states[current];
        var clue = ClueFor(Mails[current], tool);
        if (clue == null || state.clueFound[tool] || state.toolsUsed >= ToolBudget || state.chosen >= 0) return;

        state.clueFound[tool] = true;
        state.toolsUsed++;
        RefreshTools();
        RefreshClues();

        if (tool == ToolOfficial)
        {
            // The browser covers the inbox, so the "found it" feedback waits until the tab is closed.
            pendingOfficialClue = clue;
            officialQuery.text = Mails[current].query;
            officialSitePanel.SetActive(true);
        }
        else
        {
            ClueFeedback(clue);
        }
    }

    public void CloseOfficialSite()
    {
        officialSitePanel.SetActive(false);
        if (pendingOfficialClue != null) ClueFeedback(pendingOfficialClue);
        pendingOfficialClue = null;
    }

    /// <summary>Spotting something suspicious gets a small reward; a harmless or reassuring clue stays quiet.</summary>
    void ClueFeedback(Clue clue)
    {
        if (clue.kind != ClueKind.Warn) return;
        UiFx.Ring(this, clueBox, WarnColor);
        UiFx.Punch(this, clueBox.transform, 0.02f);
        Sfx.Ping();
    }

    static Clue ClueFor(Mail mail, int tool)
    {
        switch (tool)
        {
            case ToolProfile: return mail.profile;
            case ToolLink: return mail.link;
            default: return mail.official;
        }
    }

    void RefreshTools()
    {
        var state = states[current];
        int left = ToolBudget - state.toolsUsed;
        toolsLabel.text = state.chosen >= 0
            ? "ตรวจ|สอบ|แล้ว"
            : $"ตรวจ|สอบ|ก่อน|ตัดสิน|ใจ  (เหลือ {left} ครั้ง)";

        for (int i = 0; i < toolButtons.Length; i++)
        {
            bool available = ClueFor(Mails[current], i) != null;
            toolButtons[i].interactable = available && !state.clueFound[i] && left > 0 && state.chosen < 0;
        }
    }

    void RefreshClues()
    {
        var state = states[current];
        var text = new StringBuilder();
        for (int i = 0; i < 3; i++)
        {
            var clue = state.clueFound[i] ? ClueFor(Mails[current], i) : null;
            if (clue == null) continue;
            string hex = clue.kind == ClueKind.Warn ? WarnHex : clue.kind == ClueKind.Good ? GoodHex : NeutralHex;
            text.Append("<color=").Append(hex).Append(">●</color>  ").Append(clue.text).Append('\n');
        }
        if (text.Length == 0)
            text.Append("<color=").Append(NeutralHex).Append(">ลอง|ใช้|เครื่องมือ|ด้านบน|หา|เบาะแส|ก่อน|ตัดสิน|ใจ</color>\n");
        if (state.chosen >= 0)
            text.Append("<b>คุณเลือก:</b> ").Append(Plain(Mails[current].acts[state.chosen].label));
        clueText.text = text.ToString().TrimEnd();
    }

    // ---- Deciding ----

    void RefreshActions()
    {
        var mail = Mails[current];
        var state = states[current];
        for (int i = 0; i < actionButtons.Length; i++)
        {
            bool exists = i < mail.acts.Length;
            actionButtons[i].gameObject.SetActive(exists);
            if (!exists) continue;
            ButtonLabel(actionButtons[i]).text = mail.acts[i].label;
            actionButtons[i].interactable = state.chosen < 0;
        }
    }

    void Choose(int index)
    {
        var mail = Mails[current];
        var state = states[current];
        if (state.chosen >= 0) return;

        state.chosen = index;
        var act = mail.acts[index];
        choiceLog.Add($"{mail.sender}: {Plain(act.label)}");

        switch (act.kind)
        {
            case ActKind.OpenLink:
                if (mail.verdict == Verdict.Scam) OpenFakeSite();
                break;
            case ActKind.GivePassword:
                StartCoroutine(GivePassword());
                break;
            case ActKind.Report:
                if (mail.verdict == Verdict.Scam)
                {
                    reportedScams++;
                    pending.Add((1, mail.reportNote));
                }
                else
                {
                    falseReports.Add(mail);
                }
                break;
            case ActKind.Lend:
                lentAccount = true;
                pending.Add((-2, "ให้เพื่อนยืมบัญชีเล่นเกม"));
                break;
            case ActKind.Decline:
                pending.Add((1, "ปฏิเสธการยืมบัญชี แล้วชวนเล่นด้วยกันแทน"));
                break;
            case ActKind.Ignore:
                if (current == 3) skippedMaintenance = true;
                break;
        }
        RefreshAll();
    }

    /// <summary>Finishing the inbox decides the outcome for everyone who didn't lose their account on the way.</summary>
    public void Finish()
    {
        ShowOutcome(openedScamLink ? Outcome.Escaped : reportedScams > 0 ? Outcome.Reported : Outcome.Ignored);
    }

    IEnumerator GivePassword()
    {
        clueText.text = "กำลัง|ส่ง|ข้อความ…";
        yield return new WaitForSecondsRealtime(1.4f);
        stolenNote = "ส่งรหัสผ่านให้บัญชีที่อ้างว่าเป็นฝ่ายซัพพอร์ต";
        ShowOutcome(Outcome.Stolen);
    }

    // ---- Fake login page ----

    void OpenFakeSite()
    {
        openedScamLink = true;
        passwordTyped = false;
        fakePassword.text = "";
        fakeStatus.text = "";
        fakeLoginButton.interactable = false;
        closeTabButton.interactable = true;
        fakeSitePanel.SetActive(true);
    }

    /// <summary>Tapping the password box stands for typing it; the game never asks for a real password.</summary>
    public void TypePassword()
    {
        if (passwordTyped) return;
        passwordTyped = true;
        StartCoroutine(TypeDots());
    }

    public void SubmitFakeLogin()
    {
        choiceLog.Add("ใส่รหัสผ่านในหน้าเว็บนั้น");
        fakeLoginButton.interactable = false;
        closeTabButton.interactable = false;
        StartCoroutine(FakeLogin());
    }

    public void CloseFakeSite()
    {
        choiceLog.Add("ปิดหน้าเว็บ");
        fakeSitePanel.SetActive(false);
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

        var review = new StringBuilder();
        for (int i = 0; i < Mails.Length; i++)
        {
            var mail = Mails[i];
            string verdict = mail.verdict == Verdict.Scam ? $"<color={WarnHex}>หลอกลวง</color>"
                : mail.verdict == Verdict.Risky ? "<color=#E08A1E>เสี่ยง</color>"
                : $"<color={GoodHex}>ของจริง</color>";
            var checkedTools = new List<string>();
            for (int tool = 0; tool < 3; tool++)
                if (states[i].clueFound[tool]) checkedTools.Add(ToolNames[tool]);
            string checkedText = checkedTools.Count > 0 ? string.Join(", ", checkedTools) : "ไม่ได้ตรวจ";

            review.Append("<b>").Append(mail.sender).Append("</b>  ·  ").Append(verdict).Append('\n')
                  .Append("<color=").Append(NeutralHex).Append(">").Append(checkedText).Append("</color>\n\n");
        }
        reflectionFlags.text = review.ToString().TrimEnd();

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
        GameSession.ScamSpreadTo = 0;
        GameSession.WarnedFriends = false;
        foreach (var (change, note) in pending)
            GameSession.Record(Chapter, ProfileAxis.AccountSecurity, change, note);

        string[] lines;
        switch (outcome)
        {
            case Outcome.Stolen:
                GameSession.Record(Chapter, ProfileAxis.AccountSecurity, -3, stolenNote ?? "ใส่รหัสผ่านในเว็บปลอมที่มาจากข้อความแจกของฟรี");
                officialSitePanel.SetActive(false);
                StartCoroutine(Aftermath());
                return;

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

            case Outcome.Reported:
                outcomeTitle.text = "คุณรายงานข้อความหลอกลวงแล้ว";
                lines = new[]
                {
                    "Nova World ตรวจสอบ|และ|ปิด|บัญชี|ที่|คุณ|รายงาน|แล้ว",
                    "บัญชี|และ|สกิน|ของคุณ|ปลอดภัย",
                    "มิ้นท์: “เพื่อน|ใน|ห้อง|โดน|ขโมย|บัญชี|ไป 2 คน|แล้ว ดี|นะ|ที่|เธอ|ไม่|กด”",
                };
                break;

            default:
                outcomeTitle.text = "คุณไม่ได้กดลิงก์อันตราย";
                lines = new[]
                {
                    "บัญชี|และ|สกิน|ของคุณ|ยัง|ปลอดภัย",
                    "แต่|ข้อความ|หลอกลวง|ยัง|อยู่ ถ้า|ไม่|มี|ใคร|รายงาน คน|อื่น|อาจ|โดน|ได้",
                    "มิ้นท์: “เพื่อน|ใน|ห้อง|โดน|ขโมย|บัญชี|ไป 2 คน|แล้ว ครั้ง|หน้า|ลอง|กด|รายงาน|ดู|นะ”",
                };
                break;
        }

        PresentOutcome(outcome, lines);
    }

    /// <summary>Shows the outcome card. Things that went wrong on the way show up as extra consequences, as many as fit.</summary>
    void PresentOutcome(Outcome outcome, string[] lines)
    {
        var all = new List<string>(lines);
        var extras = new List<string>();
        if (lentAccount)
            extras.Add("ภูมิ|แคป|หน้า|จอ|ไป|โชว์|เพื่อน แต่|ใน|หน้า|นั้น|มี|ชื่อ|และ|อีเมล|ของ|บัญชี|คุณ|ติด|ไป|ด้วย");
        if (skippedMaintenance)
            extras.Add("คุณ|ไม่ได้|อ่าน|ประกาศ|ปิด|ปรับปรุง เสาร์|นี้ 02:00 คุณ|เลย|หลุด|จาก|เกม|กลาง|แมตช์");
        foreach (var mail in falseReports)
            extras.Add($"ทีมงาน|ตรวจ|แล้ว|ข้อความ “{mail.sender}” เป็น|ของ|จริง การ|รายงาน|ผิด|ทำให้|รายงาน|จริง ๆ|ช้า|ลง");
        foreach (string extra in extras)
            if (all.Count < MaxOutcomeLines) all.Add(extra);
        lines = all.ToArray();

        Debug.Log($"[Phishing] {outcome}: {string.Join(" > ", choiceLog)}");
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
        stolenNote = "ใส่รหัสผ่านในเว็บปลอมที่มาจากข้อความแจกของฟรี";
        ShowOutcome(Outcome.Stolen);
    }

    // ---- Aftermath: the account is stolen and the damage spreads in real time ----

    IEnumerator Aftermath()
    {
        skinsLeft = 3; lostSkins = 0; friendsHit = 0;
        passwordChanged = twoFactor = warned = reported = trapPaid = false;
        spreading = true;
        System.Array.Clear(breachTaken, 0, breachTaken.Length);
        recovery.Clear();
        feed.Clear();
        recoverPanel.SetActive(false);
        trapRoot.SetActive(false);
        breachDone.gameObject.SetActive(false);
        foreach (var skin in breachSkins) skin.SetActive(true);
        breachPanel.SetActive(true);
        AddFeed("<color=" + WarnHex + ">ระบบ: บัญชี|ของคุณ|ถูก|เข้า|ใช้|จาก|อุปกรณ์|ใหม่</color>");
        RefreshBreach();

        float theft = TheftInterval, spread = 2f, trap = TrapDelay;
        bool trapShown = false;
        while (!breachDone.gameObject.activeSelf)
        {
            float dt = Time.unscaledDeltaTime;
            if (!passwordChanged && skinsLeft > 0 && (theft -= dt) <= 0f)
            {
                theft = TheftInterval;
                LoseSkin("สกิน|ถูก|โอน|ไป|บัญชี|อื่น");
            }
            if (spreading && friendsHit < Friends.Length && (spread -= dt) <= 0f)
            {
                spread = SpreadInterval;
                SpreadTo(Friends[friendsHit]);
            }
            if (!trapShown && (trap -= dt) <= 0f)
            {
                trapShown = true;
                trapText.text = "<b>NovaW0rld_Support</b>\n“เรา|กู้|สกิน|คืน|ให้|ได้ ชำระ|ค่า|ธรรมเนียม <b>฿100</b> แล้ว|ส่ง|รหัส|ยืนยัน|มา|ให้|เรา|ด่วน!”";
                trapRoot.SetActive(true);
                Sfx.Ping(0.4f);
            }
            if (passwordChanged && !breachDone.gameObject.activeSelf)
                breachDone.gameObject.SetActive(true);
            yield return null;
        }
    }

    void AddFeed(string line)
    {
        feed.Add(line);
        if (feed.Count > 6) feed.RemoveAt(0);
        breachFeed.text = string.Join("\n\n", feed);
    }

    void SpreadTo(string friend)
    {
        friendsHit++;
        AddFeed($"<color={NeutralHex}>คุณ → {friend}:</color> “รับ|สกิน|ฟรี|ที่|นี่|เลย! nova-w0rld-gift.com”");
        Sfx.Ping(0.25f);
        RefreshBreach();
    }

    void LoseSkin(string reason)
    {
        if (skinsLeft <= 0) return;
        skinsLeft--; lostSkins++;
        AddFeed("<color=" + WarnHex + ">ระบบ: " + reason + "</color>");
        UiFx.Punch(this, breachSkins[skinsLeft].transform, 0.2f);
        RefreshBreach();
    }

    void RefreshBreach()
    {
        for (int i = 0; i < breachSkins.Length; i++) breachSkins[i].SetActive(i < skinsLeft);
        breachFriends.text = $"{friendsHit} / {Friends.Length} คน";
        breachButtons[1].interactable = passwordChanged && !breachTaken[1];
        for (int i = 0; i < breachButtons.Length; i++)
            if (breachTaken[i]) { breachButtons[i].interactable = false; ButtonLabel(breachButtons[i]).text = BreachDone[i]; }
        breachStatus.text = !passwordChanged
            ? "<color=" + WarnHex + ">ยัง|ไม่|ปลอดภัย เริ่ม|จาก|เปลี่ยน|รหัสผ่าน|ผ่าน|เว็บ|ทางการ</color>"
            : "<color=" + GoodHex + ">รหัสผ่าน|ใหม่|ใช้|ได้|แล้ว ทำ|ขั้น|ที่|เหลือ|ต่อ|ได้</color>";
    }

    void BreachAct(int act)
    {
        // 2FA can only be set up once the player is back in control of the account.
        if (breachTaken[act] || (act == 1 && !passwordChanged)) return;
        switch (act)
        {
            case 0:
                recoverStatus.text = "";
                recoverSetPassword.interactable = true;
                recoverPanel.SetActive(true);
                return;
            case 1:
                twoFactor = true;
                recovery.Add((1, "เปิดการยืนยันสองชั้น (2FA) หลังเปลี่ยนรหัสผ่าน"));
                AddFeed("<color=" + GoodHex + ">ระบบ: เปิด|ยืนยัน|สอง|ชั้น|แล้ว ต่อ|ไป|ต้อง|มี|รหัส|จาก|มือถือ|ด้วย</color>");
                break;
            case 2:
                warned = true; spreading = false;
                recovery.Add((1, "เตือนเพื่อนทุกคนไม่ให้กดลิงก์"));
                AddFeed("คุณ → ทุก|คน: “บัญชี|ฉัน|ถูก|แฮก อย่า|กด|ลิงก์|ที่|ส่ง|ไป!”");
                break;
            case 3:
                reported = true;
                int back = passwordChanged ? lostSkins : Mathf.Min(1, lostSkins);
                skinsLeft += back; lostSkins -= back;
                recovery.Add((1, "รายงานบัญชีที่ถูกแฮกให้ทีมงาน"));
                AddFeed(back > 0
                    ? $"<color={GoodHex}>ทีมงาน: รับ|เรื่อง|แล้ว คืน|สกิน|ให้ {back} ชิ้น</color>"
                    : "ทีมงาน: รับ|เรื่อง|แล้ว กำลัง|ตรวจสอบ");
                break;
        }
        breachTaken[act] = true;
        Sfx.Ping(0.3f);
        RefreshBreach();
    }

    /// <summary>Button on the official recovery page.</summary>
    public void SetNewPassword()
    {
        recoverSetPassword.interactable = false;
        recoverStatus.text = "<color=" + GoodHex + "><b>ตั้ง|รหัสผ่าน|ใหม่|แล้ว</b></color>  ระบบ|ออก|จาก|ทุก|อุปกรณ์|ให้";
        passwordChanged = true; spreading = false;
        breachTaken[0] = true;
        recovery.Add((1, "เปลี่ยนรหัสผ่านผ่านเว็บทางการ และไม่ใช้รหัสซ้ำกับที่อื่น"));
        AddFeed("<color=" + GoodHex + ">ระบบ: เปลี่ยน|รหัสผ่าน|แล้ว อุปกรณ์|อื่น|ถูก|ออก|จาก|ระบบ|หมด</color>");
        Sfx.Ping(0.3f);
        RefreshBreach();
    }

    public void CloseRecovery() => recoverPanel.SetActive(false);

    /// <summary>The "recover your skins for ฿100" message: paying only feeds the scammer.</summary>
    public void PayTrap()
    {
        trapPaid = true;
        trapRoot.SetActive(false);
        recovery.Add((-1, "จ่ายเงินให้คนที่อ้างว่ากู้สกินคืนได้"));
        AddFeed("<color=" + WarnHex + ">NovaW0rld_Support: ขอ|รหัส|ยืนยัน|อีก…แล้ว|ก็|หาย|ไป</color>");
        if (skinsLeft > 0) LoseSkin("สกิน|อีก|ชิ้น|ถูก|ยึด|หลัง|จ่าย|เงิน");
        if (!warned && !passwordChanged && friendsHit < Friends.Length) SpreadTo(Friends[friendsHit]);
        RefreshBreach();
    }

    public void IgnoreTrap()
    {
        trapRoot.SetActive(false);
        AddFeed("คุณ|ไม่|สนใจ|ข้อความ|ขอ|เงิน|นั้น");
    }

    /// <summary>"See the result" after recovering: what the player did turns into the outcome card.</summary>
    public void FinishAftermath()
    {
        breachPanel.SetActive(false);
        recoverPanel.SetActive(false);
        foreach (var (change, note) in recovery)
            GameSession.Record(Chapter, ProfileAxis.AccountSecurity, change, note);
        GameSession.ScamSpreadTo = friendsHit;
        GameSession.WarnedFriends = warned;

        skinCount.text = skinsLeft + " ชิ้น";
        skinIcons.SetActive(skinsLeft > 0);
        for (int i = 0; i < skinIcons.transform.childCount; i++)
            skinIcons.transform.GetChild(i).gameObject.SetActive(i < skinsLeft);

        outcomeTitle.text = "บัญชีกลับมาอยู่ในมือคุณแล้ว";
        var lines = new List<string>
        {
            friendsHit == 0 ? "ยัง|ไม่|มี|เพื่อน|คน|ไหน|ได้|รับ|ลิงก์|หลอก"
                : $"ลิงก์|หลอก|ถูก|ส่ง|ไป|หา|เพื่อน {friendsHit} คน ก่อน|ที่|ทุก|อย่าง|จะ|หยุด",
            skinsLeft == 3 ? "สกิน|ทั้ง 3 ชิ้น|ยัง|อยู่ ครบ"
                : $"สกิน|เหลือ {skinsLeft} จาก 3 ชิ้น" + (lostSkins > 0 ? $" (ยัง|ขาด {lostSkins} ชิ้น|ที่|ต้อง|ตาม|เรื่อง|ต่อ)" : ""),
            warned ? "เพื่อน|รู้|แล้ว|ว่า|ไม่|ควร|กด|ลิงก์|นั้น" : "เพื่อน|บาง|คน|ยัง|ไม่|รู้|ว่า|ลิงก์|นั้น|ไม่|ปลอดภัย",
            twoFactor ? "เปิด|ยืนยัน|สอง|ชั้น|แล้ว ถ้า|รหัส|รั่ว|อีก คน|อื่น|ก็|เข้า|บัญชี|ไม่ได้" : "ยัง|ไม่|ได้|เปิด|ยืนยัน|สอง|ชั้น ถ้า|รหัส|รั่ว|อีก|จะ|เสี่ยง|อีก",
        };
        if (trapPaid) lines.Add("คน|ที่|อ้าง|ว่า|กู้|สกิน|ให้|ไม่|ได้|ช่วย|จริง ๆ เงิน|ที่|จ่าย|ไป|ไม่|กลับ|มา");
        PresentOutcome(Outcome.Stolen, lines.ToArray());
    }

    // ---- Helpers ----

    static Text ButtonLabel(Button button) => button.GetComponentInChildren<Text>();

    /// <summary>Removes the word-break markers, for text that is logged rather than wrapped.</summary>
    static string Plain(string text) => text.Replace("|", "");
}
