using System;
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
    [SerializeField] private Button shoopingBtn;
    [SerializeField] private Button treasureChestBtn;
    [SerializeField] private Button firstPurchaseGiftPackBtn;
    [SerializeField] private Button benefitsBtn;
    [SerializeField] private Button questsBtn;
    [SerializeField] private Button collectionBtn;
    [SerializeField] private Button friendsBtn;
    [SerializeField] private Button guildBtn;
    [SerializeField] private Button mountsBtn;
    [SerializeField] private Button outfitsBtn;
    [SerializeField] private Button guideBtn;
    [SerializeField] private Button skillBtn;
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

        if (shoopingBtn == null) { shoopingBtn = FindUI<Button>("ShoopingBtn"); }
        if (treasureChestBtn == null) { treasureChestBtn = FindUI<Button>("TreasureChestBtn"); }
        if (firstPurchaseGiftPackBtn == null) { firstPurchaseGiftPackBtn = FindUI<Button>("FirstPurchaseGiftPackBtn"); }
        if (benefitsBtn == null) { benefitsBtn = FindUI<Button>("BenefitsBtn"); }
        if (questsBtn == null) { questsBtn = FindUI<Button>("QuestsBtn"); }
        if (collectionBtn == null) { collectionBtn = FindUI<Button>("CollectionBtn"); }
        if (friendsBtn == null) { friendsBtn = FindUI<Button>("FriendsBtn"); }
        if (guildBtn == null) { guildBtn = FindUI<Button>("GuildBtn"); }
        if (mountsBtn == null) { mountsBtn = FindUI<Button>("MountsBtn"); }
        if (outfitsBtn == null) { outfitsBtn = FindUI<Button>("OutfitsBtn"); }
        if (guideBtn == null) { guideBtn = FindUI<Button>("GuideBtn"); }
        if (skillBtn == null) { skillBtn = FindUI<Button>("SkillBtn"); }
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
            bagBtn.onClick.AddListener(() => { UIManager.Instance.OpenPanel("BagPanel"); RedDotManager.Instance.ClearNode(RedDotManager.MAIN_BAG); });

        }
        if (emailBtn != null) emailBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.OpenPanel("EmailPanel");
        });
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
            rankingBtn.onClick.AddListener(() => { UIManager.Instance.OpenPanel("RankingPanel"); RedDotManager.Instance.ClearNode(RedDotManager.MAIN_RANKING); });
        }


        if (shoopingBtn != null)
        {
            shoopingBtn.onClick.AddListener(() => { });
        }
        if (treasureChestBtn != null)
        {
            treasureChestBtn.onClick.AddListener(() => { });
        }
        if (firstPurchaseGiftPackBtn != null)
        {
            firstPurchaseGiftPackBtn.onClick.AddListener(() => { RedDotManager.Instance.ClearNode(RedDotManager.MAIN_FIRSTPURCHASEGIFTPACK); });
        }
        if (benefitsBtn != null)
        {
            benefitsBtn.onClick.AddListener(() => { RedDotManager.Instance.ClearNode(RedDotManager.MAIN_BENEFITS); });
        }
        if (questsBtn != null)
        {
            questsBtn.onClick.AddListener(() => { });
        }
        if (collectionBtn != null)
        {
            collectionBtn.onClick.AddListener(() => { });
        }
        if (friendsBtn != null)
        {
            friendsBtn.onClick.AddListener(() => { UIManager.Instance.OpenPanel("ChatPanel"); RedDotManager.Instance.ClearNode(RedDotManager.MAIN_FRIEND); });
        }
        if (guildBtn != null)
        {
            guildBtn.onClick.AddListener(() => { });
        }
        if (mountsBtn != null)
        {
            mountsBtn.onClick.AddListener(() => { });
        }
        if (outfitsBtn != null)
        {
            outfitsBtn.onClick.AddListener(() => { });
        }
        if (guideBtn != null)
        {
            guideBtn.onClick.AddListener(() => { RedDotManager.Instance.ClearNode(RedDotManager.MAIN_GUIDE); });
        }
        if (skillBtn != null)
        {
            skillBtn.onClick.AddListener(() => { });
        }
    }

    /// <summary>
    /// ????
    /// </summary>
    /// <returns></returns>
    string RandomName()
    {
        string Name = null;
        string m = middle[UnityEngine.Random.Range(0, middle.Length)];
        string h = head[UnityEngine.Random.Range(0, head.Length)];
        string t = tail[UnityEngine.Random.Range(0, tail.Length)];
        return Name = h + m + t;
    }
}
