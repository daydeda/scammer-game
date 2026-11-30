using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The on-screen layer of the 3D scenes. It shows the current goal, the "use" prompt, dialogue and choices,
/// the phone chat, notices, the character picker, the touch joystick and screen fades.
/// Directors drive it with coroutines, e.g. <c>yield return Hud.Instance.Say("มิ้นท์", "...")</c>.
/// Thai copy that may wrap marks word breaks with '|' (see ThaiText).
/// </summary>
public class Hud : MonoBehaviour
{
    public static Hud Instance { get; private set; }

    [SerializeField] CanvasGroup content;
    [SerializeField] GameObject joystick;

    [Header("Objective")]
    [SerializeField] GameObject objectiveRoot;
    [SerializeField] Text objectiveText;

    [Header("Prompt")]
    [SerializeField] GameObject promptRoot;
    [SerializeField] Text promptText;
    [SerializeField] GameObject promptKey;

    [Header("Dialogue")]
    [SerializeField] GameObject dialogueRoot;
    [SerializeField] Text dialogueSpeaker;
    [SerializeField] Text dialogueText;
    [SerializeField] GameObject dialogueNextHint;
    [SerializeField] Button[] choiceButtons;
    [SerializeField] Text[] choiceLabels;

    [Header("Phone")]
    [SerializeField] GameObject phoneRoot;
    [SerializeField] Text phoneContact;
    [SerializeField] GameObject[] phoneBubbles;
    [SerializeField] Text[] phoneBubbleTexts;
    [SerializeField] GameObject phoneTyping;
    [SerializeField] Button phoneReply;
    [SerializeField] Text phoneReplyText;

    [Header("Notice")]
    [SerializeField] GameObject noticeRoot;
    [SerializeField] Text noticeTitle;
    [SerializeField] Text noticeBody;
    [SerializeField] Text noticeButtonText;

    [Header("Character picker")]
    [SerializeField] GameObject pickerRoot;

    [Header("Fade")]
    [SerializeField] Image fade;
    [SerializeField] Text fadeText;

    bool advanced;
    int pickerStep;
    bool pickerDone;

    /// <summary>Index of the option picked in the last <see cref="Choose"/>.</summary>
    public int LastChoice { get; private set; }

    void Awake()
    {
        Instance = this;
        foreach (var panel in new[] { dialogueRoot, phoneRoot, noticeRoot, pickerRoot, promptRoot }) panel.SetActive(false);
        StyleObjective();
        SetObjective(null);
        AppScreen.OpenChanged += OnAppScreen;
    }

    void OnDestroy() => AppScreen.OpenChanged -= OnAppScreen;

    void OnAppScreen(bool open)
    {
        content.alpha = open ? 0f : 1f;
        content.blocksRaycasts = !open;
    }

    void Update()
    {
        joystick.SetActive(GameInput.UseTouchControls && !GameInput.Locked);
        promptKey.SetActive(!GameInput.UseTouchControls);
        if (GameInput.AdvancePressed) advanced = true;
    }

    RectTransform objectiveRect;
    Image objectiveBg;
    Coroutine objectivePop;

