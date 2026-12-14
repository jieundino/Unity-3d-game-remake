using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Phone : MonoBehaviour
{
    //작가님의 휴대전화인가?
    //오늘이 일요일이구나.
    //[Web발신] 112 접수완료, 출동에 다소 시간이 걸릴 수 있습니다.
    //이런, 경찰이 도착하기 전에 기억을 떠올려야 해!

    public GameObject PhonePanel;

    private bool isPone = false;
 
    void Start()
    {
        PhonePanel.SetActive(false);

        PhonePanel = GameObject.Find("Canvas").transform.Find("PhonePanel").gameObject;
    }

    //public void PhoneFalse()
    //{
    //    Debug.Log("대화창 닫기");
    //    PhonePanel.SetActive(false);
    //}

  
    void Update()
    {
        if(isPone)
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                Debug.Log("폰 발견");
                PhonePanel.SetActive(true);

            }
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            isPone = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            isPone = false;
        }

    }

    public void closePanel()
    {
        Debug.Log("대화창 닫기");
        PhonePanel.SetActive(false);
    }
}
