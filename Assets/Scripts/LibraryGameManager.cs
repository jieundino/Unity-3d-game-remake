using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LibraryGameManager : MonoBehaviour
{

    public GameObject BookStartPanel;

    //서재의 일기 UI 오브젝트 변수
    public GameObject diaryPanel;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    //시작! 버튼을 눌렀을 때 북게임씬으로 이동한다.
    public void BookGame()
    {
        Debug.Log("책 준비");
        SceneManager.LoadScene("Bookgame");
    }

    //서재에서 다이어리 false
    public void diaryFalse()
    {
        Debug.Log("일기장 끄기");
        diaryPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //책장에 다가가서 누르기
        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("책게임 준비");
            BookStartPanel.SetActive(true);
            
            
        }

        //일기장 끄기
        if (Input.GetKeyDown(KeyCode.U))
        {
            Debug.Log("편지 끄기");
            diaryPanel.SetActive(false);


        }
    }
}
