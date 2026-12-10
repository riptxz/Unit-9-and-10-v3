using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System.Threading;
using Unity.VisualScripting;

public class Enemy : MonoBehaviour
{
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        
    }

    protected virtual void FireProjectile()
    {
        Instantiate(gameObject);
    }

    //protected virtual void OnTriggerEnter(Collider other)
    //{
    //    if(other.gameObject.CompareTag("DestroyProj"))
    //    {
    //        Destroy(gameObject);
    //    }
    //}
}
