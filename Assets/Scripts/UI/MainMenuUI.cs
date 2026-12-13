using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("°´Å¥")]
    [SerializeField] private Button bagBtn;
    [SerializeField] private Button emailBtn;
    [SerializeField] private Button setBtn;
    [SerializeField] private Button closeBtn;
    [SerializeField] Button rankingBtn;
    private Button startBtn;

    Text nameTest;
    Text lvName;
    Text hpText;
    Text expText;

    Button addexpBtn;
    Button addnameBtn;
    Button addhpBtn;

    string[] head = { "ÕÅ", "Àî", "°Ø", "Îâ", "ÖÜ", "»Æ", "Íõ", "·É" };
    string[] tail = { "ÍÛ", "ÉÏ¹Ù", "ÐÇ", "¿ò", "ËÞ", "ÀÉ", "éª", "ÓÂ" };
    string[] middle = { "°×", "Å·Ñô", "³Â", "»Ô", "ç÷", "¸ê", "¸ð", "ÃÎ" };

    void Start()
    {
        AutoFindUI();
        BindEvents();
        RefreshUI();
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.OnPlayerDataChanged += RefreshUI;
        }
    }

    private void OnDestroy()
    {
        // ÒÆ³ýÊÂ¼þ¼àÌý
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.OnPlayerDataChanged -= RefreshUI;
        }
    }

    private void RefreshUI()
    {
        if (PlayerManager.Instance == null) return;
        var data = PlayerManager.Instance.PlayerData;

        if (nameTest != null) nameTest.text = $"Ãû×Ö: {data.accountName}";
        if (lvName != null) lvName.text = $"µÈ¼¶: {data.LV}";
        if (hpText != null) hpText.text = $"ÑªÁ¿: {data.HP}";
        if (expText != null) expText.text = $"¾­Ñé: {data.Exp}";
    }

    private void AutoFindUI()
    {
        if (bagBtn == null) bagBtn = FindUI<Button>("BagBtn");
        if (emailBtn == null) emailBtn = FindUI<Button>("EmailBtn");
        if (setBtn == null) setBtn = FindUI<Button>("SetBtn");
        if (startBtn == null)
        {
            startBtn = FindUI<Button>("StartBtn");
        }
        if (closeBtn == null) closeBtn = FindUI<Button>("CloseBtn");
        if (nameTest == null)
        {
            nameTest = FindUI<Text>("PlayName");
        }
        if (lvName == null)
        {
            lvName = FindUI<Text>("LvText");
        }
        if (hpText == null)
        {
            hpText = FindUI<Text>("HPText");
        }
        if (expText == null)
        {
            expText = FindUI<Text>("ExpText");
        }
        if (addexpBtn == null)
        {
            addexpBtn = FindUI<Button>("AddExpBtn");
        }
        if (addnameBtn == null)
        {
            addnameBtn = FindUI<Button>("AddNameBtn");
        }
        if (addhpBtn == null)
        {
            addhpBtn = FindUI<Button>("AddHpBtn");
        }
        if (rankingBtn == null) { rankingBtn = FindUI<Button>("LeaderboardBtn"); }
    }

    public T FindUI<T>(string name) where T : Component
    {
        Transform[] all = GetComponentsInChildren<Transform>(true);
        foreach (var t in all)
        {
            if (t.name == name) return t.GetComponent<T>();
        }
        return null;
    }

    private void BindEvents()
    {
        if (bagBtn != null)
        {
            bagBtn.onClick.AddListener(() => UIManager.Instance.OpenPanel("BagPanel"));
        }
        if (emailBtn != null) emailBtn.onClick.AddListener(() => UIManager.Instance.OpenPanel("EmailPanel"));
        if (setBtn != null) setBtn.onClick.AddListener(() => UIManager.Instance.OpenPanel("SetPanel"));
        if (startBtn != null)
        {
            startBtn.onClick.AddListener(() => SceneManager.LoadScene("3DGameScene"));
        }
        if (closeBtn != null) closeBtn.onClick.AddListener(() => UIManager.Instance.ClosePanelEdit(gameObject));
        if (addexpBtn != null)
        {
            addexpBtn.onClick.AddListener(() => PlayerManager.Instance.AddExp(20));
        }
        if (addhpBtn != null)
        {
            addhpBtn.onClick.AddListener(() => PlayerManager.Instance.TakeDamage(10));
        }
        if (addnameBtn != null)
        {
            addnameBtn.onClick.AddListener(() => PlayerManager.Instance.SetName(RandomName()));
        }
        if (rankingBtn != null)
        {
            rankingBtn.onClick.AddListener(() => UIManager.Instance.OpenPanel("RankingPanel"));
        }
    }

    /// <summary>
    /// Ëæ»úÃû×Ö
    /// </summary>
    /// <returns></returns>
    string RandomName()
    {
        string Name = null;
        string m = middle[Random.Range(0, middle.Length)];
        string h = head[Random.Range(0, head.Length)];
        string t = tail[Random.Range(0, tail.Length)];
        return Name = h + m + t;
    }
}
