using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CubeWall : MonoBehaviour
{
    public GameObject cubewalls;
    public Transform cubeparentwalls;
    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                GameObject cube = Instantiate(cubewalls, cubeparentwalls);
                cube.transform.position = new Vector3(i, j + 0.8f, 1);
            }
        }
    }

}
