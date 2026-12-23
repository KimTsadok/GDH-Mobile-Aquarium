using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    // detect and follow AttackPoint
    // detect taps seperately from swipes, validate their in the correct range
    // use attackpoint to launch trident in the direction of the tap
    // calculate launch directiom, launch the trident while disabling the held trident
    // implement trident projectile movement and rotation
    // restore held trident 
    // implement collision and damage (with enemies)

    float touchStartTime, maxTapDuration;
    bool isDragged = false;
    [SerializeField] Transform attackPoint;
    [SerializeField] GameObject heldTrident, tridentProjectile;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
