using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;
using UnityEngine.XR;

public class PlayerAniGame : MonoBehaviour
{
    // 利用对象池做一个cube墙，人物移动发射子弹打掉cube墙，子弹和被击中物体同步消失，外加UI显示得分，摄像机跟随  ok
    // 协程做开头暂停三秒不能有任何操作，三秒过了之后才能正常玩游戏  ok
    // 播放背景乐，被击中墙动画，跟框架链接上
    // 对象池做金币矩阵，人物碰到金币UI加分，金币自身旋转运动，限定范围内每隔10秒随机出现3-5个金币  ok
    // 道具加经验 进入到道具范围内鼠标点击直接拾取（道具销毁）经验加对应的值 ok
    // 换弹计时器（协程或者其他） 换弹期间不能有开枪发射操作 子弹数量UI显示  ok
    // 开关门播放动画自动感应远近开关  ok
    public static PlayerAniGame _instan;
    Animator animator;
    public Camera maincam;
    public GameObject men;
    Vector3 offset = new Vector3(0, 2.7f, -6.3f);
    Vector3 yd = Vector3.zero;
    public float speed = 0.1f;

    public Text DJStext;
    public Text cointext;
    public Text bullcounttext;
    public Text exptext;
    bool isPlay = false;
    public int time = 0;
    int countcoin = 0;
    int expion = 0;
    int countBull = 0;
    public GameObject bull;
    public Transform bullParent;
    ObjectPool<GameObject> bullfab;
    bool isbullcount = true;
    void Awake()
    {
        _instan = this;
    }
    void Start()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(StartGame(time));
        bullfab = new ObjectPool<GameObject>(createBull, actiongetBull, releaseBull, desBull, true, 20);
    }
    GameObject createBull()
    {
        GameObject gm = Instantiate(bull, bullParent);
        gm.GetComponent<Bullret>().Poolbull = bullfab;
        return gm;
    }
    void actiongetBull(GameObject gm)
    {
        gm.SetActive(true);
        gm.transform.SetParent(null);
        gm.transform.position = bullParent.transform.position;
        gm.transform.rotation = bullParent.transform.rotation;
    }
    void releaseBull(GameObject gm)
    {
        gm.SetActive(false);
    }
    void desBull(GameObject ga)
    {
        Destroy(ga);
    }
    void LateUpdate()
    {
        Vector3 newv3 = transform.TransformPoint(offset);
        Vector3 cz = Vector3.SmoothDamp(maincam.transform.position, newv3, ref yd, speed);
        maincam.transform.position = cz;
        maincam.transform.LookAt(transform);
    }

    void Update()
    {
        cointext.text = "金币：" + countcoin;
        exptext.text = "经验：" + expion;
        if (Input.GetMouseButtonDown(0))
        {


            Ray ray = maincam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform.gameObject.tag == "Props")
                {
                    expion += 5;
                    exptext.text = "经验：" + expion;
                    Destroy(hit.transform.gameObject);
                }
            }
            if (isbullcount == true)
            {
                countBull += 1;
                bullfab.Get();
            }

        }
        bullcounttext.text = "子弹：" + countBull + "/20";

        if (countBull == 20 && isbullcount == true)
        {
            isbullcount = false;
            StartCoroutine(BullCountStart(6));
        }
        if (isPlay == true)
        {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            animator.SetFloat("H", h);
            animator.SetFloat("V", v);
            if (Input.GetKeyDown(KeyCode.Space))
            {
                animator.SetTrigger("Jump");
            }
        }
    }
    IEnumerator BullCountStart(int time)
    {
        DJStext.gameObject.SetActive(true);
        while (time > 0)
        {
            time--;
            yield return new WaitForSeconds(1);
            DJStext.text = "正在换弹：" + time.ToString();
        }
        if (time <= 0)
        {
            isbullcount = true;
            DJStext.gameObject.SetActive(false);
            countBull = 0;
        }
    }
    IEnumerator StartGame(int time)
    {
        while (time > 0)
        {
            time--;
            yield return new WaitForSeconds(1);
            DJStext.text = "倒计时游戏：" + time.ToString();
        }
        if (time <= 0)
        {
            isPlay = true;
            DJStext.gameObject.SetActive(false);
        }

    }

    public void AddScore(int score)
    {
        expion += score;
    }
    void OnAnimatorMove()
    {
        transform.position += animator.deltaPosition;
        transform.rotation *= animator.deltaRotation;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Coin")
        {
            countcoin += 1;
        }
        if (other.tag == "Props")
        {
            expion += 1;
        }
    }
}
