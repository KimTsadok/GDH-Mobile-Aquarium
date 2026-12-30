using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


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
    [SerializeField] GameObject heldTrident, tridentPrefab;
    [SerializeField] ResponsiveForeground responsiveFore;
    private bool isAttacking = false;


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
        if (isAttacking || Time.timeScale == 0f) 
        return;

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
                Vector2 direction = (Vector2)(worldPos - attackPoint.position);
                direction = direction.normalized;
                // launch the trident to that direction while simultaneously disabling the held trident, for a few secs and then enabling held trident
                // and disabling projectile trident
                
                if (direction != Vector2.zero)
                {
                    isAttacking = true;
                    
                    // instantiate proejctile
                    GameObject tridentProj = Instantiate(tridentPrefab ,attackPoint.position, Quaternion.identity);
                    TridentProjectile projectile = tridentProj.GetComponent<TridentProjectile>();
                    projectile.Initialize(direction);

                    heldTrident.SetActive(false);
                    StartCoroutine(RestoreTrident(tridentProj));               
                }
            
                
            }

            else Debug.Log("Invalid attack! above attack point ");

        }

        else Debug.Log("Invalid attack! ");

    }

    private bool IsValidArea(Vector2 position)
    {
        // Reject positions outside the gameplay camera
        if (!Camera.main.pixelRect.Contains(position))
        {
            return false;
        }

        Canvas canvas = responsiveFore.GetComponent<Canvas>();
        Camera uiCamera = canvas.worldCamera;

        RectTransform left = responsiveFore.leftForeground;
        RectTransform right = responsiveFore.rightForeground;

        // Retrieve the actual inner edges in world space
        Vector3 leftEdge = left.TransformPoint(new Vector3(left.rect.xMax, left.rect.center.y, 0));

        Vector3 rightEdge = right.TransformPoint(new Vector3(right.rect.xMin, right.rect.center.y, 0));

        // Convert foreground edges into screen coordinates
        float minX = uiCamera.WorldToScreenPoint(leftEdge).x;
        float maxX = uiCamera.WorldToScreenPoint(rightEdge).x;

        Debug.Log($"Tap X: {position.x}, Min X: {minX}, Max X: {maxX}");

        return position.x >= minX && position.x <= maxX;
    }

    private IEnumerator RestoreTrident(GameObject projectile)
    {
        yield return new WaitUntil(() => projectile == null);

        heldTrident.SetActive(true);
        isAttacking = false;
    }
    
}
