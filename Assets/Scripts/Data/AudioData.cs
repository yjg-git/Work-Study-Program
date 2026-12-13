using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AudioData
{
    //音量大小
    public float volume = 1.0f;
    //是否静音
    public bool isMute = false;
    //音乐索引
    public int songIndex = 1;
}
