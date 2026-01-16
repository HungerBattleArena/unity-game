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
    [SerializeField]
    private CircleCollider2D attackCollider;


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
        // Check if attack collider is assigned
        if (attackCollider == null)
        {
            return;
        }

        // Find enemies within the attack collider
        Vector2 center = attackCollider.bounds.center;
        float radius = attackCollider.radius * Mathf.Max(attackCollider.transform.lossyScale.x, attackCollider.transform.lossyScale.y);
        
        Collider2D[] collidersInRange = Physics2D.OverlapCircleAll(center, radius);
        
        // Filter for enemies only
        GameObject nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D col in collidersInRange)
        {
            if (col == null || !col.CompareTag("Enemy")) continue;

            GameObject enemy = col.gameObject;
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
