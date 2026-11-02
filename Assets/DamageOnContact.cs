using UnityEngine;

public class DamageOnContact : MonoBehaviour
{
    public bool deleteOnDamage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Check if we overlap with something damageable
        Damageable damageable = collision.GetComponent<Damageable>();
        if (damageable != null)
        {
            // Can damage it!

            if(deleteOnDamage)
            {
                Destroy(gameObject); // Destroy Self
            }

            Destroy(damageable.gameObject);
        }
    }
}
