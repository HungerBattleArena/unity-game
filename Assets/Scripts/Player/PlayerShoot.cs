using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField]
    private GameObject bulletPrefab;
    [SerializeField]
    private float bulletSpeed;
    [SerializeField]
    private float timeBetweenBullets = 0.5f;
    
    private float shootCooldown = 0f;


    void Update()
    {
        // Decrease cooldown timer
        if (shootCooldown > 0f)
        {
            shootCooldown -= Time.deltaTime;
        }

        // Check if player wants to shoot and cooldown is ready
        if (Mouse.current != null)
        {
            if (shootCooldown <= 0f)
            {
                FireBullet();
                shootCooldown = timeBetweenBullets;
            }
        }
    }

    // private void FireBullet()
    // {
    //     Vector3 mouseScreen = Mouse.current.position.ReadValue();
    //     Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);
    //     mouseWorld.z = 0f;
    //     Vector2 direction = (mouseWorld - transform.position).normalized;

    //     GameObject bullet = Instantiate(
    //         bulletPrefab,
    //         transform.position,
    //         Quaternion.identity
    //     );

    //     Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
    //     rb.linearVelocity = direction * bulletSpeed;

    //     float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    //     bullet.transform.rotation = Quaternion.Euler(-1, 0, angle);
    // }

    private void FireBullet()
    {
        // Find the nearest enemy
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        
        if (enemies.Length == 0)
        {
            // No enemies found, don't shoot
            return;
        }

        // Find the nearest enemy
        GameObject nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;
            
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy == null)
        {
            return;
        }

        // Calculate direction to nearest enemy
        Vector2 direction = (nearestEnemy.transform.position - transform.position).normalized;

        // Instantiate bullet
        GameObject bullet = Instantiate(
            bulletPrefab,
            transform.position,
            Quaternion.identity
        );

        // Set bullet velocity
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * bulletSpeed;
        }

        // Rotate bullet to face direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
