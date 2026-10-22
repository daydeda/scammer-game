using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Chapter 1 - "Create your profile" (Cause -> Choice).
/// The player decides which personal details go on their public Nova World profile.
/// Nothing bad happens yet: the choices are stored in GameSession so later chapters
/// can turn them into consequences and reflection.
/// </summary>
public class ProfileSetupController : MonoBehaviour
{
    const int Chapter = 1;

    static readonly Color SelectedButton = new Color(0.45f, 0.32f, 0.95f);
    static readonly Color UnselectedButton = new Color(0.92f, 0.91f, 0.96f);
    static readonly Color DarkText = new Color(0.12f, 0.11f, 0.2f);

    [Tooltip("Scene loaded after the profile is posted. Must be added to Build Profiles / Build Settings.")]
    [SerializeField] string nextSceneName = "Phishing";

    [Header("Panels")]
    [SerializeField] GameObject introPanel;
    [SerializeField] GameObject profilePanel;
    [SerializeField] GameObject confirmPanel;
    [SerializeField] GameObject donePanel;

    [Header("Form")]
    [SerializeField] InputField fullNameInput;
    [SerializeField] Toggle fullNamePrivate;
    [SerializeField] InputField ageInput;
    [SerializeField] Toggle agePrivate;
    [SerializeField] InputField schoolInput;
    [SerializeField] Toggle schoolPrivate;
    [SerializeField] Button realPhotoButton;
    [SerializeField] Button avatarButton;
    [SerializeField] Button noPhotoButton;
    [SerializeField] Text errorText;

    [Header("Preview")]
    [SerializeField] Image previewPhoto;
    [SerializeField] Text previewName;
    [SerializeField] Text previewHandle;
    [SerializeField] Text previewDetails;

    [Header("Dialogs")]
    [SerializeField] Text confirmBody;
    [SerializeField] Text doneBody;

    readonly PlayerProfile profile = new PlayerProfile();

    void Awake()
    {
        profile.handle = "player" + Random.Range(1000, 10000);

        fullNameInput.onValueChanged.AddListener(_ => RefreshForm());
        ageInput.onValueChanged.AddListener(_ => RefreshForm());
        schoolInput.onValueChanged.AddListener(_ => RefreshForm());
        fullNamePrivate.onValueChanged.AddListener(_ => RefreshForm());
        agePrivate.onValueChanged.AddListener(_ => RefreshForm());
        schoolPrivate.onValueChanged.AddListener(_ => RefreshForm());

        introPanel.SetActive(true);
        profilePanel.SetActive(false);
        confirmPanel.SetActive(false);
        donePanel.SetActive(false);
        RefreshForm();
    }

    public void StartProfile()
    {
        introPanel.SetActive(false);
        profilePanel.SetActive(true);
    }

    public void ChooseRealPhoto() => ChoosePhoto(ProfilePhoto.RealPhoto);
    public void ChooseAvatar() => ChoosePhoto(ProfilePhoto.Avatar);
    public void ChooseNoPhoto() => ChoosePhoto(ProfilePhoto.None);

    /// <summary>The friction moment: pause and show exactly what is about to go public.</summary>
    public void RequestPost()
    {
        RefreshForm();
        string error = Validate();
        if (error != null)
        {
            errorText.text = error;
            return;
        }

        confirmBody.text = BuildConfirmText();
        confirmPanel.SetActive(true);
    }

    public void CancelPost()
    {
        confirmPanel.SetActive(false);
    }

    public void ConfirmPost()
    {
        GameSession.Profile = profile.Clone();
        RecordDecisions();
        Debug.Log($"[Profile] Posted {profile.DisplayName} - exposure {profile.ExposureScore}/4: " +
                  string.Join(", ", profile.SharedDetails()));

        doneBody.text = $"ยินดีต้อนรับสู่ Nova World\n{profile.DisplayName}\n\n" +
                        "มีการแจ้งเตือนแรก|เข้ามาแล้ว:\n<b>“มีคน|เข้ามาดู|โปรไฟล์|ของคุณ”</b>";
        confirmPanel.SetActive(false);
        donePanel.SetActive(true);
    }

    public void Continue()
    {
        // Opened on the 3D world's computer or game screen: just close. Played on its own: go to the next scene.
        if (!AppScreen.Close()) SceneManager.LoadScene(nextSceneName);
    }

    void ChoosePhoto(ProfilePhoto photo)
    {
        profile.photo = photo;
        RefreshForm();
    }

