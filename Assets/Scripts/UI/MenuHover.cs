using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Main menu line: shows its bar and brightens its text while hovered or selected (mouse, touch or keys).</summary>
public class MenuHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public RectTransform bar;
    public Text label;
    bool hovered, selected;
    float shown;

    void Update()
    {
        var button = GetComponent<Button>();
        bool on = (hovered || selected) && (button == null || button.interactable);
        shown = Mathf.MoveTowards(shown, on ? 1f : 0f, Time.unscaledDeltaTime * 8f);
        if (bar != null) bar.localScale = new Vector3(1f, shown, 1f);
        if (label != null && (button == null || button.interactable))
        {
            label.color = new Color(1f, 1f, 1f, 0.86f + 0.14f * shown);
            label.rectTransform.anchoredPosition = new Vector2(26f + 10f * shown, 0f);
        }
    }

    public void OnPointerEnter(PointerEventData eventData) => hovered = true;
    public void OnPointerExit(PointerEventData eventData) => hovered = false;
    public void OnSelect(BaseEventData eventData) => selected = true;
    public void OnDeselect(BaseEventData eventData) => selected = false;
}
