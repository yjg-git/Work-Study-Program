using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class BagSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [SerializeField]
    Image icon;
    [SerializeField]
    Text textnum;

    BagData current;
    RectTransform parent;//canvas用来计算是否超出边界

    void Start()
    {
        parent = transform.parent.parent.parent.parent.parent.parent as RectTransform;
        BagManager.Instance.tooltilp.SetParent(parent);
    }

    /// <summary>
    /// 传物品数据并显示
    /// </summary>
    /// <param name="data">物品数据结构</param>
    public void UpdateSlotUI(BagData data)
    {
        current = data;
        if (data == null)
        {
            icon.enabled = false;
            textnum.text = "";
            return;
        }
        icon.enabled = true;
        icon.sprite = BagManager.Instance.GetItemSprite(data.Id);
        textnum.text = data.Number.ToString();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (current != null)
        {
            BagManager.Instance.tooltilp.gameObject.SetActive(true);
            UpdateSlotConter(current);
        }
    }

    /// <summary>
    /// UI提示框 显示内容
    /// </summary>
    public void UpdateSlotConter(BagData data)
    {
        if (data == null)
        {
            BagManager.Instance.tooltilp.gameObject.SetActive(false);
            return;
        }
        BagManager.Instance.tooltilp.GetChild(0).GetComponent<Text>().text = data.Name;
        BagManager.Instance.tooltilp.GetChild(1).GetComponent<Text>().text = data.Counter;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        BagManager.Instance.tooltilp.gameObject.SetActive(false);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        //BagManager.Instance.tooltilp.transform.position = new Vector3(Input.mousePosition.x + 20, Input.mousePosition.y - 10);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position, null, out Vector2 localpos);
        Vector2 finalPos = localpos;
        finalPos.x += 20f;
        finalPos.y -= 20f;
        float tooltipWidth = BagManager.Instance.tooltilp.rect.width;
        float tooltipHeight = BagManager.Instance.tooltilp.rect.height;

        // 3. X轴翻转判断（是否超出右边界）
        // 假设 parentRect 的中心点坐标为 0，那么右边界大概是 parentRect.rect.width / 2
        // 或者更精确的是判断 mousePos.x + tooltipWidth > parentRect.rect.xMax
        if (localpos.x + tooltipWidth + 20f > parent.rect.width / 2f)
        {
            // 右边放不下了，翻转到鼠标左边
            finalPos.x = localpos.x - tooltipWidth - 10f;
        }

        // 4. Y轴翻转判断（是否超出下边界）
        if (localpos.y - tooltipHeight - 20f < -parent.rect.height / 2f)
        {
            // 下边放不下了，翻转到鼠标上方
            finalPos.y = localpos.y + tooltipHeight + 10f;
        }

        BagManager.Instance.tooltilp.anchoredPosition = finalPos;
    }
}
