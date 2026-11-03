using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 6;
    public float jumpSpeed = 10;
    public bool isGrounded = false;
    public Vector2 moveInput;
    public bool isJumpRequested = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Method to find the Rigidbody2D component attached to the GameObject
    }

    void Update() // Each frame e.g. 60 Hz
    {
        rb.linearVelocityX = moveInput.x * moveSpeed;

        if(isJumpRequested)
        {
            Jump();
        }
    }

    public void Jump()
    {       
        //if (boolean expression) {CONTENTS} will execute statements following if the bool expression evaluates to true
        if (isGrounded)
        {
            rb.linearVelocityY = jumpSpeed;
            isJumpRequested = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
}
