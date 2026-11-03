using UnityEngine;

public class AIRunnerController : MonoBehaviour
{
    public CharacterMovement movement;
    int terrainLayerMask;
    public float lookaheadDistance = 0.5f;
    public Transform groundCheck;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement = GetComponent<CharacterMovement>();
        movement.moveInput = Vector2.left;
        terrainLayerMask = LayerMask.GetMask("Terrain");
    }

    // Update is called once per frame
    void Update()
    {
        //If obstacleAhead then flip
        //CapsuleCast ahead of us to check for a wall
        RaycastHit2D rayCollision = Physics2D.CapsuleCast(
            transform.position,
            new Vector2(0.8f, 1.3f),
            CapsuleDirection2D.Vertical,
            0,
            movement.moveInput,
            lookaheadDistance,
            terrainLayerMask
            );

        bool obstacleAhead = rayCollision.collider != null;
        if( obstacleAhead )
        {
            movement.moveInput *= -1;
        }

        //If no ground ahead, then jump
        Collider2D groundCollision = Physics2D.OverlapCircle(
            (Vector2)groundCheck.position + movement.moveInput * lookaheadDistance, 
            0.1f, 
            terrainLayerMask
            );
        bool groundAhead = groundCollision != null;

        if (!groundAhead)
        {
            movement.Jump();
        }
    }
}
