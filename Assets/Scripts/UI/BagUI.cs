using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Linq;
using System;

public class BagUI : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    //5x6背包格 数据驱动生成
    //物品的prefab 与 格子对齐 
    [SerializeField]
    GameObject slotfba;
    [SerializeField]
    Transform slotparent;
    public Button addbtn;
    public Button remBtn;
    [SerializeField]
    RectTransform rect;//被拖拽
    [SerializeField]
    RectTransform canvasrect;//画布的
    int btnNum;
    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    /// <summary>
    /// 用来缓存格子
    /// </summary>
    List<BagSlotUI> allSlots = new List<BagSlotUI>();

    float maxSlouCount;
    int lastindex = -1;
    float itemWidth = 140; // 格子宽度
    [SerializeField] int columnCount = 5;    // 固定5列
    int itemHight = 130;
    [SerializeField] RectTransform viw;
    [SerializeField] RectTransform content;
    [SerializeField] ScrollRect rectshviw;
    void Awake()
    {
        // if (BagManager.Instance != null)
        // {
        //     BagManager.Instance.OnBagChanged += RefreshAllSlotsList;
        // }
        // else
        // {
        //     Debug.LogError("BagManager 实例不存在，请检查场景里有没有挂载 BagManager 脚本！");
        // }
    }
    void OnEnable()
    {
        if (BagManager.Instance != null)
        {
            //直接不刷新UI数据了，导致UI显示失误-->也有可能是别的地方有问题，待排查
            //BagManager.Instance.OnBagChanged -= RefreshAllSlotsList;
            BagManager.Instance.OnBagChanged += RefreshAllSlotsList;
            RefreshAllSlotsList(); // 关键：重新打开背包时主动拉一次最新数据
        }
    }
    //如果在disable的时候取消订阅的方法，会导致不刷新或者是刷新不及时，直接用destroy只有注销时在解除订阅事件
    //但是又会导致订阅多个事件从而出现异常
    void OnDisable()
    {
        if (BagManager.Instance != null)
        {
            BagManager.Instance.OnBagChanged -= RefreshAllSlotsList;
        }
    }
    // void OnDestroy()
    // {
    //     if (BagManager.Instance != null)
    //     {
    //         BagManager.Instance.OnBagChanged -= RefreshAllSlotsList;
    //     }
    // }
    void Start()
    {
        InstantListSlou();
        //InstantSlotFab();
        //RefreshAllSlots();
        //最小值就是屏幕长/宽 + 物体长/宽的一般
        minX = canvasrect.rect.xMin + rect.rect.width / 2;
        minY = canvasrect.rect.yMin + rect.rect.height / 2;
        maxX = canvasrect.rect.xMax - rect.rect.width / 2;
        maxY = canvasrect.rect.yMax - rect.rect.height / 2;
        addbtn.onClick.AddListener(AddBtn);
        remBtn.onClick.AddListener(RemBtn);
    }
    #region 测试按钮
    void AddBtn()
    {
        BagData testItem = new BagData();
        testItem.Id = UnityEngine.Random.Range(16, 26);
        testItem.Number = UnityEngine.Random.Range(1, 10);
        BagManager.Instance.AddItem(testItem);
    }
    void RemBtn()
    {
        // 1. 越界拦截
        if (btnNum < 0 || btnNum >= BagManager.Instance.bagDatas.Count)
        {
            return;
        }

        // 2. 取数据
        BagData targetItem = BagManager.Instance.bagDatas[btnNum];

        // 3. 判空拦截
        if (targetItem == null)
        {
            return;
        }

        // 4. 执行删除
        BagManager.Instance.RemItem(targetItem);
    }
    #endregion

    //初始化列表（1.计算当前最多能显示几个格子  2.实例化固定数量的格子  3.监听滑动事件  4.初始刷新）
    //初始刷新（1.获取数据  2.根据数量动态撑开content的高度  3.重置索引，确保必定被刷新到  4.更新可见格子（内部的数据））
    //滑动触发的事件
    //触发的事件 更新可见区域格子（1.计算当前最上面是第几个数据  2.除法取余得出滑出了几行  3.防抖：起点没变就不刷新  4.循环更新固定格子（1.纠正物理位置  2.更新数据  3.超出数据范围变空数据隐藏））
    void InstantListSlou()
    {
        maxSlouCount = 25;
        for (int i = 0; i < maxSlouCount; i++)
        {
            int j = i;
            GameObject fab = Instantiate(slotfba, slotparent);
            BagSlotUI slotUI = fab.GetComponent<BagSlotUI>();
            fab.GetComponent<Button>().onClick.AddListener(() => EnterServer(j));
            fab.SetActive(true);
            allSlots.Add(slotUI);
        }
        rectshviw.onValueChanged.AddListener(OnScrollChanged);
        RefreshAllSlotsList();
    }
    void RefreshAllSlotsList()
    {
        var datas = BagManager.Instance.bagDatas;
        print("背包物品数量：" + datas.Count);
        // 计算总行数
        int totalRows = Mathf.CeilToInt((float)datas.Count / 5);

        // 计算总宽度（5列）和总高度（行数），留点边距
        float totalWidth = 5 * itemWidth;
        float totalHeight = totalRows * itemHight;

        // 给 Content 设定尺寸
        content.sizeDelta = new Vector2(totalWidth, totalHeight);

        lastindex = -1;
        print("bagui刷新方法获取的datas" + datas);
        UpdateVisibleSlots(datas);
    }
    void OnScrollChanged(Vector2 pos)
    {
        var datas = BagManager.Instance.bagDatas;
        UpdateVisibleSlots(datas);
    }
    void UpdateVisibleSlots(List<BagData> datas)
    {
        if (datas == null) return;
        //couY 是 Content 的滑动距离。除以格子高度 itemHight，向下取整 (FloorToInt)，就算出了当前屏幕最上面那一行是第几行。
        //maxrow 是总共有多少行（总数据量 / 5列，向上取整）。
        //Clamp 是个保险，防止你滑得太快或者拉出边界，导致索引越界。
        //最后，toprowindex * 5 算出了当前最左上角那个格子，对应的是背包数据里的第几个（这就是 startindex）
        float couY = content.anchoredPosition.y;
        int toprowindex = Mathf.FloorToInt(couY / itemHight);
        int maxrow = Mathf.Max(0, Mathf.CeilToInt((float)datas.Count / columnCount));
        toprowindex = Mathf.Clamp(toprowindex, 0, maxrow);

        int startindex = toprowindex * columnCount;
        //防抖 省性能  没有滑动一整行就不刷新
        if (startindex == lastindex) return;
        lastindex = startindex;

        for (int i = 0; i < allSlots.Count; i++)
        {
            //算出当前这个物理格子，应该承载哪个数据的索引
            int dataindex = startindex + i;
            //算出行
            int row = dataindex / columnCount;
            //算出列
            int col = dataindex % columnCount;
            //偏移
            float x = col * itemWidth;
            float y = -row * itemHight;
            allSlots[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);

            //赛数据到UI显示
            if (dataindex < datas.Count)
            {
                Debug.Log($"格子 {i} 正在尝试渲染：{datas[dataindex].Id} 数量:{datas[dataindex].Number} 名字{datas[dataindex].Name}");
                allSlots[i].UpdateSlotUI(datas[dataindex]);
            }
            else
            {
                allSlots[i].UpdateSlotUI(null);
            }
        }
    }

    void EnterServer(int num)
    {
        btnNum = num;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        Vector3 newpos = rect.anchoredPosition + eventData.delta;
        newpos.x = Mathf.Clamp(newpos.x, minX, maxX);
        newpos.y = Mathf.Clamp(newpos.y, minY, maxY);
        rect.anchoredPosition = newpos;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
    }
}
