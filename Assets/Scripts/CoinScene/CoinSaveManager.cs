using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CoinSaveManager : MonoBehaviour
{
    public static CoinSaveManager Instance { get; set; }
    private string saveFolderPath;
    public string CurrentSavePath { get; private set; } // 记录当前正在玩的存档路径
    List<string> savelist = new List<string>();
    SavaToJsonList savaToJsonList = new SavaToJsonList();
    public event Action OnSaveData;
    public void Notfresll()
    {
        OnSaveData?.Invoke();
    }
    public void Awake()
    {
        Instance = this;
        saveFolderPath = Path.Combine(Application.persistentDataPath, "SaveData");

        // 确保存档文件夹存在，否则第一次扫描会报错
        if (!Directory.Exists(saveFolderPath))
        {
            Directory.CreateDirectory(saveFolderPath);
        }
    }
    public List<string> GetSaveDatas()
    {
        if (!Directory.Exists(saveFolderPath))
            Directory.CreateDirectory(saveFolderPath);

        string[] files = Directory.GetFiles(saveFolderPath, "coinTextScript_*.txt");
        //Notfresll();
        return new List<string>(files);
    }
    public string AddNewSaveData()
    {
        // 依次检查槽位 1、2、3
        // 删除存档在进行保存时，会因为找不到路径而报错，应该在删除存档的时候就退出程序并打开新游戏或者存档界面

        for (int slot = 1; slot <= 3; slot++)
        {
            string fileName = $"coinTextScript_{slot}.txt";
            string fullPath = Path.Combine(saveFolderPath, fileName);

            // 找到第一个不存在的槽位
            if (!File.Exists(fullPath))
            {
                SavaToJsonList newData = new SavaToJsonList
                {
                    knightCoinText = 0,
                    wizzardCoinText = 0,
                    saveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                };

                string json = JsonUtility.ToJson(newData, true);
                File.WriteAllText(fullPath, json);

                CurrentSavePath = fullPath; // 设为当前激活存档
                Debug.Log($"创建新存档成功：{fileName}");
                Notfresll();
                return fullPath;
            }
        }
        Notfresll();
        // 1、2、3 都存在，说明满了
        //Debug.Log("存档已满（最多3个），请先删除一个存档！");
        return null;
    }
    public SavaToJsonList LoadSaveData(string num)
    {
        //string fullPath = Path.Combine(saveFolderPath, num);
        CurrentSavePath = num;
        var red = File.ReadAllText(CurrentSavePath);
        var josndata = JsonUtility.FromJson<SavaToJsonList>(red);
        return josndata;
    }
    public void SaveData(SavaToJsonList data)
    {
        //会进行覆盖原来的数据

        if (CurrentSavePath == null)
        {
            return;
        }
        string js = JsonUtility.ToJson(data, true);
        File.WriteAllText(CurrentSavePath, js);
    }
    public void DeletSaveData()
    {
        if (CurrentSavePath == null)
        {
            return;
        }
        File.Delete(CurrentSavePath);
        CurrentSavePath = null;
        Notfresll();
    }
}
