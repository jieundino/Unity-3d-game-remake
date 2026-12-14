using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{

    //#region singleton
    //private void Awake()
    //{
    //    var obj = FindObjectsOfType<GameManager>();
    //    if (obj.Length == 1)
    //    {
    //        DontDestroyOnLoad(gameObject);
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //}
    //#endregion singleton

    private TimerControl GameTime;

    // Start is called before the first frame update
    void Start()
    {
        //처음 게임 상태는 준비 상태로 설정한다.
        //gState = GameState.Ready;

        GameTime = FindObjectOfType<TimerControl>();
        
    }

    //게임 상태 상수
    /*public enum GameState
    {
        Ready,
        Run,
        Pause,
        GameOver
    }*/

    //현재의 게임 상태 변수
    //public GameState gState;

    //옵션 화면 UI 오브젝트 변수
    public GameObject gameOption;

    //메인씬 일기장 UI 오브젝트 변수
    public GameObject MainDiary;

    //게임 설명창 다음 UI 오브젝트 변수
    public GameObject FirstUI;
    public GameObject SecondUI;

    //옵션 화면 켜기
    public void OpenOptionWindow()
    {
        //옵션 창을 활성화한다.
        gameOption.SetActive(true);
        //게임 속도를 0배속으로 전환한다.
        Time.timeScale = 0f;
        //게임 상태를 일시 정지 상태로 변경한다.
        //gState = GameState.Pause;
    }

    //계속하기 옵션
    public void CloseOptionWindow()
    {
        //옵션창을 비활성화한다.
        gameOption.SetActive(false);
        //게임 속도를 1배속으로 전환한다.
        Time.timeScale = 1f;
        //게임 상태를 게임 중 상태로 변경한다.
        //gState = GameState.Run;
    }

    //다시하기 옵션
    public void RestartGame()
    {
        // 시간 초기화
        GameTime.thisgametime = 600f;

        gameOption.SetActive(false);
        //게임 속도를 1배속으로 전환한다.
        Time.timeScale = 1f;
        //현재 씬 번호를 다시 로드한다.
        SceneManager.LoadScene("GameStart");
    }

    //게임 시작 버튼을 눌렀을 시에 게임 설명창으로 넘어간다.
    public void GameDescription()
    {
        SceneManager.LoadScene("GameDescription");
    }

    //게임 종료 옵션
    public void QuitGame()
    {
        //애플리케이션을 종료한다.
        Application.Quit();
    }

    //게임 설명창에서 본게임으로 넘어감
    public void StartGame()
    {
        //게임 시작
        SceneManager.LoadScene("Game Main Scene");

    }

    public void EndReStartGame()
    {
        // 시간 초기화
        GameTime.thisgametime = 600f;

        //게임 시작
        SceneManager.LoadScene("GameStart");
    }

    //일기장 끄기
    public void MainDiaryPanel()
    {
        MainDiary.SetActive(false);
    }

    public void FirstButton()
    {
        //첫번째 설명창을 끄고
        FirstUI.SetActive(false);
        //두번째 설명창을 킨다.
        SecondUI.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        //일기장 끄기
        if (Input.GetKeyDown(KeyCode.U))
        {
            Debug.Log("일기장 끄기");
            MainDiary.SetActive(false);
        }
    }
}
