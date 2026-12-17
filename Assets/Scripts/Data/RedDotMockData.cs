using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 单条红点状态数据（对应JSON里的一个元素）
/// </summary>
[Serializable]
public class RedDotStateItem
{
    public string nodeId;
    public bool isOn;
}
/// <summary>
/// 模拟服务器下发的红点状态总表
/// Unity 的 JsonUtility 不支持直接序列化 Dictionary，所以用 List 包装
/// </summary>
[Serializable]
public class RedDotMockData
{
    public List<RedDotStateItem> states = new List<RedDotStateItem>();
}
