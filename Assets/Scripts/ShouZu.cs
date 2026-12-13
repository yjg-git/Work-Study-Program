using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShouZu : MonoBehaviour,JiLei
{
    private void OnEnable()
    {
        GLManager._instance.Register(this);
    }
    public void JS(string message, int num)
    {
        Debug.Log(message + "兽族精神+" + num);
    }

    public void GJL(string message, int num)
    {
        Debug.Log(message + "兽族攻击力-" + num);
    }
}
