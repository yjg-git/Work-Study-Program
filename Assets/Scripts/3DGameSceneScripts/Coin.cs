using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Coin : MonoBehaviour
{

    public ObjectPool<GameObject> coinfab;
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, 1, 0);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6)
        {
            coinfab.Release(transform.gameObject);
        }
    }
}
