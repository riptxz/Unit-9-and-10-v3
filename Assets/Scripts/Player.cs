using UnityEngine;

public class Player : MonoBehaviour
{
    public Transform spaceMan;
    public Rigidbody rb;

    public bool isGrounded;

    public float jumpPower = 5f;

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
        if(spaceMan.position.z > 45.5f)
        {
            spaceMan.position += new Vector3(0, 0, -2f);
        }
        
    }

    public void MoveRight()
    {
        if(spaceMan.position.z < 50.5f)
        {
            spaceMan.position += new Vector3(0, 0, 2f);
        } 
    }

    public void Jump()
    {
        if(isGrounded)
        {
            rb.linearVelocity = new Vector3(0, 5, 0);
        }
    }

    private void OnCollisionEnter(Collision col)
    {
        if(col.gameObject.tag == "Path")
        {
            Debug.Log("Grounded");
            isGrounded = true;
        }
    }


}
