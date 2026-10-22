using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Small reusable UI animations. They run on unscaled time so they still play while a 2D chapter is paused behind the 3D world.
/// Each call takes the MonoBehaviour that should host the coroutine.
/// </summary>
public static class UiFx
{
    /// <summary>Scales a transform up a little and back, like a soft "pop".</summary>
    public static void Punch(MonoBehaviour host, Transform target, float amount = 0.08f, float seconds = 0.28f)
    {
        host.StartCoroutine(PunchRoutine(target, amount, seconds));
    }

    /// <summary>An outline that grows out of a rounded UI element and fades, to point at it.</summary>
    public static void Ring(MonoBehaviour host, Image source, Color color, float grow = 26f, float seconds = 0.7f)
    {
        var ring = new GameObject("PulseRing", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)ring.transform;
        rect.SetParent(source.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;

        var image = ring.GetComponent<Image>();
        image.sprite = source.sprite;
        image.type = source.type;
        image.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
        image.raycastTarget = false;
        image.color = color;
        host.StartCoroutine(RingRoutine(rect, image, color, grow, seconds));
    }

    static IEnumerator PunchRoutine(Transform target, float amount, float seconds)
    {
        for (float t = 0f; t < seconds && target != null; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.Sin(t / seconds * Mathf.PI);
            target.localScale = Vector3.one * (1f + amount * k);
            yield return null;
        }
        if (target != null) target.localScale = Vector3.one;
    }

    static IEnumerator RingRoutine(RectTransform rect, Image image, Color color, float grow, float seconds)
    {
        for (float t = 0f; t < seconds && rect != null; t += Time.unscaledDeltaTime)
        {
            float k = t / seconds;
            float eased = 1f - (1f - k) * (1f - k);
            rect.offsetMin = Vector2.one * -grow * eased;
            rect.offsetMax = Vector2.one * grow * eased;
            image.color = new Color(color.r, color.g, color.b, color.a * (1f - k));
            yield return null;
        }
        if (rect != null) Object.Destroy(rect.gameObject);
    }
}
