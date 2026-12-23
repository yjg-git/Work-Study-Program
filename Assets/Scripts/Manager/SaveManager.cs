using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Accessibility;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    public AccountData currentSaveData { get; private set; }
    private string currentAccountName;

    private void Awake()
    {
        // 如果场景里已经有了一个实例，并且不是自己，就把自己（多出来的）销毁掉
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        //切换场景时不要销毁
        DontDestroyOnLoad(gameObject);
        currentSaveData = new AccountData();
    }
    /// <summary>
    /// 获取路径
    /// </summary>
    /// <param name="accountName"></param>
    /// <returns></returns>
    private string GetSavePath(string accountName)
    {
        return Path.Combine(Application.persistentDataPath, $"SaveData_{accountName}.json");
    }

    /// <summary>
    /// 保存json数据
    /// </summary>
    public void SaveGame()
    {
        if (string.IsNullOrEmpty(currentAccountName))
        {
            Debug.LogWarning("没有登录账号，无法保存！");
            return;
        }

        // 从各管理器收集最新数据，更新到 currentSaveData 里
        currentSaveData.audioData = AudioManager.Instance.data;
        currentSaveData.playerData = PlayerManager.Instance.PlayerData;
        currentSaveData.bagData = BagManager.Instance.bagDatas;
        currentSaveData.rankingDatas = RankingManager.Instance.rankdata;
        currentSaveData.emailData = EmailManager.Instance.emailDatas;

        string path = GetSavePath(currentAccountName);
        string json = JsonUtility.ToJson(currentSaveData, true);
        File.WriteAllText(path, json);
        Debug.Log($"<color=green>账号 {currentAccountName} 游戏已保存！</color>");
    }
    /// <summary>
    /// 分发应用数据
    /// </summary>
    private void ApplyDataToManagers()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.data = currentSaveData.audioData;
            AudioManager.Instance.ApplyAudio();
        }

        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.PlayerData = currentSaveData.playerData;
            PlayerManager.Instance.NotifyDataChanged();
        }

        if (BagManager.Instance != null)
        {
            BagManager.Instance.bagDatas = currentSaveData.bagData;
            BagManager.Instance.NotifyDataChanged();
        }
        if (RankingManager.Instance != null)
        {
            RankingManager.Instance.rankdata = currentSaveData.rankingDatas;
            RankingManager.Instance.NotifyDataChanged();
        }
        if (EmailManager.Instance != null)
        {
            if (currentSaveData.emailData == null)
            {
                currentSaveData.emailData = new List<EmailData>();
            }

            EmailManager.Instance.emailDatas = currentSaveData.emailData;

            // 关键：读档/切账号后重建邮件动态红点
            EmailManager.Instance.RebuildEmailRedDots();

            EmailManager.Instance.NotifyDataChanged();
        }
    }
    /// <summary>
    /// 校验账号
    /// </summary>
    /// <param name="account">账号</param>
    /// <param name="Password">密码</param>
    /// <returns></returns>
    public bool LoginAccPass(string account, string Password)
    {
        if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(Password)) return false;

        string path = GetSavePath(account);

        // 1. 检查账号文件是否存在
        if (!File.Exists(path))
        {
            Debug.Log("账号不存在，请先去注册！");
            return false;
        }

        // 2. 读取该账号的数据
        string json = File.ReadAllText(path);
        AccountData loadedData = JsonUtility.FromJson<AccountData>(json);

        // 3. 验证密码
        if (loadedData.playerData.password != Password)
        {
            Debug.Log("密码错误！");
            return false;
        }

        // 4. 登录成功！保存当前状态，并分发数据
        currentAccountName = account;
        currentSaveData = loadedData;
        Debug.Log($"<color=cyan>账号 {account} 登录成功，读取存档！</color>");

        ApplyDataToManagers(); // 把数据分发给音频和玩家管理器
        return true;
    }
    /// <summary>
    /// 创建账号
    /// </summary>
    /// <param name="account">账号</param>
    /// <param name="Password">密码</param>
    /// <returns></returns>
    public bool CreateAccount(string account, string Password)
    {
        if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(Password))
        {
            Debug.Log("账号或密码不能为空");
            return false;
        }

        string path = GetSavePath(account);

        // 检查该账号文件是否已存在
        if (File.Exists(path))
        {
            Debug.Log("该账号已存在，请直接登录！");
            return false;
        }

        // 创建全新数据
        AccountData newData = new AccountData();
        newData.playerData.accountName = account;
        newData.playerData.password = Password;
        newData.playerData.accountName = "新玩家_" + account; // 默认游戏昵称

        // 写入文件
        string json = JsonUtility.ToJson(newData, true);
        File.WriteAllText(path, json);
        Debug.Log($"<color=green>账号 {account} 注册成功！</color>");
        return true;
    }
}
