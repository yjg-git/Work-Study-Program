using UnityEngine;
using UnityEngine.EventSystems;

public class UGUIDrag : MonoBehaviour, IDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [SerializeField] RectTransform m_rectTrans;
    [SerializeField] GameObject Btn;

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        m_rectTrans.anchoredPosition += eventData.delta;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Btn.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Btn.SetActive(false);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        Btn.transform.position = new Vector3(Input.mousePosition.x + 20, Input.mousePosition.y - 10);
    }
}
