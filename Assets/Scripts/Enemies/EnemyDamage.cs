using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
     public int contactDamage = 1;

     private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Enemy touched the Player");
            Debug.Log("Player takes " + contactDamage + " damage");
        }
    }
}
