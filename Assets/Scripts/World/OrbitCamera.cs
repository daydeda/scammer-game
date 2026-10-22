using UnityEngine;

/// <summary>
/// Third-person camera that orbits the player. Drag the screen (mouse or touch), use the right stick,
/// or scroll to zoom. It slides in front of obstacles, but not in front of <see cref="CutawayWall"/>s:
/// those hide themselves instead, like in a dollhouse.
/// A director can take over with <see cref="Focus"/> (e.g. to look at a monitor) and give it back with <see cref="Release"/>.
/// </summary>
public class OrbitCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float pivotHeight = 1.2f;
    [SerializeField] float distance = 4.2f;
    [SerializeField] float minDistance = 1.8f;
    [SerializeField] float maxDistance = 7f;
    [SerializeField] float yaw;
    [SerializeField] float pitch = 20f;
    [SerializeField] float minPitch = -5f;
    [SerializeField] float maxPitch = 65f;
    [SerializeField] float degreesPerPixel = 0.18f;
    [SerializeField] float collisionRadius = 0.25f;

    readonly RaycastHit[] hits = new RaycastHit[16];
    Transform focus;
    float currentDistance;

    void Start()
    {
        currentDistance = distance;
        Snap();
    }

    public void Focus(Transform view) => focus = view;
    public void Release() => focus = null;

    /// <summary>Points the camera the way the target faces, e.g. after a scene loads or a teleport.</summary>
    public void SetYaw(float degrees)
    {
        yaw = degrees;
        Snap();
    }

    void Snap()
    {
        if (target == null) return;
        var rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.SetPositionAndRotation(Pivot - rotation * Vector3.forward * distance, rotation);
    }

    Vector3 Pivot => target.position + Vector3.up * pivotHeight;

    void LateUpdate()
    {
        if (target == null) return;

        if (focus != null)
        {
            float t = 1f - Mathf.Exp(-4f * Time.deltaTime);
            transform.SetPositionAndRotation(Vector3.Lerp(transform.position, focus.position, t),
                Quaternion.Slerp(transform.rotation, focus.rotation, t));
            return;
        }

        var look = GameInput.ConsumeLook();
        yaw += look.x * degreesPerPixel;
        pitch = Mathf.Clamp(pitch - look.y * degreesPerPixel, minPitch, maxPitch);
        distance = Mathf.Clamp(distance - GameInput.Zoom * 0.005f, minDistance, maxDistance);

        var rotation = Quaternion.Euler(pitch, yaw, 0f);
        var pivot = Pivot;
        float allowed = BlockedDistance(pivot, rotation * Vector3.back, distance);

        // Pull in fast when something blocks the view, ease back out when it clears.
        currentDistance = allowed < currentDistance
            ? allowed
            : Mathf.Lerp(currentDistance, allowed, 1f - Mathf.Exp(-6f * Time.deltaTime));

        var desired = pivot + rotation * Vector3.back * currentDistance;
        float follow = 1f - Mathf.Exp(-20f * Time.deltaTime);
        transform.SetPositionAndRotation(Vector3.Lerp(transform.position, desired, follow), rotation);

        CutawayWall.UpdateAll(transform.position);
    }

    float BlockedDistance(Vector3 pivot, Vector3 direction, float wanted)
    {
        int count = Physics.SphereCastNonAlloc(pivot, collisionRadius, direction, hits, wanted,
            ~(1 << 2), QueryTriggerInteraction.Ignore); // layer 2 = Ignore Raycast, which the player uses
        float nearest = wanted;
        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            if (hit.distance <= 0f) continue; // started inside this collider
            if (hit.collider.GetComponentInParent<CutawayWall>() != null) continue;
            if (hit.transform.IsChildOf(target)) continue;
            nearest = Mathf.Min(nearest, hit.distance);
        }
        return Mathf.Max(nearest, 0.6f);
    }
}
