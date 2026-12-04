using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyProjectile : Enemy
{
    public GameObject enemyProjectile;
    public GameObject enemy;
    Rigidbody projectileRb;

    public float shootCooldown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
       
    }

    // Update is called once per frame
    protected override void Update()
    {
        FireProjectile();
    }

    protected override void FireProjectile()
    {
        shootCooldown += Time.deltaTime;

        if (shootCooldown > 2)
        {
            GameObject enemyprojectile = Instantiate(enemyProjectile, transform.position, Quaternion.identity);
            projectileRb = enemyprojectile.GetComponent<Rigidbody>();
            projectileRb.linearVelocity = new Vector3 (20, 0, 0);

            shootCooldown = 0;

        }
    }
}
