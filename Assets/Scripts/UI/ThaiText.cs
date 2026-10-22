using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A legacy uGUI Text that displays Thai correctly:
/// - shapes tone marks and vowels when the text is set (see <see cref="Thai.Shape"/>);
/// - wraps lines at word breaks. Thai has no spaces between words, and Unity only breaks lines at spaces,
///   so copy marks word breaks with '|' (drawn as nothing). A run with no break that is still too long is
///   split between syllables rather than through a vowel or tone mark.
/// </summary>
[AddComponentMenu("UI/Legacy/Thai Text")]
public class ThaiText : Text
{
    [Tooltip("Turn off for InputField text, where inserted line breaks would move the caret.")]
    [SerializeField] bool wrapThai = true;

    public bool WrapThai { get => wrapThai; set { wrapThai = value; SetVerticesDirty(); } }

    public override string text
    {
        get => base.text;
        set => base.text = Thai.Shape(value);
    }

    protected override void OnPopulateMesh(VertexHelper toFill)
    {
        string original = m_Text;
        if (wrapThai && font != null && horizontalOverflow == HorizontalWrapMode.Wrap && !resizeTextForBestFit)
            m_Text = Wrap(original, rectTransform.rect.width);

        base.OnPopulateMesh(toFill);
        m_Text = original;
    }

    /// <summary>Inserts '\n' so each line fits; Unity's own wrapping then never has to cut a word.</summary>
    string Wrap(string source, float maxWidth)
    {
        if (string.IsNullOrEmpty(source) || maxWidth <= 0f) return source;
        maxWidth *= 0.97f; // leave room for rounding so Unity doesn't wrap a second time

        var line = new StringBuilder(source);
        int lineStart = 0, lastBreak = -1, boldDepth = 0;
        float width = 0f, widthAtBreak = 0f;

        m_DisableFontTextureRebuiltCallback = true;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '<' && supportRichText && TrySkipTag(line, ref i, ref boldDepth)) continue;
            if (c == '\n') { lineStart = i + 1; lastBreak = -1; width = 0f; continue; }
            width += Advance(c, boldDepth > 0);
            if (c == ' ' || c == Thai.ZeroWidthSpace) { lastBreak = i; widthAtBreak = width; continue; }
            if (width <= maxWidth || i == lineStart) continue;

            if (lastBreak > lineStart)
            {
                line[lastBreak] = '\n';
                lineStart = lastBreak + 1;
                width -= widthAtBreak;
            }
            else
            {
                int cut = i;
                while (cut > lineStart + 1 && (Thai.IsTrailing(line[cut]) || Thai.IsLeadingVowel(line[cut - 1]))) cut--;
                line.Insert(cut, '\n');
                lineStart = cut + 1;
                width = 0f;
                i = cut;
            }
            lastBreak = -1;
        }
        m_DisableFontTextureRebuiltCallback = false;
        return line.ToString();
    }

    float Advance(char c, bool bold)
    {
        var style = bold ? FontStyle.Bold : fontStyle;
        if (!font.GetCharacterInfo(c, out CharacterInfo info, fontSize, style))
        {
            font.RequestCharactersInTexture(c.ToString(), fontSize, style);
            font.GetCharacterInfo(c, out info, fontSize, style);
        }
        return info.advance;
    }

    static bool TrySkipTag(StringBuilder s, ref int i, ref int boldDepth)
    {
        int close = -1;
        for (int j = i + 1; j < s.Length && j < i + 32; j++)
            if (s[j] == '>') { close = j; break; }
        if (close < 0) return false;

        string tag = s.ToString(i + 1, close - i - 1);
        if (tag == "b") boldDepth++;
        else if (tag == "/b") boldDepth = Mathf.Max(0, boldDepth - 1);
        else if (!(tag == "i" || tag == "/i" || tag.StartsWith("color") || tag == "/color" || tag.StartsWith("size") || tag == "/size"))
            return false;

        i = close;
        return true;
    }
}
