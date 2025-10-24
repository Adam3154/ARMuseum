using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoRotate : MonoBehaviour
{
    public float rotationSpeed = 30.0f; // 每秒旋转30度

    void Update()
    {
        //Debug.Log("testt");
        
        // 围绕Y轴（垂直向上）旋转
        transform.Rotate(transform.up, rotationSpeed * Time.deltaTime, Space.World);
    }
}
