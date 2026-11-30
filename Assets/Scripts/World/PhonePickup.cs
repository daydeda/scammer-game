using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Lifts the phone off its table to just in front of the camera, screen toward the player, and puts it back
/// when the director is done with it. The <see cref="Interactable"/> stays on the table; only <see cref="model"/>
/// moves, and while held it is parented to the camera.
/// Calls during a move wait for it to finish; lifting a held phone or putting down one on the table does nothing.
/// The placeholder model is a thin box whose screen faces +Y and whose long side runs along Z; a real asset
/// must be oriented the same way (or wrapped in a child that is).
/// </summary>
public class PhonePickup : MonoBehaviour
{
    [SerializeField] Transform model;
    [SerializeField] float duration = 1f;
    [SerializeField] float distance = 0.4f;     // metres in front of the camera
    [SerializeField] float below = 0.04f;       // metres under the view centre

    // Screen (+Y) toward the camera, top of the phone (+Z) up on screen.
    static readonly Quaternion HeldRotation = Quaternion.LookRotation(Vector3.up, Vector3.back);

    Vector3 homePosition;
    Quaternion homeRotation;
    Transform heldBy;
    bool moving;

    public bool IsLifted { get; private set; }

    void Awake()
    {
        homePosition = model.localPosition;
        homeRotation = model.localRotation;
    }

    public IEnumerator Lift()
    {
        while (moving) yield return null;
        var cam = Camera.main;
        if (IsLifted || cam == null) yield break;

        moving = true;
        heldBy = cam.transform;
        var held = new Vector3(0f, -below, distance);
        // The camera may still be moving, so aim at where it is each frame.
        yield return Move(() => new Pose(heldBy.TransformPoint(held), heldBy.rotation * HeldRotation));

        model.SetParent(heldBy, false);
        model.localPosition = held;
        model.localRotation = HeldRotation;
        IsLifted = true;
    }

    public IEnumerator PutDown()
    {
        while (moving) yield return null;
        if (!IsLifted) yield break;

        moving = true;
        model.SetParent(transform, true);
        yield return Move(() => new Pose(transform.TransformPoint(homePosition), transform.rotation * homeRotation));

        model.localPosition = homePosition;
        model.localRotation = homeRotation;
        IsLifted = false;
    }

    IEnumerator Move(Func<Pose> target)
    {
        var from = new Pose(model.position, model.rotation);
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            float eased = Mathf.SmoothStep(0f, 1f, t);
            var to = target();
            model.SetPositionAndRotation(Vector3.Lerp(from.position, to.position, eased),
                Quaternion.Slerp(from.rotation, to.rotation, eased));
            yield return null;
        }
        moving = false;
    }
}
