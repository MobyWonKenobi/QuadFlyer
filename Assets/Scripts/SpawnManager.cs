using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject target;
    private Vector3 spawnPos;

    // Start is called before the first frame update
    void Start()
    {
        SpawnWave(5);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Target").Length == 0) // check that there are zero powerups
        {
            SpawnWave(10);
        }
    }

    void SpawnWave(int spawnNum){
        for (int i = spawnNum; i > 0; i --){
            spawnPos = new Vector3(Random.Range(-100, 400),Random.Range(10, 100),Random.Range(-100, 400));
            Instantiate(target, spawnPos, target.transform.rotation);
        }
    }
}
