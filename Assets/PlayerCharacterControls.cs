using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacterControls : MonoBehaviour
{
    public Spawner gun = null; // by default a null reference. 
    public CharacterMovement movement;

    InputAction attackAction;
    InputAction moveAimAction;
    InputAction jumpAction;

    private void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        moveAimAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");

        gun = GetComponentInChildren<Spawner>();
        movement = GetComponent<CharacterMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if(jumpAction.WasPressedThisFrame())
        {
            movement.Jump();
        }

        gun.isSpawning = attackAction.IsPressed();
        Vector2 moveAimValue = moveAimAction.ReadValue<Vector2>();
        gun.transform.right = moveAimValue;
        Debug.DrawRay(gun.transform.position, moveAimValue * 2, Color.red); // draw the input vector

        movement.moveInput = moveAimValue;
    }
}
