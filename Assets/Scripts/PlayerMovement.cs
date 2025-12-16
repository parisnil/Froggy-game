using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator anim;
    [SerializeField] private AudioSource jumpSound;
    [SerializeField] private AudioSource doubleJumpSound;
    [SerializeField] private AudioSource fallingSound;
    [SerializeField] private AudioSource moveSound;

    private float horizontalInput;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float jump = 5f;
    [SerializeField] private float doubleJump = 5f;
    [SerializeField] private int numberOfJumps = 1;

    private enum MovementState { idle, running, jumping, falling, doubleJumping }
    MovementState state;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    bool IsGrounded()
    {
        return Physics2D.BoxCast(sprite.bounds.center, sprite.bounds.size, 0f, Vector2.down, 0.1f, LayerMask.GetMask("Ground"));
    }

    void Update()
    {

        horizontalInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

       
        state = MovementState.idle;

        if (rb.linearVelocity.x < -0.1f)
        {
            sprite.flipX = true;
            state = MovementState.running;

        }

        if(rb.linearVelocity.x > 0.1f)
        {
            sprite.flipX = false;
            state = MovementState.running;
        }
        

        if (rb.linearVelocity.y < -0.1f)
        {
            state = MovementState.falling;
           
        }

        if (rb.linearVelocity.y > 0.1f)
        {
            if (numberOfJumps == 1) 
                state = MovementState.jumping;
            else
                state = MovementState.doubleJumping;

        }

        if (IsGrounded())
        {
            numberOfJumps = 1;
        }

        //Vanligt hopp
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump);
            jumpSound.Play();
        }

        //Dubbelhopp
        if (Input.GetKeyDown(KeyCode.Space) && numberOfJumps > 0 && !IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, doubleJump);
            numberOfJumps--;
            doubleJumpSound.Play(); 
        }

        anim.SetInteger("state", (int)state);

    }

}



