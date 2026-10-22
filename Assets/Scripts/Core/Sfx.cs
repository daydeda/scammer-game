using UnityEngine;

/// <summary>
/// Tiny sound effects made in code, so the game needs no audio files yet.
/// Sounds are soft and short; none of them is a buzzer.
/// </summary>
public static class Sfx
{
    const int SampleRate = 44100;

    static AudioSource source;
    static AudioListener listener;
    static AudioClip ping;

    /// <summary>A gentle two-note chime for "you noticed something".</summary>
    public static void Ping(float volume = 0.5f)
    {
        if (ping == null) ping = MakeChime(1318.5f, 1760f, 0.38f);
        Play(ping, volume);
    }

    static void Play(AudioClip clip, float volume)
    {
        if (source == null)
        {
            var host = new GameObject("Sfx");
            Object.DontDestroyOnLoad(host);
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            listener = host.AddComponent<AudioListener>();
        }

        // A chapter played on its own has no listener; borrow ours only while nothing else provides one.
        listener.enabled = true;
        foreach (var other in Object.FindObjectsByType<AudioListener>())
        {
            if (other != listener && other.isActiveAndEnabled)
            {
                listener.enabled = false;
                break;
            }
        }
        source.PlayOneShot(clip, volume);
    }

    static AudioClip MakeChime(float first, float second, float seconds)
    {
        int count = Mathf.CeilToInt(SampleRate * seconds);
        var data = new float[count];
        int split = count / 4;
        for (int i = 0; i < count; i++)
        {
            bool late = i >= split;
            float t = (late ? i - split : i) / (float)SampleRate;
            float freq = late ? second : first;
            float envelope = Mathf.Min(1f, t * 200f) * Mathf.Exp(-t * (late ? 9f : 20f));
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * 0.35f;
        }
        var clip = AudioClip.Create("Ping", count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
