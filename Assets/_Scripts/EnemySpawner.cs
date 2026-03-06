using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public float spawnRate = 2f;
    public float minSpawnRadius = 4f;
    public float maxSpawnRadius = 7f;

    private Transform player;

    void Start()
    {
        GameObject p = GameObject.Find("Player");

        if (p != null)
        {
            player = p.transform;
            InvokeRepeating(nameof(SpawnEnemy), 1f, spawnRate);
        }
        else
        {
            Debug.LogError("Player not found in scene!");
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || player == null)
        {
            Debug.LogWarning("Missing prefab or player!");
            return;
        }

        Vector2 direction = Random.insideUnitCircle.normalized;
        float distance = Random.Range(minSpawnRadius, maxSpawnRadius);
        Vector2 spawnPosition = (Vector2)player.position + direction * distance;

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}