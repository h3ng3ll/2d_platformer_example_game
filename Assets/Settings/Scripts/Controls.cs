using UnityEngine;

public class Controls : MonoBehaviour
{
    public bool moveRight = false;
    public bool moveLeft = false;


    public Rigidbody2D rb;
    public float movespeed;
    public float jumpHeight;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rb.linearVelocity = new Vector2(
                -movespeed,
                rb.linearVelocity.y
            );
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            rb.linearVelocity = new Vector2(
                movespeed,
                rb.linearVelocity.y
            );
        }


        if (moveRight)
        {
            rb.linearVelocity = new Vector2(
                movespeed, rb.linearVelocity.y
            );
        }

        if (moveLeft)
        {
            rb.linearVelocity = new Vector2(
                -movespeed, rb.linearVelocity.y
            );
        }
    }

    void Jump()
    {
        rb.velocity = new Vector2(
            rb.velocity.x,
            jumpHeight
        );
    }
}