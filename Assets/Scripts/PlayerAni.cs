using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;

public class PlayerAni : MonoBehaviour
{
    Vector3 yd = Vector3.zero;
    Vector3 offset = new Vector3(0, 2.7f, -6.3f);
    public Camera main;
    private Animator player;
    void Start()
    {
        player = GetComponent<Animator>();
    }
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * v * Time.deltaTime * 5);
        transform.Translate(Vector3.right * h * Time.deltaTime * 5);
        player.SetFloat("IsSpeed", v);
        player.SetFloat("IsSP", h);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            player.SetTrigger("IsJump");
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            player.SetTrigger("IsSlide");
        }
    }
    //private void OnAnimatorMove()
    //{
    //    transform.position += player.deltaPosition;
    //}
    private void LateUpdate()
    {
        //先确定偏移量   在算出摄像机到玩家的距离  平滑的过去
        Vector3 spyl = transform.TransformPoint(offset);
        Vector3 sxjwz = Vector3.SmoothDamp(main.transform.position, spyl, ref yd,0.1f);
        main.transform.position = sxjwz;
        main.transform.LookAt(transform.position);
    }
}
