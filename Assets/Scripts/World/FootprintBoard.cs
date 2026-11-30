using System.Collections;
using UnityEngine;

/// <summary>
/// The corkboard on the bedroom wall (กระดานร่องรอย). Each thing the player has revealed (<see cref="GameSession.Pins"/>)
/// is a paper note pinned to it; new ones pop in. The notes are coloured by kind and read up close in the Board screen.
/// </summary>
public class FootprintBoard : MonoBehaviour
{
    const int Columns = 4, Rows = 3;

    [SerializeField] Transform surface;   // local +Z points into the wall; notes go on the -Z side
    [SerializeField] Material paper;
    [SerializeField] Vector2 size = new Vector2(1.5f, 0.95f);

    readonly System.Collections.Generic.Dictionary<string, Transform> notes = new System.Collections.Generic.Dictionary<string, Transform>();

    /// <summary>
    /// Makes the notes match the pins. With <paramref name="animate"/>, new notes pop in one by one and notes for
    /// pins that were taken down (Day 7) shrink away.
    /// </summary>
    public void Refresh(bool animate)
    {
        var pins = GameSession.Pins;
        foreach (var kind in new System.Collections.Generic.List<string>(notes.Keys))
        {
            if (pins.Exists(p => p.kind == kind)) continue;
            var note = notes[kind];
            notes.Remove(kind);
            if (animate) StartCoroutine(Remove(note));
            else Destroy(note.gameObject);
        }

        int fresh = 0;
        for (int i = 0; i < pins.Count && i < Columns * Rows; i++)
        {
            float cellW = size.x / Columns, cellH = size.y / Rows;
            var place = new Vector3(-size.x / 2f + cellW * (i % Columns + 0.5f), size.y / 2f - cellH * (i / Columns + 0.5f), -0.03f);
            var finalScale = new Vector3(cellW * 0.78f, cellH * 0.74f, 0.01f);
            if (notes.TryGetValue(pins[i].kind, out var existing))
            {
                existing.localPosition = place;
                continue;
            }
            var note = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(note.GetComponent<Collider>());
            note.name = "Pin " + pins[i].kind;
            var t = note.transform;
            t.SetParent(surface, false);
            t.localPosition = place;
            t.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(i * 12.9898f) * 7f);
            var renderer = note.GetComponent<Renderer>();
            renderer.sharedMaterial = paper;
            renderer.material.color = ColorFor(pins[i].kind);
            notes[pins[i].kind] = t;
            if (animate) StartCoroutine(PopIn(t, finalScale, fresh++ * 0.35f));
            else t.localScale = finalScale;
        }
    }

    static Color ColorFor(string kind) => kind switch
    {
        "password" or "password2" or "otp" => new Color(1f, 0.55f, 0.5f),
        "uniform" or "photo" or "photo2" => new Color(0.75f, 0.88f, 1f),
        "angry" => new Color(1f, 0.72f, 0.45f),
        _ => new Color(1f, 0.93f, 0.55f),
    };

    IEnumerator Remove(Transform note)
    {
        var start = note.localScale;
        for (float t = 0f; t < 0.4f; t += Time.deltaTime)
        {
            note.localScale = Vector3.Lerp(start, Vector3.zero, t / 0.4f);
            yield return null;
        }
        Destroy(note.gameObject);
    }

    IEnumerator PopIn(Transform note, Vector3 scale, float delay)
    {
        note.localScale = Vector3.zero;
        yield return new WaitForSeconds(Mathf.Min(delay, 1.2f));
        for (float t = 0f; t < 0.3f; t += Time.deltaTime)
        {
            note.localScale = scale * Mathf.SmoothStep(0f, 1.15f, t / 0.3f);
            yield return null;
        }
        note.localScale = scale;
    }
}
