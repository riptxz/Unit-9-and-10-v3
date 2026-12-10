using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public Transform spaceMan;
    public Rigidbody rb;

    public bool isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MoveLeft()
    {
        if(spaceMan.position.z > 46.32f)
        {
            spaceMan.position += new Vector3(0, 0, -2f);
        }
        
    }

    public void MoveRight()
    {
        if(spaceMan.position.z < 50f)
        {
            spaceMan.position += new Vector3(0, 0, 2f);
        } 
    }

    public void Jump()
    {
        if(isGrounded == true)
        {
            rb.linearVelocity = new Vector3(0, 6, 0);
            isGrounded = false;
            Debug.Log(isGrounded);
        }
        
    }

    public void OnCollisionEnter(Collision col)
    {
        if(col.gameObject.tag == "Path")
        {
            isGrounded = true;
            Debug.Log(isGrounded);
        }

        if(col.gameObject.tag == "Projectile" || col.gameObject.tag == "Obstacle" || col.gameObject.tag == "Enemy")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
    }



}
