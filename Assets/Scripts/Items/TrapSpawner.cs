using UnityEngine;
using UnityEngine.InputSystem;

public class TrapSpawner : MonoBehaviour
{
    [SerializeField] private GameObject trapPrefab;
    [SerializeField] private float spawnDistance = 3f;
    [SerializeField] private float distanceRandomness = 2f; // Random distance variation

    public void SpawnAroundPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("[Trap] Player not found. Cannot spawn traps around player.");
            return;
        }

        Vector2 playerPosition = player.transform.position;

        if (trapPrefab == null)
        {
            trapPrefab = Resources.Load<GameObject>("Trap");
            if (trapPrefab == null)
            {
                Debug.LogWarning("[Trap] Trap prefab not found. Please assign a trap prefab.");
                return;
            }
        }

        // Random angle (0-360 degrees)
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        
        // Random distance variation
        float randomDistance = spawnDistance + Random.Range(-distanceRandomness, distanceRandomness);
        
        Vector2 spawnOffset = new Vector2(
            Mathf.Cos(randomAngle) * randomDistance,
            Mathf.Sin(randomAngle) * randomDistance
        );
        Vector3 spawnPosition = new Vector3(
            playerPosition.x + spawnOffset.x,
            playerPosition.y + spawnOffset.y,
            0f
        );

        Instantiate(trapPrefab, spawnPosition, Quaternion.identity);
    }
}
