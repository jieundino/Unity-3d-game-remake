using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainDiarySearch : MonoBehaviour
{
    //메인씬 일기장 UI 오브젝트 변수
    public GameObject DiaryPanel;

    private bool isSearch = false;

    // Start is called before the first frame update
    void Start()
    {
        DiaryPanel.SetActive(false);

        DiaryPanel = GameObject.Find("Canvas").transform.Find("MainDiaryPanel").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if(isSearch)
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                Debug.Log("일기장 발견");
                DiaryPanel.SetActive(true);
            }
        }
    }

    // 일기장 볼 수 있음
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            isSearch = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            isSearch = false;
        }
    }
    public void closePanel()
    {
        Debug.Log("대화창 닫기");
        DiaryPanel.SetActive(false);
    }
}
