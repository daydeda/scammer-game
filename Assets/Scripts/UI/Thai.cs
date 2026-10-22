using System.Text;

/// <summary>
/// Thai helpers for legacy uGUI Text, which has no complex-script shaping or Thai line breaking.
/// - Mark positions: Unity draws every mark at the font's default spot, so a tone mark after an upper vowel
///   (ที่, นี้, เพื่อน) lands on the vowel. <see cref="ThaiText"/> moves those marks in its mesh
///   (<see cref="IsStackedTone"/>, <see cref="IsTall"/>); the text itself stays standard Unicode.
///   (An earlier version swapped marks for "pre-positioned" Private Use Area glyphs, but Kanit's PUA
///   code points are empty, so the marks vanished. <see cref="Shape"/> now turns any such glyphs back.)
/// - Line breaks: <see cref="FindLineBreaks"/> finds where words start, using <see cref="ThaiWords"/>.
/// </summary>
public static class Thai
{
    /// <summary>Authoring marker for "a line must be allowed to break here", written in copy as '|'. Rendered as a zero-width space.</summary>
    public const char BreakMarker = '|';
    public const char ZeroWidthSpace = '​';

    /// <summary>Prepares copy for display: '|' becomes a zero-width space and old PUA glyphs become standard Thai.
    /// One character for one, so string indices stay valid.</summary>
    public static string Shape(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        var result = new StringBuilder(text);
        for (int i = 0; i < result.Length; i++)
        {
            char c = result[i];
            result[i] = c == BreakMarker ? ZeroWidthSpace : Unshape(c);
        }
        return result.ToString();
    }

    /// <summary>True if the text still contains glyphs from the old PUA shaping (e.g. text saved in a scene).</summary>
    public static bool HasShapedGlyphs(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        foreach (char c in text) if (c >= 0xF700 && c <= 0xF71A) return true;
        return false;
    }

    /// <summary>A tone mark that sits on an upper vowel (ที่) or on the circle of ำ (น้ำ), so it must be raised.</summary>
    public static bool IsStackedTone(string s, int i) =>
        IsToneMark(s[i]) && ((i > 0 && IsUpperVowel(s[i - 1])) || (i + 1 < s.Length && s[i + 1] == 'ำ'));

    /// <summary>Consonants with a tall stem on the right (ป ฝ ฟ ฬ); marks above them move left of the stem.</summary>
    public static bool IsTall(char c) => c == 'ป' || c == 'ฝ' || c == 'ฟ' || c == 'ฬ';

    /// <summary>The consonant a mark at <paramref name="i"/> belongs to, or -1.</summary>
    public static int BaseOf(string s, int i)
    {
        for (int j = i - 1; j >= 0 && i - j <= 3; j--)
        {
            if (IsConsonant(s[j])) return j;
            if (!IsCombining(s[j])) return -1;
        }
        return -1;
    }

    /// <summary>The standard Thai character a shaped (Private Use Area) glyph stands for; other characters pass through.</summary>
    public static char Unshape(char c)
    {
        if (c < 0xF700 || c > 0xF71A) return c;
        if (c == 0xF700) return 'ฐ';
        if (c == 0xF70F) return 'ญ';
        if (c <= 0xF704) return (char)('ิ' + (c - 0xF701));
        if (c <= 0xF709) return (char)('่' + (c - 0xF705));
        if (c <= 0xF70E) return (char)('่' + (c - 0xF70A));
        if (c == 0xF710) return 'ั';
        if (c == 0xF711) return 'ํ';
        if (c == 0xF712) return '็';
        if (c <= 0xF717) return (char)('่' + (c - 0xF713));
        return (char)('ุ' + (c - 0xF718));
    }

    public static bool IsThai(char c) => c >= 'ก' && c <= '๛';

    /// <summary>
    /// Whether a line may start at <paramref name="i"/> without tearing a Thai character cluster apart:
    /// never after a leading vowel, never before a mark, a following vowel (ะ า ำ), ๆ, or a silent letter (ร์, ติ์).
    /// This alone still allows cuts inside words; <see cref="FindLineBreaks"/> uses it with the word list.
    /// </summary>
    public static bool IsClusterBoundary(string s, int i)
    {
        if (i <= 0 || i >= s.Length) return true;
        char c = s[i];
        if (IsTrailing(c) || IsLeadingVowel(s[i - 1])) return false;
        if (IsConsonant(c))
        {
            int next = i + 1;
            if (next < s.Length && (s[next] == 'ิ' || s[next] == 'ุ')) next++;
            if (next < s.Length && s[next] == '์') return false;
        }
        return true;
    }

