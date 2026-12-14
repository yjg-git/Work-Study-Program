using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class InterfaceDrag : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    //拖拽移动  移动到指定格子内是否判断能进去
    Vector3 rectitme;
    RectTransform rectTrans;
    CanvasGroup canvasGroup;
    void Awake()
    {
        rectitme = transform.position;
        rectTrans = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.8f;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTrans.anchoredPosition += eventData.delta;
    }
}
