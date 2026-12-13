using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.UI;

public class Testing : MonoBehaviour
{
    public Camera main;
    public GameObject cubeone;
    public Transform one;
    public GameObject cube;
    public Transform diqiu;
    public Transform yueqiu;
    public Transform taiyang;
    private GameObject btn;
    [Serializable]
    class plsyData
    {
        public string name;
        public int lv;
    }
    void Start()
    {
        GameObject game = new GameObject();
        game.transform.position = new Vector3(0, 0, 0);
        game.name = "CU";
        game.AddComponent<Image>().color = Color.blue;
        game.transform.SetParent(gameObject.transform.Find("Canvas").transform);

        //TestAPI();
        gameObject.AddComponent<Image>();
        btn = GameObject.Find("Button");
        btn.GetComponent<Button>().onClick.AddListener(()=> btn.SetActive(false));
        //GameObject.FindWithTag("UI");
        //Debug.Log(btn.name);

        GameObject.Instantiate(btn,gameObject.transform.Find("Canvas").transform);
        //Destroy(btn);
        //GameObject.DontDestroyOnLoad(btn);
    }

    void TestAPI()
    {
        Debug.Log("查找子物体个数" + transform.childCount);
        Debug.Log("分离子对象");
        //transform.DetachChildren();
        Debug.Log("查找" + transform.Find("Canvas/Image").name);
        print(transform.GetSiblingIndex());
        Debug.Log(one.transform.IsChildOf(transform));
    }


    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.A))
        //{
        //    PlayerPrefs.SetString("myKeys", "myValues");
        //    PlayerPrefs.Save();
        //}
        //if (Input.GetKeyDown(KeyCode.S))
        //{
        //    Debug.Log(PlayerPrefs.GetString("myKeys"));
        //}
        //if (Input.GetKeyDown(KeyCode.C))
        //{
        //    //PlayerPrefs.DeleteAll();
        //    Debug.Log(cube.transform.position);
        //    Debug.Log(cube.transform.localPosition);
        //    Debug.Log(cube.transform.rotation);
        //    Debug.Log(cube.transform.localRotation);
        //}
        //if (Input.GetKeyDown(KeyCode.D))
        //{
        //    GameObject cu = GameObject.CreatePrimitive(PrimitiveType.Cube);
        //    cu.name = "CUBE";
        //    cu.transform.position = new Vector3(1, 1, 1);

        //    cu.SetActive(true);
        //    //Destroy(cu, 5f);
        //    cu.transform.localScale = new Vector3(0.5f, 0.5f, 1.5f);
        //    //cu.transform.rotation = new Quaternion(0, 45, 35, 0);
        //    cu.transform.rotation = Quaternion.Euler(23, 43, 34);
        //    //cu.transform.Rotate(56, 32, 29);
            
        //}
        cube.transform.Rotate(Vector3.up,60F* Time.deltaTime, Space.World);
        yueqiu.transform.Rotate(Vector3.up, 60F * Time.deltaTime, Space.World);
        yueqiu.transform.RotateAround(diqiu.position, Vector3.up, 40f * Time.deltaTime);
        taiyang.transform.Rotate(Vector3.up, 50f * Time.deltaTime, Space.World);
        diqiu.transform.RotateAround(taiyang.position, Vector3.up, 50f * Time.deltaTime);
        //Debug.Log(diqiu.transform.localToWorldMatrix);

        float h = Input.GetAxis("Horizontal");
        float V =  Input.GetAxis("Vertical");
        //cubeone.transform.Rotate(0, h * 30f * Time.deltaTime, 0);
        //cubeone.transform.Rotate(0, 0, V * 50f * Time.deltaTime);
        //cubeone.transform.Rotate(Vector3.up * h * 30f * Time.deltaTime);
        //cubeone.transform.Rotate(Vector3.right * V * 30f * Time.deltaTime);

        cubeone.transform.Translate(Vector3.forward * V * 10f * Time.deltaTime);
        cubeone.transform.Translate(Vector3.right * h * 10f * Time.deltaTime);
        if (Input.GetKey(KeyCode.Q))
        {
            cubeone.transform.Rotate(0, -30f * Time.deltaTime, 0);
            //cubeone.transform.rotation = Quaternion.Euler(Vector3.up * -30f);
            GLManager._instance.boss.InvokeBoss("boss开大招了",50);
        }
        if(Input.GetKey(KeyCode.E))
        {
            cubeone.transform.Rotate(0,  30f * Time.deltaTime,0);
            GLManager._instance.boss.InvokeLZFB("人族副首领使用同归于尽", 70);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            cubeone.transform.GetComponent<Rigidbody>().AddForce(0, 5, 0,ForceMode.Impulse);
        }
        Vector3 target = cubeone.transform.position - cube.transform.position;
        Vector3 forword = cube.transform.forward;
        float angle = Vector3.Angle(target, forword);
        if(angle < 5f)
        {
            Debug.Log("close");
        }
        //print(angle);
        
    }

    Vector3 yd = Vector3.zero;
    Vector3 offset = new Vector3(0, 2.7f, -6.3f);
    private void LateUpdate()
    {
        //先确定偏移量   在算出摄像机到玩家的距离  平滑的过去
        Vector3 spyl = cubeone.transform.TransformPoint(offset);
        //Vector3 le = Vector3.Lerp(main.transform.position, spyl, Time.deltaTime);
        //Vector3 sle = Vector3.Slerp(main.transform.position, spyl, Time.deltaTime);
        Vector3 sxjwz = Vector3.SmoothDamp(main.transform.position, spyl, ref yd, Time.deltaTime);
        main.transform.position = sxjwz;
        main.transform.LookAt(cubeone.transform.position);
    }
}
