using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playercontroler : MonoBehaviour
{
    private bool grounded = true;
    public Rigidbody2D rb2d;

    private void OnTriggerStay2D(Collider2D collision)
    {
        grounded = true;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        grounded = true;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        grounded = false;
    }
    
    void Update()
    {
        ProcessInput();
        CheckIfDead();
    }
    void CheckIfDead()
    {
        if (transform.position.y < -12)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    void ProcessInput()
    {
        rb2d.linearVelocity = new Vector2(0, rb2d.linearVelocity.y);
        if (Input.GetKey(KeyCode.RightArrow))
        {
            rb2d.linearVelocity = new Vector2(10, rb2d.linearVelocity.y);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rb2d.linearVelocity = new Vector2(-10, rb2d.linearVelocity.y);
        }
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb2d.AddForce(new Vector2(0, 600));
        }
        
    }

}
