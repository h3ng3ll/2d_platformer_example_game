using UnityEngine;

public class Controls : MonoBehaviour
{
    public bool moveRight = false;
    public bool moveLeft = false;
    public bool jump = false;

    public Rigidbody2D rb;
    public float movespeed;
    public float jumpHeight;


    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundMask;
    private bool onGround;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        onGround = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundMask
        );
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

        Jump();
    }


    void Jump()
    {
        bool canJump = (Input.GetKey(KeyCode.Space) || jump) &&
                       onGround;

        if (canJump)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpHeight
            );
            jump = false;
        }
    }
}