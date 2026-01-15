using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    private PlayerStats _playerStats;

    void Start()
    {
        _playerStats = GetComponent<PlayerStats>();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    /// <summary>
    /// Handles player movement for both keyboard (desktop) and touch (mobile).
    /// - Keyboard: arrow keys
    /// - Touch: player moves towards the touch position on the screen
    /// </summary>
    void HandleMovement()
    {
        Vector2 input = Vector2.zero;

        // TOUCH CONTROLS (mobile / touch devices)
        // Move the player towards the point being touched on the screen.
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            Vector2 touchScreenPos = Touchscreen.current.primaryTouch.position.ReadValue();

            // Convert screen position to world position
            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(touchScreenPos.x, touchScreenPos.y, -cam.transform.position.z));
                Vector2 direction = (Vector2)worldPos - rb.position;
                input = direction.normalized;
            }
        }
        // KEYBOARD CONTROLS (editor / desktop)
        else if (Keyboard.current != null)
        {
            // Use arrow keys instead of WASD
            if (Keyboard.current.leftArrowKey.isPressed) input.x -= 1;
            if (Keyboard.current.rightArrowKey.isPressed) input.x += 1;
            if (Keyboard.current.downArrowKey.isPressed) input.y -= 1;
            if (Keyboard.current.upArrowKey.isPressed) input.y += 1;
        }

        input = input.normalized;

        if (_playerStats != null)
        {
            rb.linearVelocity = input * _playerStats.Speed;
        }
    }
}
