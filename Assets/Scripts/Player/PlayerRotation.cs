using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRotation : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        // Lock Z axis position and rotation (stay in 2D plane)
        Vector3 pos = transform.position;
        pos.z = 0f;
        transform.position = pos;
        transform.rotation = Quaternion.identity;

        // Find nearest enemy to decide facing direction
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0)
        {
            return;
        }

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

        if (nearestEnemy == null) return;

        // Flip player to face nearest enemy horizontally
        float dx = nearestEnemy.transform.position.x - transform.position.x;
        if (dx < 0f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (dx > 0f)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        // If dx is 0, keep current facing
    }
}
