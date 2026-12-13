using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    //判断输入的账号是否是新玩家
    //是的话读取原有数据 不是就新建数据
    //登录界面的账号密码如果有直接进主场景，没有GUI给一个提示到注册界面
    //注册界面账号密码输好之后点击按钮把数据存储，在重新输入下账号密码核对

    //代码实例化出来服务器的按钮选择，更改名字，内容  点击按钮生成不同的数据，来模拟
    Transform serverParent;
    InputField loginacc;
    InputField signpass;
    InputField sig_loginacc;
    InputField sig_signpass;
    Button btnacc;
    Button btnpass;
    Button sig_btnsig;
    Button closebtn;
    Button setbtn;
    Button server;
    RectTransform signup;
    RectTransform login;
    [SerializeField]
    GameObject serverfab;
    void Start()
    {
        AutoFindUIs();
        BindEvents();
        Generate();
    }
    /// <summary>
    /// 查找UI组件
    /// </summary>
    void AutoFindUIs()
    {
        loginacc = FindUI<InputField>("InputLogin");
        signpass = FindUI<InputField>("InputSignup");
        sig_loginacc = FindUI<InputField>("Sig_InputLogin");
        sig_signpass = FindUI<InputField>("Sig_InputSignup");
        btnacc = FindUI<Button>("BtnLogin");
        btnpass = FindUI<Button>("BtnSignup");
        sig_btnsig = FindUI<Button>("Sig_BtnSignup");
        closebtn = FindUI<Button>("CloseBtn");
        setbtn = FindUI<Button>("SetBtn");
        server = FindUI<Button>("Server");
        signup = FindUI<RectTransform>("Signup");
        login = FindUI<RectTransform>("Login");
        serverParent = FindUI<Transform>("GameObject");
        serverParent.gameObject.SetActive(false);
        //print(loginacc.name + signpass.name + btnacc.name + btnpass.name + signup.name);
    }
    /// <summary>
    /// 注册事件
    /// </summary>
    void BindEvents()
    {
        btnacc.onClick.AddListener(BtnAcc);
        btnpass.onClick.AddListener(SigPass);
        sig_btnsig.onClick.AddListener(Sig_BtnSignup);
        closebtn.onClick.AddListener(CloseBtn);
        server.onClick.AddListener(SetServer);
    }
    /// <summary>
    /// 登录按钮  判断新账号
    /// </summary>
    void BtnAcc()
    {
        string acc = loginacc.text;
        string pass = signpass.text;

        if (SaveManager.Instance.LoginAccPass(acc, pass))
        {
            // 登录成功，跳转主场景
            SceneManager.LoadScene("MainScene");
        }
        else
        {
            // 登录失败（账号不存在或密码错误，控制台已输出原因）
            // 这里可以加个弹窗提示，暂时用清空输入框代替
            loginacc.text = "";
        }
    }
    /// <summary>
    /// 打开注册界面按钮
    /// </summary>
    void SigPass()
    {
        signup.gameObject.SetActive(true);
        login.gameObject.SetActive(false);

    }
    /// <summary>
    /// 返回登录
    /// </summary>
    void Sig_BtnSignup()
    {
        string acc = sig_loginacc.text;
        string pass = sig_signpass.text;

        if (SaveManager.Instance.CreateAccount(acc, pass))
        {
            // 注册成功，跳回登录界面
            Debug.Log("注册成功，请重新登录！");
            signup.gameObject.SetActive(false);
            login.gameObject.SetActive(true);

            // 顺便把刚才注册的账号填到登录框里，方便玩家
            loginacc.text = acc;
            signpass.text = "";
        }
        else
        {
            // 注册失败（例如账号已存在）
            // 这里可以加个弹窗提示
        }
    }
    public T FindUI<T>(string name) where T : Component
    {
        Transform[] all = GetComponentsInChildren<Transform>(true);
        foreach (var t in all)
        {
            if (t.name == name) return t.GetComponent<T>();
        }
        return null;
    }

    void CloseBtn()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;//如果是在unity编译器中
#else
        Application.Quit();//否则在打包文件中
#endif
    }

    void SetServer()
    {
        serverParent.gameObject.SetActive(true);
    }
    /// <summary>
    /// 代码控制服务器选项，实际应该是服务器下发（服务器个数，服务器能不能进，服务器数据不能互通）
    /// </summary>
    void Generate()
    {
        for (int i = 0; i < 12; i++)
        {
            int j = i;
            GameObject fab = Instantiate(serverfab, serverParent);
            fab.name = "ServerFab_" + i;
            fab.transform.GetChild(0).GetComponent<Text>().text = "热血" + i + "服";
            fab.GetComponent<Button>().onClick.AddListener(() => EnterServer(j, "热血" + j + "服"));
        }
    }
    void EnterServer(int num, string servername)
    {
        Debug.Log("正在链接" + servername + "请稍后········");
        StartCoroutine(ServerTiem(5, num, servername));
    }
    IEnumerator ServerTiem(int time, int num, string servername)
    {
        while (time > 0)
        {
            time--;
            yield return new WaitForSeconds(1);
            Debug.Log(time);
        }
        //预留一个Bug，重复点击按钮会重复开启协程
        if (time <= 0)
        {
            switch (num)
            {
                case 0:
                    Debug.Log("按钮" + servername);
                    break;
                case 1:
                    Debug.Log("按钮" + servername);
                    break;
                case 2:
                    Debug.Log("按钮" + servername);
                    break;
                case 3:
                    Debug.Log("按钮" + servername);
                    break;
                case 4:
                    Debug.Log("按钮" + servername);
                    break;
                case 5:
                    Debug.Log("按钮" + servername);
                    break;
                case 6:
                    Debug.Log("按钮" + servername);
                    break;
                case 7:
                    Debug.Log("按钮" + servername);
                    break;
                case 8:
                    Debug.Log("按钮" + servername);
                    break;
                case 9:
                    Debug.Log("按钮" + servername);
                    break;
                case 10:
                    Debug.Log("按钮" + servername);
                    break;
                case 11:
                    Debug.Log("按钮" + servername);
                    break;
                case 12:
                    Debug.Log("按钮" + servername);
                    break;
                default:
                    Debug.Log("错误，发生错误！");
                    break;
            }
        }
    }
}
