using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BtnClass
{
    public delegate void BtnClassDelegate();
    public BtnClassDelegate OnClickBtn = null;

    public void ClickMt()
    {
        if (OnClickBtn != null)
        {
            OnClickBtn();
        }
        else
        {
            Debug.Log("ÐÂ½¨°´Å¥");
        }
    }
}
