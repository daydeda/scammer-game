using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A legacy uGUI Text that displays Thai correctly:
/// - places marks: a tone mark on an upper vowel (ที่) or on ำ (น้ำ) is raised, and marks over ป ฝ ฟ ฬ move left
///   of the stem. This is done on the mesh, measured from the font, so any Thai font works and the text stays
///   standard Unicode;
/// - wraps lines between words. Thai has no spaces between words and Unity only breaks lines at spaces, so this
///   inserts the line breaks itself: between dictionary words (<see cref="ThaiWords"/>), at spaces, and at any
///   '|' the copy marks (drawn as nothing). A word wider than the whole box is cut between character clusters.
/// The line widths are measured at the size Unity really draws (font size × canvas scale), and the result is
/// checked against Unity's own layout, so Unity never has to wrap a second time in the middle of a word.
/// </summary>
[AddComponentMenu("UI/Legacy/Thai Text")]
public class ThaiText : Text
{
    const int MaxWrapAttempts = 4;
    const float TallShift = 0.14f;  // of the font size: how far marks over ป ฝ ฟ ฬ move left
    const float StackGap = 0.03f;   // of the font size: space between a vowel and the tone mark raised above it
    const int ReferenceSize = 100;  // pixel size the mark offsets are measured at

    [Tooltip("Turn off for InputField text, where inserted line breaks would move the caret.")]
    [SerializeField] bool wrapThai = true;

    public bool WrapThai { get => wrapThai; set { wrapThai = value; SetVerticesDirty(); } }

    string breaksFor;
    bool[] breaks;

    public override string text
    {
        get => base.text;
        set => base.text = Thai.Shape(value);
    }

    protected override void Awake()
    {
        base.Awake();
        // Scenes generated before the mark fix saved PUA glyphs, which Kanit draws as nothing.
        if (Thai.HasShapedGlyphs(m_Text)) m_Text = Thai.Shape(m_Text);
    }

    /// <summary>
    /// The box this text needs when it may be at most <paramref name="maxWidth"/> wide: its one-line width if that fits,
    /// otherwise maxWidth and the height of the lines it wraps to. Used to size chat bubbles. Must be under a canvas.
    /// </summary>
    public Vector2 Measure(float maxWidth)
    {
        var generator = cachedTextGeneratorForLayout;
        float scale = pixelsPerUnit > 0f ? pixelsPerUnit : 1f;
        float width = generator.GetPreferredWidth(m_Text, GetGenerationSettings(Vector2.zero)) / scale;
        string laidOut = m_Text;
        if (width > maxWidth)
        {
            width = maxWidth;
            if (wrapThai) laidOut = Wrap(m_Text, maxWidth * 0.98f);
        }
        float height = generator.GetPreferredHeight(laidOut, GetGenerationSettings(new Vector2(maxWidth, 0f))) / scale;
        return new Vector2(Mathf.Ceil(width), Mathf.Ceil(height));
    }

    protected override void OnPopulateMesh(VertexHelper toFill)
    {
        string original = m_Text;
        RequestMarkGlyphs(original);
        if (!wrapThai || font == null || horizontalOverflow != HorizontalWrapMode.Wrap || resizeTextForBestFit || string.IsNullOrEmpty(original))
        {
            base.OnPopulateMesh(toFill);
            PlaceMarks(toFill, original);
            return;
        }

        // Narrow the measured width a little each time Unity would still add a line of its own.
        float width = rectTransform.rect.width * 0.98f;
        for (int attempt = 0; attempt < MaxWrapAttempts; attempt++, width *= 0.96f)
        {
            m_Text = Wrap(original, width);
            base.OnPopulateMesh(toFill);
            if (cachedTextGenerator.lineCount <= CountLines(m_Text)) break;
        }
        PlaceMarks(toFill, m_Text);
        m_Text = original;
    }

