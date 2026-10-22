using UnityEngine;

/// <summary>
/// Third-person walking for the player character: moves relative to the camera, turns to face the way it walks,
/// and drives the Kenney animator (Speed 0 idle, 1 walk, 2 sprint; Sit bool).
/// Several character models sit under it; <see cref="ShowModel"/> picks the one the player chose.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    static readonly int SpeedId = Animator.StringToHash("Speed");
    static readonly int SitId = Animator.StringToHash("Sit");

    [SerializeField] Transform cameraTransform;
    [SerializeField] GameObject[] models;
    [SerializeField] float walkSpeed = 2.2f;
    [SerializeField] float runSpeed = 4.6f;
    [SerializeField] float turnSpeed = 720f;
    [SerializeField] float gravity = -20f;

    CharacterController body;
    Animator animator;
    float verticalSpeed;

    public bool Frozen { get; set; }
    public bool Sitting { get; private set; }
    public int ModelCount => models.Length;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        ShowModel(GameSession.Character);
    }

    public void ShowModel(int index)
    {
        index = ((index % models.Length) + models.Length) % models.Length;
        for (int i = 0; i < models.Length; i++) models[i].SetActive(i == index);
        animator = models[index].GetComponent<Animator>();
    }

    void Update()
    {
        if (Sitting) return;

        var input = Frozen ? Vector2.zero : GameInput.Move;
        var forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        var right = Vector3.Cross(Vector3.up, forward);
        var direction = forward * input.y + right * input.x;

        // On touch, pushing the stick all the way runs; on keyboard, Shift runs.
        bool running = GameInput.Sprinting || (GameInput.UseTouchControls && input.magnitude > 0.95f);
        float speed = direction.magnitude * (running ? runSpeed : walkSpeed);

        if (direction.sqrMagnitude > 0.0001f)
        {
            var facing = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
        }

        verticalSpeed = body.isGrounded ? -1f : verticalSpeed + gravity * Time.deltaTime;
        body.Move((direction.normalized * speed + Vector3.up * verticalSpeed) * Time.deltaTime);

        float animSpeed = speed <= walkSpeed ? speed / walkSpeed : 1f + (speed - walkSpeed) / (runSpeed - walkSpeed);
        if (animator != null) animator.SetFloat(SpeedId, animSpeed, 0.08f, Time.deltaTime);
    }

    /// <summary>Snaps onto a seat and plays the sit loop. The seat's forward is the way the player faces.</summary>
    public void SitAt(Transform seat)
    {
        Sitting = true;
        body.enabled = false;
        transform.SetPositionAndRotation(seat.position, seat.rotation);
        if (animator != null)
        {
            animator.SetFloat(SpeedId, 0f);
            animator.SetBool(SitId, true);
        }
    }

    public void StandAt(Transform spot)
    {
        transform.SetPositionAndRotation(spot.position, spot.rotation);
        body.enabled = true;
        Sitting = false;
        if (animator != null) animator.SetBool(SitId, false);
    }
}
