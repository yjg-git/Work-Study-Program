using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("拖拽绑定")]
    [SerializeField] private Button closeBtn;
    [SerializeField] private Slider audioAdjust;
    [SerializeField] private Toggle isPlay;
    [SerializeField] private Dropdown audioSwitch;

    [Header("左侧按钮列表")]
    public Toggle[] menuToggles;
    [Header("右侧面板列表")]
    public GameObject[] contentPanels;

    void Start()
    {
        AutoFindUI();
        InitUIState();
        BindEvents();
        InitTabController();
    }

    private void AutoFindUI()
    {
        if (closeBtn == null) closeBtn = FindUI<Button>("CloseBtn");
        if (audioAdjust == null) audioAdjust = FindUI<Slider>("AudioAdjust");
        if (isPlay == null) isPlay = FindUI<Toggle>("IsPlay");
        if (audioSwitch == null) audioSwitch = FindUI<Dropdown>("AudioSwitch");
    }

    private T FindUI<T>(string name) where T : Component
    {
        Transform[] all = GetComponentsInChildren<Transform>(true);
        foreach (var t in all)
        {
            if (t.name == name) return t.GetComponent<T>();
        }
        return null;
    }

    // 从 AudioManager 读取当前数据并同步到 UI
    private void InitUIState()
    {
        if (AudioManager.Instance == null) return;
        var data = AudioManager.Instance.data;

        if (audioAdjust != null) audioAdjust.SetValueWithoutNotify(data.volume);
        if (isPlay != null) isPlay.SetIsOnWithoutNotify(!data.isMute);
        if (audioSwitch != null) audioSwitch.SetValueWithoutNotify(data.songIndex);
    }

    private void BindEvents()
    {
        if (closeBtn != null) closeBtn.onClick.AddListener(() => UIManager.Instance.ClosePanel(gameObject));

        // 将 UI 变化传递给 AudioManager
        if (audioAdjust != null) audioAdjust.onValueChanged.AddListener((val) => AudioManager.Instance.SetVolume(val));
        if (isPlay != null) isPlay.onValueChanged.AddListener((ison) => AudioManager.Instance.SetMute(!ison));
        if (audioSwitch != null) audioSwitch.onValueChanged.AddListener((index) => AudioManager.Instance.SetSong(index));
    }

    /// <summary>
    /// 设置切换
    /// </summary>
    private void InitTabController()
    {
        for (int i = 0; i < menuToggles.Length; i++)
        {
            int index = i;
            menuToggles[i].onValueChanged.AddListener((bool isOn) =>
            {
                if (isOn)
                {
                    for (int j = 0; j < contentPanels.Length; j++)
                    {
                        contentPanels[j].SetActive(j == index);
                    }
                }
            });
        }
        if (menuToggles.Length > 0) menuToggles[0].isOn = true;
    }
}
