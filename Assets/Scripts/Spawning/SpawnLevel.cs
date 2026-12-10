using System;
using UnityEngine;

public class SpawnLevel : MonoBehaviour
{
    public GameObject enviromentPrefab;
    bool canSpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(canSpawn)
        {
            Instantiate(enviromentPrefab, new Vector3(-69.3f, 2.2f, 39.3f), Quaternion.identity);
            canSpawn = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("SpawnLevel"))
        {
            Debug.Log("Spawned");
            canSpawn = true;
        }
    }
}