    /// <summary>Restyles the top-left goal so it can't be missed: a warm yellow card with a "เป้าหมาย" tag that pulses.</summary>
    void StyleObjective()
    {
        objectiveRect = (RectTransform)objectiveRoot.transform;
        objectiveBg = objectiveRoot.GetComponent<Image>();
        objectiveRect.sizeDelta = new Vector2(780f, 112f);
        objectiveRect.anchoredPosition = new Vector2(420f, -88f);
        objectiveBg.color = Look.Hex("FFE9A8");
        var edge = objectiveRoot.AddComponent<Outline>();
        edge.effectColor = Look.Hex("E0A100");
        edge.effectDistance = new Vector2(4f, -4f);
        var tag = Look.Box("Tag", objectiveRect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -10f), new Vector2(150f, 34f), Look.Hex("E0A100"), 17f);
        Look.Write(Look.Fill("Label", tag.transform), "เป้าหมาย", Look.KanitBold, 21, Color.white, TextAnchor.MiddleCenter);
        var rt = (RectTransform)objectiveText.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(22f, 8f);
        rt.sizeDelta = new Vector2(736f, 62f);
        objectiveText.fontSize = 38;
        objectiveText.fontStyle = FontStyle.Bold;
        objectiveText.color = Look.Hex("3A2A00");
        objectiveText.alignment = TextAnchor.MiddleLeft;
    }

    public void SetObjective(string text)
    {
        bool show = !string.IsNullOrEmpty(text);
        objectiveRoot.SetActive(show);
        if (!show) return;
        objectiveText.text = text;
        if (objectivePop != null) StopCoroutine(objectivePop);
        objectivePop = StartCoroutine(PopObjective());
    }

    // Slides in with a bounce, then breathes gently so the eye keeps finding it.
    IEnumerator PopObjective()
    {
        var rest = new Vector2(420f, -88f);
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
        {
            float k = t / 0.4f;
            float bounce = 1f + 0.12f * Mathf.Sin(k * Mathf.PI) * (1f - k);
            objectiveRect.anchoredPosition = rest + new Vector2(-600f * (1f - Mathf.SmoothStep(0f, 1f, k)), 0f);
            objectiveRect.localScale = Vector3.one * bounce;
            yield return null;
        }
        objectiveRect.anchoredPosition = rest;
        while (true)
        {
            float pulse = Mathf.PingPong(Time.unscaledTime * 0.9f, 1f);
            objectiveRect.localScale = Vector3.one * (1f + 0.03f * pulse);
            objectiveBg.color = Color.Lerp(Look.Hex("FFE9A8"), Look.Hex("FFD54F"), pulse);
            yield return null;
        }
    }

    public void ShowPrompt(string text)
    {
        promptRoot.SetActive(text != null);
        if (text != null && promptText.text != text) promptText.text = text;
    }

    // ---- Buttons (wired by the builder) ----

    public void Advance() => advanced = true;
    public void SelectChoice(int index)
    {
        LastChoice = index;
        advanced = true;
    }
    public void PickerPrevious() => pickerStep--;
    public void PickerNext() => pickerStep++;
    public void PickerConfirm() => pickerDone = true;
    public void Prompt()
    {
        if (PlayerInteractor.Instance != null) PlayerInteractor.Instance.UseCurrent();
    }

    // ---- Coroutines for directors ----

    /// <summary>Shows one line of dialogue and waits for a tap, click, E or Space.</summary>
    public IEnumerator Say(string speaker, string line)
    {
        GameInput.Locked = true;
        ShowDialogue(speaker, line, 0);
        dialogueNextHint.SetActive(Pace.Manual);
        var bar = TimeBar();
        bar.gameObject.SetActive(!Pace.Manual);
        // Skip a frame so the key press that opened this doesn't also close it.
        yield return null;
        advanced = false;
        yield return Pace.Wait(line, () => advanced, left => bar.anchorMax = new Vector2(left, 1f));
        advanced = false;
        dialogueRoot.SetActive(false);
        Unlock();
    }

    RectTransform timeBar;

    /// <summary>A thin bar along the bottom of the dialogue box that drains while the line is up.</summary>
    RectTransform TimeBar()
    {
        if (timeBar != null) return timeBar;
        var track = Look.Node("TimeTrack", dialogueRoot.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(0f, 5f));
        track.anchorMin = new Vector2(0.04f, 0f);
        track.anchorMax = new Vector2(0.96f, 0f);
        track.sizeDelta = new Vector2(0f, 5f);
        Look.Paint(Look.Fill("Track", track), new Color(1f, 1f, 1f, 0.12f)).raycastTarget = false;
        var fill = Look.Paint(Look.Fill("Fill", track), new Color(1f, 1f, 1f, 0.55f));
        fill.raycastTarget = false;
        timeBar = fill.rectTransform;
        timeBar.pivot = new Vector2(0f, 0.5f);
        return timeBar;
    }

    /// <summary>Shows a line with up to four answers; the picked index ends up in <see cref="LastChoice"/>.</summary>
    public IEnumerator Choose(string speaker, string line, params string[] options)
    {
        GameInput.Locked = true;
        ShowDialogue(speaker, line, options.Length);
        for (int i = 0; i < options.Length; i++) choiceLabels[i].text = options[i];

        LastChoice = -1;
        yield return null;
        advanced = false;
        // Only a choice button ends this; E/Space would pick nothing.
        yield return new WaitUntil(() => LastChoice >= 0);
        dialogueRoot.SetActive(false);
        Unlock();
    }

    void ShowDialogue(string speaker, string line, int choices)
    {
        dialogueRoot.SetActive(true);
        dialogueSpeaker.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(speaker));
        dialogueSpeaker.text = speaker;
        dialogueText.text = line;
        dialogueNextHint.SetActive(choices == 0);
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            choiceButtons[i].gameObject.SetActive(i < choices);
            // Stack upwards from the dialogue box, first option on top.
            var rect = (RectTransform)choiceButtons[i].transform;
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, 205f + (choices - 1 - i) * 92f);
        }
    }

    /// <summary>Opens the phone on a chat, reveals the messages one by one, then waits for the reply button.</summary>
    public IEnumerator Phone(string contact, string[] messages, string reply)
    {
        GameInput.Locked = true;
        phoneRoot.SetActive(true);
        phoneContact.text = contact;
        phoneReply.gameObject.SetActive(false);
        foreach (var bubble in phoneBubbles) bubble.SetActive(false);

        for (int i = 0; i < messages.Length && i < phoneBubbles.Length; i++)
        {
            phoneTyping.SetActive(true);
            yield return new WaitForSecondsRealtime(i == 0 ? 0.6f : 1.1f);
            phoneTyping.SetActive(false);
            phoneBubbles[i].SetActive(true);
            phoneBubbleTexts[i].text = messages[i];
        }

        phoneReplyText.text = reply;
        phoneReply.gameObject.SetActive(true);
        yield return WaitForAdvance();
        phoneRoot.SetActive(false);
        Unlock();
    }

    /// <summary>A pop-up card (new message, chapter end…) that waits for its button.</summary>
    public IEnumerator Notice(string title, string body, string button)
    {
        GameInput.Locked = true;
        noticeRoot.SetActive(true);
        noticeTitle.text = title;
        noticeBody.text = body;
        noticeButtonText.text = button;
        yield return WaitForAdvance();
        noticeRoot.SetActive(false);
        Unlock();
    }

    /// <summary>Lets the player flip through the character models and pick one.</summary>
    public IEnumerator PickCharacter(PlayerMotor player)
    {
        GameInput.Locked = true;
        pickerRoot.SetActive(true);
        pickerStep = GameSession.Character;
        pickerDone = false;
        int shown = pickerStep;
        player.ShowModel(shown);
        while (!pickerDone)
        {
            if (pickerStep != shown)
            {
                shown = pickerStep;
                player.ShowModel(shown);
            }
            yield return null;
        }
        GameSession.Character = ((pickerStep % player.ModelCount) + player.ModelCount) % player.ModelCount;
        pickerRoot.SetActive(false);
        Unlock();
    }

    public IEnumerator FadeTo(float alpha, float seconds, string caption = null)
    {
        fade.gameObject.SetActive(true);
        fadeText.text = caption ?? "";
        float start = fade.color.a;
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            SetFade(Mathf.Lerp(start, alpha, t / seconds));
            yield return null;
        }
        SetFade(alpha);
        if (alpha <= 0f) fade.gameObject.SetActive(false);
    }

    void SetFade(float alpha)
    {
        var color = fade.color;
        color.a = alpha;
        fade.color = color;
        var textColor = fadeText.color;
        textColor.a = alpha;
        fadeText.color = textColor;
    }

    IEnumerator WaitForAdvance()
    {
        // Skip a frame so the key press that opened this doesn't also close it.
        yield return null;
        advanced = false;
        yield return new WaitUntil(() => advanced);
        advanced = false;
    }

    static void Unlock()
    {
        if (!AppScreen.IsOpen) GameInput.Locked = false;
    }
}
