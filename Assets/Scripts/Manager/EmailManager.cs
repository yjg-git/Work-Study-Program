using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.U2D;

public class EmailManager : MonoBehaviour
{
    SpriteAtlas emailIcon;
    public static EmailManager Instance { get; private set; }
    public List<EmailData> emailDatas = new List<EmailData>();
    public event Action OnEmailChanged;
    private const string EMAIL_ITEM_PREFIX = "Main/Email/Item_";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        emailIcon = Resources.Load<SpriteAtlas>("PictureCollection/BagSpriteAtlas");
    }
    public void NotifyDataChanged()
    {
        OnEmailChanged?.Invoke();
    }
    public void AddItem(EmailData emailItems)
    {
        //原先的程序运行的红点没有保存，再次运行红点不显示，节点丢失
        //需要解决把原先的节点同步存入，再次进入的时候并读取

        //原先已有的邮件，再次点击新建邮件，就会出现问题（同时显示多封，是nodeid没有清理干净导致新建邮件用之前的了）
        //每次新建的时候都会从 EMAIL_ITEM_PREFIX + 1 ····开始去新建
        if (emailItems == null) return;

        emailDatas.Add(emailItems);
        SyncEmailRedDot(emailItems);
        NotifyDataChanged();
    }
    /// <summary>
    /// 单封邮件的删除
    /// </summary>
    /// <param name="data"></param>
    public void DeletItem(EmailData data)
    {
        DeletOne(data);
        NotifyDataChanged();
    }
    void DeletOne(EmailData data)
    {
        if (data == null) return;

        string nodeId = GetEmailNodeId(data.id);

        emailDatas.Remove(data);

        if (RedDotManager.Instance != null)
        {
            RedDotManager.Instance.RemoveDynamicNode(nodeId);
        }
    }
    /// <summary>
    /// 删除所有的已读的邮件
    /// </summary>
    public void DeleteAll()
    {
        print("遍历了所有的邮件并找到已读的，并删除了");
        //分为已读未领取 --> 领取之后
        //  已读已领取
        //倒序 防止出现报错-->运行时修改
        for (int i = emailDatas.Count - 1; i >= 0; i--)
        {
            var item = emailDatas[i];
            if (item == null) continue;
            if (item.isRead)
            {
                ContentClatimItemInternal(item, true);
                DeletOne(item);
            }
            //DeletItem(item);
        }
        NotifyDataChanged();
    }
    /// <summary>
    /// 领取所有的未领取的邮件并已读
    /// </summary>
    public void ClaimAll()
    {
        print("遍历了所有的未领取的邮件，领取之后，并标记为已读");
        foreach (var item in emailDatas)
        {
            //过滤一下 已领取的邮件 --> 需要去过滤查找  因为有可能是已读但是未领取
            if (!item.isClaimed)
            {
                print("过滤已读和已领取的剩下的邮件：" + item.Content);
                ContentClatimItemInternal(item, true);
            }
        }
        NotifyDataChanged();
    }
    /// <summary>
    /// 单封邮件的领取
    /// </summary>
    /// <param name="data"></param>
    public void ContentClatimItem(EmailData data, bool isclaimedNum)
    {
        ContentClatimItemInternal(data, isclaimedNum);

        NotifyDataChanged();
    }
    /// <summary>
    /// 处理领取的逻辑，可以在单封以及一键领取全部去调用
    /// </summary>
    /// <param name="data"></param>
    public void ContentClatimItemInternal(EmailData data, bool isclaimedNum)
    {
        if (data == null) return;

        bool hasAttachment = !string.IsNullOrEmpty(data.attachment);

        // 只有有附件且未领取时才发放，防止重复领取
        if (hasAttachment && !data.isClaimed && isclaimedNum == true)
        {
            if (BagManager.Instance == null)
            {
                Debug.LogError("BagManager 不存在，无法发放附件");
                return;
            }

            // 根据 attachment 映射并发到背包
            BagData reward = new BagData();
            reward.Id = 78; // 示例
            reward.Number = 1;
            reward.Name = data.attachment;
            reward.Counter = data.Content;
            reward.Lv = 0;
            reward.Refined = 0;

            if (BagManager.Instance != null && BagManager.Instance.bagDatas != null)
            {
                //添加到背包内  这步逻辑走了，但是背包没有同步刷新UI
                BagManager.Instance.AddItem(reward);
                print("确实要添加到背包！！");
            }

            data.isClaimed = true; // 领取成功
            print($"领取{data.attachment}成功！！");
        }

        // 无附件邮件，点领取就等于已读
        data.isRead = true;
        SyncEmailRedDot(data);
    }
    public Sprite GetItemSprite(int id)
    {
        if (emailIcon == null) return null;

        return emailIcon.GetSprite("Bag_" + id);
    }
    /// <summary>
    /// 获取邮件的nodeid
    /// </summary>
    /// <param name="emailId"></param>
    /// <returns></returns>
    public string GetEmailNodeId(int emailId)
    {
        return EMAIL_ITEM_PREFIX + emailId;
    }
    /// <summary>
    /// 单封邮件红点规则：未读，或 有附件且未领取(也保持单封邮件的未读)
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public bool HasEmailRedDot(EmailData data)
    {
        if (data == null) return false;

        bool hasAttachment = !string.IsNullOrEmpty(data.attachment);
        bool needClaim = hasAttachment && !data.isClaimed && !data.isRead;
        print($"hasAttachment:{hasAttachment}     //     needClaim:{needClaim}     //     !data.isRead || needClaim:{!data.isRead || needClaim}");

        return !data.isRead || needClaim;
    }

    /// <summary>
    /// 单封邮件同步红点节点
    /// </summary>
    /// <param name="data"></param>
    public void SyncEmailRedDot(EmailData data)
    {
        if (data == null) return;
        if (RedDotManager.Instance == null) return;

        string nodeId = GetEmailNodeId(data.id);
        RedDotManager.Instance.RegisterDynamicNode(nodeId, RedDotManager.MAIN_EMAIL);
        RedDotManager.Instance.SetNodeState(nodeId, HasEmailRedDot(data));
    }

    /// <summary>
    /// 读档/切账号后全量重建邮件动态红点
    /// </summary>
    public void RebuildEmailRedDots()
    {
        if (RedDotManager.Instance == null) return;

        RedDotManager.Instance.RemoveDynamicNodesByPrefix(EMAIL_ITEM_PREFIX);

        if (emailDatas == null) return;

        for (int i = 0; i < emailDatas.Count; i++)
        {
            SyncEmailRedDot(emailDatas[i]);
        }
    }
    /// <summary>
    /// 排序：已读放在最下面，未读放在最上面
    /// </summary>
    /// <returns></returns>
    public List<EmailData> GetSortedRankData()
    {
        List<EmailData> newdata = new List<EmailData>(emailDatas);
        return newdata.OrderBy(a => a.isRead).ThenBy(a => a.isClaimed).ToList();
    }
}
