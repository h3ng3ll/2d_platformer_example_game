using UnityEngine;

public class Controls : MonoBehaviour
{
    public int apples = 0;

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

    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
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
        animator.SetBool(
            "onTheGround",
            onGround
        );
        animator.SetBool(
            "moving",
            Input.GetKey(KeyCode.LeftArrow) || moveLeft ||
            Input.GetKey(KeyCode.RightArrow) || moveRight
        );
        
        if (Input.GetKey(KeyCode.LeftArrow) || moveLeft)
        {
            rb.linearVelocity = new Vector2(
                -movespeed,
                rb.linearVelocity.y
            );
        }

        if (Input.GetKey(KeyCode.RightArrow) || moveRight)
        {
            rb.linearVelocity = new Vector2(
                movespeed,
                rb.linearVelocity.y
            );
        }

        Jump();
    }


    void Jump()
    {
 
        bool canJump = (Input.GetKey(KeyCode.Space) || jump) &&
                       onGround;
        
        // show jumping when press btn of some keys , and 
        /// show state till it falling
        animator.SetBool(
            "jumping",
            (Input.GetKey(KeyCode.Space) || jump) && !onGround
        );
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