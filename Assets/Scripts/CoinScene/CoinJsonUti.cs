using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class CoinJsonUti : MonoBehaviour
{
    //按 对应的人物增加按钮对应的文本增加  存储到json中 能够存读
    [SerializeField] Button knightBtn;
    [SerializeField] Button wizzardBtn;
    [SerializeField] Text knightText;
    [SerializeField] Text wizzardText;
    [SerializeField] Button saveExitBtn;
    [SerializeField] Button deletBtn;
    [SerializeField] GameObject cundangFab;
    [SerializeField] Transform parent;
    int knig;
    int wiz;
    SavaToJsonList savaToJsonList = new SavaToJsonList();
    string path;
    void Awake()
    {
        //初始化脚本的时候，如果没有json文档就创建一个默认的json并读取
        //将所有的存档可视化在UI上，选中可以选择删除存档，并比较最近时间的存档读取  最多只能存3个，多余的提示需要删除一个存档

        path = Path.Combine(Application.persistentDataPath, $"CoinTextScript{System.DateTime.Now:yyyy.dd.M HH-mm-ss}.txt");

        savaToJsonList.knightCoinText = 0;
        savaToJsonList.wizzardCoinText = 0;

        if (!File.Exists(path))
        {
            var knigdata = JsonUtility.ToJson(savaToJsonList);
            File.WriteAllText(path, knigdata);
        }

        var json = File.ReadAllText(path);
        var startdata = JsonUtility.FromJson<SavaToJsonList>(json);

        knig = startdata.knightCoinText;
        wiz = startdata.wizzardCoinText;

        knightText.text = startdata.knightCoinText.ToString();
        wizzardText.text = startdata.wizzardCoinText.ToString();

    }
    void Start()
    {
        InstanceFab();
        knightBtn.onClick.AddListener(AddknightCoin);
        wizzardBtn.onClick.AddListener(AddwizzardCoin);
        saveExitBtn.onClick.AddListener(SaveExitJson);
        deletBtn.onClick.AddListener(DeletJson);
    }

    void InstanceFab()
    {
        for (int i = 0; i < 3; i++)
        {
            int j = i;
            GameObject ga = Instantiate(cundangFab, parent);
            ga.SetActive(true);
            ga.name = "存档" + i;
            ga.GetComponentInChildren<Text>().text = "存档" + i;
            ga.GetComponent<Button>().onClick.AddListener(() => EvetBtn(j));
        }
    }
    void EvetBtn(int i)
    {
        switch (i)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                break;
            default:
                return;
        }
    }
    void AddknightCoin()
    {
        knig++;
        knightText.text = knig.ToString();
    }
    void AddwizzardCoin()
    {
        wiz++;
        wizzardText.text = wiz.ToString();

    }
    void SaveExitJson()
    {
        NotResfall();
    }
    void NotResfall()
    {
        savaToJsonList.knightCoinText = knig;
        savaToJsonList.wizzardCoinText = wiz;
        var knigdata = JsonUtility.ToJson(savaToJsonList);
        File.WriteAllText(path, knigdata);
    }
    void DeletJson()
    {
        File.Delete(path);
        knig = 0;
        knightText.text = knig.ToString();
        wiz = 0;
        wizzardText.text = wiz.ToString();
    }
}
[Serializable]
public class SavaToJsonList
{
    public int knightCoinText;
    public int wizzardCoinText;
}
