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

    void HandleMovement()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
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
