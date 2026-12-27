using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Pool;
using UnityEngine.UI;

public class RankingUI : MonoBehaviour, IPointerDownHandler
{
    [Header("UI 引用")]
    [SerializeField] GameObject rankplayerfab;//预制体
    [SerializeField] ScrollRect scrollRect;//Scroll View 组件
    [SerializeField] Button addbtn;
    [SerializeField] Button findbtn;
    [SerializeField] RectTransform contentRect;    // 拖入 Content 的 RectTransform
    [SerializeField] RectTransform viewportRect;   // 拖入 Viewport 的 RectTransform

    float itemHeight = 120f;      // 每个格子的高度(需包含上下间距)
    private int maxVisibleCount;                   // 可视区域最多能显示几个

    private List<RankPlayerUI> uiList = new List<RankPlayerUI>(); // 缓存的 UI 实例
    private int lastStartIndex = -1;               // 记录上一次滑动的起始索引，用于防抖
    void Awake()
    {

    }
    void OnEnable()
    {
        if (RankingManager.Instance != null)
        {
            RankingManager.Instance.OnRankChanged += RefreshAllSlots;
        }
    }
    void OnDisable()
    {
        if (RankingManager.Instance != null)
        {
            RankingManager.Instance.OnRankChanged -= RefreshAllSlots;
        }
    }
    void Start()
    {
        InitRankingUI();
        BtnEvents();
    }

    void BtnEvents()
    {
        addbtn.onClick.AddListener(AddBtnEvent);
        findbtn.onClick.AddListener(FindBtnEvent);
    }

    void AddBtnEvent()
    {
        print("添加测试");
        RankingData data = new RankingData();
        data.id = Random.Range(1, 1000);
        data.ID = Random.Range(18, 25);
        data.lv = Random.Range(1, 100);
        data.name = "李四_" + Random.Range(1, 1000);
        RankingManager.Instance.AddItemPlayer(data);
    }
    void FindBtnEvent()
    {
        print("查找测试");
    }

    // 初始化列表
    private void InitRankingUI()
    {
        //itemHeight = rankplayerfab.GetComponent<RectTransform>().rect.height;
        // 1. 计算当前屏幕最多能显示几个格子 (向下取整，+1 是为了缓冲)
        maxVisibleCount = Mathf.CeilToInt(viewportRect.rect.height / itemHeight) + 1;

        // 2. 实例化固定数量的格子
        for (int i = 0; i < maxVisibleCount; i++)
        {
            GameObject fab = Instantiate(rankplayerfab, contentRect);
            fab.name = "Player_" + i;
            RankPlayerUI ui = fab.GetComponent<RankPlayerUI>();
            uiList.Add(ui);
        }

        // 3. 监听滑动事件
        scrollRect.onValueChanged.AddListener(OnScrollChanged);

        // 4. 初始刷新一次
        RefreshAllSlots();
    }

    void RefreshAllSlots()
    {
        //获取单个排行信息的等级，排序后再把数据传输到显示的UI上面
        var datas = RankingManager.Instance.GetSortedRankData();

        // 1. 根据数据量，动态撑开 Content 的高度
        contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, datas.Count * itemHeight);

        // 2. 重置起始索引，确保必定刷新
        lastStartIndex = -1;

        // 3. 更新可见格子
        UpdateVisibleSlots(datas);
    }
    // 玩家滑动时触发
    private void OnScrollChanged(Vector2 pos)
    {
        var datas = RankingManager.Instance.GetSortedRankData();
        UpdateVisibleSlots(datas);
    }

    // 核心逻辑：只更新可视区域的格子
    private void UpdateVisibleSlots(List<RankingData> datas)
    {
        // 计算当前排在最上面的是第几个数据
        // 因为 Pivot 是 (0.5, 1)，Content 往下滑时 Y 会变成负数（或者正值，取决于坐标系）
        float contentY = contentRect.anchoredPosition.y;

        // 如果 Y 是负数（向下滑），除法取整得出滑过了几行
        int startIndex = Mathf.FloorToInt(contentY / itemHeight);
        startIndex = Mathf.Clamp(startIndex, 0, Mathf.Max(0, datas.Count - 1));

        // 【防抖】：如果算出来的起点没变，就不刷新，省性能
        if (startIndex == lastStartIndex) return;
        lastStartIndex = startIndex;

        // 循环更新这个固定的几十个格子
        for (int i = 0; i < uiList.Count; i++)
        {
            int dataIndex = startIndex + i;

            // 1. 纠正格子的物理位置
            // 排在第一个的永远是 content 的顶部
            uiList[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -dataIndex * itemHeight);

            // 2. 更新数据
            if (dataIndex < datas.Count)
            {
                // 传入数据，注意排名传 dataIndex + 1
                uiList[i].UpdataItemCounter(datas[dataIndex], dataIndex + 1);
            }
            else
            {
                // 超出数据范围了，变成空数据隐藏
                uiList[i].UpdataItemCounter(null, -1);
            }
        }
    }
    /// <summary>
    /// 点击选中显示在最顶层
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerDown(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
    }
}
