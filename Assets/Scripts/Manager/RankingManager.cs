using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.Video;
using System.Linq;

public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance { get; set; }
    public event Action OnRankChanged;
    public List<RankingData> rankdata;
    SpriteAtlas sprite;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        sprite = Resources.Load<SpriteAtlas>("PictureCollection/BagSpriteAtlas");
        rankdata = new List<RankingData>();
    }
    public void NotifyDataChanged()
    {
        OnRankChanged?.Invoke();
    }
    public void AddItemPlayer(RankingData datas)
    {
        rankdata.Add(datas);
        NotifyDataChanged();
    }
    public void RemItemPlayer(RankingData datas)
    {
        rankdata.Remove(datas);
        NotifyDataChanged();
    }
    public Sprite GetSprites(int num)
    {
        return sprite.GetSprite("Bag_" + num);
    }
    /// <summary>
    /// 获取排序后的list列表并返出去
    /// </summary>
    /// <returns></returns>
    public List<RankingData> GetSortedRankData()
    {
        List<RankingData> newdata = new List<RankingData>(rankdata);
        //newdata.Sort((a, b) => b.lv.CompareTo(a.lv));
        return newdata.OrderByDescending(a => a.lv).ThenByDescending(a => a.id).ToList();
    }
}
