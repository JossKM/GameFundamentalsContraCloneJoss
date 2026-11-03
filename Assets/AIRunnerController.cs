using UnityEngine;

public class AIRunnerController : MonoBehaviour
{
    public CharacterMovement movement;

   // float timer = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement = GetComponent<CharacterMovement>();
        movement.moveInput = Vector2.left;
    }

    // Update is called once per frame
    void Update()
    {
        //If obstacleAhead
            movement.moveInput *= -1;


      //  timer -= Time.deltaTime;

      //  if(timer < 0)
      //  {
          //  timer = 2;
       // }
    }
}
