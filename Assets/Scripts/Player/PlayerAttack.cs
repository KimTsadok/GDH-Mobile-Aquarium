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

     [SerializeField] Transform attackPoint;
    [SerializeField] GameObject heldTrident, tridentProjectile;
    [SerializeField] ResponsiveForeground responsiveFore;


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
                Vector2 mousePos = Mouse.current.position.ReadValue();
                Debug.Log("Mouse coords: " + mousePos);
                Attack(mousePos);
            }
        }
        
        if (Touchscreen.current != null)
        {
            if (Touchscreen.current.primaryTouch.tap.wasPressedThisFrame)
            {
                Debug.Log("A tap was detected! ");
                Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();
                Debug.Log("Touch coords: " + touchPos);
                Attack(touchPos);
            }
        }
    }

    public void Attack(Vector2 coords) // original screen position
    {

        if (IsValidArea(coords))
        {
            float cameraDepth = attackPoint.position.z - Camera.main.transform.position.z;
            Vector3 screenPos = new Vector3(coords.x, coords.y, cameraDepth);

            Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
            Debug.Log("Converted world position: " + worldPos);

            if (worldPos.y <= attackPoint.transform.position.y) // where the player tapped vs where the player is
            {
                // attack
                Debug.Log("Valid attack! ");
                
            }

            else Debug.Log("Invalid attack! above attack point ");

        }

        else Debug.Log("Invalid attack! ");

    }

    private bool IsValidArea(Vector2 position)
    {
        bool isInsideLeftForeground = RectTransformUtility.RectangleContainsScreenPoint(responsiveFore.leftForeground, position, Camera.main);
        bool isInsideRightForeground = RectTransformUtility.RectangleContainsScreenPoint(responsiveFore.rightForeground, position, Camera.main);

        Debug.Log("Right: " + isInsideRightForeground);
        Debug.Log("Left: " + isInsideLeftForeground);

        if (isInsideLeftForeground || isInsideRightForeground)
        {
            Debug.Log("Invalid foreground");
            return false;
        }
        
        return true;
    }

    
}
