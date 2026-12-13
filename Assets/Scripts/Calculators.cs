using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Calculators : MonoBehaviour
{

    [SerializeField] Button startBtn;
    [SerializeField] Button stopBtn;
    [SerializeField] Button closeBtn;
    [SerializeField] Text texts;

    public Button start;
    public Text numone;
    public Text numtwo;
    public Text oper;
    public Text result;

    void Start()
    {
        start.onClick.AddListener(Calculate);

        BtnClass btnClass = new BtnClass();
        btnClass.OnClickBtn = new BtnClass.BtnClassDelegate(StartBtn);
        BtnClass btnClass1 = new BtnClass();
        btnClass1.OnClickBtn = new BtnClass.BtnClassDelegate(StopBtn);
        BtnClass btnClass2 = new BtnClass();
        btnClass2.OnClickBtn = new BtnClass.BtnClassDelegate(CloseBtn);
        startBtn.onClick.AddListener(btnClass.ClickMt);
        stopBtn.onClick.AddListener(btnClass1.ClickMt);
        closeBtn.onClick.AddListener(btnClass2.ClickMt);
    }

    void StartBtn()
    {
        texts.text = "开始游戏了哦！";
    }
    void StopBtn()
    {
        texts.text = "暂停游戏了哦！点击esc继续游戏。";
    }
    void CloseBtn()
    {
        texts.text = "结束游戏了哦！并不存档！";
    }

    private void Calculate()
    {
        double a = double.Parse(numone.text);
        double b = double.Parse(numtwo.text);
        string op = oper.text.ToString();
        string res;
        switch (op)
        {
            case "+":
                res = (a + b).ToString();
                result.text = res;
                break;
            case "-":
                res = (a - b).ToString();
                result.text = res;
                break;
            case "*":
                res = (a * b).ToString(); 
                result.text = res;
                break;
            case "/":
                if (b != 0)
                {
                    res = (a / b).ToString();
                    result.text = res;
                }
                else
                {
                    Debug.Log("被除数不能为0");
                }
                break;
            default:
                Debug.Log("运算符错误");
                break;
        }
    }

    void Update()
    {
        
    }

    
}
