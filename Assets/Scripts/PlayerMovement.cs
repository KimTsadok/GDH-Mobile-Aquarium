
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private float horizontalInput;
    private float touchStartX;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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
        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );
    }
}
