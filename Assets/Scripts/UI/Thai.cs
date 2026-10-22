using System.Text;

/// <summary>
/// Makes Thai readable in legacy uGUI Text, which has no complex-script shaping.
/// Without this, a tone mark after an upper vowel (ที่, นี้, เพื่อน) is drawn on top of the vowel and disappears.
/// Shape() swaps marks for the font's pre-positioned glyphs in the Private Use Area (the Windows/Mac Thai
/// convention, which Kanit includes). Every swap is one character for one, so string indices stay valid.
/// </summary>
public static class Thai
{
    /// <summary>Authoring marker for "a line may break here", written in copy as '|'. Rendered as a zero-width space.</summary>
    public const char BreakMarker = '|';
    public const char ZeroWidthSpace = '​';

    public static string Shape(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        var result = new StringBuilder(text);
        int consonant = -1;
        for (int i = 0; i < result.Length; i++)
        {
            char c = result[i];
            if (c == BreakMarker) { result[i] = ZeroWidthSpace; continue; }
            if (IsConsonant(c)) { consonant = i; continue; }
            if (consonant < 0) continue;

            char baseChar = text[consonant];
            bool tall = baseChar == 'ป' || baseChar == 'ฝ' || baseChar == 'ฟ' || baseChar == 'ฬ';

            if (IsUpperVowel(c))
            {
                if (tall) result[i] = UpperVowelLeft(c);
            }
            else if (IsToneMark(c))
            {
                bool stacked = (i > 0 && IsUpperVowel(text[i - 1])) || (i + 1 < text.Length && text[i + 1] == 'ำ');
                if (stacked) result[i] = (char)(0xF713 + (c - '่'));      // raised (and nudged left)
                else if (tall) result[i] = (char)(0xF705 + (c - '่'));    // low, moved left of the ascender
            }
            else if (IsLowerVowel(c))
            {
                if (baseChar == 'ฐ') result[consonant] = '';             // drop the tail so the vowel fits
                else if (baseChar == 'ญ') result[consonant] = '';
                else if (baseChar == 'ฎ' || baseChar == 'ฏ') result[i] = (char)(0xF718 + (c - 'ุ'));
            }
            else if (!IsCombining(c))
            {
                consonant = -1;
            }
        }
        return result.ToString();
    }

    /// <summary>Marks drawn above or below the previous character; a line must never start with one.</summary>
    public static bool IsCombining(char c) =>
        IsUpperVowel(c) || IsToneMark(c) || IsLowerVowel(c) || (c >= '' && c <= '' && c != '');

    /// <summary>Characters that can't start a line (following vowels and repetition marks).</summary>
    public static bool IsTrailing(char c) => c == 'ะ' || c == 'า' || c == 'ำ' || c == 'ๆ' || c == 'ฯ' || IsCombining(c);

    /// <summary>Leading vowels are written before the consonant, so a line can't end with one.</summary>
    public static bool IsLeadingVowel(char c) => c >= 'เ' && c <= 'ไ';

    static bool IsConsonant(char c) => c >= 'ก' && c <= 'ฮ';
    static bool IsUpperVowel(char c) => c == 'ั' || (c >= 'ิ' && c <= 'ื') || c == '็' || c == 'ํ';
    static bool IsToneMark(char c) => c >= '่' && c <= '์';
    static bool IsLowerVowel(char c) => c >= 'ุ' && c <= 'ฺ';

    static char UpperVowelLeft(char c) => c switch
    {
        'ั' => '',
        'ํ' => '',
        '็' => '',
        _ => (char)(0xF701 + (c - 'ิ')),
    };
}
