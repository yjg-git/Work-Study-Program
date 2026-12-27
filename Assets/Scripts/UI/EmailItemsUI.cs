using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class EmailItemsUI : MonoBehaviour
{
    [Header("左侧邮件列表显示UI（自身的显示）")]
    [SerializeField] Text emailText;//邮件大概内容显示
    [SerializeField] Text emailTime;//倒计时销毁时间显示
    [SerializeField] Image contentImage;//邮件缩略图
    [SerializeField] RedDotUI redDotUI;
    private EmailData currentData;

    public void SetEmailItemData(EmailData emailData)
    {
        if (emailData == null)
        {
            currentData = null;

            if (redDotUI != null)
                redDotUI.UnBind();

            emailText.text = "";
            emailTime.text = "";
            contentImage.sprite = null;
            SetSelected(false);

            gameObject.SetActive(false);
            return;
        }

        currentData = emailData;
        gameObject.SetActive(true);

        emailText.text = emailData.Title;
        emailTime.text = emailData.timeDay + "天后会自动删除";
        contentImage.sprite = EmailManager.Instance.GetItemSprite(UnityEngine.Random.Range(16, 26));

        string nodeId = EmailManager.Instance.GetEmailNodeId(emailData.id);
        if (redDotUI != null)
            redDotUI.Bind(nodeId);
    }

    public EmailData GetCurrentData()
    {
        return currentData;
    }
    /// <summary>
    /// 选中更改颜色高亮
    /// </summary>
    /// <param name="isSelected"></param>
    public void SetSelected(bool isSelected)
    {
        // 改边框颜色/透明度
        gameObject.transform.GetComponent<Image>().color = isSelected ? Color.yellow : Color.white;
    }
}
