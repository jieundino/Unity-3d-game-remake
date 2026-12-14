using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BathClear : MonoBehaviour
{
    // 다 치웠다! 어? TV 리모콘이 여기 있었네!
    // 이 도끼로 Richard씨를... 정말 끔찍해
    // 일단 다시 거실로 가봐야겠다.
    public GameObject BathClearPanel;

    public FinalManager Final;

    void Start()
    {
        BathClearPanel.SetActive(false);

        Final = FindObjectOfType<FinalManager>();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("욕조게임 클리어");
            BathClearPanel.SetActive(true);
            Final.isTvOn = true;
        }
    }

    public void GameMainScene()
    {

        Debug.Log("거실로 가기");
        SceneManager.LoadScene("Game Main Scene");
    }

}
