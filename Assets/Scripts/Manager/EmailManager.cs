using System;
using System.Collections;
using System.Collections.Generic;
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
        if (emailItems == null) return;

        emailDatas.Add(emailItems);
        SyncEmailRedDot(emailItems);
        NotifyDataChanged();
    }
    public void DeletItem(EmailData data)
    {
        if (data == null) return;

        string nodeId = GetEmailNodeId(data.id);

        emailDatas.Remove(data);

        if (RedDotManager.Instance != null)
        {
            RedDotManager.Instance.RemoveDynamicNode(nodeId);
        }
        NotifyDataChanged();
    }
    public Sprite GetItemSprite(int id)
    {
        if (emailIcon == null) return null;

        return emailIcon.GetSprite("Bag_" + id);
    }
    public string GetEmailNodeId(int emailId)
    {
        return EMAIL_ITEM_PREFIX + emailId;
    }
    // 单封邮件红点规则：未读，或 有附件且未领取
    public bool HasEmailRedDot(EmailData data)
    {
        if (data == null) return false;

        bool hasAttachment = !string.IsNullOrEmpty(data.attachment);
        bool needClaim = hasAttachment && !data.isClaimed;

        return !data.isRead || needClaim;
    }

    // 单封邮件同步红点节点
    public void SyncEmailRedDot(EmailData data)
    {
        if (data == null) return;
        if (RedDotManager.Instance == null) return;

        string nodeId = GetEmailNodeId(data.id);
        RedDotManager.Instance.RegisterDynamicNode(nodeId, RedDotManager.MAIN_EMAIL);
        RedDotManager.Instance.SetNodeState(nodeId, HasEmailRedDot(data));
    }

    // 读档/切账号后全量重建邮件动态红点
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
}
