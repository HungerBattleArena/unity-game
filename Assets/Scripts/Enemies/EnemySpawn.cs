using System.Collections;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float enemySpawnInterval = 5f;
    [SerializeField] private float minimumSpawnInterval = 2f;
    [SerializeField] private float spawnIntervalDecrease = 0.5f;

    private void Start()
    {
        StartCoroutine(SpawnEnemy(enemyPrefab, enemySpawnInterval));
    }

    private IEnumerator SpawnEnemy(GameObject monster, float interval)
    {
        yield return new WaitForSeconds(interval);
        Instantiate(monster, new Vector3(Random.Range(-10f, 10f), Random.Range(-5f, 5f), 0), Quaternion.identity);

        // Make enemies spawn more frequently over time
        float nextInterval = Mathf.Max(minimumSpawnInterval, interval - spawnIntervalDecrease);
        StartCoroutine(SpawnEnemy(monster, nextInterval));
    }

    public void SpawnEnemyManually(float? x = null, float? y = null)
    {
        float spawnX = x ?? Random.Range(-10f, 10f);
        float spawnY = y ?? Random.Range(-5f, 5f);
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
