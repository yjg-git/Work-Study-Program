using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EmailLeftPanelUI : MonoBehaviour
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
    bool IsCli = false;
    int i = 0;
    void Awake()
    {
        EmailManager.Instance.OnEmailChanged += RefreshAllSlots;
        emailContentText.text = "";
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
        i++;
        EmailData data = new EmailData();
        data.attachment = "宝箱";
        data.Content = "这个是宝箱，系统进行的补偿";
        data.id = i;
        data.isRead = false;
        data.Title = "系统邮件：\n维护系统大放送，宝箱*1";
        data.timeDay = UnityEngine.Random.Range(0, 10).ToString();
        data.emailType = 0;
        data.isClaimed = false;
        EmailManager.Instance.AddItem(data);
    }
    void DeleteBtn()
    {
        print("删除已读");
    }
    void ClaimBtn()
    {
        print("一键领取");
    }
    #endregion

    #region 右侧单封邮件的领取/删除
    void ContentClatimBtn()
    {
        if (selectedEmail == null) return;

        EmailManager.Instance.ContentClatimItem(selectedEmail);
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
        var datas = EmailManager.Instance.emailDatas;

        // 1. 数据变多：只补差
        if (emailItem.Count < datas.Count)
        {
            for (int idx = emailItem.Count; idx < datas.Count; idx++)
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

        // 3. 同步剩余条目数据
        UpdateVisibleSlots(datas);

        // 4. 如果当前选中的邮件已经被删了，清空右侧
        if (selectedEmail != null && !datas.Contains(selectedEmail))
        {
            selectedEmail = null;
            emailContentText.text = "";
        }
    }
    void UpdateVisibleSlots(List<EmailData> datas)
    {
        for (int i = 0; i < emailItem.Count; i++)
        {
            //赛数据到UI显示
            if (i < datas.Count)
            {
                emailItem[i].SetEmailItemData(datas[i]);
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
        contentClatimBtn.GetComponent<Button>().interactable = !selectedEmail.isClaimed;
    }
    void ShowRightDetail(EmailData data)
    {
        //直接把领取后的那一封邮件的按钮的interactable给禁用掉

        contentClatimBtn.GetComponent<Button>().interactable = IsCli;
    }
}
