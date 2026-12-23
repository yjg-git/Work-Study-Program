using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class RedDotUI : MonoBehaviour
{
    [SerializeField] private string nodeId;
    [SerializeField] private Image image;

    private void Awake()
    {
        if (image == null) image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (RedDotManager.Instance == null) return;
        if (string.IsNullOrEmpty(nodeId)) return;

        RedDotManager.Instance.RegisterUI(nodeId, this);
    }

    private void OnDisable()
    {
        if (RedDotManager.Instance == null) return;
        if (string.IsNullOrEmpty(nodeId)) return;

        RedDotManager.Instance.UnregisterUI(nodeId, this);
    }

    /// <summary>
    /// 设置红点image启用还是禁用
    /// </summary>
    /// <param name="isOn">image的enable状态</param>
    public void Refresh(bool isOn)
    {
        if (image != null)
        {
            image.enabled = isOn;
        }
    }

    public void Bind(string newNodeId)
    {
        if (string.IsNullOrEmpty(newNodeId))
        {
            UnBind();
            return;
        }

        // 先解绑旧节点，避免复用串红点
        if (!string.IsNullOrEmpty(nodeId) && nodeId != newNodeId && RedDotManager.Instance != null)
        {
            RedDotManager.Instance.UnregisterUI(nodeId, this);
        }

        nodeId = newNodeId;

        if (RedDotManager.Instance != null)
        {
            RedDotManager.Instance.RegisterUI(nodeId, this);
        }
    }

    public void UnBind()
    {
        if (!string.IsNullOrEmpty(nodeId) && RedDotManager.Instance != null)
        {
            RedDotManager.Instance.UnregisterUI(nodeId, this);
        }

        nodeId = string.Empty;
        Refresh(false);
    }
}