    /// <summary>
    /// Moves Thai marks that the font would draw on top of something. Unity emits one quad per character except
    /// spaces, line breaks, tabs and rich-text tags; if the count doesn't match that, the mesh is left alone.
    /// </summary>
    void PlaceMarks(VertexHelper mesh, string s)
    {
        if (string.IsNullOrEmpty(s) || font == null) return;

        var quadOf = new int[s.Length];
        int quads = 0, bold = 0;
        bool anyMarks = false;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '<' && supportRichText && TrySkipTag(s, i, ref bold, out int close))
            {
                for (int j = i; j <= close; j++) quadOf[j] = -1;
                i = close;
                continue;
            }
            if (c == ' ' || c == '\n' || c == '\t') { quadOf[i] = -1; continue; }
            quadOf[i] = quads++;
            if (Thai.IsUpperVowel(c) || Thai.IsToneMark(c)) anyMarks = true;
        }
        if (!anyMarks || quads * 4 != mesh.currentVertCount) return;

        var vertex = new UIVertex();
        bold = 0;
        m_DisableFontTextureRebuiltCallback = true;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '<' && supportRichText && TrySkipTag(s, i, ref bold, out int close)) { i = close; continue; }
            if (quadOf[i] < 0 || !(Thai.IsUpperVowel(c) || Thai.IsToneMark(c))) continue;

            var style = bold > 0 ? FontStyle.Bold : fontStyle;
            int baseIndex = Thai.BaseOf(s, i);
            float dx = baseIndex >= 0 && Thai.IsTall(s[baseIndex]) ? -TallShift * fontSize : 0f;
            float dy = 0f;
            if (Thai.IsStackedTone(s, i))
            {
                // Lift the tone mark so its bottom clears the top of the vowel (or of ำ's small circle) below it.
                char below = i > 0 && Thai.IsUpperVowel(s[i - 1]) ? s[i - 1] : 'ํ';
                // Measured at a large reference size: small sizes round glyph boxes up and would lift it too far.
                var under = Glyph(below, ReferenceSize, style);
                var tone = Glyph(c, ReferenceSize, style);
                dy = Mathf.Max(0f, (float)(under.maxY - tone.minY) / ReferenceSize + StackGap) * fontSize;
            }
            if (dx == 0f && dy == 0f) continue;

            for (int v = quadOf[i] * 4, end = v + 4; v < end; v++)
            {
                mesh.PopulateUIVertex(ref vertex, v);
                vertex.position += new Vector3(dx, dy, 0f);
                mesh.SetUIVertex(vertex, v);
            }
        }
        m_DisableFontTextureRebuiltCallback = false;
    }

    /// <summary>
    /// Loads the glyphs PlaceMarks measures before any mesh is built. Adding a glyph rebuilds the font texture,
    /// which re-meshes every other Text through the shared VertexHelper and would wipe the vertices being edited.
    /// </summary>
    void RequestMarkGlyphs(string s)
    {
        if (string.IsNullOrEmpty(s) || font == null) return;
        int bold = 0;
        m_DisableFontTextureRebuiltCallback = true;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '<' && supportRichText && TrySkipTag(s, i, ref bold, out int close)) { i = close; continue; }
            if (!(Thai.IsUpperVowel(c) || Thai.IsToneMark(c)) || !Thai.IsStackedTone(s, i)) continue;
            var style = bold > 0 ? FontStyle.Bold : fontStyle;
            Glyph(i > 0 && Thai.IsUpperVowel(s[i - 1]) ? s[i - 1] : 'ํ', ReferenceSize, style);
            Glyph(c, ReferenceSize, style);
        }
        m_DisableFontTextureRebuiltCallback = false;
    }

    CharacterInfo Glyph(char c, int size, FontStyle style)
    {
        if (!font.GetCharacterInfo(c, out CharacterInfo info, size, style))
        {
            font.RequestCharactersInTexture(c.ToString(), size, style);
            font.GetCharacterInfo(c, out info, size, style);
        }
        return info;
    }

    static int CountLines(string s)
    {
        int lines = 1;
        foreach (char c in s) if (c == '\n') lines++;
        return lines;
    }

    /// <summary>Inserts '\n' so each line fits; Unity's own wrapping then never has to cut a word.</summary>
    string Wrap(string source, float maxWidth)
    {
        if (maxWidth <= 0f) return source;
        bool[] canBreak = LineBreaks(source);

        // Built a character at a time; src remembers where each output character came from (-1 = inserted '\n').
        var output = new List<char>(source.Length + 8);
        var src = new List<int>(source.Length + 8);
        var boldBefore = new int[source.Length];
        int lineStart = 0, lastBreak = -1, boldDepth = 0;
        bool breakIsSpace = false;
        float width = 0f, widthAtBreak = 0f;

        m_DisableFontTextureRebuiltCallback = true;
        for (int i = 0; i < source.Length; i++)
        {
            boldBefore[i] = boldDepth;
            char c = source[i];

            if (c == '<' && supportRichText && TrySkipTag(source, i, ref boldDepth, out int close))
            {
                for (int j = i; j <= close; j++) { output.Add(source[j]); src.Add(j); }
                i = close;
                continue;
            }
            if (c == '\n')
            {
                output.Add(c); src.Add(i);
                lineStart = output.Count; lastBreak = -1; width = 0f;
                continue;
            }
            if (canBreak[i] && output.Count > lineStart)
            {
                lastBreak = output.Count; breakIsSpace = false; widthAtBreak = width;
            }

            output.Add(c); src.Add(i);
            width += Advance(c, boldDepth > 0);
            if (c == ' ' || c == Thai.ZeroWidthSpace)
            {
                lastBreak = output.Count - 1; breakIsSpace = true; widthAtBreak = width;
                continue;
            }
            if (width <= maxWidth || output.Count - 1 == lineStart) continue;

            if (lastBreak > lineStart)
            {
                // Break at the last space or word boundary; what came after it starts the new line.
                if (breakIsSpace) output[lastBreak] = '\n';
                else { output.Insert(lastBreak, '\n'); src.Insert(lastBreak, -1); }
                lineStart = lastBreak + 1;
                width -= widthAtBreak;
                lastBreak = -1;
                continue;
            }

            // One word is wider than the box: cut it between clusters, then lay out the rest again.
            int cut = output.Count - 1;
            while (cut > lineStart + 1 && (src[cut] < 0 || !Thai.IsClusterBoundary(source, src[cut]))) cut--;
            int resume = src[cut];
            output.RemoveRange(cut, output.Count - cut);
            src.RemoveRange(cut, src.Count - cut);
            output.Add('\n'); src.Add(-1);
            lineStart = output.Count; lastBreak = -1; width = 0f;
            boldDepth = boldBefore[resume];
            i = resume - 1;
        }
        m_DisableFontTextureRebuiltCallback = false;
        return new string(output.ToArray());
    }

    /// <summary>Where lines may start between Thai words. Cached, since the mesh is rebuilt far more often than the text changes.</summary>
    bool[] LineBreaks(string source)
    {
        if (breaksFor == source) return breaks;
        breaks = new bool[source.Length];
        Thai.FindLineBreaks(source, breaks);
        breaksFor = source;
        return breaks;
    }

    /// <summary>A character's width in layout units, measured at the pixel size Unity draws it on this canvas.</summary>
    float Advance(char c, bool bold)
    {
        var style = bold ? FontStyle.Bold : fontStyle;
        float scale = pixelsPerUnit > 0f ? pixelsPerUnit : 1f;
        int size = Mathf.Max(1, Mathf.RoundToInt(fontSize * scale));
        if (!font.GetCharacterInfo(c, out CharacterInfo info, size, style))
        {
            font.RequestCharactersInTexture(c.ToString(), size, style);
            font.GetCharacterInfo(c, out info, size, style);
        }
        return info.advance / scale;
    }

    static bool TrySkipTag(string s, int i, ref int boldDepth, out int close)
    {
        close = -1;
        for (int j = i + 1; j < s.Length && j < i + 32; j++)
            if (s[j] == '>') { close = j; break; }
        if (close < 0) return false;

        string tag = s.Substring(i + 1, close - i - 1);
        if (tag == "b") boldDepth++;
        else if (tag == "/b") boldDepth = Mathf.Max(0, boldDepth - 1);
        else if (!(tag == "i" || tag == "/i" || tag.StartsWith("color") || tag == "/color" || tag.StartsWith("size") || tag == "/size"))
            return false;

        return true;
    }
}
