using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Men : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        transform.GetComponent<Animator>().SetTrigger("kai");
    }
    void OnTriggerExit(Collider other)
    {
        transform.GetComponent<Animator>().SetTrigger("guan");
    }
}
