using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using Unity.VisualScripting;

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
        //EmailManager.Instance.OnEmailChanged += RefreshAllSlots;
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
        int maxID = EmailManager.Instance.emailDatas.Where(s => s != null).Select(s => s.id).DefaultIfEmpty(0).Max();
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
    void ShowRightDetail(EmailData data)
    {
        //直接把领取后的那一封邮件的按钮的interactable给禁用掉
        contentClatimBtn.GetComponent<Button>().interactable = !data.isClaimed;
    }
}
