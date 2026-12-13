using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class NewHelp : MonoBehaviour
{
    //来消息/物体先存入队列中，实例化出来队列中的消息或者物体，做了点击操作直接销毁并出队列
    [SerializeField]
    Button[] btns;
    public Button message;
    Queue<Button> queue = new Queue<Button>();

    [SerializeField] private GameObject cube;
    GameObject game;
    private Stack stack = new Stack();
    //private void Awake()
    //{
    //    Debug.Log("Awake");
    //}
    //private void OnEnable()
    //{
    //    Debug.Log("OnEnable");
    //}
    void Start()
    {

        //Debug.Log("Start");
        game = Instantiate(cube);
        game.transform.position = new Vector3(1, 1, 1);

        foreach (var t in btns)
        {
            queue.Enqueue(t);
        } 
        message.onClick.AddListener(OnClickbtn);
    }

    private void OnClickbtn()
    {
        if (queue.Count > 0)
        {
            Button obj = queue.Dequeue();
            Debug.Log(obj);
            Destroy(obj.gameObject);
        }
    }

    //private void FixedUpdate()
    //{
    //    Debug.Log("FixedUpdate");
    //}

    void Update()
    {
        //Debug.Log("Update");
        if (Input.GetKeyDown(KeyCode.B))
        {
            Destroy(game, 5);
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            
            stack.Push(game.transform.position);
            game.transform.position = new Vector3(4, 2, 2);
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            
            stack.Push(game.transform.position);
            game.transform.position = new Vector3(2, 2, 4);
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            
            stack.Push(game.transform.position);
            game.transform.position = new Vector3(2, 4, 4);
        }
        if (Input.GetKeyDown(KeyCode.O))
        {
            
            stack.Push(game.transform.position);
            game.transform.position = new Vector3(4, 2, 4);
        }
        if (Input.GetKeyUp(KeyCode.X))
        {
            if (stack.Count > 0)
            {
                game.transform.position = (Vector3)stack.Pop();
            }
            else
            {
                Debug.Log("不能撤销了宝宝");
            }
        }
    }

    //private void LateUpdate()
    //{
    //    Debug.Log("LateUpdate");
    //}
    //private void OnDisable()
    //{
    //    Debug.Log("OnDisable");
    //}
    //private void OnDestroy()
    //{
    //    Debug.Log("OnDestroy");
    //}
}
