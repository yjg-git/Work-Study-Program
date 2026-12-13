using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BaseClosePanel : MonoBehaviour
{
    [SerializeField] private Button closeBtn;

    void Start()
    {
        if (closeBtn == null)
        {
            // 自动查找底下的关闭按钮
            Button[] btns = GetComponentsInChildren<Button>(true);
            foreach (var b in btns)
            {
                if (b.name == "CloseBtn") { closeBtn = b; break; }
            }
        }

        if (closeBtn != null)
            closeBtn.onClick.AddListener(() => UIManager.Instance.ClosePanel(gameObject));
    }
}
