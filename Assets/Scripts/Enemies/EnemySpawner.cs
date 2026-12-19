using UnityEngine;
public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject enemyPrefab;
    public RectTransform leftForeground;
    public RectTransform rightForeground;

    [Header("Spawn Settings")]
    public int maxEnemies = 3;
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 5f;
    public float spawnChance = 0.6f;
    private float spawnTimer;
    private int activeEnemyCount = 0;
    public void EnemyDestroyed()
{
    activeEnemyCount--;
}

    void Start()
    {
        spawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            TrySpawnEnemy();

            spawnTimer = Random.Range(
                minSpawnInterval,
                maxSpawnInterval
            );
        }
    }

    void TrySpawnEnemy()
{
    if (activeEnemyCount >= maxEnemies)
    {
        return;
    }

    if (Random.value > spawnChance)
    {
        return;
    }

    GameObject newEnemy = Instantiate(enemyPrefab);

    EnemyScroll enemyScript = newEnemy.GetComponent<EnemyScroll>();
    enemyScript.SetSpawner(this);
    enemyScript.SetBoundaries(leftForeground, rightForeground);
    activeEnemyCount++;
}
}