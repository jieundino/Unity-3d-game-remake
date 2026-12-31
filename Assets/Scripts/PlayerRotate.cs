using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRotate : MonoBehaviour
{
    public float rotSpeed = 200f;

    // Mouse X/Y is already a per-frame delta. 165 keeps the previous feel at 165 FPS.
    const float ReferenceFrameRate = 165f;

    float mx = 0;

    void Start()
    {

    }

    void Update()
    {
        float mouse_X = Input.GetAxis("Mouse X");

        mx += mouse_X * rotSpeed * Time.timeScale / ReferenceFrameRate;

        transform.eulerAngles = new Vector3(0, mx, 0);
    }
}
