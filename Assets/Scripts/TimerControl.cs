using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TimerControl : MonoBehaviour
{

    public Text[] timeText;
    //public Text gameOverText;
    public float thisgametime = 600f; //제한 시간 600초 10분
    int min, sec;
    private int displayedMinutes = -1;
    private int displayedSeconds = -1;

    private bool isEnd = false;

    [SerializeField]
    private GameObject toEndGamePanel;

    // Start is called before the first frame update
    void Start()
    {
        //제한시간 10:00
        timeText[0].text = "10";
        timeText[1].text = "00";

        toEndGamePanel = GameObject.Find("Canvas").transform.Find("toEndGamePanel").gameObject;
        toEndGamePanel.SetActive(false);
    }

    //dontdestoryobject
    private void Awake()
    {
        var obj = FindObjectsOfType<DontDestoryObject>();
        if (obj.Length == 1)
        {
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        thisgametime -= Time.deltaTime;
        //timeValue = 0;

        min = (int)thisgametime / 60;
        sec = ((int)thisgametime - min * 60) % 60;

        //만약 0초가 되었을 경우
        if(min <= 0 && sec <= 0)
        {
            UpdateTimeText(0, 0);

            isEnd = true;
        }
        else
        {
            if(sec >= 60)
            {
                min += 1;
                sec -= 60;
            }
            else
            {
                UpdateTimeText(min, sec);
            }
        }

        if(isEnd)
        {
            toEndGamePanel.SetActive(true);
        }
    }


    private void UpdateTimeText(int minutes, int seconds)
    {
        if (minutes != displayedMinutes)
        {
            displayedMinutes = minutes;
            timeText[0].text = minutes.ToString();
        }
        if (seconds != displayedSeconds)
        {
            displayedSeconds = seconds;
            timeText[1].text = seconds.ToString();
        }
    }
}
