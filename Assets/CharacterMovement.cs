using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 6;
    public float jumpSpeed = 10;
    public bool isGrounded = false;
    public Vector2 moveInput;
    public bool isJumpRequested = false;
    public Transform groundCheck;
    public int terrainLayerMask;

    //Audio
    public AudioSource jumpAudioSource;
    public AudioSource runAudioSource;
    

    private void Start()
    {
        terrainLayerMask = LayerMask.GetMask("Terrain");
        rb = GetComponent<Rigidbody2D>(); // Method to find the Rigidbody2D component attached to the GameObject
    }

    void Update() // Each frame e.g. 60 Hz
    {
        //Want footstep sound to play when..
        if(moveInput.x != 0 && isGrounded) //1. When we are trying to run, AND on the ground, AND
        {
            if (runAudioSource) // 2. The AudioSource reference is not null
            {
                if(!runAudioSource.isPlaying)  //3. It's NOT already playing
                {
                    runAudioSource.Play();
                }
            }
        }
       

        rb.linearVelocityX = moveInput.x * moveSpeed;

        if(isJumpRequested)
        {
            Jump();
        }

        //If no ground ahead, then jump
        Collider2D groundCollision = Physics2D.OverlapCircle(
            (Vector2)groundCheck.position,
            0.2f,
            terrainLayerMask
            );
        isGrounded = groundCollision != null;
    }

    public void Jump()
    {       
        //if (boolean expression) {CONTENTS} will execute statements following if the bool expression evaluates to true
        if (isGrounded)
        {
            if(jumpAudioSource) // Check if not null
            {
                jumpAudioSource.Play();
            }
            rb.linearVelocityY = jumpSpeed;
            isJumpRequested = false;
        }
    }
}
