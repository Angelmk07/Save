using UnityEngine;
using UnityEngine.EventSystems;

public class ClickButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Click clicker;

    public void OnPointerDown(PointerEventData eventData)
    {
        clicker.OnClickIn();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        clicker.OnClickOut();
    }
}