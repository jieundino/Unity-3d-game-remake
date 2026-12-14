using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BathLine : MonoBehaviour
{
    // 욕조에 책이 왜 이렇게 많지? 치워드려야겠다. 마우스로 책을 클릭하여 욕조를 청소하자.
    public GameObject BathPanel; 

    void Start()
    {
        BathPanel.SetActive(false);
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("욕조게임 준비");
            BathPanel.SetActive(true);

        }
    }

    public void CleaningBath()
    {
        Debug.Log("욕조게임 시작");
        SceneManager.LoadScene("CleaningBath");
    }

}
