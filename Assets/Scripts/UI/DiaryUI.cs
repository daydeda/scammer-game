using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The page the character writes before sleeping: a lined school notebook on the desk, a date, and a few
/// sentences in their own words (no scores, no lists). Lines appear one by one as if being written.
/// </summary>
public static class DiaryUI
{
    const float PageWidth = 860f, PageHeight = 1000f, LineGap = 58f, FirstLine = 196f, TextLeft = 112f, BodyDrop = 6f;
    const int FontSize = 36;

    public static IEnumerator Write(string date, string[] lines, string signOff)
    {
        GameInput.Locked = true;
        var layer = Look.Layer("Diary", 320);
        Look.Paint(Look.Fill("Desk", layer), Look.Desk);
        var page = Look.Box("Page", layer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(PageWidth, PageHeight), Look.Paper, 8f).rectTransform;
        var shadow = page.gameObject.AddComponent<Shadow>();
        shadow.effectColor = Look.Hex("3E2F24");
        shadow.effectDistance = new Vector2(0f, -6f);

        for (float y = FirstLine; y < PageHeight - 30f; y += LineGap)
            Look.Box("Rule", page, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -y), new Vector2(PageWidth, 2f), Look.PaperLine);
        Look.Box("Margin", page, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(84f, 0f), new Vector2(3f, PageHeight), Look.Margin);
        var tape = Look.Box("Tape", page, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(-60f, 6f), new Vector2(210f, 44f), Look.Tape);
        tape.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -3f);

        // Text sits on the rules: one line of text per ruled line.
        var font = Look.Itim;
        font.RequestCharactersInTexture("ก", FontSize);
        float natural = font.lineHeight * FontSize / (float)Mathf.Max(1, font.fontSize);
        float spacing = natural > 0f ? LineGap / natural : 1.4f;

        Look.Label("Date", page, new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(TextLeft, -FirstLine + 4f), new Vector2(PageWidth - TextLeft - 40f, LineGap), date, font, 32, Look.InkBrown, TextAnchor.LowerLeft);
        var body = Look.Label("Body", page, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(TextLeft, -FirstLine - BodyDrop), new Vector2(PageWidth - TextLeft - 48f, PageHeight), "", font, FontSize, Look.Ink);
        body.lineSpacing = spacing;

        bool tapped = false;
        Look.Tap(Look.Paint(Look.Fill("Tap", layer), new Color(0f, 0f, 0f, 0f)), () => tapped = true).transition = Selectable.Transition.None;
        var close = Look.MakeButton("Close", page, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 36f), new Vector2(200f, 60f), "ปิดสมุด", font, 32, Look.Alpha(Look.Paper, 0f), Look.InkBrown, 0f, () => tapped = true);
        close.gameObject.SetActive(false);

        yield return new WaitForSecondsRealtime(0.6f);
        string written = "";
        foreach (var line in lines)
        {
            string start = written.Length == 0 ? "" : written + "\n";
            for (int i = 1; i <= line.Length && !tapped; i += 2)
            {
                body.text = start + line.Substring(0, i);
                yield return new WaitForSecondsRealtime(0.03f);
            }
            tapped = false;
            written = start + line;
            body.text = written;
            yield return new WaitForSecondsRealtime(0.35f);
        }
        if (!string.IsNullOrEmpty(signOff))
        {
            var note = Look.Label("SignOff", page, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-60f, 140f), new Vector2(300f, 50f), signOff, font, 30, Look.InkBrown, TextAnchor.MiddleRight);
            note.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 4f);
        }

        close.gameObject.SetActive(true);
        tapped = false;
        while (!tapped && !GameInput.AdvancePressed) yield return null;
        Object.Destroy(layer.gameObject);
        Look.Unlock();
    }
}
