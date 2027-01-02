using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class GameApp : MonoBehaviour
{
    string Data = "http://wwww.baidu.com";
    string userPlayer = "http://127.0.0.1:6080/";
    string data1 = "uploadData?uname=张三&upsw=123456";
    string data2 = "version.txt";
    string data3 = "AudioSoures/AtticSecrets.mp3";

    public void EnterGame()
    {
        //this.StartCoroutine(this.GetDownServerFile());
    }

    IEnumerator GetDownServerFile()
    {

        string path = Application.persistentDataPath + "/BgAudio.mp3";
        byte[] dataaudio = File.ReadAllBytes(path);
        UnityWebRequest rqe = UnityWebRequest.Put(userPlayer + "UploadFile", dataaudio);
        yield return rqe.SendWebRequest();
        Debug.Log($"服务器数据：{rqe.downloadHandler.text}");
        yield break;
    }
    IEnumerator EnterGameScene()
    {
        UnityWebRequest rqe = UnityWebRequest.Get(userPlayer + data3);
        yield return rqe.SendWebRequest();
        byte[] body = rqe.downloadHandler.data;
        string path = Application.persistentDataPath + "/BgAudio.mp3";
        Debug.Log($"下载服务器内容到：{path}");
        File.WriteAllBytes(path, body);

        Debug.Log("从唯一的主入口进去到场景内");
        Debug.Log($"拉取得是百度网址得数据：{rqe.downloadHandler.text}");

        yield break;
    }

}
