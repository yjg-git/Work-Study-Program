using System;

[Serializable]
public class EmailData
{
    /// <summary>
    /// 邮件ID
    /// </summary>
    public int id;
    /// <summary>
    /// 邮件标题
    /// </summary>
    public string Title;
    /// <summary>
    /// 邮件内容
    /// </summary>
    public string Content;
    /// <summary>
    /// 是否已读
    /// </summary>
    public bool isRead;
    /// <summary>
    /// 邮件附件
    /// </summary>
    public string attachment;
    /// <summary>
    /// 是否领取附件
    /// </summary>
    public bool isClaimed;
    /// <summary>
    /// 几天后删除
    /// </summary>
    public string timeDay;
    /// <summary>
    /// 邮件类型
    /// </summary>
    public EmailType emailType;
}
public enum EmailType
{
    系统邮件 = 0,
    活动邮件 = 1
}
