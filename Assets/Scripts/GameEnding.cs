using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameEnding : MonoBehaviour
{
    public GameObject FirstBackground;
    public GameObject SecondBackground;
    public GameObject ThirdBackground;

    //첫번째 선택에서 2번을 선택했을 때
    public void First_the_right_choice()
    {
        //첫번째 선택창이 꺼지고
        FirstBackground.SetActive(false);
        //두번째 선택창이 켜진다.
        SecondBackground.SetActive(true);
    }

    //두번쨰 선택지에서 4번을 선택했을 떄
    public void Second_the_right_choice()
    {
        //두번째 선택창이 꺼지고
        SecondBackground.SetActive(false);
        //세번째 선택창이 켜진다
        ThirdBackground.SetActive(true);
    }

    //세번째 선택지에서 3번을 선택하면 클리어 화면으로 이동
    public void Third_the_right_choice()
    {
        SceneManager.LoadScene("GameClear");
    }


    //모든 선택지에서 이상한 선택지를 골랐을때 게임 오버 씬으로 이동
    public void WrongChoice()
    {
        SceneManager.LoadScene("GameOver");
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
