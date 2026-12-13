using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Bullret : MonoBehaviour
{
    public float speed;
    // Start is called before the first frame update
    public ObjectPool<GameObject> Poolbull;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        if (transform.position.z >= 30)
        {
            Poolbull.Release(transform.gameObject);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Cube")
        {
            Poolbull.Release(transform.gameObject);
        }
    }
}
