using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player
{
    private int healh;
    public int Healh
    {
        get { return healh; }
        set { healh = value; }
    }
    public Player()
    {
        healh = 100;
    }
    public void Attck(int attck)
    {
        healh -= attck;
        Debug.Log("ÑªÁ¿: " + healh);
    }
}
