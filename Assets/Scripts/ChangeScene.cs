using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public void ChangeSceneBtn1()
    {
        SceneManager.LoadScene("AnagramGame");
    }

    public void ChangeSceneBtn2()
    {
        SceneManager.LoadScene("AnagramHow");
    }

    public void ChangeSceneBtn3()
    {
        SceneManager.LoadScene("AnagramStart");
    }

    public void ChangeSceneBtn4()
    {
        SceneManager.LoadScene("AnagramGame2");
    }

    public void ChangeSceneBtn5()
    {
        SceneManager.LoadScene("AnagramGame3");
    }

    public void ExitBtn()
    {
        SceneManager.LoadScene("Game Main Scene");
    }

}
