using UnityEngine;

public class DamageOnContact : MonoBehaviour
{
    //Properties
    public int damage = 1;
    public bool destroySelfOnDamage = true;
    public bool destroySelfOnContact = false;

    public GameObject spawnOnDamage = null; // Prefab to spawn when a hit deals damage
    public GameObject spawnOnContact = null; // Prefab to spawn when hit but no damage

    //Functions
    void DealDamageTo(GameObject objectToDamage)
    {
        //Get Damageable
        Damageable hp = objectToDamage.GetComponent<Damageable>();
        if (hp != null) // Damageable
        {
            hp.TakeDamage(damage);

            if (destroySelfOnDamage)
            {
                Destroy(gameObject);
            }

            if(spawnOnDamage) // We hit a damageable
            {
                //Spawn prefab at our position 
                GameObject justSpawned = Instantiate(spawnOnDamage, transform.position, Quaternion.identity);
                Destroy(justSpawned, 0.2f);
            }
        } else // Not damageable
        {
            if(destroySelfOnContact)
            {
                Destroy(gameObject);
            }

            if(spawnOnContact) // We hit a non-damageable
            {
                GameObject justSpawned = Instantiate(spawnOnContact, transform.position, Quaternion.identity);
                Destroy(justSpawned, 0.2f);
            }
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        DealDamageTo(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        DealDamageTo(collider.gameObject);
    }
}
