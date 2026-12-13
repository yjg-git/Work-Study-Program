using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;
    public PlayerData PlayerData = new PlayerData();

    public event Action OnPlayerDataChanged;


    private void Awake()
    {
        // 1. 如果场景里已经有了一个实例，并且不是自己，就把自己（多出来的）销毁掉
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 2. 认自己为老大
        Instance = this;

        // 3. 核心：告诉 Unity，切换场景时不要销毁我
        DontDestroyOnLoad(gameObject);
    }

    public void NotifyDataChanged()
    {
        OnPlayerDataChanged?.Invoke();
    }

    public void AddExp(int addExp)
    {
        PlayerData.Exp += addExp;

        //当前经验 = 新经验 + 原经验
        //如果当前经验 >= 100 就升级并减去 100 经验等级 + 1 在判断是否小于100，退出循环
        while (PlayerData.Exp >= 100)
        {
            PlayerData.Exp -= 100;
            if (PlayerData.Exp < 100)
            {
                PlayerData.LV += 1;
                if (PlayerData.LV % 5 == 0)
                {
                    PlayerData.HP += 3;
                }
                NotifyDataChanged();
                return;
            }
        }

        NotifyDataChanged();
    }
    public void SetName(string name)
    {
        PlayerData.accountName = name;
        NotifyDataChanged();
    }
    public void TakeDamage(int takeDamage)
    {
        PlayerData.HP += takeDamage;
        NotifyDataChanged();
    }
}
