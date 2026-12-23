using System.Collections;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using UnityEngine;

public class RedDotManager : MonoBehaviour
{
    public static RedDotManager Instance { get; private set; }
    /// <summary>
    /// 红点树
    /// </summary>
    private Dictionary<string, RedDotNode> nodes = new Dictionary<string, RedDotNode>();
    // 节点ID
    public const string MAIN = "Main";//主界面
    public const string MAIN_BAG = "Main/Bag";//主界面/背包   点击进入就直接消除红点
    public const string MAIN_RANKING = "Main/Ranking";//排行榜     点击进入就直接消除红点
    public const string MAIN_EMAIL = "Main/Email";//邮件   业务逻辑红点，需要全部子节点满足条件后才能消除主界面入口的红点
    public const string MAIN_SHOP = "Main/Shop";//商城
    public const string MAIN_SHOP_TAB1 = "Main/Shop/Tab1";//主界面/商城/标签页1
    public const string MAIN_SHOP_TAB2 = "Main/Shop/Tab2";
    public const string MAIN_SHOP_TAB3 = "Main/Shop/Tab3";
    public const string MAIN_TASK = "Main/Task";//任务
    public const string MAIN_FRIEND = "Main/Friend";//好友
    public const string MAIN_GUILD = "Main/Guild";//工会
    public const string MAIN_SKILL = "Main/Skill";//技能
    public const string MAIN_TREASURECHEST = "Main/TreasureChest";//宝箱
    public const string MAIN_FIRSTPURCHASEGIFTPACK = "Main/FirstPurchaseGiftPack";//首充礼包    点击进入就直接消除红点，不在乎是否充值
    public const string MAIN_BENEFITS = "Main/Benefits";//福利     点击进入就直接消除红点
    public const string MAIN_COLLECTION = "Main/Collection";//图鉴
    public const string MAIN_MOUNTS = "Main/Mounts";//载具
    public const string MAIN_OUTFITS = "Main/Outfits";//时装
    public const string MAIN_GUIDE = "Main/Guide";//攻略    点击进入就直接消除红点

