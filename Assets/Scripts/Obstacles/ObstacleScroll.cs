using UnityEngine;

public class ObstacleScroll : MonoBehaviour
{
    public float moveSpeed = 3f;

    private ObstacleSpawner obstacleSpawner;
    private Camera mainCamera;
    public RectTransform leftForeground;
    public RectTransform rightForeground;
    void Start()
    {
        mainCamera = Camera.main;

        Vector3[] leftCorners = new Vector3[4];
        Vector3[] rightCorners = new Vector3[4];

        float leftEdge = mainCamera.WorldToScreenPoint(leftCorners[2]).x;

        float rightEdge = mainCamera.WorldToScreenPoint(rightCorners[0]).x;

        float leftWorld = mainCamera.ScreenToWorldPoint(new Vector3(leftEdge, 0f, 0f)).x;

        float rightWorld = mainCamera.ScreenToWorldPoint(new Vector3(rightEdge, 0f, 0f)).x;

        float enemyWidth = GetComponent<Renderer>().bounds.extents.x;

        float minX = leftWorld + enemyWidth;
        float maxX = rightWorld - enemyWidth;

        float randomX = Random.Range(minX, maxX);

        float screenBottom = mainCamera.transform.position.y - mainCamera.orthographicSize;

        transform.position = new Vector3(randomX,screenBottom - 1f,transform.position.z);

    }

    void Update()
    {
        float newY = transform.position.y + moveSpeed * Time.deltaTime;

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        float screenTop = mainCamera.transform.position.y + mainCamera.orthographicSize;

        if (transform.position.y > screenTop + 1f)
        {
            Destroy(gameObject);
        }
    }

    public void SetSpawner(ObstacleSpawner spawner)
    {
        obstacleSpawner = spawner;
    }

    void OnDestroy()
    {
        if (obstacleSpawner != null)
        {
            obstacleSpawner.ObstacleDestroyed();
        }
    }
}
