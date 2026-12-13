using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class MoveCube : MonoBehaviour
{

    public GameObject cube;
    public Camera mainCamera;
    public Material material;
    public LayerMask mask;
    public Button tz;

    [SerializeField]
    private Transform playGame;
    public Vector3 offset;

    public float smoothTime = 0.3f;
    Vector3 velocity = Vector3.zero;

    
    void Start()
    {
        tz.onClick.AddListener(TZScene);
    }

    private void TZScene()
    {
        //点击按钮 跳转到另一个场景 中间做个假场景倒计时5-10秒后才开始显示真正跳转的
        print("跳转场景");
        StartCoroutine(SceneMan(10));
        
    }
    IEnumerator SceneMan(int time)
    {
        while (time > 0)
        {
            yield return new WaitForSeconds(1);
            time--;
            print("加载中·········" + time);
        }
        if (time == 0)
        {
            SceneManager.LoadScene(4);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Destroy(collision.gameObject);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Finish")
        {
            Destroy(other.gameObject);
        }
    }
    private void FixedUpdate()
    {
        Vector3 desiredPosition = playGame.position + offset;
        //Vector3 smoothedPosition = Vector3.Lerp(mainCamera.transform.position, desiredPosition, 5F * Time.deltaTime);
        //mainCamera.transform.position = smoothedPosition;
        mainCamera.transform.position = Vector3.SmoothDamp(mainCamera.transform.position, desiredPosition, ref velocity, smoothTime);
    }

    void Update()
    {
        float movehorizontal = Input.GetAxis("Horizontal");
        float movevertical = Input.GetAxis("Vertical");
        //if (Input.GetKeyDown(KeyCode.E))
        //{
        //    cube.transform.Rotate(Vector3.up * 100 * Time.deltaTime);
        //}
        //if (Input.GetKeyDown(KeyCode.Q))
        //{
        //    cube.transform.Rotate(Vector3.down * 100 * Time.deltaTime);
        //}
        Vector3 vector=new Vector3(movehorizontal, 0.0f, movevertical);
        cube.transform.Translate(vector * 5f * Time.deltaTime, Space.World);
        //cube.transform.Rotate(Vector3.up * 100 * Time.deltaTime * movehorizontal);

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit,Mathf.Infinity,mask))
        {
            hit.collider.gameObject.GetComponent<Renderer>().material = material;
            hit.collider.gameObject.layer = 5;
            Debug.Log("Name: " + hit.collider.gameObject.name);
            Debug.DrawLine(transform.position, hit.point, Color.yellow);
        }
    }
}
