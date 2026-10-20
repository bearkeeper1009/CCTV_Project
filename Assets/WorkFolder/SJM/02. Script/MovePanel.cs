using UnityEngine;
using UnityEngine.EventSystems;

public class MovePanel : MonoBehaviour, IPointerDownHandler,IDragHandler
{
    public RectTransform _dictionary;
    private Vector2 downPos;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        downPos = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
       Vector2 offset = eventData.position - downPos;
       downPos = eventData.position;
       
       _dictionary.anchoredPosition += offset;
     
    }
}
