using System.Diagnostics;
using UnityEngine;


public class Bullet : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
       RemoveWhenOutOfBounds();
    }

    [System.Obsolete]
    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
        if (other.gameObject.tag == "Enemy")
        {
            float playerDamage = PlayerStats.Instance.Damage;
            other.gameObject.GetComponent<Enemy>().TakeDamage(playerDamage);
        }        
    }

    private void RemoveWhenOutOfBounds()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            cam = FindFirstObjectByType<Camera>();
        }
        
        if (cam != null)
        {
            // For orthographic cameras (2D), calculate bounds directly
            if (cam.orthographic)
            {
                float orthoSize = cam.orthographicSize;
                float aspect = cam.aspect;
                float orthoWidth = orthoSize * aspect;
                
                Vector3 camPos = cam.transform.position;
                Vector3 bulletPos = transform.position;
                
                // Check if bullet is outside camera bounds (with margin)
                float margin = 1f;
                if (bulletPos.x < camPos.x - orthoWidth - margin ||
                    bulletPos.x > camPos.x + orthoWidth + margin ||
                    bulletPos.y < camPos.y - orthoSize - margin ||
                    bulletPos.y > camPos.y + orthoSize + margin)
                {
                    Destroy(gameObject);
                }
            }
            else
            {
                // For perspective cameras, use viewport check
                Vector3 viewportPosition = cam.WorldToViewportPoint(transform.position);
                
                // Destroy if outside viewport bounds or behind the camera
                if (viewportPosition.z < 0 || 
                    viewportPosition.x < -0.1f || viewportPosition.x > 1.1f ||
                    viewportPosition.y < -0.1f || viewportPosition.y > 1.1f)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
