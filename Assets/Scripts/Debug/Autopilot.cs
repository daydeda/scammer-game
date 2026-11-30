using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Test helper (not used by the game): plays by itself, for checking that every day runs from start to end.
/// Each tick it uses whatever is waiting to be used, then taps a random button on the top-most screen.
/// Start it from the editor with Autopilot.Run(seed). Logs "[Autopilot]" lines.
/// </summary>
public class Autopilot : MonoBehaviour
{
    static Autopilot instance;
    System.Random random;
    float wait;
    public static int Clicks;
    public static string Last = "";

    public static void Run(int seed, float timeScale = 3f)
    {
        if (instance == null)
        {
            instance = new GameObject("Autopilot").AddComponent<Autopilot>();
            DontDestroyOnLoad(instance.gameObject);
        }
        instance.random = new System.Random(seed);
        Time.timeScale = timeScale;
    }

    public static void Stop()
    {
        if (instance != null) Destroy(instance.gameObject);
        instance = null;
        Time.timeScale = 1f;
    }

    void Update()
    {
        wait -= Time.unscaledDeltaTime;
        if (wait > 0f) return;
        wait = 0.15f;

        if (Hud.Instance != null) Hud.Instance.Advance();
        var usable = Interactable.Active.Where(t => t != null && t.enabled).OrderBy(t => t.name == "BoardUse" ? 1 : 0).ToList();
        foreach (var target in usable)
        {
            if (target != null && target.enabled && !GameInput.Locked)
            {
                Last = "use " + target.name;
                target.Use();
                return;
            }
        }

        // Quest pickups are collected by walking into them: hop the player onto the nearest one.
        var motor = FindAnyObjectByType<PlayerMotor>();
        if (motor != null && !GameInput.Locked)
        {
            var gem = FindObjectsByType<Spin>(FindObjectsSortMode.None).Where(s => s.name == "Gem" && s.GetComponent<Interactable>() == null)
                .OrderBy(s => (s.transform.position - motor.transform.position).sqrMagnitude).FirstOrDefault();
            if (gem != null)
            {
                var controller = motor.GetComponent<CharacterController>();
                if (controller != null) controller.enabled = false;
                motor.transform.position = new Vector3(gem.transform.position.x, motor.transform.position.y, gem.transform.position.z);
                if (controller != null) controller.enabled = true;
                Last = "walk to gem";
                wait = 0.6f;
                return;
            }
        }

        var buttons = FindObjectsByType<Button>(FindObjectsSortMode.None)
            .Where(b => b.isActiveAndEnabled && b.interactable && b.GetComponentInParent<Canvas>() != null)
            .Where(b => { var g = b.GetComponentInParent<CanvasGroup>(); return g == null || (g.alpha > 0.01f && g.blocksRaycasts); })
            .ToList();
        if (buttons.Count == 0) return;
        int top = buttons.Max(b => b.GetComponentInParent<Canvas>().rootCanvas.sortingOrder);
        var candidates = buttons.Where(b => b.GetComponentInParent<Canvas>().rootCanvas.sortingOrder == top).ToList();
        // Prefer real choices over "tap anywhere" catchers when both are there.
        var real = candidates.Where(b => b.name != "Shade" && b.name != "Screen" && b.name != "Prompt").ToList();
        if (real.Count > 0 && random.NextDouble() < 0.85) candidates = real;
        var pick = candidates[random.Next(candidates.Count)];
        var label = pick.GetComponentInChildren<Text>();
        Last = top + ":" + pick.name + (label != null ? " '" + label.text + "'" : "");
        Clicks++;
        pick.onClick.Invoke();
    }
}
