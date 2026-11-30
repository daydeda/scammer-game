using System;
using System.Collections.Generic;

public enum ProfilePhoto { NotChosen, RealPhoto, Avatar, None }

/// <summary>
/// What the player chose to put on their Nova World profile. Later chapters read this
/// to decide which consequences happen (e.g. a stranger knowing which school they go to).
/// </summary>
[Serializable]
public class PlayerProfile
{
    public string handle;
    public string fullName;
    public bool shareFullName;
    public int age;
    public bool shareAge;
    public string school;
    public bool shareSchool;
    public ProfilePhoto photo;

    public bool SharesRealPhoto => photo == ProfilePhoto.RealPhoto;

    /// <summary>The name shown over the avatar: what the player typed (real or not), else the handle.</summary>
    public string DisplayName => !string.IsNullOrEmpty(fullName) ? fullName : "@" + handle;

    /// <summary>How many personal details are visible to strangers (0-4).</summary>
    public int ExposureScore =>
        (shareFullName ? 1 : 0) + (shareAge ? 1 : 0) + (shareSchool ? 1 : 0) + (SharesRealPhoto ? 1 : 0);

    public List<string> SharedDetails()
    {
        var details = new List<string>();
        if (shareFullName) details.Add($"ชื่อจริงของคุณ ({fullName})");
        if (shareAge) details.Add($"อายุของคุณ ({age} ปี)");
        if (shareSchool) details.Add($"โรงเรียนของคุณ ({school})");
        if (SharesRealPhoto) details.Add("รูปถ่ายจริงของคุณ");
        return details;
    }

    public PlayerProfile Clone() => (PlayerProfile)MemberwiseClone();
}
