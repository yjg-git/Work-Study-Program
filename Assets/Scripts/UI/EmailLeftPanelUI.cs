using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.EventSystems;

public class EmailLeftPanelUI : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    // 邮件的itme预制体代码实例化到UI
    //      需要把几天后删除，自动进行删除
    // 能够进行滑动  -->  只渲染显示可见的部分  -->  只刷新数据
    // 一键领取：全部未领取的邮件和未读的邮件全部变成已读
    // 删除已读：把已读的邮件全部删除并红点消失，未读的邮件（包含没有附件的）正常显示补位
    // 点击某一封邮件，右侧显示对应的详细信息<标题，内容，附件>
    //               点击右侧的领取或删除时：
    //                        领取（有附件的领取附件到背包，没有附件的变成已读 红点取消）
    //                        删除（有附件的领取附件到背包，没有附件的变成已读 红点取消并把此邮件删除不显示）
    // 红点的显示  -->  业务逻辑已读和领取都是可以把红点消失
    // 分为系统邮件和活动邮件：多个标签页，以及多个标签页红点  -->  内容红点


    //删除逻辑有问题
    //程序关闭再次运行查找不到nodeid无法给红点

    //复刻不加判空的代码，为什么会出现
    // 领取附件的时候没有办法加到背包内
    // 背包空物体拖拽会生成一个空格子数据
    // 关闭背包界面只打开邮件界面领取附件，然后打开背包界面没有UI内容显示，只能再次领取背包才显示（可以测试关闭再打开背包界面，看是否有无及时刷新）

    //item列表复用  -->  虚拟列表
    //拖拽底面板  -->  拖拽事件
    //选中即高亮  -->  选中哪个 则哪个为高亮


    [Header("预制体以及父位置")]
    [SerializeField] GameObject emailItemFab;
    [SerializeField] Transform parentTrans;

    [Header("测试按钮")]
    [SerializeField] Button addBtn;
    [SerializeField] Button deleteBtn;
    [SerializeField] Button claimBtn;

    [Header("右侧详细信息显示UI")]
    [SerializeField] Text emailContentText;//邮件具体内容显示
    [SerializeField] Button contentClatimBtn;//领取按钮
    [SerializeField] Button contentDeletBtn;//删除按钮

    List<EmailItemsUI> emailItem = new List<EmailItemsUI>();
    EmailData selectedEmail = null;

    [SerializeField] RectTransform rect;//email总控面板
    [SerializeField] RectTransform canvas;//canvas面板
    [Header("虚拟列表组件")]
    [SerializeField] ScrollRect scrollRect;//scrollview滑动组件
    [SerializeField] RectTransform view;
    [SerializeField] RectTransform content;
    float maxX;
    float maxY;
    float minX;
    float minY;
    float itemHight = 150f;
    int maxSlotItem;
    private int lastStartIndex = -1;
    void Awake()
    {
        //EmailManager.Instance.OnEmailChanged += RefreshAllSlots;
        maxX = canvas.rect.xMax - rect.rect.width / 2;
        maxY = canvas.rect.yMax - rect.rect.height / 2;
        minX = canvas.rect.xMin + rect.rect.width / 2;
        minY = canvas.rect.yMin + rect.rect.height / 2;
        print($"X最大{maxX}+Y最大{maxY}+X最小{minX}+Y最小{minY}");
        print($"画布X最大{canvas.rect.xMax}+画布Y最大{canvas.rect.yMax}+画布X最小{canvas.rect.xMin}+画布Y最小{canvas.rect.yMin}");

        emailContentText.text = "";
    }
    void OnEnable()
    {
        if (EmailManager.Instance != null)
        {
            EmailManager.Instance.OnEmailChanged += RefreshAllSlots;
        }
    }
    void OnDisable()
    {
        if (EmailManager.Instance != null)
        {
            EmailManager.Instance.OnEmailChanged -= RefreshAllSlots;
        }
    }
    void Start()
    {
        RefreshAllSlots();
        InitBtnEvents();
    }
    /// <summary>
    /// 按钮点击事件
    /// </summary>
    void InitBtnEvents()
    {
        addBtn.onClick.AddListener(AddBtn);
        deleteBtn.onClick.AddListener(DeleteBtn);
        claimBtn.onClick.AddListener(ClaimBtn);
        contentClatimBtn.onClick.AddListener(ContentClatimBtn);
        contentDeletBtn.onClick.AddListener(ContentDeletBtn);
    }
    #region 邮件左侧测试按钮及删除/已读
    /// <summary>
    /// 添加邮件测试按钮
    /// </summary>
    private void AddBtn()
    {
        //保存数据之后，再次运行程序点击添加测试按钮，i==0 然后++ id就会从0/1开始
        //应该获取所有的nodeid并找到最大值然后 + 1

        //linq直接获取最大的ID然后+1 并存入到manager里
        int maxID = EmailManager.Instance.GetSortedRankData().Where(s => s != null).Select(s => s.id).DefaultIfEmpty(0).Max();
        int newId = maxID + 1;
        print($"linq语句查询到的最大的id是：{maxID}   最新ID为{newId}");
        EmailData data = new EmailData();
        data.Content = "明天下午13.00-15.00系统维护，届时无法登录游戏，已登录的游戏也会强制下线的";
        data.id = newId;
        data.isRead = false;
        data.Title = "系统邮件：\n系统大维护";
        data.timeDay = UnityEngine.Random.Range(0, 10).ToString();
        data.emailType = 0;
        //data.isClaimed = false;
        EmailManager.Instance.AddItem(data);
    }
    void DeleteBtn()
    {
        EmailManager.Instance.DeleteAll();
    }
    void ClaimBtn()
    {
        EmailManager.Instance.ClaimAll();
    }
    #endregion

    #region 右侧单封邮件的领取/删除
    void ContentClatimBtn()
    {
        if (selectedEmail == null) return;

        EmailManager.Instance.ContentClatimItem(selectedEmail, true);
        // 同步刷新右侧显示（比如清空/更新附件状态）
        ShowRightDetail(selectedEmail);
        print("领取");
    }
    void ContentDeletBtn()
    {
        if (selectedEmail == null) return;

        EmailManager.Instance.DeletItem(selectedEmail);
        selectedEmail = null;
        emailContentText.text = "";

        print("删除");
    }
    #endregion


    /// <summary>
    /// 唯一的刷新入口
    /// </summary>
    void RefreshAllSlots()
    {
        InitInstantiateFab();
    }
    /// <summary>
    /// 实例化邮件
    /// </summary>
    void InitInstantiateFab()
    {
        var datas = EmailManager.Instance.GetSortedRankData();
        maxSlotItem = Mathf.CeilToInt(view.rect.height / itemHight) + 1;
        print($"计算得出最大能容了几个item：{maxSlotItem}");
        // 1. 数据变多：只补差
        if (emailItem.Count < datas.Count)
        {
            for (int idx = emailItem.Count; idx < maxSlotItem; idx++)
            {
                GameObject itemGame = Instantiate(emailItemFab, parentTrans);
                itemGame.name = "EmailItem_" + idx;
                itemGame.SetActive(true);

                EmailItemsUI ui = itemGame.GetComponent<EmailItemsUI>();
                Button btn = itemGame.GetComponent<Button>();

                if (btn != null)
                {
                    // 不要捕获循环外的 itemGame，捕获当前 ui
                    btn.onClick.AddListener(() => EventBtnData(ui.GetCurrentData()));
                }

                emailItem.Add(ui);
            }
        }

        // 2. 数据变少：从尾部精确回收，直到数量相等
        while (emailItem.Count > datas.Count)
        {
            int lastIndex = emailItem.Count - 1;
            EmailItemsUI ui = emailItem[lastIndex];
            emailItem.RemoveAt(lastIndex);

            if (ui != null)
            {
                ui.SetEmailItemData(null); // 解绑红点并清空/隐藏
                Destroy(ui.gameObject);
            }
        }

        scrollRect.onValueChanged.AddListener(OnScrollChanged);

        // 3. 同步剩余条目数据
        //UpdateVisibleSlots(datas);
        RefreshAllSlotItems();

        // 4. 如果当前选中的邮件已经被删了，清空右侧
        if (selectedEmail != null && !datas.Contains(selectedEmail))
        {
            selectedEmail = null;
            emailContentText.text = "";
        }
    }
    /// <summary>
    /// 刷新content显示的高度-->内容是虚拟的
    /// </summary>
    void RefreshAllSlotItems()
    {
        var datas = EmailManager.Instance.GetSortedRankData();
        content.sizeDelta = new Vector2(content.sizeDelta.x, datas.Count * itemHight);
        print($"邮件父物体的高度为：{content.sizeDelta}");
        lastStartIndex = -1;
        UpdateVisibleSlots(datas);
    }
    /// <summary>
    /// 监听滑动的事件
    /// </summary>
    /// <param name="arg0"></param>
    private void OnScrollChanged(Vector2 arg0)
    {
        var datas = EmailManager.Instance.GetSortedRankData();
        UpdateVisibleSlots(datas);
    }
    /// <summary>
    /// 更新数据方法到格子内-->虚拟的内容格子数据，根据滑动的位置来计算出相应要显示的格子内容数据
    /// </summary>
    /// <param name="datas"></param>
    void UpdateVisibleSlots(List<EmailData> datas)
    {
        float contentY = content.anchoredPosition.y;

        int startIndex = Mathf.FloorToInt(contentY / itemHight);
        startIndex = Mathf.Clamp(startIndex, 0, Mathf.Max(0, datas.Count - 1));

        if (startIndex == lastStartIndex) return;
        lastStartIndex = startIndex;

        for (int i = 0; i < emailItem.Count; i++)
        {
            int dataIndex = startIndex + i;

            emailItem[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -dataIndex * itemHight);
            //赛数据到UI显示
            if (dataIndex < datas.Count)
            {
                emailItem[i].SetEmailItemData(datas[dataIndex]);
                //更新下选中状态
                emailItem[i].SetSelected(emailItem[i].GetCurrentData() == selectedEmail);
            }
            else
            {
                emailItem[i].SetEmailItemData(null);
            }
        }
    }
    void EventBtnData(EmailData num)
    {
        selectedEmail = num;
        emailContentText.text = selectedEmail.Content;
        RefreshSelectedHighlight();

        //点击就会直接领取，应该是点击变成已读，不领取
        EmailManager.Instance.ContentClatimItem(selectedEmail, false);

        if (string.IsNullOrWhiteSpace(selectedEmail.attachment))
        {
            contentClatimBtn.GetComponent<Button>().interactable = false;
            print($"附件为空:{selectedEmail.attachment}直接禁用或者隐藏领取按钮");
        }
        else
        {
            contentClatimBtn.GetComponent<Button>().interactable = !selectedEmail.isClaimed;
        }
    }
    /// <summary>
    /// 刷新选中高光
    /// </summary>
    void RefreshSelectedHighlight()
    {
        for (int i = 0; i < emailItem.Count; i++)
        {
            var ui = emailItem[i];
            if (ui == null) continue;

            ui.SetSelected(ui.GetCurrentData() == selectedEmail);
        }
    }
    /// <summary>
    /// 领取的时候，禁用当前邮件的领取按钮
    /// </summary>
    /// <param name="data"></param>
    void ShowRightDetail(EmailData data)
    {
        //直接把领取后的那一封邮件的按钮的interactable给禁用掉
        contentClatimBtn.GetComponent<Button>().interactable = !data.isClaimed;
    }
    /// <summary>
    /// 拖拽/限制屏幕内移动
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDrag(PointerEventData eventData)
    {
        //transform.GetComponent<RectTransform>().anchoredPosition += eventData.delta;

        Vector3 newpos = rect.anchoredPosition + eventData.delta;
        newpos.x = Mathf.Clamp(newpos.x, minX, maxX);
        newpos.y = Mathf.Clamp(newpos.y, minY, maxY);
        rect.anchoredPosition = newpos;
        print("需要移动的面板名字：" + transform.name);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
    }
}
