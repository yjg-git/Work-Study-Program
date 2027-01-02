using UnityEngine;
using UnityEngine.UI;

public class ChatPanelUI : MonoBehaviour
{
    private const string IP = "192.168.1.3";//电脑IP ipconfig出来
    private const int PORT = 3306;//端口
    [SerializeField] Button sendBtn;//发送按钮
    [SerializeField] InputField chatIF;//输入文本框
    [SerializeField] Text infoBoxText;//显示全部人发的信息
    [SerializeField] Button loginBtn;//登录按钮
    [SerializeField] Text connectBtnText;
    [SerializeField] Text stateTxt;
    private ClientSocket clientSocket = new ClientSocket();

    void Start()
    {
        infoBoxText.text = "";

        //先点击登录，用于连接聊天服务器
        loginBtn.onClick.AddListener(() =>
        {
            if (clientSocket.connected)
            {
                // 断开
                clientSocket.CloseSocket();
                stateTxt.text = "已断开";
                connectBtnText.text = "连接";
            }
            else
            {
                // 连接 先调用客户端主要代码
                clientSocket.Connect(IP, PORT);
                stateTxt.text = clientSocket.connected ? "已连接" : "未连接";
                connectBtnText.text = clientSocket.connected ? "断开" : "连接";

                // 登录
                Send("login");
            }
        });

        //发送的时候判断有无内容，防止发送空消息
        sendBtn.onClick.AddListener(() =>
        {
            if (chatIF.text != "")
            {
                Send("chat", chatIF.text);
            }
            chatIF.text = "";
        });
    }

    private void Update()
    {
        if (clientSocket.connected)
        {
            //每帧尝试接收信息
            clientSocket.BeginReceive();
        }
        var msg = clientSocket.GetMsgFromQueue();
        if (!string.IsNullOrEmpty(msg))
        {
            infoBoxText.text += msg + "\n";

            Debug.Log("RecvCallBack: " + msg);
        }
    }

    private void Send(string protocol, string msg = "")
    {
        JSONObject jsonObj = new JSONObject();
        jsonObj["protocol"] = protocol;
        jsonObj["uname"] = SaveManager.Instance.currentSaveData.playerData.accountName;
        jsonObj["msg"] = msg;
        // JSONObject转string
        string jsonStr = JSONConvert.SerializeObject(jsonObj);
        // string转byte[]
        byte[] data = System.Text.Encoding.UTF8.GetBytes(jsonStr);
        // 发送消息给服务端
        clientSocket.SendData(data);
    }

    private void OnApplicationQuit()
    {
        if (clientSocket.connected)
        {
            clientSocket.CloseSocket();
        }
    }
}
