using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MoveCubeCoin : MonoBehaviour
{

    //方块移动  摄像机跟随  碰撞、触发金币+分数  金币被碰撞、触发销毁  UI文本显示分数  金币自身旋转、代码实例化
    //优化：代码实例化金币并存储到数据结构 / 添加金币自身旋转

    public GameObject player;
    public Camera camera;
    public GameObject coin;
    public List<GameObject> coins = new List<GameObject>();
    public Transform spehers;
    public LayerMask laymask;
    public Material color;
    GameObject co;
    public Transform coinparent;
    public Text UI;
    int sum = 0;
    Vector3 offset = new Vector3(0, 2.7f, -12f);


    IEnumerator e;

    public Text strText;
    private string newstr = "hello world 你好 世界 我现在要逐字显示哦";

    bool iscamer = false;
    bool isanxia = true;
    public int djs = 5;
    Coroutine djsCoroutine;
    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            co = Instantiate(coin, coinparent);
            co.transform.position = new Vector3
                (Random.Range(0, 10), 0, Random.Range(0, 10));
            coins.Add(co);
        }
    }
    IEnumerator TimeTest()
    {
        for (int i = 0; i < 10; i++)
        {
            print(i);
            yield return new WaitForSeconds(1);
        }
    }

    IEnumerator StrText()
    {
        for (int i = 0; i <= newstr.Length; i++)
        {
            strText.text = newstr.Substring(0, i);
            yield return new WaitForSeconds(0.07f);
        }
    }

    private void FixedUpdate()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = camera.ScreenPointToRay(Input.mousePosition);

            RaycastHit rayinfo;
            if (Physics.Raycast(ray, out rayinfo, 100, laymask))
            {
                //spehers.position = rayinfo.point;
                if (rayinfo.transform.gameObject.tag == "Coin")
                {
                    rayinfo.transform.gameObject.SetActive(false);
                    sum++;
                    UI.text = sum.ToString();
                }
                if (rayinfo.transform.gameObject.layer == 3)
                {
                    rayinfo.transform.gameObject.GetComponent<MeshRenderer>().material = color;
                    rayinfo.transform.gameObject.name = "射线";
                }
            }
        }
    }
    float time = 10;
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        player.transform.Translate(Vector3.right * 20f * h * Time.deltaTime);
        player.transform.Translate(Vector3.forward * 20f * v * Time.deltaTime);

        coin.transform.Rotate(Vector3.up, 1, 0);
        foreach (GameObject co in coins)
        {
            co.transform.Rotate(Vector3.up, 1, 0);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            print("按空格，时间暂停！");
            StopCoroutine(e);
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            if (iscamer)
            {
                StartCoroutine(CamerTest());
            }
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            //开始倒计时 倒计时结束才开启别的协程，在倒计时结束之前，全部暂停  重新按M又重新计数，倒计时结束后再按没有反应
            //
            if (djsCoroutine != null)
            {
                StopCoroutine(djsCoroutine);
                if (isanxia)
                {
                    djsCoroutine = StartCoroutine(Djs(djs));
                }
            }
            else
            {
                if (isanxia)
                {
                    djsCoroutine = StartCoroutine(Djs(djs));
                }
            }
        }
    }
    IEnumerator Djs(int ti)
    {
        while (ti > 0)
        {
            ti--;
            yield return new WaitForSeconds(1);
            print("倒计时： " + ti);
        }
        if (ti == 0)
        {
            print("开始游戏");
            isanxia = false;
            StartCoroutine(TestIE());
            e = TimeTest();
            StartCoroutine(e);
            StartCoroutine(StrText());
            iscamer = true;
        }
    }

    IEnumerator CamerTest()
    {
        Vector3 yd = camera.transform.localPosition;
        float sc = 0.3f;
        float qd = 0.2f;
        while (sc > 0)
        {
            camera.transform.localPosition = new Vector3(Random.insideUnitCircle.x * qd, Random.insideUnitCircle.y * qd, 0) + yd;
            sc -= Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator TestIE()
    {
        while (time > 0)
        {
            UI.text = time.ToString();
            yield return new WaitForSeconds(1);
            time--;
        }
    }
    private void LateUpdate()
    {
        Vector3 newposition = player.transform.TransformPoint(offset);
        Vector3 newcam = Vector3.Lerp(camera.transform.position, newposition, Time.deltaTime);
        camera.transform.position = newcam;
        camera.transform.LookAt(player.transform.position);

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            sum += 1;
            UI.text = sum.ToString();
            collision.gameObject.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Coin")
        {
            sum += 1;
            UI.text = sum.ToString();
            other.gameObject.SetActive(false);
        }
    }
}
