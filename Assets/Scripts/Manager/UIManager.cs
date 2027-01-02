using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("手动拖拽面板")]
    [SerializeField] private List<GameObject> manualPanels = new List<GameObject>();

    private Dictionary<string, GameObject> panelDict = new Dictionary<string, GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 1. 优先加载你拖拽进列表的面板
        foreach (var panel in manualPanels)
        {
            if (panel != null && !panelDict.ContainsKey(panel.name))
                panelDict.Add(panel.name, panel);
        }

        // 2. 如果手动列表为空，则全场景自动查找
        if (panelDict.Count == 0)
        {
            // FindObjectsOfType 可以无视父子层级和隐藏状态，找到场景里所有激活或未激活的物体
            GameObject[] allObjects = FindObjectsOfType<GameObject>(true);
            foreach (var go in allObjects)
            {
                if (go.name.EndsWith("Panel") && !panelDict.ContainsKey(go.name))
                {
                    // 排除 Canvas 自身的特殊过滤
                    if (go.GetComponent<Canvas>() == null)
                    {
                        panelDict.Add(go.name, go);
                        Debug.Log($"<color=cyan>[UIManager] 成功自动注册面板: {go.name}</color>");
                    }
                }
            }
        }
    }

    public void OpenPanel(string panelName)
    {
        if (panelDict.TryGetValue(panelName, out GameObject panel))
        {
            panel.SetActive(true);
        }
        else
        {
            Debug.LogError($"UIManager: 找不到名为 {panelName} 的面板！请检查名字拼写或手动拖拽。");
        }
    }

    public void ClosePanel(GameObject panel)
    {
        if (panel != null) panel.SetActive(false);
    }

    public void ClosePanelEdit(GameObject panel)
    {
        if (panel != null)
        {
            panel.SetActive(false);
            SaveManager.Instance.SaveGame();
            // 根据是否在编辑器中运行，选择不同的退出方式
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // 在编辑器中停止运行
#else
            Application.Quit(); // 在打包后的游戏中退出程序
#endif
        }
    }
}
