using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeWalls : MonoBehaviour
{
    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = transform.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Bull")
        {
            animator.SetTrigger("IsPlay");
            FindObjectOfType<PlayerAniGame>().AddScore(1);
            Destroy(transform.gameObject, 0.5f);
        }
    }
}
