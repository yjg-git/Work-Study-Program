using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// 游戏入口
/// </summary>
public class GameLanch : MonoBehaviour
{
    void Awake()
    {
        //初始化框架  manager
        this.gameObject.AddComponent<GameApp>();
        this.GameStart();
    }
    public void GameStart()
    {
        //检查资源更新-->服务器拉取版本

        //进入游戏内
        this.gameObject.GetComponent<GameApp>().EnterGame();
    }
}