    /// <summary>
    /// 模拟红点的数据类，读取这个类来保证UI层的显示与隐藏
    /// </summary>
    private string mockJsonPath => Path.Combine(Application.persistentDataPath, "RedDotMock.json");
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        InitStaticTree();
        LoadMockData();
        RecalculateAll();
        // 邮件入口只能靠子节点聚合，防止 Mock JSON 或旧逻辑把父节点自身状态锁死
        if (nodes.TryGetValue(MAIN_EMAIL, out RedDotNode emailNode))
        {
            emailNode.SelfState = false;
        }
    }
    /// <summary>
    /// 静态树  节点id信息注册到红点树中
    /// </summary>
    public void InitStaticTree()
    {
        nodes.Clear();

        // 根
        CreateNode(MAIN, null);

        // 主界面一级入口
        CreateNode(MAIN_BAG, MAIN);
        CreateNode(MAIN_RANKING, MAIN);
        CreateNode(MAIN_EMAIL, MAIN);
        CreateNode(MAIN_SHOP, MAIN);
        CreateNode(MAIN_TASK, MAIN);
        CreateNode(MAIN_FRIEND, MAIN);
        CreateNode(MAIN_GUILD, MAIN);
        CreateNode(MAIN_SKILL, MAIN);

        CreateNode(MAIN_TREASURECHEST, MAIN);
        CreateNode(MAIN_FIRSTPURCHASEGIFTPACK, MAIN);
        CreateNode(MAIN_BENEFITS, MAIN);
        CreateNode(MAIN_COLLECTION, MAIN);
        CreateNode(MAIN_MOUNTS, MAIN);
        CreateNode(MAIN_OUTFITS, MAIN);
        CreateNode(MAIN_GUIDE, MAIN);


        // 商城页签子节点
        CreateNode(MAIN_SHOP_TAB1, MAIN_SHOP);
        CreateNode(MAIN_SHOP_TAB2, MAIN_SHOP);
        CreateNode(MAIN_SHOP_TAB3, MAIN_SHOP);
    }
    /// <summary>
    /// 创建节点
    /// </summary>
    /// <param name="nodeid">自身节点</param>
    /// <param name="parentid">所代表的父节点</param>
    private void CreateNode(string nodeid, string parentid)
    {
        //自身节点有无被注册 
        if (nodes.ContainsKey(nodeid)) return;

        RedDotNode node = new RedDotNode(nodeid, parentid);
        nodes.Add(nodeid, node);

        if (!string.IsNullOrEmpty(parentid))
        {
            if (nodes.TryGetValue(parentid, out RedDotNode parentNode))
            {
                parentNode.Children.Add(node);
            }
            else
            {
                Debug.LogWarning($"父节点不存在: {parentid}");
            }
        }
    }

    /// <summary>
    /// UI 注册绑定
    /// </summary>
    public void RegisterUI(string nodeId, RedDotUI ui)
    {
        if (string.IsNullOrEmpty(nodeId)) return;
        if (ui == null) return;

        if (!nodes.TryGetValue(nodeId, out RedDotNode node))
        {
            Debug.LogWarning($"注册红点 UI 失败，节点不存在: {nodeId}");
            return;
        }

        if (!node.BindUIs.Contains(ui))
        {
            node.BindUIs.Add(ui);
        }

        ui.Refresh(node.FinalState);
    }

    /// <summary>
    /// UI 注销绑定
    /// </summary>
    public void UnregisterUI(string nodeId, RedDotUI ui)
    {
        if (string.IsNullOrEmpty(nodeId)) return;
        if (ui == null) return;
        if (string.IsNullOrEmpty(nodeId)) return;

        if (nodes.TryGetValue(nodeId, out RedDotNode node))
        {
            node.BindUIs.Remove(ui);
        }
    }

    /// <summary>
    /// 读取模拟服务器 JSON，没有就生成一份默认测试数据
    /// </summary>
    private void LoadMockData()
    {
        RedDotMockData mockData;

        //判断路径是否合法 是否有文件
        if (File.Exists(mockJsonPath))
        {
            string json = File.ReadAllText(mockJsonPath);
            mockData = JsonUtility.FromJson<RedDotMockData>(json);
        }
        else
        {
            //初始化模拟服务器下发的状态，主界面入口的节点哪个亮
            mockData = new RedDotMockData();
            mockData.states.Add(new RedDotStateItem { nodeId = MAIN_BAG, isOn = true });
            mockData.states.Add(new RedDotStateItem { nodeId = MAIN_FRIEND, isOn = true });
            mockData.states.Add(new RedDotStateItem { nodeId = MAIN_SKILL, isOn = true });
            mockData.states.Add(new RedDotStateItem { nodeId = MAIN_RANKING, isOn = true });
            mockData.states.Add(new RedDotStateItem { nodeId = MAIN_FIRSTPURCHASEGIFTPACK, isOn = true });
            mockData.states.Add(new RedDotStateItem { nodeId = MAIN_GUIDE, isOn = true });
            mockData.states.Add(new RedDotStateItem { nodeId = MAIN_BENEFITS, isOn = true });
            //mockData.states.Add(new RedDotStateItem { nodeId = MAIN_EMAIL, isOn = true });

            string json = JsonUtility.ToJson(mockData, true);
            File.WriteAllText(mockJsonPath, json);
            Debug.Log($"已生成模拟红点数据 JSON: {mockJsonPath}");
        }

        if (mockData == null || mockData.states == null) return;

        foreach (var item in mockData.states)
        {
            //找到节点ID信息，并把是否显示红点bool给到自身状态
            if (nodes.TryGetValue(item.nodeId, out RedDotNode node))
            {
                node.SelfState = item.isOn;
            }
            else
            {
                Debug.LogWarning($"模拟 JSON 中存在未定义节点: {item.nodeId}");
            }
        }
    }

    /// <summary>
    /// 设置某节点自身状态，并向上冒泡重算
    /// </summary>
    public void SetNodeState(string nodeId, bool isOn)
    {
        if (!nodes.TryGetValue(nodeId, out RedDotNode node))
        {
            Debug.LogWarning($"设置红点失败，节点不存在: {nodeId}");
            return;
        }

        if (node.SelfState == isOn) return;

        node.SelfState = isOn;
        RecalculateUpwards(node);
    }

    /// <summary>
    /// 清除某节点红点
    /// </summary>
    public void ClearNode(string nodeId)
    {
        SetNodeState(nodeId, false);
    }

    /// <summary>
    /// 获取某节点最终聚合状态
    /// </summary>
    public bool GetNodeState(string nodeId)
    {
        if (nodes.TryGetValue(nodeId, out RedDotNode node))
        {
            return node.FinalState;
        }
        return false;
    }

    /// <summary>
    /// 从某节点开始向上重算
    /// </summary>
    private void RecalculateUpwards(RedDotNode startNode)
    {
        RedDotNode current = startNode;

        while (current != null)
        {
            bool changed = current.RecalculateFinalState();

            if (changed)
            {
                RefreshNodeUI(current);
            }

            if (!string.IsNullOrEmpty(current.ParentId) &&
                nodes.TryGetValue(current.ParentId, out RedDotNode parent))
            {
                current = parent;
            }
            else
            {
                break;
            }
        }
    }

    /// <summary>
    /// 初始化后统一重算整棵树（先算子再算父）
    /// </summary>
    private void RecalculateAll()
    {
        if (nodes.TryGetValue(MAIN, out RedDotNode root))
        {
            RecalculateRecursive(root);
        }
    }

    private void RecalculateRecursive(RedDotNode node)
    {
        foreach (var child in node.Children)
        {
            RecalculateRecursive(child);
        }

        node.RecalculateFinalState();
        RefreshNodeUI(node);
    }

    /// <summary>
    /// 刷新绑定在该节点上的所有 UI
    /// </summary>
    private void RefreshNodeUI(RedDotNode node)
    {
        for (int i = node.BindUIs.Count - 1; i >= 0; i--)
        {
            if (node.BindUIs[i] != null)
            {
                node.BindUIs[i].Refresh(node.FinalState);
            }
            else
            {
                node.BindUIs.RemoveAt(i);
            }
        }
    }

    // 后续邮件动态节点预留
    public void RegisterDynamicNode(string nodeId, string parentId)
    {
        if (string.IsNullOrEmpty(nodeId)) return;

        if (!nodes.ContainsKey(nodeId))
        {
            CreateNode(nodeId, parentId);
        }

        // 已存在时也保证父子关系正确
        if (nodes.TryGetValue(nodeId, out RedDotNode node) &&
            !string.IsNullOrEmpty(parentId) &&
            nodes.TryGetValue(parentId, out RedDotNode parentNode))
        {
            if (node.ParentId != parentId)
                node.ParentId = parentId;

            if (!parentNode.Children.Contains(node))
                parentNode.Children.Add(node);
        }
    }

    public void RemoveDynamicNode(string nodeId)
    {
        if (string.IsNullOrEmpty(nodeId)) return;
        if (!nodes.TryGetValue(nodeId, out RedDotNode node)) return;

        RedDotNode parent = null;
        if (!string.IsNullOrEmpty(node.ParentId) &&
            nodes.TryGetValue(node.ParentId, out RedDotNode parentNode))
        {
            parentNode.Children.Remove(node);
            parent = parentNode;
        }

        // 清理残留 UI 绑定
        for (int i = node.BindUIs.Count - 1; i >= 0; i--)
        {
            if (node.BindUIs[i] != null)
                node.BindUIs[i].Refresh(false);
        }
        node.BindUIs.Clear();

        nodes.Remove(nodeId);

        if (parent != null)
            RecalculateUpwards(parent);
        else
            RecalculateAll();
    }

    // 批量清理某前缀的动态子节点（切账号/读档重建邮件红点用）
    public void RemoveDynamicNodesByPrefix(string prefix)
    {
        if (string.IsNullOrEmpty(prefix)) return;

        List<string> removeList = new List<string>();
        foreach (var kv in nodes)
        {
            if (kv.Key.StartsWith(prefix))
                removeList.Add(kv.Key);
        }

        for (int i = 0; i < removeList.Count; i++)
        {
            RemoveDynamicNode(removeList[i]);
        }
    }
}
