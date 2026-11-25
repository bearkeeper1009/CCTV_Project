using UnityEngine;using UnityEngine.EventSystems;

public class SmallMan : MonoBehaviour, IPointerDownHandler
{

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        Destroy(gameObject);
    }

}
