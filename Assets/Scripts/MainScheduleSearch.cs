using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainScheduleSearch : MonoBehaviour
{
    //메인씬 주간일정표 UI 오브젝트 변수
    public GameObject SchedulePanel;
    public GameObject SchedulePicPanel;
    public GameObject ScheduleStoryPanel;

    private bool isSearch = false;

    // Start is called before the first frame update
    void Start()
    {
        SchedulePanel.SetActive(false);
        SchedulePicPanel.SetActive(false);
        ScheduleStoryPanel.SetActive(false);

        SchedulePanel = GameObject.Find("Canvas").transform.Find("MainSchedulePanel").gameObject;
        SchedulePicPanel = GameObject.Find("Canvas").transform.Find("MainSchedulePicPanel").gameObject;
        ScheduleStoryPanel = GameObject.Find("Canvas").transform.Find("MainScheduleStoryPanel").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (isSearch)
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                Debug.Log("주간일정표 발견");
                SchedulePanel.SetActive(true);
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

    public void searchPanel()
    {
        Debug.Log("주간일정표 살펴보기");
        SchedulePanel.SetActive(false);
        SchedulePicPanel.SetActive(true);
    }

    public void schedulePanel()
    {
        Debug.Log("주간일정표 내려놓기");
        SchedulePicPanel.SetActive(false);
        ScheduleStoryPanel.SetActive(true);
    }

    public void closePanel()
    {
        Debug.Log("스토리 닫기");
        ScheduleStoryPanel.SetActive(false);
    }
}
