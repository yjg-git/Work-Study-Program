using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

public class RankPlayerUI : MonoBehaviour
{
    [Header("引用应用的物体")]
    [SerializeField] Image icon;
    [SerializeField] Text nametext;
    [SerializeField] Text lvtext;
    [SerializeField] Text rankingtext;
    private RankingData currentData;
    void Awake()
    {
        transform.GetComponent<Button>().onClick.AddListener(RankPlayerBtn);
    }

    private void RankPlayerBtn()
    {
        if (currentData != null)
        {
            RankingManager.Instance.RemItemPlayer(currentData);
        }
    }

    public void UpdataItemCounter(RankingData rankitem, int rannum)
    {
        if (rankitem == null)
        {
            transform.gameObject.SetActive(false);
            currentData = null;
            return;
        }
        if (rannum <= 3)
        {
            transform.GetComponent<Image>().enabled = true;
            print(transform.GetComponent<Image>().name);
        }
        else
        {
            transform.GetComponent<Image>().enabled = false;
        }

        currentData = rankitem;
        transform.gameObject.SetActive(true);
        nametext.text = rankitem.name;
        lvtext.text = "等级：" + rankitem.lv;
        rankingtext.text = "排名：" + rannum + "/战力：" + rankitem.id;
        icon.sprite = RankingManager.Instance.GetSprites(rankitem.ID);
    }
}
