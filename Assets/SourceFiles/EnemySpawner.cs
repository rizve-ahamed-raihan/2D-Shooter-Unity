using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRate = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnRate);
    }

    void SpawnEnemy()
    {
        Vector2 pos = Random.insideUnitCircle.normalized * 8f;
        Instantiate(enemyPrefab, pos, Quaternion.identity);
    }
}
