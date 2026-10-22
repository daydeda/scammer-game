using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// A transparent full-screen UI layer behind the HUD buttons: dragging on it turns the camera.
/// Works the same for a mouse and a finger, and doesn't steal touches from the joystick or buttons.
/// </summary>
public class LookArea : MonoBehaviour, IDragHandler
{
    public void OnDrag(PointerEventData eventData)
    {
        GameInput.AddLook(eventData.delta * (1080f / Screen.height));
    }
}
