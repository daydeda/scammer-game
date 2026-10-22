using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// A room wall that hides itself (keeping its shadow) when the camera is on its outside,
/// so the third-person camera can look into a small room from any angle.
/// Its local forward points into the room.
/// </summary>
public class CutawayWall : MonoBehaviour
{
    static readonly List<CutawayWall> all = new List<CutawayWall>();

    Renderer[] renderers;
    bool hidden;

    void Awake() => renderers = GetComponentsInChildren<Renderer>();
    void OnEnable() => all.Add(this);
    void OnDisable() => all.Remove(this);

    public static void UpdateAll(Vector3 cameraPosition)
    {
        foreach (var wall in all)
        {
            // A small margin so the wall doesn't flicker when the camera sits right on its plane.
            bool outside = Vector3.Dot(cameraPosition - wall.transform.position, wall.transform.forward) < 0.15f;
            if (outside != wall.hidden) wall.SetHidden(outside);
        }
    }

    void SetHidden(bool hide)
    {
        hidden = hide;
        foreach (var r in renderers) r.shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
    }
}
