using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CleaningBath : MonoBehaviour
{

    public GameObject book;

    // 효과음 사용하기 위한 멤버변수
    private CleanSoundManager cleanSound;

    private void Start()
    {
        cleanSound = FindObjectOfType<CleanSoundManager>();
    }

    void OnMouseUp()
    {
        // 효과음 재생
        cleanSound.PlaySound();
        Debug.Log("마우스클릭");
        Destroy(book);
    }

}
