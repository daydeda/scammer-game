using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Draws the round profile pictures (real photo, cartoon avatar, default silhouette) in code,
/// so the prototype needs no art assets.
/// </summary>
public static class ProfilePictureArt
{
    const int Size = 256;
    const float RingWidth = 0.06f;

    static readonly Dictionary<ProfilePhoto, Sprite> cache = new Dictionary<ProfilePhoto, Sprite>();

    public static Sprite Get(ProfilePhoto photo)
    {
        if (photo == ProfilePhoto.NotChosen) photo = ProfilePhoto.None;

        if (!cache.TryGetValue(photo, out Sprite sprite))
        {
            sprite = Create(photo);
            cache[photo] = sprite;
        }
        return sprite;
    }

    static Sprite Create(ProfilePhoto photo)
    {
        var pixels = new Color32[Size * Size];
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                // -1..1 with y up, centre of the picture at the origin.
                var p = new Vector2((x + 0.5f) / Size * 2f - 1f, (y + 0.5f) / Size * 2f - 1f);

                Color c = photo switch
                {
                    ProfilePhoto.RealPhoto => RealPhoto(p),
                    ProfilePhoto.Avatar => Avatar(p),
                    _ => Silhouette(p),
                };

                float r = p.magnitude;
                c = Color.Lerp(c, Color.white, Fill(1f - RingWidth - r));
                c.a = Fill(r - 1f);
                pixels[y * Size + x] = c;
            }
        }

        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            name = "ProfilePicture_" + photo,
        };
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f);
    }

    static Color RealPhoto(Vector2 p)
    {
        // Warm room background, shoulders, neck, hair and face.
        Color c = Color.Lerp(new Color(0.93f, 0.8f, 0.62f), new Color(0.55f, 0.72f, 0.88f), (p.y + 1f) * 0.5f);
        var skin = new Color(0.91f, 0.73f, 0.58f);
        c = Paint(c, new Color(0.84f, 0.32f, 0.3f), Ellipse(p, new Vector2(0f, -1.05f), new Vector2(0.78f, 0.62f)));
        c = Paint(c, skin * 0.92f, Ellipse(p, new Vector2(0f, -0.3f), new Vector2(0.13f, 0.25f)));
        c = Paint(c, new Color(0.25f, 0.16f, 0.11f), Circle(p, new Vector2(0f, 0.3f), 0.37f));
        c = Paint(c, skin, Ellipse(p, new Vector2(0f, 0.17f), new Vector2(0.29f, 0.34f)));
        c = Paint(c, new Color(0.2f, 0.14f, 0.12f), Circle(p, new Vector2(-0.11f, 0.2f), 0.035f));
        c = Paint(c, new Color(0.2f, 0.14f, 0.12f), Circle(p, new Vector2(0.11f, 0.2f), 0.035f));
        c = Paint(c, new Color(0.75f, 0.42f, 0.4f), Ellipse(p, new Vector2(0f, 0.02f), new Vector2(0.08f, 0.025f)));
        return c;
    }

    static Color Avatar(Vector2 p)
    {
        Color c = new Color(0.55f, 0.42f, 0.95f);
        var ink = new Color(0.2f, 0.16f, 0.25f);
        c = Paint(c, new Color(1f, 0.82f, 0.28f), Circle(p, Vector2.zero, 0.62f));
        c = Paint(c, ink, Ellipse(p, new Vector2(-0.22f, 0.15f), new Vector2(0.07f, 0.11f)));
        c = Paint(c, ink, Ellipse(p, new Vector2(0.22f, 0.15f), new Vector2(0.07f, 0.11f)));

        // Smile: the lower part of a thick ring.
        float smile = Mathf.Abs(Circle(p, new Vector2(0f, 0.05f), 0.33f)) - 0.045f;
        if (p.y < -0.05f) c = Paint(c, ink, smile);
        return c;
    }

    static Color Silhouette(Vector2 p)
    {
        Color c = new Color(0.86f, 0.88f, 0.91f);
        var shape = new Color(0.64f, 0.68f, 0.74f);
        c = Paint(c, shape, Ellipse(p, new Vector2(0f, -1f), new Vector2(0.72f, 0.62f)));
        c = Paint(c, shape, Circle(p, new Vector2(0f, 0.2f), 0.33f));
        return c;
    }

    static Color Paint(Color under, Color over, float distance) => Color.Lerp(under, over, Fill(distance));

    /// <summary>Anti-aliased coverage of a shape from its signed distance (negative = inside).</summary>
    static float Fill(float distance) => Mathf.Clamp01(0.5f - distance * Size * 0.5f);

    static float Circle(Vector2 p, Vector2 centre, float radius) => (p - centre).magnitude - radius;

    static float Ellipse(Vector2 p, Vector2 centre, Vector2 radii)
    {
        var q = new Vector2((p.x - centre.x) / radii.x, (p.y - centre.y) / radii.y);
        return (q.magnitude - 1f) * Mathf.Min(radii.x, radii.y);
    }
}
