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

    [Range(0f, 1f)]
    public float wallSpawnChance = 0.7f;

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

    int maxAllowed = Mathf.Min(maxFormationSize, availableSpace);

    int formationSize = Random.Range(1, maxAllowed + 1);

    float obstacleWidth = selectedPrefab.GetComponent<Renderer>().bounds.size.x;

    float formationWidth = obstacleWidth * formationSize;

    float screenBottom = mainCamera.transform.position.y - mainCamera.orthographicSize;

    float leftEdge = GetBoundaryWorldX(leftForeground, 2);
    float rightEdge = GetBoundaryWorldX(rightForeground,0);

    Debug.Log("LEFT EDGE: " + leftEdge);
    Debug.Log("RIGHT EDGE: " + rightEdge);
    Debug.Log("OBSTACLE WIDTH: " + obstacleWidth);

    bool wallSpawn = Random.value < wallSpawnChance;

    Debug.Log("WALL SPAWN: " + wallSpawn);

    bool spawnLeft = false;
    bool spawnRight = false;

    float firstObstacleX;
    if (wallSpawn)
    {
        spawnLeft = Random.value < 0.5f;
        spawnRight = !spawnLeft;

        if (spawnLeft)
        {
            Debug.Log("LEFT WALL SELECTED");
            firstObstacleX = leftEdge + obstacleWidth / 2f;
        }

        else
        {
            Debug.Log("RIGHT WALL SELECTED");
            firstObstacleX = rightEdge - obstacleWidth / 2f;
        }
    }
    else
    {
        float minCenter = leftEdge + formationWidth / 2f;
        float maxCenter = rightEdge - formationWidth / 2f;

    if (minCenter > maxCenter)
    {
        return;
    }

        float formationCenter = Random.Range(minCenter, maxCenter);

        firstObstacleX = formationCenter - formationWidth / 2f + obstacleWidth / 2f;

    }

float direction = spawnRight ? -1f : 1f;

    for (int i = 0; i < formationSize; i++)
    {
        float spawnX = firstObstacleX + (obstacleWidth * i * direction);

        Vector3 spawnPosition = new Vector3(spawnX,screenBottom - 1f,0f);

        GameObject newObstacle = Instantiate(selectedPrefab,spawnPosition,Quaternion.identity);

            Renderer spawnedRenderer = newObstacle.GetComponent<Renderer>();
                Debug.Log("ACTUAL OBSTACLE LEFT: " + spawnedRenderer.bounds.min.x);
                Debug.Log("ACTUAL OBSTACLE RIGHT: " + spawnedRenderer.bounds.max.x);
                Debug.Log("SPAWN DIRECTION: " + direction);

        ObstacleScroll obstacleScript = newObstacle.GetComponent<ObstacleScroll>();
        obstacleScript.SetSpawner(this);

        activeObstacleCount++;
    }
}

float GetBoundaryWorldX(RectTransform rect, int cornerIndex)
{
    Vector3[] corners = new Vector3[4];

    rect.GetWorldCorners(corners);

    Canvas canvas = rect.GetComponentInParent<Canvas>();

    Camera uiCamera = null;

    if (canvas != null &&
        canvas.renderMode != RenderMode.ScreenSpaceOverlay)
    {
        uiCamera = canvas.worldCamera;
    }

    Vector3 screenPoint =
        RectTransformUtility.WorldToScreenPoint(uiCamera,corners[cornerIndex]);

    float cameraDepth = Vector3.Dot(-mainCamera.transform.position,mainCamera.transform.forward
    );

    screenPoint.z = cameraDepth;

    return mainCamera.ScreenToWorldPoint(screenPoint).x;
}

}