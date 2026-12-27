using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class BagSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [SerializeField]
    Image icon;
    [SerializeField]
    Text textnum;

    BagData current;
    [SerializeField] RectTransform parent;//canvas用来计算是否超出边界
    Image linshiicon;

    void Start()
    {
        linshiicon = parent.Find("BagPanel/BagSlots/LinShiIcon").GetComponent<Image>();
        BagManager.Instance.tooltilp.SetParent(parent);
    }

    /// <summary>
    /// 传物品数据并显示
    /// </summary>
    /// <param name="data">物品数据结构</param>
    public void UpdateSlotUI(BagData data)
    {
        print("格子的更新UI方法" + data);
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
            var tip = BagManager.Instance.tooltilp;
            tip.gameObject.SetActive(true);
            tip.SetAsLastSibling();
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
        var tip = BagManager.Instance.tooltilp;
        tip.SetAsLastSibling();
        //BagManager.Instance.tooltilp.transform.position = new Vector3(Input.mousePosition.x + 20, Input.mousePosition.y - 10);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position, null, out Vector2 localpos);
        Vector2 finalPos = localpos;
        finalPos.x += 20f;
        finalPos.y -= 20f;
        float tooltipWidth = tip.rect.width;
        float tooltipHeight = tip.rect.height;
        print($"返出来的localpos：{localpos}");
        // 3. X轴翻转判断（是否超出右边界）
        // 假设 parentRect 的中心点坐标为 0，那么右边界大概是 parentRect.rect.width / 2
        // 或者更精确的是判断 mousePos.x + tooltipWidth > parentRect.rect.xMax
        if (localpos.x + tooltipWidth > parent.rect.width / 2f)
        {
            // 右边放不下了，翻转到鼠标左边
            finalPos.x = localpos.x - tooltipWidth;
            print($"X轴计算得来的：{finalPos.x}+位置X加宽:{localpos.x + tooltipWidth}");
        }

        // 4. Y轴翻转判断（是否超出下边界）
        if (localpos.y - tooltipHeight < -parent.rect.height / 2f)
        {
            // 下边放不下了，翻转到鼠标上方
            finalPos.y = localpos.y + tooltipHeight;
            print($"Y轴计算得来的：{finalPos.y}+位置Y减高{localpos.y - tooltipHeight}");
        }

        BagManager.Instance.tooltilp.anchoredPosition = finalPos;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (current == null)
        {
            eventData.pointerDrag = null; return;
        }
        linshiicon.GetComponent<RectTransform>().position = Input.mousePosition;
        //linshiicon.GetComponent<RectTransform>().anchoredPosition += eventData.delta;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (current == null)
        {
            eventData.pointerDrag = null; return;
        }
        linshiicon.gameObject.SetActive(true);
        if (current != null)
        {
            linshiicon.sprite = BagManager.Instance.GetItemSprite(current.Id);
        }
        float alpha = 0.5f;
        Color co = transform.gameObject.GetComponent<Image>().color;
        co.a = alpha;
        transform.gameObject.GetComponent<Image>().color = co;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (current == null)
        {
            eventData.pointerDrag = null; return;
        }
        linshiicon.gameObject.SetActive(false);
        linshiicon.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
        float alpha = 1f;
        Color co = transform.gameObject.GetComponent<Image>().color;
        co.a = alpha;
        transform.gameObject.GetComponent<Image>().color = co;


        List<RaycastResult> results = new List<RaycastResult>();
        //射线检测  并把值存储到list里面
        EventSystem.current.RaycastAll(eventData, results);
        //临时变量用来记录托拽到别的格子的格子数据
        BagSlotUI targetSlot = null;
        foreach (var item in results)
        {
            //把拖拽的数据给到格子上   有数据就交换  没有数据就把拖拽的数据赋给空格子
            if (item.gameObject.GetComponent<BagSlotUI>() == null)
            {
                continue;
            }
            else if (item.gameObject != gameObject)
            {
                targetSlot = item.gameObject.GetComponent<BagSlotUI>();
                break;
            }
            else
            {
                break;
            }
        }
        if (targetSlot == null)
        {
            return;
        }
        BagData targetdata = targetSlot.current;
        //把自身数据和要被被拖拽的格子数据交给manager进行交换
        BagManager.Instance.SwapItem(current, targetdata);
    }
}
