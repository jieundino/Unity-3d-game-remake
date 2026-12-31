using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamRotate : MonoBehaviour
{
    public float rotSpeed = 200f;

    // Mouse X/Y is already a per-frame delta. 165 keeps the previous feel at 165 FPS.
    const float ReferenceFrameRate = 165f;

    float mx = 0;
    float my = 0;

    void Start()
    {
        
    }

    void Update()
    {
        float mouse_X = Input.GetAxis("Mouse X");
        float mouse_Y = Input.GetAxis("Mouse Y");

        mx += mouse_X * rotSpeed * Time.timeScale / ReferenceFrameRate;
        my += mouse_Y * rotSpeed * Time.timeScale / ReferenceFrameRate;

        my = Mathf.Clamp(my, -90f, 90f);

        transform.eulerAngles = new Vector3(-my, mx, 0);
    }
}
