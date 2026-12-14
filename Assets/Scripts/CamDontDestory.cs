using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamDontDestory : MonoBehaviour
{
    private void Awake()
    {
        var cam = FindObjectsOfType<DontDestoryObject>();
        if (cam.Length == 1)
        {
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
