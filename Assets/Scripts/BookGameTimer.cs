using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BookGameTimer : MonoBehaviour
{
    public Text timeText;

    //0초가 되면 뜨는 패널, 이 패널이 뜨면 원래 씬으로 돌아간다.
    public GameObject GamePanel;

    //public Text gameOverText;
    private int displayedSeconds = 20;
    float time = 20; //제한 시간 30초

    public bool isClear;
    public GameObject BookSpawner;

    public FinalManager Final;

    // Start is called before the first frame update
    void Start()
    {
        //제한시간 30초
        timeText.text = "20";
        isClear = false;

        Final = FindObjectOfType<FinalManager>();
    }

    //돌아가기 버튼을 누르면 서재로 되돌아감
    public void ReturnLibraryGame()
    {
        Final.isBath = true;
        Final.PlaySoundEffect("KEY");
        SceneManager.LoadScene("StudyRoom");
        isClear = true;
    }

    void Update()
    {
        time -= Time.deltaTime;
        int seconds = Mathf.Max(0, Mathf.CeilToInt(time));
        if (seconds != displayedSeconds)
        {
            displayedSeconds = seconds;
            timeText.text = seconds.ToString();
        }

        //만약 0초가 되었을 경우
        if(time <= 0)
        {
            Time.timeScale = 0;
            GamePanel.SetActive(true);

            timeText.text = "0";

            Destroy(BookSpawner);

            //isClear = true;
        }

        if (isClear)
        {
            Time.timeScale = 1f;
        }

        /*//만약 0초가 되었을 경우
        if (sec <= 0)
        {
            timeText.text = 0.ToString();
        }
        else
        {
            timeText.text = sec.ToString();
        }*/
    }
}
