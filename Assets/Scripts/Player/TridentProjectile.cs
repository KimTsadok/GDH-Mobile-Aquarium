using UnityEngine;

public class TridentProjectile : MonoBehaviour
{
    [SerializeField] float projectileSpeed = 10f;
    private Rigidbody2D rb;
    [SerializeField] float lifeTime = 2f;


    void Awake()
    {
       
        rb = GetComponent<Rigidbody2D>(); 
    }


    public void Initialize(Vector2 direction)
    {
        
        rb.linearVelocity = direction * projectileSpeed;
        Destroy(gameObject, lifeTime);
    }
}
