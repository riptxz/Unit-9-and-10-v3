using NUnit.Framework;
using System;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject pathPrefab1;
    public GameObject pathPrefab2;

    public GameObject enviromentPrefab;
    

    public bool canSpawn;
    public bool canSpawnLevel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        ChoosePath();

        if (canSpawnLevel)
        {
            Instantiate(enviromentPrefab, new Vector3(-69.3f, 2.2f, 39.3f), Quaternion.identity);
            canSpawnLevel = false;
        }
    }

    public void ChoosePath()
    {
        System.Random rng = new System.Random();
        int RandomNum = rng.Next(0, 3);  // Between 0 to 3

        if(RandomNum == 0 && canSpawn)
        {
            Instantiate(pathPrefab1, new Vector3(-92.8f, 8.88f, 48.6f), Quaternion.identity);
            canSpawn = false;
        }

        if (RandomNum == 1 && canSpawn)
        {
            Instantiate(pathPrefab2 , new Vector3(-92.8f, 8.88f, 48.6f), Quaternion.identity);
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

       if(other.gameObject.CompareTag("SpawnLevel"))
       {
            canSpawnLevel = true;
       }
    }
}
