using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Assist : MonoBehaviour
{
    public GameObject toEndGamePanel;

    // Start is called before the first frame update
    void Start()
    {
        toEndGamePanel = GameObject.Find("Canvas").transform.Find("toEndGamePanel").gameObject;

        toEndGamePanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
