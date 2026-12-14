using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalManager : MonoBehaviour
{
    // 캔버스의 자식 객체로 있음

    public bool isTvOn = false;

    // 체스밑에서 열쇠 찾기 전에는 서재 못 들어감
    public bool isLibrary = false;

    // 북 게임에서 열쇠 찾기 전에는 화장실 못 들어감
    public bool isBath = false;


    // 키 얻으면 나오는 소리
    public AudioClip GetKey;

    AudioSource audioSource;

    // Start is called before the first frame update
    private void Awake()
    {
        //열리자마자 오디오소스 컴포넌트 가져오기
        audioSource = GetComponent<AudioSource>();
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    // 효과음 재생 메소드
    public void PlaySoundEffect(string action)
    {
        switch (action)
        {
            case "KEY":
                audioSource.clip = GetKey;
                //presentMusic = "mainHome";
                break;
        }
        audioSource.Play();
    }
}
