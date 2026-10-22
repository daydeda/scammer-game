using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Something the player can use when standing near it (E key, gamepad A, or the on-screen prompt button).
/// While enabled, an optional marker bobs above it so players know where to go next.
/// Scene directors usually wait on it with <c>yield return thing.WaitForUse()</c>.
/// </summary>
public class Interactable : MonoBehaviour
{
    static readonly List<Interactable> active = new List<Interactable>();
    public static IReadOnlyList<Interactable> Active => active;

    [SerializeField] string prompt = "ใช้";
    [SerializeField] float range = 1.6f;
    [SerializeField] Transform marker;

    Vector3 markerHome;
    bool used;

    public event Action Used;

    public string Prompt { get => prompt; set => prompt = value; }
    public float Range => range;

    void Awake()
    {
        if (marker != null) markerHome = marker.localPosition;
    }

    void OnEnable()
    {
        active.Add(this);
        if (marker != null) marker.gameObject.SetActive(true);
    }

    void OnDisable()
    {
        active.Remove(this);
        if (marker != null) marker.gameObject.SetActive(false);
    }

    void Update()
    {
        if (marker == null) return;
        marker.localPosition = markerHome + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.08f);
        marker.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
    }

    public void Use()
    {
        used = true;
        Used?.Invoke();
    }

    /// <summary>Enables this, waits until the player uses it, then disables it again.</summary>
    public IEnumerator WaitForUse()
    {
        used = false;
        enabled = true;
        yield return new WaitUntil(() => used);
        enabled = false;
    }
}