    void RefreshForm()
    {
        profile.fullName = fullNameInput.text.Trim();
        profile.shareFullName = !fullNamePrivate.isOn;
        profile.age = int.TryParse(ageInput.text, out int age) ? age : 0;
        profile.shareAge = !agePrivate.isOn;
        profile.school = schoolInput.text.Trim();
        profile.shareSchool = !schoolPrivate.isOn;

        fullNameInput.interactable = profile.shareFullName;
        ageInput.interactable = profile.shareAge;
        schoolInput.interactable = profile.shareSchool;

        Highlight(realPhotoButton, profile.photo == ProfilePhoto.RealPhoto);
        Highlight(avatarButton, profile.photo == ProfilePhoto.Avatar);
        Highlight(noPhotoButton, profile.photo == ProfilePhoto.None);

        errorText.text = "";
        RefreshPreview();
    }

    void RefreshPreview()
    {
        previewPhoto.sprite = ProfilePictureArt.Get(profile.photo);
        previewName.text = profile.DisplayName;
        previewHandle.text = profile.shareFullName ? "@" + profile.handle : "ไม่เปิดเผยชื่อจริง";
        previewDetails.text =
            Detail("อายุ", profile.shareAge, profile.age > 0 ? profile.age + " ปี" : "") + "\n" +
            Detail("โรงเรียน", profile.shareSchool, profile.school);
    }

    static string Detail(string label, bool shared, string value)
    {
        if (!shared) return $"{label}:  <color=#9A98AA>ไม่เปิดเผย</color>";
        return string.IsNullOrEmpty(value) ? $"{label}:  <color=#9A98AA>...</color>" : $"{label}:  {value}";
    }

    static void Highlight(Button button, bool selected)
    {
        button.image.color = selected ? SelectedButton : UnselectedButton;
        button.GetComponentInChildren<Text>().color = selected ? Color.white : DarkText;
    }

    string Validate()
    {
        if (profile.shareFullName && profile.fullName.Length == 0) return "กรอกชื่อจริง หรือติ๊ก “ไม่เปิดเผย”";
        if (profile.shareAge && profile.age <= 0) return "กรอกอายุ หรือติ๊ก “ไม่เปิดเผย”";
        if (profile.shareSchool && profile.school.Length == 0) return "กรอกชื่อโรงเรียน หรือติ๊ก “ไม่เปิดเผย”";
        if (profile.photo == ProfilePhoto.NotChosen) return "เลือกรูปโปรไฟล์ก่อนนะ";
        return null;
    }

    /// <summary>Each public detail lowers the Privacy side of the Digital Profile shown at the end.</summary>
    void RecordDecisions()
    {
        GameSession.ForgetChapter(Chapter);
        if (profile.shareFullName) GameSession.Record(Chapter, ProfileAxis.Privacy, -1, "ใส่ชื่อจริงในโปรไฟล์สาธารณะ");
        if (profile.shareAge) GameSession.Record(Chapter, ProfileAxis.Privacy, -1, "ใส่อายุในโปรไฟล์สาธารณะ");
        if (profile.shareSchool) GameSession.Record(Chapter, ProfileAxis.Privacy, -1, "ใส่ชื่อโรงเรียนในโปรไฟล์สาธารณะ");
        if (profile.SharesRealPhoto) GameSession.Record(Chapter, ProfileAxis.Privacy, -1, "ใช้รูปถ่ายจริงเป็นรูปโปรไฟล์");
        if (profile.ExposureScore == 0) GameSession.Record(Chapter, ProfileAxis.Privacy, 1, "ไม่เปิดเผยข้อมูลส่วนตัวในโปรไฟล์");
    }

    string BuildConfirmText()
    {
        var shared = profile.SharedDetails();
        if (shared.Count == 0)
            return "คุณเลือก|เก็บ|ข้อมูล|ส่วนตัว|ทั้งหมด|ไว้|ไม่เปิดเผย\n\n" +
                   "เพื่อน|ในห้อง|อาจ|จำ|โปรไฟล์|คุณ|ไม่ได้ และ|อาจ|มีคน|แอด|เพื่อน|คุณ|น้อยลง";

        var text = new StringBuilder("โปรไฟล์|ของคุณ|เป็นแบบ<b>สาธารณะ</b> ทุกคน|ใน Nova World รวมถึง|คน|ที่คุณ|ไม่เคย|รู้จัก|จะ|เห็น:\n");
        foreach (string detail in shared)
            text.Append("\n•  ").Append(detail);
        text.Append("\n\nเมื่อ|โพสต์|แล้ว ใคร|ก็|แคป|หน้าจอ|เก็บ|ไว้|ได้");
        return text.ToString();
    }
}
