using UnityEngine;
public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Settings")]
    public GameObject[] obstaclePrefabs;
    public RectTransform leftForeground;
    public RectTransform rightForeground;

    [Header("Spawn Settings")]
    public int maxFormationSize = 3;
    public int maxObstacles = 3;
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 5f;
    public float spawnChance = 0.6f;
    private float spawnTimer;
    private int activeObstacleCount = 0;
    private Camera mainCamera;
    public void ObstacleDestroyed()
{
    activeObstacleCount--;
}
    void Start()
    {
        spawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);

        mainCamera = Camera.main;
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            TrySpawnObstacle();

            spawnTimer = Random.Range(minSpawnInterval,maxSpawnInterval);
        }
    }

    void TrySpawnObstacle()
{
    if (activeObstacleCount >= maxObstacles)
    {
        return;
    }

    if (Random.value > spawnChance)
    {
        return;
    }

    GameObject selectedPrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

    int availableSpace = maxObstacles - activeObstacleCount;

    int formationSize = Random.Range(1, Mathf.Min(maxFormationSize, availableSpace) + 1);

    float obstacleWidth = selectedPrefab.GetComponent<Renderer>().bounds.size.x;
    float formationWidth = obstacleWidth * formationSize;
    float startX = transform.position.x - formationWidth / 2f + obstacleWidth / 2f;

    float screenBottom = mainCamera.transform.position.y - mainCamera.orthographicSize;

    Vector3[] leftCorners = new Vector3[4];
    Vector3[] rightCorners = new Vector3[4];

    leftForeground.GetWorldCorners(leftCorners);
    rightForeground.GetWorldCorners(rightCorners);

    float leftEdge = mainCamera.ScreenToWorldPoint(leftCorners[2]).x;
    float rightEdge = mainCamera.ScreenToWorldPoint(rightCorners[0]).x;

    for (int i = 0; i < formationSize; i++)
    {
        float spawnX = startX + (obstacleWidth * i);

        Vector3 spawnPosition = new Vector3(spawnX,screenBottom - 1f,0f);

        GameObject newObstacle = Instantiate(selectedPrefab,spawnPosition,Quaternion.identity);

        ObstacleScroll obstacleScript = newObstacle.GetComponent<ObstacleScroll>();
        obstacleScript.SetSpawner(this);

        activeObstacleCount++;
    }
}

}