using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public UnityEngine.Events.UnityEvent onGoalReached;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<PlayerCharacterControls>())
        {
            onGoalReached.Invoke();
            Debug.Log("You Win!");
        }
    }
}
