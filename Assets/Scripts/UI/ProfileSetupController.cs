using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The Nova World sign-up page, on the bedroom computer (Day 1). Like a real sign-up, the form comes already filled
/// in from the character's account: real name, age, school and a real photo. Whatever real detail the player leaves
/// in goes on their public profile (and the footprint board); a nickname, a cleared field or a cartoon picture
/// keeps it private. Nothing warns them here: friends notice later.
/// </summary>
public class ProfileSetupController : MonoBehaviour
{
    const int Chapter = 1;

    static readonly Color Selected = new Color(0.24f, 0.56f, 0.36f);
    static readonly Color Unselected = new Color(0.95f, 0.96f, 0.95f);
    static readonly Color Ink = new Color(0.17f, 0.23f, 0.18f);

    [Tooltip("Scene loaded after sign-up when this screen is played on its own.")]
    [SerializeField] string nextSceneName = "NovaWorld";

    [Header("Form")]
    [SerializeField] InputField nameInput;
    [SerializeField] InputField ageInput;
    [SerializeField] InputField schoolInput;
    [SerializeField] Button realPhotoButton;
    [SerializeField] Button avatarButton;
    [SerializeField] Button noPhotoButton;
    [SerializeField] Text errorText;

    [Header("Preview")]
    [SerializeField] Image previewPhoto;
    [SerializeField] Text previewName;
    [SerializeField] Text previewDetails;

    readonly PlayerProfile profile = new PlayerProfile();

    void Awake()
    {
        // Filled in from the character's account, the way sign-up pages do.
        nameInput.SetTextWithoutNotify(Story.RealName);
        ageInput.SetTextWithoutNotify(Story.Age.ToString());
        schoolInput.SetTextWithoutNotify(Story.School);
        profile.photo = ProfilePhoto.RealPhoto;

        nameInput.onValueChanged.AddListener(_ => Refresh());
        ageInput.onValueChanged.AddListener(_ => Refresh());
        schoolInput.onValueChanged.AddListener(_ => Refresh());
        Refresh();
    }

    public void ChooseRealPhoto() => ChoosePhoto(ProfilePhoto.RealPhoto);
    public void ChooseAvatar() => ChoosePhoto(ProfilePhoto.Avatar);
    public void ChooseNoPhoto() => ChoosePhoto(ProfilePhoto.None);

    void ChoosePhoto(ProfilePhoto photo)
    {
        profile.photo = photo;
        Refresh();
    }

    public void SignUp()
    {
        Refresh();
        if (profile.fullName.Length == 0)
        {
            errorText.text = "ตั้งชื่อที่แสดงในเกมก่อนนะ";
            return;
        }
        GameSession.Profile = profile.Clone();
        RecordDecisions();
        Debug.Log($"[Profile] {profile.DisplayName} - real details public: {profile.ExposureScore}/4");
        if (!AppScreen.Close()) SceneManager.LoadScene(nextSceneName);
    }

    void Refresh()
    {
        string name = nameInput.text.Trim();
        string school = schoolInput.text.Trim();
        int.TryParse(ageInput.text, out int age);

        profile.fullName = name;
        profile.handle = name.Length > 0 ? name : Story.Nickname;
        profile.age = age;
        profile.school = school;
        // Only the character's real details count as exposed: a made-up name, age or school is fine.
        profile.shareFullName = Story.IsRealName(name);
        profile.shareAge = age == Story.Age;
        profile.shareSchool = Story.IsRealSchool(school);

        Highlight(realPhotoButton, profile.photo == ProfilePhoto.RealPhoto);
        Highlight(avatarButton, profile.photo == ProfilePhoto.Avatar);
        Highlight(noPhotoButton, profile.photo == ProfilePhoto.None);

        errorText.text = "";
        previewPhoto.sprite = ProfilePictureArt.Get(profile.photo);
        previewName.text = name.Length > 0 ? name : "…";
        string details = "";
        if (age > 0) details += "อายุ  " + age + " ปี\n";
        if (school.Length > 0) details += school;
        previewDetails.text = details;
    }

    static void Highlight(Button button, bool selected)
    {
        button.image.color = selected ? Selected : Unselected;
        button.GetComponentInChildren<Text>().color = selected ? Color.white : Ink;
    }

    /// <summary>Each real detail left public lowers Privacy at the end of the week and goes on the footprint board.</summary>
    void RecordDecisions()
    {
        GameSession.ForgetChapter(Chapter);
        if (profile.shareFullName) GameSession.Record(Chapter, ProfileAxis.Privacy, -1, "ใช้ชื่อจริงเป็นชื่อในเกม");
        if (profile.shareAge) GameSession.Record(Chapter, ProfileAxis.Privacy, -1, "ใส่อายุจริงในโปรไฟล์สาธารณะ");
        if (profile.shareSchool) GameSession.Record(Chapter, ProfileAxis.Privacy, -1, "ใส่ชื่อโรงเรียนในโปรไฟล์สาธารณะ");
        if (profile.SharesRealPhoto) GameSession.Record(Chapter, ProfileAxis.Privacy, -1, "ใช้รูปถ่ายจริงเป็นรูปโปรไฟล์");
        if (profile.ExposureScore == 0) GameSession.Record(Chapter, ProfileAxis.Privacy, 1, "ไม่เปิดเผยข้อมูลจริงในโปรไฟล์");

        GameSession.Pins.RemoveAll(p => p.kind == "name" || p.kind == "age" || p.kind == "school" || p.kind == "photo");
        if (profile.shareFullName) GameSession.AddPin("name", "ชื่อจริง: " + profile.fullName);
        if (profile.shareAge) GameSession.AddPin("age", "อายุ " + profile.age + " ปี");
        if (profile.shareSchool) GameSession.AddPin("school", "โรงเรียน: " + profile.school);
        if (profile.SharesRealPhoto) GameSession.AddPin("photo", "รูปถ่ายจริงของคุณ");
        GameSession.Log(profile.ExposureScore > 0
            ? "ใส่ข้อมูลจริงบนโปรไฟล์ " + profile.ExposureScore + " อย่าง"
            : "ตั้งโปรไฟล์โดยไม่เปิดเผยข้อมูลจริง");
    }
}