    /// <summary>
    /// Marks where lines may start inside runs of Thai letters: breakBefore[i] is true between two words.
    /// Splits each run into dictionary words (<see cref="ThaiWords"/>), preferring the split that leaves the fewest
    /// letters unrecognised and then the fewest pieces. Unrecognised letters stay together as one piece, so an
    /// unknown word moves to the next line whole rather than being cut at a guess.
    /// Works on standard Thai; pass text through <see cref="Unshape"/> first.
    /// </summary>
    public static void FindLineBreaks(string s, bool[] breakBefore)
    {
        for (int start = 0; start < s.Length; start++)
        {
            if (!IsThai(s[start])) continue;
            int end = start;
            while (end < s.Length && IsThai(s[end])) end++;
            SegmentRun(s, start, end, breakBefore);
            start = end;
        }
    }

    static void SegmentRun(string s, int start, int end, bool[] breakBefore)
    {
        int n = end - start;
        // best[k]: cost of segmenting s[start + k .. end) as (unknown letters, pieces); next[k]: where the piece ends.
        var unknown = new int[n + 1];
        var pieces = new int[n + 1];
        var next = new int[n + 1];
        var isWord = new bool[n + 1];
        int longest = ThaiWords.Longest;

        for (int k = n - 1; k >= 0; k--)
        {
            unknown[k] = int.MaxValue;
            int at = start + k;
            if (!IsClusterBoundary(s, at)) continue;

            for (int len = System.Math.Min(longest, n - k); len >= 1; len--)
            {
                int stop = at + len;
                if (stop < end && !IsClusterBoundary(s, stop)) continue;
                if (unknown[k + len] == int.MaxValue || !ThaiWords.Contains(s.Substring(at, len))) continue;
                // A known word followed by unknown letters that can't start a syllable (รอ|งเท้า, ขอ|งบ|ริษัท)
                // means the split is wrong: keep the letters together instead.
                if (k + len < n && !isWord[k + len] && !LooksLikeSyllableStart(s, stop)) continue;
                Consider(k, k + len, unknown[k + len], pieces[k + len] + 1, true);
            }

            // Otherwise take one cluster as unknown; it joins a following unknown piece without a break.
            int cluster = k + 1;
            while (cluster < n && !IsClusterBoundary(s, start + cluster)) cluster++;
            if (unknown[cluster] != int.MaxValue)
            {
                bool joins = cluster < n && !isWord[cluster];
                Consider(k, cluster, unknown[cluster] + (cluster - k), pieces[cluster] + (joins ? 0 : 1), false);
            }
        }

        for (int k = 0; k < n; k = next[k])
        {
            if (unknown[k] == int.MaxValue) break;
            int stop = next[k];
            if (stop < n && (isWord[k] || isWord[stop])) breakBefore[start + stop] = true;
        }

        void Consider(int k, int stop, int unknownCost, int pieceCost, bool word)
        {
            if (unknownCost > unknown[k] || (unknownCost == unknown[k] && pieceCost >= pieces[k])) return;
            unknown[k] = unknownCost;
            pieces[k] = pieceCost;
            next[k] = stop;
            isWord[k] = word;
        }
    }

    /// <summary>
    /// A cautious guess that a syllable starts at <paramref name="i"/>: a leading vowel, or a consonant with a vowel
    /// or tone mark right after it. Used only to decide whether unknown letters may be split off from a known word,
    /// so saying "no" just keeps them together.
    /// </summary>
    static bool LooksLikeSyllableStart(string s, int i)
    {
        if (IsLeadingVowel(s[i])) return true;
        if (!IsConsonant(s[i]) || i + 1 >= s.Length) return false;
        char next = s[i + 1];
        return IsUpperVowel(next) || IsLowerVowel(next) || IsToneMark(next) || next == 'ะ' || next == 'า' || next == 'ำ';
    }

    /// <summary>Marks drawn above or below the previous character; a line must never start with one.</summary>
    public static bool IsCombining(char c) => IsUpperVowel(c) || IsToneMark(c) || IsLowerVowel(c);

    /// <summary>Characters that can't start a line (following vowels and repetition marks).</summary>
    public static bool IsTrailing(char c) => c == 'ะ' || c == 'า' || c == 'ำ' || c == 'ๆ' || c == 'ฯ' || IsCombining(c);

    /// <summary>Leading vowels are written before the consonant, so a line can't end with one.</summary>
    public static bool IsLeadingVowel(char c) => c >= 'เ' && c <= 'ไ';

    public static bool IsConsonant(char c) => c >= 'ก' && c <= 'ฮ';
    public static bool IsUpperVowel(char c) => c == 'ั' || (c >= 'ิ' && c <= 'ื') || c == '็' || c == 'ํ';
    public static bool IsToneMark(char c) => c >= '่' && c <= '์';
    public static bool IsLowerVowel(char c) => c >= 'ุ' && c <= 'ฺ';
}
