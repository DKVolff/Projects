using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed = 3f;
    public Rigidbody2D rb2d;
    public GameObject groundCheck;
    public int maxJumps = 2;
    public int currentJumps = 2;
    public bool isGrounded;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        rb2d.velocity = new Vector2(Input.GetAxisRaw("Horizontal") * playerSpeed, rb2d.velocity.y);
        if (Input.GetKeyDown(KeyCode.Space) && currentJumps > 0)
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, 0);
            rb2d.AddForce(new Vector2(0, 200));
            currentJumps--;
        }


    }
}
