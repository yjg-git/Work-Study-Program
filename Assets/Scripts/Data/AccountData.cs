using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AccountData
{
    public AudioData audioData = new AudioData();
    public PlayerData playerData = new PlayerData();
    public List<EmailData> emailData = new List<EmailData>();
    public List<BagData> bagData = new List<BagData>();
    public List<RankingData> rankingDatas = new List<RankingData>();
}
