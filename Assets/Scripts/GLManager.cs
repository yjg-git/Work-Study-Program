using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GLManager : MonoBehaviour
{
    public static GLManager _instance;
    public EventBoss boss;
    public List<JiLei> jiLeis = new List<JiLei>();
    private void Awake()
    {
        _instance = this;
    }
    private void Start()
    {
        // 【核心】由管理员统一向 Boss 订阅事件！
        if (boss != null)
        {
            boss.Boss += OnBossShout;
            boss.LZFB += OnLZFB;
        }
    }

    private void OnDestroy()
    {
        // 管理员销毁时退订
        if (boss != null)
        {
            boss.Boss -= OnBossShout;
            boss.LZFB -= OnLZFB;
        }
    }
    // 管理员收到 Boss 的怒吼
    private void OnBossShout(string message, int num)
    {
        // 遍历名单，挨个通知实现了接口的种族
        foreach (var race in jiLeis)
        {
            race.JS(message, num);
        }
    }

    // 管理员收到离子风暴的通知
    private void OnLZFB(string message, int num)
    {
        foreach (var race in jiLeis)
        {
            race.GJL(message, num);
        }
    }

    public void Register(JiLei jiLei)
    {
        if (!jiLeis.Contains(jiLei))
            jiLeis.Add(jiLei);
    }

    public void UnRegister(JiLei jiLei)
    {
        if (jiLeis.Contains(jiLei))
            jiLeis.Remove(jiLei);
    }
}
