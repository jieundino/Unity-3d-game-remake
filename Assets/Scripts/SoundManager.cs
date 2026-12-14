using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 이건 안 쓰는 스크립트!!! 근데 중간 중간 참고할 수도 있어서 남겨둠!

[System.Serializable]
public class Sound
{
    public string name;     // 곡의 이름
    public AudioClip clip;  // 곡
}


public class SoundManager : MonoBehaviour
{
    static public SoundManager instance;

    #region singleton
    private void Awake()    // 객체 생성시 최초 실행.
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }
    #endregion singleton

    public AudioSource[] audioSourceEffects;    // 효과음을 관리하는 mp3, 배열로 생성
    public AudioSource audioSourceBgm;        // 브금을 관리하는 mp3. 메인 브금과 미니게임 브금 재생

    // 오디오 소스 1은 메인게임브금
    // 2부터 7까지는 효과음

    public string[] playSoundName;

    public Sound[] effectSounds;
    public Sound[] bgmSounds;

    // 효과음 재생
    public void PlaySE(string _name)
    {
        for (int i = 0; i < effectSounds.Length; i++)
        {
            if(_name==effectSounds[i].name)
            {
                for (int j = 0; j < audioSourceEffects.Length; j++)
                {
                    if(!audioSourceEffects[j].isPlaying)
                    {
                        playSoundName[j] = effectSounds[i].name;
                        audioSourceEffects[j].clip = effectSounds[i].clip;
                        audioSourceEffects[j].Play();
                        return;
                    }
                }
                Debug.Log("모든 가용 AudioSource가 사용 중입니다.");
                return;
            }
        }
        Debug.Log(_name + "사운드가 SoundManager에 등록되지 않았습니다.");
    }

    // 모든 효과음들 멈춤
    public void StopAllSE()
    {
        for (int i = 0; i < audioSourceEffects.Length; i++)
        {
            audioSourceEffects[i].Stop();
        }
    }

    // 특정 효과음 사운드 멈춤
    public void StopSE(string _name)
    {
        for (int i = 0; i < audioSourceEffects.Length; i++)
        {
            if(playSoundName[i]==_name)
            {
                audioSourceEffects[i].Stop();
                return;
            }
        }
        Debug.Log("재생 중인"+_name+"사운드가 없습니다.");
    }

    // 브금 재생 (메인에서는 메인 브금 재생하고 미니게임에선 미니겜 브금 재생함)
    // 메인은 메인 게임 씬.
    // 미니게임은 서재 미니게임, 화장실 미니게임, 애너그램 미니게임
    public void PlayBgm(string _name)
    {
        for (int i = 0; i < bgmSounds.Length; i++)
        {
            if (_name == bgmSounds[i].name)
            {
                if (!audioSourceBgm.isPlaying)
                {
                    audioSourceBgm.clip = bgmSounds[i].clip;
                    audioSourceBgm.Play();
                    return;
                }

                Debug.Log("모든 가용 AudioSource가 사용 중입니다.");
                return;
            }
        }
        Debug.Log(_name + "브금이 SoundManager에 등록되지 않았습니다.");
    }

    // 브금 멈춤
    public void StopBgm()
    {
        audioSourceBgm.Stop();
    }

}
