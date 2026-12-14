using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragSpriteRenderer : MonoBehaviour
{
    Vector2 zeroPos;
    bool isMove;
    [SerializeField] Transform currentSetPos;
    void Start()
    {
        zeroPos = transform.position;
    }
    void OnMouseDrag()
    {
        if (!isMove)
        {
            Vector2 currentPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector2(currentPos.x, currentPos.y);
        }
    }
    void OnMouseEnter()
    {
        transform.localScale += Vector3.one * 0.1f;
    }
    void OnMouseExit()
    {
        transform.localScale -= Vector3.one * 0.1f;
    }
    void OnMouseUp()
    {
        if (Mathf.Abs(transform.position.x - currentSetPos.transform.position.x) <= 0.5f &&
        Mathf.Abs(transform.position.y - currentSetPos.transform.position.y) <= 0.5f)
        {
            transform.position = new Vector2(currentSetPos.position.x, currentSetPos.position.y);
            isMove = true;
        }
        else
        {
            transform.position = zeroPos;
        }
    }
}
