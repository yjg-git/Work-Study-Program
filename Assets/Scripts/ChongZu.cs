using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChongZu : MonoBehaviour,JiLei
{
    private void OnEnable()
    {
        GLManager._instance.Register(this);
    }

    public void JS(string message, int num)
    {
        Debug.Log(message + "虫族族精神+" + num);
    }

    public void GJL(string message, int num)
    {
        Debug.Log(message + "虫族攻击力-" + num);
    }
}
