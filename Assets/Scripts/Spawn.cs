using NUnit.Framework;
using System;
using UnityEditor;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject pathPrefab1;
    public GameObject pathPrefab2;
    public GameObject pathPrefab3;
    public GameObject pathPrefab4;

    public bool canSpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        ChoosePath();
    }

    public void ChoosePath()
    {
        System.Random rng = new System.Random();
        int RandomNum = rng.Next(0, 3);  // Between 0 to 3

        if(RandomNum == 0 && canSpawn)
        {
            Instantiate(pathPrefab1, new Vector3(-3.94f, 29.15256f, 49.34f), Quaternion.identity);
            canSpawn = false;
        }

        if (RandomNum == 1 && canSpawn)
        {
            Instantiate(pathPrefab2 , new Vector3(-3.94f, 29.15256f, 49.34f), Quaternion.identity);
            canSpawn = false;
        }

        if (RandomNum == 2 && canSpawn)
        {
            Instantiate(pathPrefab3 , new Vector3(-3.94f, 29.15256f, 49.34f), Quaternion.identity);
            canSpawn = false;
        }

        if (RandomNum == 3 && canSpawn)
        {
            Instantiate(pathPrefab4, new Vector3(-3.94f, 29.15256f, 49.34f), Quaternion.identity);
            canSpawn = false;
        }

    }


    private void OnTriggerEnter(Collider other)
    {
       if(other.gameObject.CompareTag("Spawn"))
       {
            Debug.Log("Spawned");
            canSpawn = true;
       }
    }
}
