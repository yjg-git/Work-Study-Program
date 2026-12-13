using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

public class CoinGame : MonoBehaviour
{
    public GameObject coinprefab;
    public GameObject propsfab;
    public Transform parent;
    int range;
    int cointime = 10;
    ObjectPool<GameObject> coinfb;
    void Awake()
    {
        coinfb = new ObjectPool<GameObject>(createCoin, actiongetCoin, releaseCoin, desCoin, true);
    }
    GameObject createCoin()
    {
        GameObject coinfab = Instantiate(coinprefab, parent);
        coinfab.GetComponent<Coin>().coinfab = coinfb;
        coinfab.transform.position = new Vector3(Random.Range(2, 20), 1, Random.Range(1, 20));
        return coinfab;
    }
    void actiongetCoin(GameObject game)
    {
        game.SetActive(true);
    }
    void releaseCoin(GameObject game)
    {
        game.SetActive(false);
    }
    void desCoin(GameObject game)
    {
        Destroy(game);
    }
    void Start()
    {
        PropsFab();
        //coinfb.Get();
        StartCoroutine(CoinTime());
    }

    void PropsFab()
    {
        GameObject ga = GameObject.Instantiate(propsfab, parent);
        ga.transform.position = new Vector3(Random.Range(1, 10), 1, Random.Range(1, 10));
    }
    IEnumerator CoinTime()
    {
        while (cointime > 0)
        {
            cointime--;
            yield return new WaitForSeconds(1);
        }
        if (cointime <= 0)
        {
            range = Random.Range(2, 6);
            for (int i = 0; i < range; i++)
            {
                coinfb.Get();
            }
            cointime = 10;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (cointime == 0)
        {
            StartCoroutine(CoinTime());
        }
    }
}
