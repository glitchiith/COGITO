using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Put this on the star's Image/graphic (must have "Raycast Target" on,
/// live under a Canvas with a GraphicRaycaster, and the scene needs an
/// EventSystem). Drag the sibling name's CircleTextHover into nameHover.
/// </summary>
public class StarCreditHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public CircleTextHover nameHover;

    public void OnPointerEnter(PointerEventData eventData) => nameHover.Show();
    public void OnPointerExit(PointerEventData eventData) => nameHover.Hide();
}
