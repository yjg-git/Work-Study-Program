using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.U2D;

public class BagManager : MonoBehaviour
{
    public static BagManager Instance { get; set; }
    SpriteAtlas bagatlas;
    //格子里物品叠加最大数
    int maxSlot = 5;
    [SerializeField]
    public RectTransform tooltilp;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        bagatlas = Resources.Load<SpriteAtlas>("PictureCollection/BagSpriteAtlas");
        // if (bagDatas == null)
        // {
        //     bagDatas = new List<BagData>();
        // }
    }
    public List<BagData> bagDatas;
    /// <summary>
    /// 数据变动用于通知
    /// </summary>
    public event Action OnBagChanged;
    public void NotifyDataChanged()
    {
        OnBagChanged?.Invoke();
    }
    /// <summary>
    /// 添加物品
    /// </summary>
    /// <param name="newItem">新物品</param>
    public void AddItem(BagData newItem)
    {
        if (newItem == null || newItem.Number <= 0) return;
        if (bagDatas == null) bagDatas = new List<BagData>();

        // 清理可能混入的空数据，防止 LINQ 空引用
        bagDatas.RemoveAll(a => a == null);

        //linq查询传入的物品在背包数据里有无，有的话就累加（一直到最大叠加数量然后新开格子），没有加新开格子存储显示
        var existingItem = bagDatas.FirstOrDefault(a => a.Id == newItem.Id && a.Number < maxSlot);
        if (existingItem != null)
        {
            //如果格子物品大于最大叠加数的话，就新开一个格子存数据
            //如果没有就累加数量
            if (newItem.Number > maxSlot - existingItem.Number)
            {
                print("获取的数量大于格子最大叠加数量了" + newItem.Number);
                int shengyu = maxSlot - existingItem.Number;
                existingItem.Number = maxSlot;
                newItem.Number = newItem.Number - shengyu;
                AddItem(newItem);
            }
            else if (newItem.Number <= maxSlot - existingItem.Number)
            {
                existingItem.Number += newItem.Number;
                print("获取的数量小于格子最大叠加数量，直接叠加");
            }
        }
        else
        {
            if (newItem.Number > maxSlot)
            {
                print("获取的新格子数量大于格子最大叠加数量了");
                BagData fullSlot = new BagData();
                fullSlot.Id = newItem.Id;
                fullSlot.Name = newItem.Name;
                fullSlot.Counter = newItem.Counter;
                fullSlot.Lv = newItem.Lv;
                fullSlot.Refined = newItem.Refined;
                fullSlot.Number = maxSlot;

                bagDatas.Add(fullSlot);

                newItem.Number = newItem.Number - maxSlot;
                AddItem(newItem);
            }
            else
            {
                bagDatas.Add(newItem);
            }
        }
        NotifyDataChanged();
    }
    /// <summary>
    /// 删除物品
    /// </summary>
    /// <param name="remItem">要删除的物品</param>
    public void RemItem(BagData remItem)
    {
        if (remItem == null) return;
        bagDatas.Remove(remItem);
        NotifyDataChanged();
    }
    public Sprite GetItemSprite(int id)
    {
        if (bagatlas == null) return null;

        return bagatlas.GetSprite("Bag_" + id);
    }
    public void SwapItem(BagData itemA, BagData itemB)
    {
        //加判断防止itemA以及itemB全部等于null的时候把空数据加入bagdatas
        if (itemA == null)
        {
            return;
        }
        if (bagDatas == null) return;
        print("拖拽按钮的第一个参数itemA：" + itemA);
        //获取真实索引
        int targetindex = bagDatas.IndexOf(itemA);
        int endindex = bagDatas.IndexOf(itemB);
        //要被拖拽到的格子是否为空，不为空就进行交换 为空就删除拖拽的格子数据并添加到末尾
        if (itemB != null)
        {
            BagData temp = bagDatas[targetindex];
            bagDatas[targetindex] = bagDatas[endindex];
            bagDatas[endindex] = temp;
        }
        if (itemB == null)
        {
            bagDatas.Remove(itemA);
            bagDatas.Add(itemA);
        }
        //刷新UI数据
        NotifyDataChanged();
    }
}
