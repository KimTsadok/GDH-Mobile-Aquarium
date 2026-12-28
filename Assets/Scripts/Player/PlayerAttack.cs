using System.Runtime.InteropServices;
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
        HandleTouchInput();
    }


    private void HandleTouchInput()
    {
        // detect left mouse key pressed for pc
        // and detect single tap for touch screen
        if (Touchscreen.current != null || Mouse.current != null)
        {
           if (Mouse.current) // Touchscreen.current.primaryTouch.tap ||
            {
                Debug.Log("A press has been detected ");
            }            
        }
    }

    public void Attack()
    {
        
    }

    
}
