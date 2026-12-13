using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    void Start()
    {
        Player player = new Player();
        player.Attck(10);

        Enumy enumy = new Enumy("Enumy");
        enumy.Attck();
        enumy.Attck(20);

        BossEnumy boss = new BossEnumy();
        boss.Attck();
        boss.Attck(30);
    }
}
