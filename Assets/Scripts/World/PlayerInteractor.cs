using UnityEngine;

/// <summary>
/// Finds the nearest enabled <see cref="Interactable"/> in reach, shows its prompt on the HUD,
/// and uses it on E / gamepad A or when the prompt button is tapped.
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    public static PlayerInteractor Instance { get; private set; }

    Interactable current;

    void Awake() => Instance = this;

    void Update()
    {
        current = GameInput.Locked ? null : Nearest();
        if (Hud.Instance != null) Hud.Instance.ShowPrompt(current != null ? current.Prompt : null);
        if (current != null && GameInput.InteractPressed) UseCurrent();
    }

    /// <summary>Called by the HUD's prompt button.</summary>
    public void UseCurrent()
    {
        if (current == null) return;
        var target = current;
        current = null;
        if (Hud.Instance != null) Hud.Instance.ShowPrompt(null);
        target.Use();
    }

    Interactable Nearest()
    {
        Interactable best = null;
        float bestDistance = float.MaxValue;
        var here = transform.position;
        // In first person only things in front of the player count, so two nearby objects don't compete.
        var facing = FirstPersonRig.Instance != null ? FirstPersonRig.Instance.Facing : Vector3.zero;
        foreach (var candidate in Interactable.Active)
        {
            var offset = candidate.transform.position - here;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (facing != Vector3.zero && distance > 0.8f && Vector3.Dot(facing, offset / distance) < 0.3f) continue;
            if (distance <= candidate.Range && distance < bestDistance)
            {
                best = candidate;
                bestDistance = distance;
            }
        }
        return best;
    }
}
