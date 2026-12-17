using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RedDotUI : MonoBehaviour
{
    [SerializeField] private string nodeId;
    [SerializeField] private Image image;

    private void Awake()
    {
        if (image == null) image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (RedDotManager.Instance != null)
        {
            RedDotManager.Instance.RegisterUI(nodeId, this);
        }
    }

    private void OnDisable()
    {
        if (RedDotManager.Instance != null)
        {
            RedDotManager.Instance.UnregisterUI(nodeId, this);
        }
    }

    public void Refresh(bool isOn)
    {
        if (image != null)
        {
            image.enabled = isOn;
        }
    }
}
