using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
public class CubeAni : MonoBehaviour
{
    Animator cubeAni;
    public GameObject prefabBull;
    public Transform parentpos;
    public Transform shooting;
    ObjectPool<GameObject> pool;
    void Start()
    {
        cubeAni = GetComponent<Animator>();
        pool = new ObjectPool<GameObject>(createbull, getbull, onreleasebull, desbull, true);
    }
    GameObject createbull()
    {
        GameObject bu = Instantiate(prefabBull, parentpos);
        bu.GetComponent<Bullret>().Poolbull = pool;
        return bu;
    }
    void getbull(GameObject game)
    {
        game.SetActive(true);
        game.transform.position = shooting.transform.position;
        game.transform.rotation = shooting.transform.rotation;
    }
    void onreleasebull(GameObject game)
    {
        game.SetActive(false);
    }
    void desbull(GameObject game)
    {
        Destroy(game);
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        cubeAni.SetFloat("IsH", v);
        cubeAni.SetFloat("IsV", h);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            cubeAni.SetTrigger("IsJump");
        }
        if (Input.GetMouseButtonDown(0))
        {
            pool.Get();
        }
    }

    private void OnAnimatorMove()
    {
        transform.position += cubeAni.deltaPosition;
        transform.rotation *= cubeAni.deltaRotation;
    }
}
