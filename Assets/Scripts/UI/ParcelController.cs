using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Chapter 3 - "Whose parcel?" (a fake delivery-fee SMS). Real life, the evening after Nova World.
/// Cause: Mom ordered shoes, and the phone has four messages about parcels: two real, two fake.
/// Choice: investigate each one with limited tools (sender, where the link goes, the courier's own app),
/// then open, ask, report or delete it.
/// Consequence: the fake page first asks to confirm name, address and phone (a privacy leak), then a 15-baht fee by
/// card and OTP. Paying lets the scammers drain the savings in real time until the player freezes the card.
/// Reflection: what each message really was, and what to do if this happens for real.
/// Built like Chapter 2 (<see cref="PhishingController"/>). The courier "SongWai" is made up on purpose.
/// </summary>
public class ParcelController : MonoBehaviour
{
    const int Chapter = 3;
    const int ToolBudget = 2;
    const int ToolSender = 0, ToolLink = 1, ToolApp = 2;
    const int MaxOutcomeLines = 6;
    const int StartingSavings = 3250;
    const int FirstCharge = 1990;   // what the OTP really authorises, not the 15 baht the page shows
    const int LaterCharge = 500;
    const float ChargeInterval = 4.5f, TrapDelay = 9f;

    enum Outcome { Drained, Leaked, Escaped, Reported, Ignored }
    enum Verdict { Scam, Safe }
    enum ClueKind { Warn, Good }
    enum ActKind { OpenLink, Report, Ignore, Read, Reply, AskMom }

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
        public string answer; // shown under the clues once chosen (e.g. Mom's reply)
        public Act(string label, ActKind kind, string answer = null) { this.label = label; this.kind = kind; this.answer = answer; }
    }

    class Mail
    {
        public string sender, role, initial, preview, body, linkText, query, reportNote;
        public Color color;
        public Verdict verdict;
        public Clue senderClue, link, app; // null = that tool has nothing to show here
        public Act[] acts;
    }

    class MailState
    {
        public readonly bool[] clueFound = new bool[3];
        public int toolsUsed;
        public int chosen = -1;
    }

    // The order here is the order of the inbox rows (newest first). "{name}" becomes how the scam greets the player.
    static readonly Mail[] Mails =
    {
        new Mail
        {
            sender = "+66 92 418 7735", role = "SMS · 10 นาทีที่แล้ว", initial = "#", color = new Color(0.55f, 0.55f, 0.62f),
            preview = "SONGWAI: พัสดุของคุณส่งไม่สำเร็จ…", verdict = Verdict.Scam,
            body = "SONGWAI: เรียน{name} พัสดุของคุณส่งไม่สำเร็จ เพราะที่อยู่ไม่ครบ กรุณายืนยันที่อยู่และชำระค่าจัดส่งเพิ่ม 15 บาท ภายใน 24 ชม. ไม่อย่างนั้นพัสดุจะถูกตีกลับ",
            linkText = "songwai-th.delivery-fee.com/p8x",
            senderClue = new Clue(ClueKind.Warn, "ส่งจากเบอร์มือถือธรรมดา ไม่ใช่ชื่อ SONGWAI ที่ส่ง SMS ถึงคุณเป็นประจำ"),
            link = new Clue(ClueKind.Warn, "ลิงก์จริงคือ songwai-th.delivery-fee.com ไม่ใช่ songwai.co.th แค่มีคำว่า songwai อยู่ข้างหน้า"),
            app = new Clue(ClueKind.Warn, "ในแอป SongWai พัสดุของคุณกำลังนำส่ง ไม่มีค่าจัดส่งค้างจ่าย"),
            query = "เลขพัสดุ SW58213   <color=#28A86B><b>กำลังนำส่ง · ค่าส่งจ่ายแล้ว</b></color>",
            reportNote = "รายงาน SMS ค่าส่งปลอมว่าเป็นสแปม",
            acts = new[] { new Act("กดลิงก์ยืนยันที่อยู่", ActKind.OpenLink), new Act("รายงานว่าเป็นสแปม", ActKind.Report), new Act("ลบทิ้ง", ActKind.Ignore) },
        },
        new Mail
        {
            sender = "+66 63 902 1148", role = "SMS · 25 นาทีที่แล้ว", initial = "#", color = new Color(0.55f, 0.55f, 0.62f),
            preview = "พัสดุติดศุลกากร ติดต่อเจ้าหน้าที่", verdict = Verdict.Scam,
            body = "แจ้งเตือน: พัสดุของคุณติดตรวจศุลกากร ต้องจ่ายภาษีก่อนนำส่ง แอดไลน์เจ้าหน้าที่ @songwai-help เพื่อรับลิงก์ชำระเงิน",
            linkText = "LINE: @songwai-help",
            senderClue = new Clue(ClueKind.Warn, "เบอร์มือถือธรรมดา • ไม่บอกเลขพัสดุ บอกแค่ว่า “พัสดุของคุณ”"),
            link = new Clue(ClueKind.Warn, "@songwai-help เป็นบัญชี LINE ทั่วไป ไม่มีเครื่องหมายบัญชีทางการ • ให้ย้ายไปคุยที่อื่น"),
            app = new Clue(ClueKind.Warn, "พัสดุของคุณส่งในประเทศ ไม่ต้องผ่านศุลกากร และไม่มีภาษีค้างจ่าย"),
            query = "เลขพัสดุ SW58213   <color=#DB3842><b>ไม่มีภาษีหรือค่าศุลกากร</b></color>",
            reportNote = "รายงาน SMS เจ้าหน้าที่ศุลกากรปลอม",
            acts = new[] { new Act("แอดไลน์เจ้าหน้าที่", ActKind.OpenLink), new Act("รายงานว่าเป็นสแปม", ActKind.Report), new Act("ลบทิ้ง", ActKind.Ignore) },
        },
        new Mail
        {
            sender = "SONGWAI", role = "SMS · 1 ชั่วโมงที่แล้ว", initial = "S", color = new Color(0.98f, 0.55f, 0.2f),
            preview = "พัสดุ SW58213 จะถึงพรุ่งนี้", verdict = Verdict.Safe,
            body = "SONGWAI: พัสดุเลข SW58213 จะถึงวันพรุ่งนี้ 13:00–17:00 น. ติดตามสถานะได้ในแอป SongWai",
            linkText = "songwai.co.th/track",
            senderClue = new Clue(ClueKind.Good, "ชื่อผู้ส่ง SONGWAI เป็นชื่อทางการ เคยส่ง SMS ถึงคุณมาก่อน • ไม่ขอเงินหรือข้อมูล"),
            link = new Clue(ClueKind.Good, "ลิงก์ไป https://songwai.co.th เว็บของบริษัทเอง"),
            app = new Clue(ClueKind.Good, "เลขพัสดุตรงกับในแอป: รองเท้าจากร้าน ShoeBox ค่าส่งจ่ายแล้ว"),
            query = "เลขพัสดุ SW58213   <color=#28A86B><b>พบ 1 รายการ</b></color>",
            acts = new[] { new Act("ดูสถานะในแอป", ActKind.Read), new Act("รายงานว่าเป็นสแปม", ActKind.Report), new Act("ลบทิ้ง", ActKind.Ignore) },
        },
        new Mail
        {
            sender = "แม่", role = "LINE · 2 ชั่วโมงที่แล้ว", initial = "ม", color = new Color(0.3f, 0.75f, 0.45f),
            preview = "แม่สั่งรองเท้าให้แล้วนะ", verdict = Verdict.Safe,
            body = "แม่สั่งรองเท้าให้แล้วนะ จ่ายค่าส่งไปแล้วด้วย น่าจะมาถึงพรุ่งนี้ ช่วยรับแทนแม่หน่อยนะลูก",
            linkText = null,
            senderClue = new Clue(ClueKind.Good, "แม่ของคุณ • บัญชี LINE เดิมที่คุยกันทุกวัน"),
            link = null,
            app = new Clue(ClueKind.Good, "ในแอป SongWai มีพัสดุ 1 ชิ้นจากร้านรองเท้า ค่าส่งจ่ายแล้ว"),
            query = "พัสดุของแม่   <color=#28A86B><b>ค่าส่งจ่ายแล้ว</b></color>",
            acts = new[]
            {
                new Act("ถามแม่เรื่อง SMS ค่าส่ง", ActKind.AskMom, "แม่: “ไม่ต้องจ่ายอะไรเพิ่มนะลูก แม่จ่ายค่าส่งแล้ว ถ้ามี SMS ให้จ่ายเงิน อย่ากดนะ”"),
                new Act("ตอบว่า ได้เลย", ActKind.Reply, "แม่: “ขอบใจจ้ะ”"),
                new Act("ข้ามไป", ActKind.Ignore),
            },
        },
    };

    static readonly string[] ToolNames = { "ดูผู้ส่ง", "ดูปลายทางลิงก์", "เช็กในแอปขนส่ง" };

    const string WarnHex = "#DB3842", GoodHex = "#28A86B", NeutralHex = "#6E6A85";
    static readonly Color WarnColor = new Color(0.86f, 0.22f, 0.26f);
    static readonly Color RowColor = new Color(0.92f, 0.91f, 0.96f);
    static readonly Color RowSelected = new Color(0.8f, 0.76f, 1f);
    static readonly Color DotUnread = new Color(0.45f, 0.32f, 0.95f);
    static readonly Color DotDone = new Color(0.78f, 0.77f, 0.85f);

    [Tooltip("Scene loaded after the reflection when played on its own. Must be in Build Settings.")]
    [SerializeField] string nextSceneName = "MainMenu";

    [Header("My phone")]
    [SerializeField] Text savingsText;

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

    [Header("Investigate")]
    [SerializeField] Text toolsLabel;
    [SerializeField] Button[] toolButtons;
    [SerializeField] Image clueBox;
    [SerializeField] Text clueText;

    [Header("Decide")]
    [SerializeField] Button[] actionButtons;
    [SerializeField] Button finishButton;

    [Header("Courier app")]
    [SerializeField] GameObject appPanel;
    [SerializeField] Text appQuery;

    [Header("Fake page")]
    [SerializeField] GameObject fakePanel;
    [SerializeField] GameObject addressStep;
    [SerializeField] Text addressValue;
    [SerializeField] Button confirmAddressButton;
    [SerializeField] GameObject payStep;
    [SerializeField] Text cardValue;
    [SerializeField] Button otpField;
    [SerializeField] Text otpValue;
    [SerializeField] Button payButton;
    [SerializeField] Button closeTabButton;
    [SerializeField] Text fakeStatus;
    [SerializeField] GameObject otpBanner;

    [Header("Aftermath (stage 2)")]
    [SerializeField] GameObject drainPanel;
    [SerializeField] Text drainBalance;
    [SerializeField] Text drainCard;
    [SerializeField] Text drainFeed;
    [SerializeField] Button[] drainButtons;
    [SerializeField] Button drainDone;
    [SerializeField] GameObject trapRoot;
    [SerializeField] Text trapText;
    [SerializeField] GameObject callPanel;

    [Header("Outcome")]
    [SerializeField] GameObject outcomePanel;
    [SerializeField] Text outcomeTitle;
    [SerializeField] Text outcomeBody;
    [SerializeField] GameObject outcomeContinue;

    [Header("Reflection")]
    [SerializeField] GameObject reflectionPanel;
    [SerializeField] Text reflectionChoices;
    [SerializeField] Text reflectionReview;
    [SerializeField] Text reflectionScore;

    static readonly string[] DrainActions = { "โทรหาธนาคาร", "บอกพ่อแม่", "เก็บหลักฐาน (แคปหน้าจอ)", "แจ้ง 1441" };
    static readonly string[] DrainDoneLabels = { "อายัดบัตรแล้ว", "บอกแม่แล้ว", "เก็บหลักฐานแล้ว", "แจ้ง 1441 แล้ว" };

    readonly MailState[] states = new MailState[Mails.Length];
    readonly List<string> choiceLog = new List<string>();
    readonly List<(ProfileAxis axis, int change, string note)> pending = new List<(ProfileAxis, int, string)>();
    readonly List<Mail> falseReports = new List<Mail>();
    int current = -1;
    int reportedScams;
    bool openedLink, addressLeaked, askedMom, addressFilled, cardFilled;
    string greeting;
    Clue pendingAppClue;

    // Aftermath
    readonly List<string> feed = new List<string>();
    readonly List<(ProfileAxis axis, int change, string note)> recovery = new List<(ProfileAxis, int, string)>();
    readonly bool[] drainTaken = new bool[4];
    int balance, lost;
    bool cardFrozen, calledWrongNumber, trapPaid, keptEvidence, reported1441;

    void Awake()
    {
        var profile = GameSession.Profile;
        bool named = profile != null && profile.shareFullName && !string.IsNullOrEmpty(profile.fullName);
        greeting = named ? " คุณ" + profile.fullName : "ลูกค้า";
        savingsText.text = Baht(StartingSavings);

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
        for (int i = 0; i < drainButtons.Length; i++)
        {
            int act = i;
            drainButtons[i].onClick.AddListener(() => DrainAct(act));
            ButtonLabel(drainButtons[i]).text = DrainActions[i];
        }

        appPanel.SetActive(false);
        fakePanel.SetActive(false);
        otpBanner.SetActive(false);
        drainPanel.SetActive(false);
        callPanel.SetActive(false);
        outcomePanel.SetActive(false);
        reflectionPanel.SetActive(false);
        SelectMessage(0);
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
        detailBody.text = mail.body.Replace("{name}", greeting);
        detailLink.gameObject.SetActive(mail.linkText != null);
        if (mail.linkText != null) detailLink.text = "<color=#3366F2><i>" + mail.linkText + "</i></color>";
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
        inboxHeader.text = $"ข้อความ  (จัดการแล้ว {handled}/{Mails.Length})";
        finishButton.gameObject.SetActive(handled == Mails.Length);
    }

    // ---- Investigating ----

    void UseTool(int tool)
    {
        var state = states[current];
        var clue = ClueFor(current, tool);
        if (clue == null || state.clueFound[tool] || state.toolsUsed >= ToolBudget || state.chosen >= 0) return;

        state.clueFound[tool] = true;
        state.toolsUsed++;
        RefreshTools();
        RefreshClues();

        if (tool == ToolApp)
        {
            // The courier app covers the inbox, so the "found it" feedback waits until it is closed.
            pendingAppClue = clue;
            appQuery.text = Mails[current].query;
            appPanel.SetActive(true);
        }
        else
        {
            ClueFeedback(clue);
        }
    }

    public void CloseApp()
    {
        appPanel.SetActive(false);
        if (pendingAppClue != null) ClueFeedback(pendingAppClue);
        pendingAppClue = null;
    }

    void ClueFeedback(Clue clue)
    {
        if (clue.kind != ClueKind.Warn) return;
        UiFx.Ring(this, clueBox, WarnColor);
        UiFx.Punch(this, clueBox.transform, 0.02f);
        Sfx.Ping();
    }

    /// <summary>The scam greets the player by their real name if Chapter 1 made it public; the sender tool says how it knew.</summary>
    Clue ClueFor(int mail, int tool)
    {
        var data = Mails[mail];
        switch (tool)
        {
            case ToolSender:
                if (mail == 0 && greeting != "ลูกค้า")
                    return new Clue(ClueKind.Warn, data.senderClue.text + " • รู้ชื่อจริงของคุณ เพราะชื่ออยู่บนโปรไฟล์สาธารณะใน Nova World");
                return data.senderClue;
            case ToolLink: return data.link;
            default: return data.app;
        }
    }

    void RefreshTools()
    {
        var state = states[current];
        int left = ToolBudget - state.toolsUsed;
        toolsLabel.text = state.chosen >= 0 ? "ตรวจสอบแล้ว" : $"ตรวจสอบก่อนตัดสินใจ  (เหลือ {left} ครั้ง)";
        for (int i = 0; i < toolButtons.Length; i++)
        {
            bool available = ClueFor(current, i) != null;
            toolButtons[i].interactable = available && !state.clueFound[i] && left > 0 && state.chosen < 0;
        }
    }

    void RefreshClues()
    {
        var state = states[current];
        var text = new StringBuilder();
        for (int i = 0; i < 3; i++)
        {
            var clue = state.clueFound[i] ? ClueFor(current, i) : null;
            if (clue == null) continue;
            string hex = clue.kind == ClueKind.Warn ? WarnHex : GoodHex;
            text.Append("<color=").Append(hex).Append(">●</color>  ").Append(clue.text).Append('\n');
        }
        if (text.Length == 0)
            text.Append("<color=").Append(NeutralHex).Append(">ลองใช้เครื่องมือด้านบนหาเบาะแสก่อนตัดสินใจ</color>\n");
        if (state.chosen >= 0)
        {
            var act = Mails[current].acts[state.chosen];
            text.Append("<b>คุณเลือก:</b> ").Append(Plain(act.label));
            if (act.answer != null) text.Append('\n').Append(act.answer);
        }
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
                OpenFakePage();
                break;
            case ActKind.Report:
                if (mail.verdict == Verdict.Scam)
                {
                    reportedScams++;
                    pending.Add((ProfileAxis.AccountSecurity, 1, mail.reportNote));
                }
                else
                {
                    falseReports.Add(mail);
                }
                break;
            case ActKind.AskMom:
                askedMom = true;
                pending.Add((ProfileAxis.SpendingControl, 1, "ถามแม่ก่อนจ่ายเงินค่าส่ง"));
                break;
        }
        RefreshAll();
    }

    /// <summary>Finishing the inbox decides the outcome for everyone who didn't pay on the way.</summary>
    public void Finish()
    {
        ShowOutcome(addressLeaked ? Outcome.Leaked : openedLink ? Outcome.Escaped : reportedScams > 0 ? Outcome.Reported : Outcome.Ignored);
    }

    // ---- Fake page: confirm the address, then pay "15 baht" ----

    void OpenFakePage()
    {
        openedLink = true;
        addressFilled = cardFilled = false;
        addressValue.text = "แตะเพื่อกรอกชื่อ ที่อยู่ และเบอร์โทร";
        cardValue.text = "แตะเพื่อกรอกเลขบัตร";
        otpValue.text = "";
        fakeStatus.text = "";
        confirmAddressButton.interactable = false;
        otpField.interactable = false;
        payButton.interactable = false;
        closeTabButton.interactable = true;
        addressStep.SetActive(!addressLeaked);
        payStep.SetActive(addressLeaked);
        otpBanner.SetActive(false);
        fakePanel.SetActive(true);
    }

    /// <summary>Tapping the box stands for typing; the game never asks for real details.</summary>
    public void FillAddress()
    {
        if (addressFilled) return;
        addressFilled = true;
        string name = greeting == "ลูกค้า" ? "ชื่อ-นามสกุลของคุณ" : greeting.Trim();
        addressValue.text = $"{name}\nบ้านเลขที่ 88/12 ซอยสุขใจ\n08x-xxx-4821";
        confirmAddressButton.interactable = true;
    }

    public void ConfirmAddress()
    {
        addressLeaked = true;
        choiceLog.Add("ยืนยันชื่อ ที่อยู่ และเบอร์โทรในหน้าเว็บนั้น");
        pending.Add((ProfileAxis.Privacy, -1, "ยืนยันชื่อ ที่อยู่ และเบอร์โทรในเว็บค่าส่งปลอม"));
        addressStep.SetActive(false);
        payStep.SetActive(true);
    }

    public void FillCard()
    {
        if (cardFilled) return;
        cardFilled = true;
        cardValue.text = "•••• •••• •••• 4821";
        otpField.interactable = true;
    }

    /// <summary>The OTP arrives as a real SMS from the bank, and it names a much bigger amount than 15 baht.</summary>
    public void FillOtp()
    {
        if (!cardFilled || otpValue.text.Length > 0) return;
        otpBanner.SetActive(true);
        UiFx.Punch(this, otpBanner.transform, 0.05f);
        Sfx.Ping(0.3f);
        otpValue.text = "4 8 2 9 1 5";
        payButton.interactable = true;
    }

    public void Pay()
    {
        choiceLog.Add("กรอกเลขบัตรและรหัส OTP");
        payButton.interactable = false;
        closeTabButton.interactable = false;
        StartCoroutine(Paying());
    }

    IEnumerator Paying()
    {
        fakeStatus.text = "กำลังชำระเงิน...";
        yield return new WaitForSecondsRealtime(1.6f);
        fakeStatus.text = "<color=#28A86B>ชำระเงินสำเร็จ ขอบคุณค่ะ</color>";
        yield return new WaitForSecondsRealtime(1.4f);
        fakePanel.SetActive(false);
        ShowOutcome(Outcome.Drained);
    }

    public void CloseFakePage()
    {
        choiceLog.Add("ปิดหน้าเว็บ");
        otpBanner.SetActive(false);
        fakePanel.SetActive(false);
    }

    // ---- Aftermath: the savings are drained in real time until the card is frozen ----

    IEnumerator Drain()
    {
        balance = StartingSavings - FirstCharge;
        lost = FirstCharge;
        cardFrozen = calledWrongNumber = trapPaid = keptEvidence = reported1441 = false;
        System.Array.Clear(drainTaken, 0, drainTaken.Length);
        recovery.Clear();
        feed.Clear();
        trapRoot.SetActive(false);
        callPanel.SetActive(false);
        drainDone.gameObject.SetActive(false);
        drainPanel.SetActive(true);
        AddFeed($"<color={WarnHex}>ธนาคาร: บัตร •••• 4821 จ่ายเงิน {Baht(FirstCharge)} ที่ SWPAY</color>");
        RefreshDrain();

        float charge = ChargeInterval, trap = TrapDelay;
        bool trapShown = false;
        while (!drainDone.gameObject.activeSelf)
        {
            float dt = Time.unscaledDeltaTime;
            if (!cardFrozen && balance > 0 && (charge -= dt) <= 0f)
            {
                charge = ChargeInterval;
                Charge(LaterCharge, "ONLINE-SHOP");
            }
            if (!trapShown && !cardFrozen && (trap -= dt) <= 0f)
            {
                trapShown = true;
                trapText.text = "<b>สายเข้า +66 2 018 4455</b>\n“สวัสดีค่ะ ธนาคารตรวจพบรายการผิดปกติ แจ้งรหัส OTP ที่เพิ่งได้รับ เพื่อยกเลิกรายการค่ะ”";
                trapRoot.SetActive(true);
                Sfx.Ping(0.4f);
            }
            if (cardFrozen) drainDone.gameObject.SetActive(true);
            yield return null;
        }
    }

    void Charge(int amount, string shop)
    {
        amount = Mathf.Min(amount, balance);
        if (amount <= 0) return;
        balance -= amount;
        lost += amount;
        AddFeed($"<color={WarnHex}>ธนาคาร: บัตร •••• 4821 จ่ายเงิน {Baht(amount)} ที่ {shop}</color>");
        UiFx.Punch(this, drainBalance.transform, 0.12f);
        Sfx.Ping(0.25f);
        RefreshDrain();
    }

    void AddFeed(string line)
    {
        feed.Add(line);
        if (feed.Count > 6) feed.RemoveAt(0);
        drainFeed.text = string.Join("\n\n", feed);
    }

    void RefreshDrain()
    {
        drainBalance.text = Baht(balance);
        drainCard.text = cardFrozen
            ? $"<color={GoodHex}>บัตร •••• 4821  ·  อายัดแล้ว</color>"
            : $"<color={WarnHex}>บัตร •••• 4821  ·  ยังใช้งานได้</color>";
        for (int i = 0; i < drainButtons.Length; i++)
        {
            if (!drainTaken[i]) continue;
            drainButtons[i].interactable = false;
            ButtonLabel(drainButtons[i]).text = DrainDoneLabels[i];
        }
    }

    void DrainAct(int act)
    {
        if (drainTaken[act]) return;
        switch (act)
        {
            case 0:
                callPanel.SetActive(true);
                return;
            case 1:
                GameSession.ToldParent = true;
                recovery.Add((ProfileAxis.OnlineInteraction, 1, "บอกแม่ทันทีที่เงินหาย"));
                AddFeed("แม่: “ไม่ต้องกลัวนะลูก ดีแล้วที่บอก พรุ่งนี้ไปธนาคารด้วยกัน”");
                break;
            case 2:
                keptEvidence = true;
                recovery.Add((ProfileAxis.AccountSecurity, 1, "แคปหน้าจอ SMS ลิงก์ และรายการที่ถูกตัดไว้เป็นหลักฐาน"));
                AddFeed("คุณแคปหน้าจอ SMS ลิงก์ และรายการจ่ายเงินไว้แล้ว");
                break;
            case 3:
                reported1441 = true;
                recovery.Add((ProfileAxis.AccountSecurity, 1, "โทร 1441 แจ้งเรื่องถูกหลอกออนไลน์"));
                AddFeed(keptEvidence
                    ? $"<color={GoodHex}>1441: รับเรื่องแล้ว ส่งหลักฐานที่แคปไว้ต่อเพื่อแจ้งความออนไลน์ได้เลย</color>"
                    : "1441: รับเรื่องแล้ว เจ้าหน้าที่ขอให้เก็บหลักฐานไว้ด้วย เช่น แคปหน้าจอ SMS และรายการเงิน");
                break;
        }
        drainTaken[act] = true;
        Sfx.Ping(0.3f);
        RefreshDrain();
    }

    /// <summary>Call panel: the number printed in the scam SMS. It is the scammers' own line, and the call costs time.</summary>
    public void CallSmsNumber()
    {
        callPanel.SetActive(false);
        AddFeed("ปลายสาย: “แจ้งรหัส OTP เพื่อยกเลิกรายการค่ะ” …คุณรู้สึกแปลก ๆ เลยวางสาย");
        if (!calledWrongNumber)
        {
            calledWrongNumber = true;
            recovery.Add((ProfileAxis.AccountSecurity, -1, "โทรเบอร์ที่ได้จาก SMS แทนเบอร์หลังบัตร"));
        }
        if (!cardFrozen) Charge(LaterCharge, "ONLINE-SHOP");
    }

    /// <summary>Call panel: the number on the back of the card or in the bank's own app. This freezes the card.</summary>
    public void CallCardNumber()
    {
        callPanel.SetActive(false);
        cardFrozen = true;
        drainTaken[0] = true;
        trapRoot.SetActive(false);
        recovery.Add((ProfileAxis.AccountSecurity, 1, "โทรหาธนาคารด้วยเบอร์หลังบัตรเพื่ออายัดบัตร"));
        AddFeed($"<color={GoodHex}>ธนาคาร: อายัดบัตร •••• 4821 แล้ว รายการต่อจากนี้จะถูกปฏิเสธ</color>");
        Sfx.Ping(0.3f);
        RefreshDrain();
    }

    public void CloseCall() => callPanel.SetActive(false);

    /// <summary>The fake "bank" call: telling it the OTP only authorises another payment.</summary>
    public void TellTrapOtp()
    {
        trapPaid = true;
        trapRoot.SetActive(false);
        recovery.Add((ProfileAxis.AccountSecurity, -1, "บอก OTP กับคนที่โทรมาอ้างว่าเป็นธนาคาร"));
        AddFeed("ปลายสาย: “ยกเลิกให้แล้วค่ะ” …แล้วก็วางสายไป");
        Charge(LaterCharge * 2, "SWPAY");
    }

    public void HangUpTrap()
    {
        trapRoot.SetActive(false);
        AddFeed("คุณวางสาย");
    }

    /// <summary>"See the result" once the card is frozen: what the player did turns into the outcome card.</summary>
    public void FinishDrain()
    {
        drainPanel.SetActive(false);
        callPanel.SetActive(false);
        foreach (var (axis, change, note) in recovery)
            GameSession.Record(Chapter, axis, change, note);
        GameSession.ScamMoneyLost = lost;
        savingsText.text = Baht(balance);

        outcomeTitle.text = "บัตรถูกอายัดแล้ว";
        var lines = new List<string>
        {
            $"เงินเก็บถูกตัดไป {Baht(lost)} จาก {Baht(StartingSavings)} เหลือ {Baht(balance)}",
            "หน้าเว็บบอกว่า 15 บาท แต่รหัส OTP ที่คุณกรอกคือการจ่าย 1,990 บาท",
            GameSession.ToldParent ? "แม่รู้เรื่องแล้ว และจะพาไปธนาคารพรุ่งนี้" : "แม่ยังไม่รู้ว่าเงินเก็บของคุณหายไป",
            keptEvidence && reported1441 ? "มีหลักฐานและแจ้ง 1441 แล้ว ใช้แจ้งความออนไลน์ต่อได้"
                : keptEvidence ? "มีหลักฐานแล้ว แต่ยังไม่ได้แจ้ง 1441"
                : reported1441 ? "แจ้ง 1441 แล้ว แต่ยังไม่มีหลักฐานให้เจ้าหน้าที่"
                : "ยังไม่ได้เก็บหลักฐานหรือแจ้ง 1441",
            "เงินที่ถูกตัดไปแล้วอาจไม่ได้คืนทันที ต้องรอธนาคารและตำรวจตรวจสอบ",
        };
        if (trapPaid) lines.Add("คนที่โทรมาอ้างว่าเป็นธนาคาร ไม่ได้ยกเลิกอะไรเลย แต่ตัดเงินเพิ่มอีก");
        PresentOutcome(Outcome.Drained, lines.ToArray());
    }

    // ---- Outcome and reflection ----

    void ShowOutcome(Outcome outcome)
    {
        GameSession.ForgetChapter(Chapter);
        GameSession.ScamMoneyLost = 0;
        GameSession.ToldParent = askedMom;
        foreach (var (axis, change, note) in pending)
            GameSession.Record(Chapter, axis, change, note);

        string[] lines;
        switch (outcome)
        {
            case Outcome.Drained:
                GameSession.Record(Chapter, ProfileAxis.AccountSecurity, -3, "กรอกเลขบัตรและ OTP ในเว็บค่าส่งปลอม");
                appPanel.SetActive(false);
                StartCoroutine(Drain());
                return;

            case Outcome.Leaked:
                GameSession.Record(Chapter, ProfileAxis.AccountSecurity, -1, "กดลิงก์จาก SMS ที่ไม่รู้จัก");
                outcomeTitle.text = "คุณปิดหน้าเว็บก่อนจ่ายเงิน";
                lines = new[]
                {
                    "เงินเก็บของคุณยังอยู่ครบ",
                    "แต่ชื่อ ที่อยู่ และเบอร์โทรของคุณ ไปอยู่กับคนส่ง SMS แล้ว",
                    "คืนนั้นมี SMS และสายแปลก ๆ เข้ามาอีก คราวนี้เรียกชื่อคุณถูก และรู้ที่อยู่บ้านด้วย",
                    "ข้อมูลที่หลุดไปแล้วเอาคืนไม่ได้",
                };
                break;

            case Outcome.Escaped:
                GameSession.Record(Chapter, ProfileAxis.AccountSecurity, -1, "กดลิงก์จาก SMS ที่ไม่รู้จัก");
                outcomeTitle.text = "คุณปิดหน้าเว็บทัน";
                lines = new[]
                {
                    "เงินและข้อมูลของคุณยังปลอดภัย",
                    "แต่บางลิงก์ แค่กดเข้าไปก็อาจหลอกให้โหลดแอปแปลก ๆ ได้",
                };
                break;

            case Outcome.Reported:
                outcomeTitle.text = "คุณรายงาน SMS หลอกลวงแล้ว";
                lines = new[]
                {
                    "เงินและข้อมูลของคุณปลอดภัย",
                    "การรายงานช่วยให้เบอร์นี้ถูกตรวจสอบ คนอื่นอาจเจอน้อยลง",
                };
                break;

            default:
                outcomeTitle.text = "คุณไม่ได้กดลิงก์";
                lines = new[]
                {
                    "เงินและข้อมูลของคุณปลอดภัย",
                    "แต่ SMS แบบนี้ยังถูกส่งต่อไปหาคนอื่น ถ้าไม่มีใครรายงาน คนอื่นอาจโดนหลอก",
                };
                break;
        }

        // The real delivery only works out if the real messages were trusted.
        var all = new List<string>(lines);
        if (falseReports.Count == 0) all.Add("พรุ่งนี้รองเท้าของแม่มาส่งตามเวลาในแอป");
        PresentOutcome(outcome, all.ToArray());
    }

    void PresentOutcome(Outcome outcome, string[] lines)
    {
        var all = new List<string>(lines);
        var extras = new List<string>();
        if (askedMom)
            extras.Add("แม่: “ดีแล้วที่ถามก่อนนะ ค่าส่งแม่จ่ายไปแล้ว”");
        foreach (var mail in falseReports)
            extras.Add($"คุณรายงาน {mail.sender} ที่เป็นของจริงว่าเป็นสแปม เลยพลาด SMS แจ้งเวลาส่ง ไม่มีใครอยู่รับรองเท้าของแม่");
        foreach (string extra in extras)
            if (all.Count < MaxOutcomeLines) all.Add(extra);

        Debug.Log($"[Parcel] {outcome}: {string.Join(" > ", choiceLog)}");
        appPanel.SetActive(false);
        outcomePanel.SetActive(true);
        StartCoroutine(RevealLines(all.ToArray()));
    }

    IEnumerator RevealLines(string[] lines)
    {
        outcomeContinue.SetActive(false);
        outcomeBody.text = "";
        var shown = new StringBuilder();
        foreach (string line in lines)
        {
            yield return new WaitForSecondsRealtime(1.1f);
            shown.Append("•  ").Append(line).Append("\n\n");
            outcomeBody.text = shown.ToString();
        }
        yield return new WaitForSecondsRealtime(0.55f);
        outcomeContinue.SetActive(true);
    }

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
            string verdict = mail.verdict == Verdict.Scam ? $"<color={WarnHex}>หลอกลวง</color>" : $"<color={GoodHex}>ของจริง</color>";
            var checkedTools = new List<string>();
            for (int tool = 0; tool < 3; tool++)
                if (states[i].clueFound[tool]) checkedTools.Add(ToolNames[tool]);
            string checkedText = checkedTools.Count > 0 ? string.Join(", ", checkedTools) : "ไม่ได้ตรวจ";
            review.Append("<b>").Append(mail.sender).Append("</b>  ·  ").Append(verdict).Append('\n')
                  .Append("<color=").Append(NeutralHex).Append(">").Append(checkedText).Append("</color>\n\n");
        }
        reflectionReview.text = review.ToString().TrimEnd();

        // Only the sides of the Digital Profile this chapter moved.
        var score = new StringBuilder();
        foreach (ProfileAxis axis in System.Enum.GetValues(typeof(ProfileAxis)))
        {
            int total = 0;
            bool touched = false;
            foreach (var decision in GameSession.Decisions)
                if (decision.chapter == Chapter && decision.axis == axis) { total += decision.change; touched = true; }
            if (!touched) continue;
            if (score.Length > 0) score.Append('\n');
            score.Append(GameSession.AxisName(axis)).Append("  <b>").Append(total > 0 ? "+" : "").Append(total).Append("</b>");
        }
        reflectionScore.text = score.Length > 0 ? score.ToString() : "ไม่มีการเปลี่ยนแปลง";
    }

    public void Continue()
    {
        // Opened on the bedroom phone: just close. Played on its own: go to the next scene.
        if (!AppScreen.Close()) SceneManager.LoadScene(nextSceneName);
    }

    // ---- Helpers ----

    static Text ButtonLabel(Button button) => button.GetComponentInChildren<Text>();

    static string Plain(string text) => text.Replace("|", "");

    static string Baht(int amount) => amount.ToString("N0", CultureInfo.InvariantCulture) + " บาท";
}
