using UnityEngine;

/// <summary>Keeps a world-space name tag or speech bubble facing the camera.</summary>
public class Billboard : MonoBehaviour
{
    void LateUpdate()
    {
        var camera = Camera.main;
        if (camera != null) transform.rotation = camera.transform.rotation;
    }
}
