using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enumy : Player
{
    public string EnumyType { get; set; }
    public Enumy(string enumyName)
    {
        EnumyType = enumyName;
    }
    public void Attck()
    {
        Debug.Log(EnumyType + "±»¹¥»÷ÁË£¡");
    }
}
