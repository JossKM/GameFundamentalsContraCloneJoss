using UnityEngine;

public class RunnerCharacterControl : MonoBehaviour
{
    CharacterMovement movement;
    public float lookAheadDistance = 1.0f; // Distance ahead to look for obstacles
    int terrainMask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement = GetComponent<CharacterMovement>();
        movement.moveInput = Vector2.right;
        terrainMask = LayerMask.GetMask("Terrain");
    }

    // Update is called once per frame
    void Update()
    {

        //Obstacle check for obstacles in front. If there is, turn around
        RaycastHit2D obstacleAhead = Physics2D.CapsuleCast(
                transform.position + new Vector3(0.0f, 0.2f, 0.0f),
                new Vector2(0.75f, 1.8f),
                CapsuleDirection2D.Vertical,
                0,
                movement.moveInput,
                lookAheadDistance,
                terrainMask
                );

        if(obstacleAhead.collider != null) //something ahead of us?
        {
          //  Debug.Log("Obstacle: " + obstacleAhead.collider.name);
            movement.moveInput *= -1;
        }

        //Look for ground in front of us, if no ground, then jump
        Vector2 groundCheckPos = (Vector2)movement.groundCheck.position + movement.moveInput * lookAheadDistance;
        Collider2D groundAhead = Physics2D.OverlapCircle(groundCheckPos, 0.1f, terrainMask);
        if(groundAhead == null)
        {
            movement.Jump();
        }
    }
}
