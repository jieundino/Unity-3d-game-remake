using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float SpawnRataMin = 2f;
    public float SpawnRateMax = 15f;

    private float spawnRate;
    private float timerAfterSpawn;

    // Start is called before the first frame update
    void Start()
    {
        timerAfterSpawn = 0f;
        spawnRate = Random.Range(SpawnRataMin, SpawnRateMax);
    }

    // Update is called once per frame
    void Update()
    {
        // 생성 시점에서 지난 시간이 증가
        timerAfterSpawn += Time.deltaTime;
        // 생성 주기 이상으로 시간이 증가하면
        if (timerAfterSpawn >= spawnRate)
        {
            // 0으로 초기화하고
            timerAfterSpawn = 0f;
            // BulletPrefab를 transform 위치와 회전으로 생성
            GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
            // 다음번 생성 간격을 다시 랜덤 지정
            spawnRate = Random.Range(SpawnRataMin, SpawnRateMax);
        }
    }

}
