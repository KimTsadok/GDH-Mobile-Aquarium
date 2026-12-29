using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerAttack : MonoBehaviour
{
    // detect and follow AttackPoint
    // detect taps seperately from swipes, validate theyre in the correct range
    // use attackpoint to launch trident in the direction of the tap
    // calculate launch direction, launch the trident while disabling the held trident
    // implement trident projectile movement and rotation
    // restore held trident 
    // implement collision and damage (with enemies and obstacles)

    float touchStartTime, maxTapDuration;
    //bool isDragged = false;
    [SerializeField] Transform attackPoint;
    [SerializeField] GameObject heldTrident, tridentProjectile;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleAttackInput();
    }


    private void HandleAttackInput()
    {
        // detect left mouse key pressed for pc
        // and detect single tap for touch screen
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Debug.Log("A mouse click was detected! ");
            }
        }
        
        if (Touchscreen.current != null)
        {
            if (Touchscreen.current.primaryTouch.tap.wasPressedThisFrame)
            {
                Debug.Log("A tap was detected! ");
            }
        }
    }

    public void Attack()
    {
        
    }

    
}
