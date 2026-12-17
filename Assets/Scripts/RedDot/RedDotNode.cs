using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 纯数据类：红点树中的单个节点
/// </summary>
public class RedDotNode
{
    // 节点唯一ID（例如 "Main/Bag", "Main/Shop/Tab1"）
    public string NodeId { get; private set; }

    // 父节点ID（根节点为空）
    public string ParentId { get; set; }

    // 子节点集合
    public List<RedDotNode> Children { get; private set; } = new List<RedDotNode>();

    // 自身状态：服务器下发或业务直接设置的红点状态
    public bool SelfState { get; set; } = false;

    // 最终聚合状态：自身状态 或 任意子节点状态
    public bool FinalState { get; private set; } = false;

    // 绑定到该节点的所有UI红点组件（支持多个UI绑定同一个节点）
    public List<RedDotUI> BindUIs { get; private set; } = new List<RedDotUI>();

    public RedDotNode(string nodeId, string parentId = null)
    {
        NodeId = nodeId;
        ParentId = parentId;
    }

    /// <summary>
    /// 重新计算最终状态
    /// 规则：自身有红点 OR 任意子节点有红点
    /// </summary>
    /// <returns>最终状态是否发生了改变（用于决定是否需要向上冒泡和通知UI）</returns>
    public bool RecalculateFinalState()
    {
        bool oldState = FinalState;
        bool newState = SelfState;

        if (!newState)
        {
            for (int i = 0; i < Children.Count; i++)
            {
                if (Children[i].FinalState)
                {
                    newState = true;
                    break;
                }
            }
        }

        FinalState = newState;
        return oldState != newState;
    }
}
