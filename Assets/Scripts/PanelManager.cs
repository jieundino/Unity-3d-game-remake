using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelManager : MonoBehaviour
{
    public GameObject AnagramGamePanel;     // 다가가고 플레이어가 G키를 누르면 뜨는 패널

    public GameObject AnagramStartPanel;     // 다가가고 플레이어가 G키를 누르면 뜨는 패널

    //메인씬 일기장 UI 오브젝트 변수
    public GameObject DiaryPanel;

    public GameObject PhonePanel;

    //메인씬 주간일정표 UI 오브젝트 변수
    public GameObject SchedulePanel;
    public GameObject SchedulePicPanel;
    public GameObject ScheduleStoryPanel;

    // Start is called before the first frame update
    void Start()
    {
        AnagramGamePanel.SetActive(false);
        AnagramStartPanel.SetActive(false);
        DiaryPanel.SetActive(false);
        PhonePanel.SetActive(false);
        SchedulePanel.SetActive(false);
        SchedulePicPanel.SetActive(false);
        ScheduleStoryPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 애너그램
    public void AnagramPanelClose()
    {
        AnagramGamePanel.SetActive(false);
        AnagramStartPanel.SetActive(false);
    }

    public void AnagramPanelStart()
    {
        SceneManager.LoadScene("AnagramStart");
        AnagramGamePanel.SetActive(false);
        AnagramStartPanel.SetActive(false);
    }

    // 메인 다이어리
    public void closeMainDiary()
    {
        Debug.Log("대화창 닫기");
        DiaryPanel.SetActive(false);
    }

    // 메인 주간일정표
    public void searchMainSchedule()
    {
        Debug.Log("주간일정표 샬펴보기");
        SchedulePanel.SetActive(false);
        SchedulePicPanel.SetActive(true);
    }

    public void storyMainSchedule()
    {
        Debug.Log("주간일정표 내려놓기");
        SchedulePicPanel.SetActive(false);
        ScheduleStoryPanel.SetActive(true);
    }

    public void closeMainSchedule()
    {
        Debug.Log("스토리 닫기");
        ScheduleStoryPanel.SetActive(false);
    }

    // 스마트폰
    public void closePhonePanel()
    {
        Debug.Log("대화창 닫기");
        PhonePanel.SetActive(false);
    }

    // 마지막 씬
    public void goToEndScene()
    {
        //0초가 되면 게임 엔딩 선택지로 이동
        SceneManager.LoadScene("GameEnding");
    }
}
