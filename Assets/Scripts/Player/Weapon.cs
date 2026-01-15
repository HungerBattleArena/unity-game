using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Camera.main != null)
        {
            // Get mouse position in screen coordinates
            Vector3 mouseScreen = Mouse.current.position.ReadValue();
            
            // Convert to world coordinates
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);
            mouseWorld.z = 0f;
            
            // Calculate direction from weapon to mouse
            Vector2 direction = (mouseWorld - transform.position).normalized;
            
            // Calculate angle in degrees
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            
            // Check if mouse is on the left side
            bool mouseOnLeft = mouseWorld.x < transform.position.x;
            
            // Reverse direction when mouse is on the left side
            if (mouseOnLeft)
            {
                angle += 180f;
            }
            
            // Apply rotation to weapon
            transform.rotation = Quaternion.Euler(0, 0, angle);
            
            // Always keep Y scale positive to prevent flipping when parent flips
            Vector3 localScale = transform.localScale;
            localScale.y = Mathf.Abs(localScale.y);
            transform.localScale = localScale;
            
            // Ensure sprite renderer doesn't flip on Y axis
            if (spriteRenderer != null)
            {
                spriteRenderer.flipY = false;
            }
        }
    }
}
