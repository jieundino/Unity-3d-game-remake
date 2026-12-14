using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CleanSoundManager : MonoBehaviour
{
    // 효과음
    public AudioClip cleanSound;

    AudioSource audioSource;

    //private GameObject[] books;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        //for (int i = 0; i < 15; i++)
        //{
        //    books[i] = GameObject.FindWithTag("Book");
        //}
    }

    void Update()
    {

    }

    // 효과음 재생 메소드
    void PlaySoundEffect(string action)
    {
        switch (action)
        {
            case "CLEAN":
                audioSource.clip = cleanSound;
                break;
        }
        audioSource.Play();
    }

    public void PlaySound()
    {
        PlaySoundEffect("CLEAN");
    }
}
