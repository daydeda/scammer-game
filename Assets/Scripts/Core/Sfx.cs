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

    // ---- Game-feel sounds, all made in code (no audio files) ----

    static readonly System.Collections.Generic.Dictionary<string, AudioClip> cache = new System.Collections.Generic.Dictionary<string, AudioClip>();

    /// <summary>Right answer / good move: three quick rising notes.</summary>
    public static void Good(float volume = 0.5f) => Play(Cached("good", () => Tones(0.3f, 0, (660f, 0f, 0.07f), (880f, 0f, 0.07f), (1320f, 0f, 0.2f))), volume);
    /// <summary>Wrong answer: two low falling notes.</summary>
    public static void Bad(float volume = 0.5f) => Play(Cached("bad", () => Tones(0.3f, 1, (233f, 0f, 0.12f), (175f, 0f, 0.26f))), volume);
    /// <summary>A coin: two bright notes.</summary>
    public static void Coin(float volume = 0.45f) => Play(Cached("coin", () => Tones(0.3f, 2, (988f, 0f, 0.06f), (1319f, 0f, 0.24f))), volume);
    /// <summary>Small tick for counters and timers.</summary>
    public static void Tick(float volume = 0.25f) => Play(Cached("tick", () => Tones(0.25f, 2, (1900f, 0f, 0.025f))), volume);
    /// <summary>A rising arpeggio for wins and level-ups.</summary>
    public static void Win(float volume = 0.55f) => Play(Cached("win", () => Tones(0.3f, 0, (523f, 0f, 0.09f), (659f, 0f, 0.09f), (784f, 0f, 0.09f), (1047f, 0f, 0.34f))), volume);
    /// <summary>A rushing sweep for banners and screens sliding in.</summary>
    public static void Whoosh(float volume = 0.35f) => Play(Cached("whoosh", () => Tones(0.25f, 3, (300f, 1800f, 0.28f))), volume);
    /// <summary>A heavy thump for a stamp landing.</summary>
    public static void Stamp(float volume = 0.7f) => Play(Cached("stamp", () => Tones(0.5f, 4, (110f, 55f, 0.2f))), volume);
    /// <summary>Warning pulse for pressure and countdowns.</summary>
    public static void Alarm(float volume = 0.4f) => Play(Cached("alarm", () => Tones(0.25f, 1, (880f, 0f, 0.09f), (660f, 0f, 0.09f), (880f, 0f, 0.09f))), volume);
    /// <summary>A soft bubble pop.</summary>
    public static void Thud(float volume = 0.4f) => Play(Cached("thud", () => Tones(0.4f, 4, (160f, 60f, 0.14f))), volume);
    /// <summary>A chat message arrives: two soft low-mid notes, falling (unlike the high notification chime).</summary>
    public static void Received(float volume = 0.3f) => Play(Cached("received", () => Tones(0.3f, 0, (784f, 0f, 0.07f), (587f, 0f, 0.13f))), volume);
    /// <summary>Your own message leaves: one short rising blip.</summary>
    public static void Sent(float volume = 0.25f) => Play(Cached("sent", () => Tones(0.25f, 2, (420f, 640f, 0.07f))), volume);
    public static void Pop(float volume = 0.35f) => Play(Cached("pop", () => Tones(0.3f, 0, (500f, 900f, 0.08f))), volume);

    static AudioClip Cached(string key, System.Func<AudioClip> make)
    {
        if (!cache.TryGetValue(key, out var clip) || clip == null) cache[key] = clip = make();
        return clip;
    }

    /// <summary>Notes in a row: (start frequency, end frequency or 0 for flat, seconds). wave: 0 sine, 1 triangle, 2 soft square, 3 noise sweep, 4 thud.</summary>
    static AudioClip Tones(float gain, int wave, params (float from, float to, float seconds)[] notes)
    {
        float total = 0f;
        foreach (var n in notes) total += n.seconds;
        int count = Mathf.CeilToInt(SampleRate * (total + 0.05f));
        var data = new float[count];
        int offset = 0;
        var random = new System.Random(7);
        foreach (var n in notes)
        {
            int length = Mathf.CeilToInt(SampleRate * n.seconds);
            float phase = 0f, low = 0f;
            for (int i = 0; i < length && offset + i < count; i++)
            {
                float k = i / (float)length;
                float freq = n.to > 0f ? Mathf.Lerp(n.from, n.to, k) : n.from;
                phase += 2f * Mathf.PI * freq / SampleRate;
                float value;
                switch (wave)
                {
                    case 1: value = Mathf.PingPong(phase / Mathf.PI, 1f) * 2f - 1f; break;
                    case 2: value = Mathf.Sin(phase) + 0.3f * Mathf.Sin(phase * 3f); break;
                    case 3: low += ((float)random.NextDouble() * 2f - 1f - low) * Mathf.Lerp(0.04f, 0.5f, k); value = low * 2.2f; break;
                    case 4: value = Mathf.Sin(phase) + 0.4f * ((float)random.NextDouble() * 2f - 1f) * (1f - k); break;
                    default: value = Mathf.Sin(phase); break;
                }
                float attack = Mathf.Min(1f, i / (SampleRate * 0.006f));
                float decay = wave == 3 ? Mathf.Sin(k * Mathf.PI) : Mathf.Exp(-k * 3.2f);
                data[offset + i] += value * attack * decay * gain;
            }
            offset += length;
        }
        var clip = AudioClip.Create("Sfx", count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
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
