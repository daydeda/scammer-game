using UnityEngine;

/// <summary>
/// Another player strolling around Nova World: walks between waypoints, pauses, and walks on.
/// Makes the plaza feel like a live online game.
/// </summary>
public class Wanderer : MonoBehaviour
{
    static readonly int SpeedId = Animator.StringToHash("Speed");

    [SerializeField] Transform[] waypoints;
    [SerializeField] float speed = 1.8f;
    [SerializeField] Vector2 pauseRange = new Vector2(1f, 4f);

    Animator animator;
    int next;
    float waitUntil;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        next = Random.Range(0, waypoints.Length);
        waitUntil = Time.time + Random.Range(0f, pauseRange.y);
    }

    void Update()
    {
        if (waypoints.Length == 0) return;
        bool walking = Time.time >= waitUntil;
        if (walking)
        {
            var offset = waypoints[next].position - transform.position;
            offset.y = 0f;
            if (offset.magnitude < 0.2f)
            {
                next = (next + Random.Range(1, waypoints.Length)) % waypoints.Length;
                waitUntil = Time.time + Random.Range(pauseRange.x, pauseRange.y);
                walking = false;
            }
            else
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(offset), 360f * Time.deltaTime);
                transform.position += offset.normalized * (speed * Time.deltaTime);
            }
        }
        if (animator != null) animator.SetFloat(SpeedId, walking ? speed / 2.2f : 0f, 0.1f, Time.deltaTime);
    }
}
