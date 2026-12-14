using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bullet : MonoBehaviour
{
    //이동속도
    public float speed = 0.005f;
    private Rigidbody bulletRigidbody;

    //0초가 되었을 때 모든 책 삭제
    public GameObject BookGameTimer;

    // Start is called before the first frame update
    void Start()
    {
        bulletRigidbody = GetComponent<Rigidbody>();

        //아래로 떨어지게 하기 위해서
        //bulletRigidbody.velocity = transform.up * speed;

    }
    void OnTriggerEnter(Collider other)
    {
        /*if (other.tag == "Player")
        {
            PlayerController playerController = other.GetComponent<PlayerController>();

            if (playerController != null)
            {
                //부딪쳤을 시에 게임오버?
                SceneManager.LoadScene("GameOver");
            }
        }*/

        if (other.tag == "Wall")
        {
            Destroy(gameObject);
        }

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
