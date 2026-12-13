using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public Text Text;
    public Sprite iocn;
    public void SetData(string content)
    {
        Text.text = content;
    }
}
