using UnityEngine;

public class Damageable : MonoBehaviour
{
    public int HP = 1;
    public UnityEngine.Events.UnityEvent onDeath;

    public void TakeDamage(int damage)
    {
        HP -= damage;

        if(HP <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if(onDeath != null)
        {
            onDeath.Invoke();
        }
        Destroy(gameObject);
    }
} 
