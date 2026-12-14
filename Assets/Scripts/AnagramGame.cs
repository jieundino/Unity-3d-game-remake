using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnagramGame : MonoBehaviour
{
    private bool isTV = false;    // 플레이어가 TV 주변 다가가면 활성화 되는 변수
    private bool isGame = false;

    [SerializeField]
    private GameObject AnagramGamePanel;     // 다가가고 플레이어가 G키를 누르면 뜨는 패널

    [SerializeField]
    private GameObject AnagramStartPanel;     // 다가가고 플레이어가 G키를 누르면 뜨는 패널


    public FinalManager Final;

    //private void Awake()
    //{
    //    var obj = FindObjectsOfType<AnagramGame>();
    //    if (obj.Length == 1)
    //    {
    //        DontDestroyOnLoad(gameObject);
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //}

    void Start()
    {
        Final = FindObjectOfType<FinalManager>();

        AnagramGamePanel.SetActive(false);
        AnagramStartPanel.SetActive(false);

        AnagramGamePanel =GameObject.Find("Canvas").transform.Find("AnagramGamePanel").gameObject;
        AnagramStartPanel = GameObject.Find("Canvas").transform.Find("AnagramStartPanel").gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            if (Final.isTvOn)
            {
                isGame = true;
            }
            else
            {
                isTV = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            isTV = false;
            isGame = false;

        }

    }

    void Update()
    {
        if (isGame)
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                Debug.Log("TV 켜기");
                AnagramStartPanel.SetActive(true);
            }
        }
        else if (isTV)
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                Debug.Log("TV 조사");
                AnagramGamePanel.SetActive(true);
            }

        }

    }

    public void OnclickClose()
    {
        AnagramGamePanel.SetActive(false);
    }

    public void OnclickStart()
    {
        SceneManager.LoadScene("AnagramStart");
        AnagramGamePanel.SetActive(false);
    }
}