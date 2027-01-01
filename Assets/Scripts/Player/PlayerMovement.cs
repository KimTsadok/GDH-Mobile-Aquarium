
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private float horizontalInput;
    private float touchStartX;

    [SerializeField] ResponsiveForeground responsiveFore;
    private Collider2D playerCollider;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        horizontalInput = 0f;

        // Keyboard input
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed ||
                Keyboard.current.aKey.isPressed)
                horizontalInput = -1f;

            if (Keyboard.current.rightArrowKey.isPressed ||
                Keyboard.current.dKey.isPressed)
                horizontalInput = 1f;
        }

        // Touch input
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.isPressed)
        {
            float touchX = Touchscreen.current.primaryTouch.position.ReadValue().x;

            if (touchStartX == 0f)
                touchStartX = touchX;

            float difference = touchX - touchStartX;
            horizontalInput = Mathf.Clamp(difference / 100f, -1f, 1f);
        }
        else
        {
            touchStartX = 0f;
        }
    }

   void FixedUpdate()
    {
        GetMovementBounds(out float minX, out float maxX);

        if (minX > maxX)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        float clampedX = Mathf.Clamp(rb.position.x, minX, maxX);

        // Correct the position after an orientation change.
        if (rb.position.x != clampedX)
        {
            rb.position = new Vector2(clampedX, rb.position.y);
        }

        float desiredVelocity = horizontalInput * moveSpeed;

        // Calculate how far the player can move this physics step.
        float targetX = Mathf.Clamp(clampedX + desiredVelocity * Time.fixedDeltaTime, minX, maxX);

        float allowedVelocity = (targetX - clampedX) / Time.fixedDeltaTime;

        rb.linearVelocity = new Vector2(allowedVelocity, rb.linearVelocity.y);
    }


    private void GetMovementBounds(out float minX, out float maxX) // retrieves world space boundaries
    {
        responsiveFore.GetGameplayScreenBounds(out float screenMinX, out float screenMaxX);

        Camera cam = Camera.main;

        float depth = transform.position.z - cam.transform.position.z;

        minX = cam.ScreenToWorldPoint(new Vector3(screenMinX, 0, depth)).x;

        maxX = cam.ScreenToWorldPoint(new Vector3(screenMaxX, 0, depth)).x;

        // Account for the player's collider width and offset.
        minX += rb.position.x - playerCollider.bounds.min.x;
        maxX -= playerCollider.bounds.max.x - rb.position.x;
    }
}
