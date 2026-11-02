using UnityEngine;
using UnityEngine.TerrainUtils;

//We want this to be a kind of Pawn class, that can be controlled by different Controllers, Player or AI
public class CharacterMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 6;
    public float jumpSpeed = 10;
    public bool isGrounded = false;
    public Vector2 moveInput;
    public bool jumpRequested = false;
    public Transform groundCheck;
    int terrainMask;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Method to find the Rigidbody2D component attached to the GameObject
        terrainMask = LayerMask.GetMask("Terrain");
    }

    void Update() // Each frame e.g. 60 Hz
    {
        //Look for ground below us
        Vector2 groundCheckPos = (Vector2)groundCheck.position;
        Collider2D groundUnderneath = Physics2D.OverlapCircle(groundCheckPos, 0.2f, terrainMask);
        isGrounded = groundUnderneath != null;

        // Read the "Move" action value, which is a 2D vector
        rb.linearVelocityX = moveInput.x * moveSpeed;

        if(jumpRequested)
        {
            Jump();
        }
    }

    public void Jump()
    {
        if(isGrounded)
        {
            rb.linearVelocityY = jumpSpeed;
            jumpRequested = false;
        }
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    isGrounded = true;
    //}

    //private void OnCollisionExit2D(Collision2D collision)
    //{
    //    isGrounded = false;
    //}
}
