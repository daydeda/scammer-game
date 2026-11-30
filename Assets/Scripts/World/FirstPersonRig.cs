using UnityEngine;

/// <summary>
/// First-person movement for real life (the bedroom, later home and school): WASD / joystick to walk, drag the screen
/// (or the right stick) to look. The body is a CharacterController; the camera is a separate object that follows the eyes.
/// A director can take the camera with <see cref="Focus"/> (e.g. to look at the monitor) and return it with <see cref="Release"/>.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonRig : MonoBehaviour
{
    public static FirstPersonRig Instance { get; private set; }

    [SerializeField] Transform cameraTransform;
    [SerializeField] float eyeHeight = 1.6f;
    [SerializeField] float walkSpeed = 2.4f;
    [SerializeField] float runSpeed = 4.2f;
    [SerializeField] float degreesPerPixel = 0.15f;
    [SerializeField] float gravity = -20f;

    CharacterController body;
    float yaw, pitch, verticalSpeed;
    Transform focus;
    bool returning;

    /// <summary>Horizontal direction the player is looking, for choosing which object to use.</summary>
    public Vector3 Facing => Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;

    void Awake()
    {
        Instance = this;
        body = GetComponent<CharacterController>();
        yaw = transform.eulerAngles.y;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Focus(Transform view) { focus = view; returning = false; }
    public void Release() { focus = null; returning = true; }

    void Update()
    {
        if (focus != null) return;

        var look = GameInput.ConsumeLook();
        yaw += look.x * degreesPerPixel;
        pitch = Mathf.Clamp(pitch - look.y * degreesPerPixel, -70f, 70f);
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        var input = GameInput.Move;
        var direction = transform.forward * input.y + transform.right * input.x;
        float speed = direction.magnitude * (GameInput.Sprinting ? runSpeed : walkSpeed);
        verticalSpeed = body.isGrounded ? -1f : verticalSpeed + gravity * Time.deltaTime;
        body.Move((direction.normalized * speed + Vector3.up * verticalSpeed) * Time.deltaTime);
    }

    void LateUpdate()
    {
        if (focus != null)
        {
            float t = 1f - Mathf.Exp(-4f * Time.deltaTime);
            cameraTransform.SetPositionAndRotation(Vector3.Lerp(cameraTransform.position, focus.position, t),
                Quaternion.Slerp(cameraTransform.rotation, focus.rotation, t));
            return;
        }

        var eyes = transform.position + Vector3.up * eyeHeight;
        var rotation = Quaternion.Euler(pitch, yaw, 0f);
        if (returning)
        {
            float t = 1f - Mathf.Exp(-6f * Time.deltaTime);
            cameraTransform.SetPositionAndRotation(Vector3.Lerp(cameraTransform.position, eyes, t), Quaternion.Slerp(cameraTransform.rotation, rotation, t));
            if ((cameraTransform.position - eyes).sqrMagnitude < 0.0004f) returning = false;
        }
        else
        {
            cameraTransform.SetPositionAndRotation(eyes, rotation);
        }
    }
}
