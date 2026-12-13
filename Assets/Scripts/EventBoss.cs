using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class EventBoss : MonoBehaviour
{
    public event Action<string,int> Boss;
    public event Action<string,int> LZFB;
    public void InvokeBoss(string message,int num)
    {
        Boss?.Invoke(message, num);
    }
    public void InvokeLZFB(string message,int num)
    {
        LZFB?.Invoke(message,num);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            InvokeBoss("Boss发出怒吼",10);
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            InvokeLZFB("离子风暴刮起来了",10);
        }
    }
}
