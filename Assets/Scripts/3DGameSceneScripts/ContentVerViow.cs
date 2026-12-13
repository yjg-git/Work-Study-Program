using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

public class ContentVerViow : MonoBehaviour, IPointerDownHandler
{
    //容器位置
    public RectTransform contentrect;
    //item列表，需要滑动的内容
    public List<Item> itemList = new List<Item>();
    public List<string> data = new List<string>();
    //当前位置  记录两次坐标，原坐标和新坐标
    private Vector3 lastPos;
    //偏移量
    private float offset;
    float size;
    float index0Y;

    //开始下标
    int startIndex = 0;
    //结尾下标
    int endIndex = 0;
    //标记
    bool isMoveItem;
    //是否上下滑
    bool sliderUp;
    bool isDrag;
    void Awake()
    {
        for (int i = 0; i < 10; i++)
        {
            data.Add(i.ToString());
        }

        size = itemList[0].GetComponent<RectTransform>().rect.size.y;
        index0Y = itemList[0].transform.localPosition.y;

        for (int i = 0; i < itemList.Count; i++)
        {
            itemList[i].SetData(data[i]);
        }

        startIndex = 0;
        endIndex = itemList.Count - 2;
    }
    void UpdataList(Vector2 position)
    {
        //偏移量等于新的减去原先的
        offset = position.y - lastPos.y;
        offset = Mathf.Clamp(offset, -100, 100);
        //记录当前
        lastPos = position;

        for (int i = 0; i < itemList.Count; i++)
        {
            itemList[i].transform.localPosition += Vector3.up * offset;
        }

        if (offset > 0)
        {
            if (!sliderUp && isMoveItem)
            {
                startIndex++;
                if (startIndex > data.Count - 1)
                {
                    startIndex = 0;
                }
                isMoveItem = false;
            }
            sliderUp = true;
            //往上滑
            if (itemList[0].transform.localPosition.y >= index0Y && !isMoveItem)
            {
                isMoveItem = true;
                itemList[itemList.Count - 1].transform.localPosition = itemList[itemList.Count - 2].transform.localPosition - Vector3.up * size;

                endIndex++;
                if (endIndex > data.Count - 1)
                {
                    endIndex = 0;
                }
                itemList[itemList.Count - 1].SetData(data[endIndex]); ;
            }
            else
            {
                if (itemList[0].transform.localPosition.y >= index0Y + size)
                {
                    isMoveItem = false;
                    Item temp = itemList[0];
                    temp.transform.localPosition = itemList[itemList.Count - 1].transform.localPosition - Vector3.up * size;
                    for (int i = 1; i < itemList.Count; i++)
                    {
                        itemList[i - 1] = itemList[i];
                    }
                    itemList[itemList.Count - 1] = temp;

                    startIndex++;
                    if (startIndex > data.Count - 1)
                    {
                        startIndex = 0;
                    }
                }
            }
        }
        else if (offset < 0)
        {
            if (sliderUp && isMoveItem)
            {
                endIndex--;
                if (endIndex < 0)
                {
                    endIndex = data.Count - 1;
                }
                isMoveItem = false;
            }
            sliderUp = false;
            //往下滑
            if (itemList[0].transform.localPosition.y <= index0Y && !isMoveItem)
            {
                isMoveItem = true;
                itemList[itemList.Count - 1].transform.localPosition = itemList[0].transform.localPosition + Vector3.up * size;

                startIndex--;
                if (startIndex < 0)
                {
                    startIndex = data.Count - 1;
                }
                itemList[itemList.Count - 1].SetData(data[startIndex]);
            }
            else
            {
                if (itemList[0].transform.localPosition.y <= index0Y - size)
                {
                    isMoveItem = false;
                    Item temps = itemList[itemList.Count - 1];
                    temps.transform.localPosition = itemList[0].transform.localPosition + Vector3.up * size;
                    for (int i = itemList.Count - 1; i >= 1; i--)
                    {
                        itemList[i] = itemList[i - 1];
                    }
                    itemList[0] = temps;

                    endIndex--;
                    if (endIndex < 0)
                    {
                        endIndex = data.Count - 1;
                    }
                }
            }
        }
    }
    Vector3 targertPos;
    Vector3 currentPos;
    void Update()
    {
        if (isDrag)
        {
            if (Input.GetMouseButtonUp(0))
            {
                isDrag = false;
                targertPos = Input.mousePosition + Vector3.Project(Input.mousePosition - currentPos, Vector3.up) * 50;
            }
            else
            {
                currentPos = Input.mousePosition;
                UpdataList(currentPos);
            }
        }
        else
        {
            currentPos = Vector3.Lerp(currentPos, targertPos, Time.deltaTime);
            UpdataList(currentPos);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDrag = true;
        lastPos = eventData.position;
    }
}
