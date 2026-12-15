using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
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
    [SerializeField] Button newGame;
    [SerializeField] GameObject panel;
    [SerializeField] Text tilp;
    int knig;
    int wiz;
    SavaToJsonList savaToJsonList = new SavaToJsonList();
    List<string> str = new List<string>();

    void Awake()
    {
        //初始化脚本的时候，如果没有json文档就创建一个默认的json并读取
        //将所有的存档可视化在UI上，选中可以选择删除存档，并比较最近时间的存档读取  最多只能存3个，多余的提示需要删除一个存档

        // path = Path.Combine(Application.persistentDataPath, "SaveData\\CoinTextScript_1.txt");

        // savaToJsonList.knightCoinText = 0;
        // savaToJsonList.wizzardCoinText = 0;

        // if (!File.Exists(path))
        // {
        //     var knigdata = JsonUtility.ToJson(savaToJsonList);
        //     File.WriteAllText(path, knigdata);
        // }

        // var json = File.ReadAllText(path);
        // var startdata = JsonUtility.FromJson<SavaToJsonList>(json);

        // knig = startdata.knightCoinText;
        // wiz = startdata.wizzardCoinText;

        // knightText.text = startdata.knightCoinText.ToString();
        // wizzardText.text = startdata.wizzardCoinText.ToString();

        tilp.gameObject.SetActive(false);

    }
    void Resllf()
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }

        str = CoinSaveManager.Instance.GetSaveDatas();
        if (str.Count == 0)
        {
            return;
        }
        GameObject ga = null;
        for (int i = 0; i < str.Count; i++)
        {
            int j = i;
            ga = Instantiate(cundangFab, parent);
            ga.SetActive(true);
            ga.name = "存档" + i;
            string cundangtext = Path.GetFileNameWithoutExtension(str[i]);
            string[] dange = cundangtext.Split("_");

            ga.GetComponentInChildren<Text>().text = "存档：" + Path.GetFileNameWithoutExtension(dange[1]);
            ga.GetComponent<Button>().onClick.AddListener(() => EvetBtn(j, str[j]));
        }
    }
    void Start()
    {
        CoinSaveManager.Instance.OnSaveData += Resllf;
        Resllf();
        knightBtn.onClick.AddListener(AddknightCoin);
        wizzardBtn.onClick.AddListener(AddwizzardCoin);
        saveExitBtn.onClick.AddListener(SaveExitJson);
        deletBtn.onClick.AddListener(DeletJson);
        newGame.onClick.AddListener(NewGames);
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
        panel.SetActive(true);
        savaToJsonList.knightCoinText = knig;
        savaToJsonList.wizzardCoinText = wiz;
        savaToJsonList.saveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        CoinSaveManager.Instance.SaveData(savaToJsonList);
    }
    void DeletJson()
    {
        panel.SetActive(true);

        knig = 0;
        knightText.text = knig.ToString();
        wiz = 0;
        wizzardText.text = wiz.ToString();
        CoinSaveManager.Instance.DeletSaveData();
    }
    void NewGames()
    {
        if (CoinSaveManager.Instance.AddNewSaveData() == null)
        {
            panel.SetActive(true);
            tilp.gameObject.SetActive(true);
            tilp.text = "最多只能创建3个存档，如果想要创建新存档就需要删除一个呢！";
            StartCoroutine(ISetActiveTextTilp(1));
        }
        else
        {
            knig = 0;
            knightText.text = knig.ToString();
            wiz = 0;
            wizzardText.text = wiz.ToString();
            panel.SetActive(false);
        }

    }
    IEnumerator ISetActiveTextTilp(int time)
    {
        while (time >= 0)
        {
            print(time);
            time--;
            yield return new WaitForSecondsRealtime(1);
        }
        if (time <= 0)
        {
            tilp.gameObject.SetActive(false);
        }
    }
    void EvetBtn(int i, string s)
    {

        switch (i)
        {
            case 0:
                panel.SetActive(false);
                loadListData(s);
                break;
            case 1:
                panel.SetActive(false);
                loadListData(s);
                break;
            case 2:
                panel.SetActive(false);
                loadListData(s);
                break;
            default:
                return;
        }
    }
    void loadListData(string path)
    {
        print(path);
        SavaToJsonList sa = new SavaToJsonList();
        sa = CoinSaveManager.Instance.LoadSaveData(path);
        knightText.text = sa.knightCoinText.ToString();
        knig = sa.knightCoinText;
        wizzardText.text = sa.wizzardCoinText.ToString();
        wiz = sa.wizzardCoinText;
    }
}
[Serializable]
public class SavaToJsonList
{
    public int knightCoinText;
    public int wizzardCoinText;
    public string saveTime;
}
