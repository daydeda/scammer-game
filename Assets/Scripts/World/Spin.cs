using UnityEngine;

/// <summary>Slowly turns and bobs a pickup.</summary>
public class Spin : MonoBehaviour
{
    Vector3 home;
    void Start() => home = transform.position;
    void Update()
    {
        transform.Rotate(0f, 70f * Time.deltaTime, 0f, Space.World);
        transform.position = home + Vector3.up * (Mathf.Sin(Time.time * 2.4f) * 0.08f);
    }
}
