
using UnityEngine;

public class EnemyScroll : MonoBehaviour
{
    public float moveSpeed = 3f;

    [Header("Hover Movement")]
    public float minHoverDistance = 0.2f;
    public float maxHoverDistance = 0.5f;
    public float minHoverSpeed = 0.5f;
    public float maxHoverSpeed = 1.2f;

    private float startingX;
    private float hoverDistance;
    private float hoverSpeed;
    private float hoverDirection;

    private EnemySpawner enemySpawner;

    [Header("UI Boundaries")]
    public RectTransform leftForeground;
    public RectTransform rightForeground;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        Vector3[] leftCorners = new Vector3[4];
        Vector3[] rightCorners = new Vector3[4];

        leftForeground.GetWorldCorners(leftCorners);
        rightForeground.GetWorldCorners(rightCorners);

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

        startingX = transform.position.x;

        hoverDistance = Random.Range(minHoverDistance,maxHoverDistance);

        hoverSpeed = Random.Range(minHoverSpeed,maxHoverSpeed);

        hoverDirection = Random.value < 0.5f ? -1f : 1f;
    }

    void Update()
    {
        float newY = transform.position.y + moveSpeed * Time.deltaTime;

        float hoverOffset = Mathf.Sin(Time.time * hoverSpeed);

        float newX = startingX + hoverOffset * hoverDistance * hoverDirection;

        transform.position = new Vector3(newX,newY,transform.position.z);

        float screenTop = mainCamera.transform.position.y + mainCamera.orthographicSize;

        if (transform.position.y > screenTop + 1f)
        {
            Destroy(gameObject);
        }
    }

    public void SetSpawner(EnemySpawner spawner)
    {
        enemySpawner = spawner;
    }

    public void SetBoundaries(RectTransform left, RectTransform right)
    {
        leftForeground = left;
        rightForeground = right;
    }

    void OnDestroy()
    {
        if (enemySpawner != null)
        {
            enemySpawner.EnemyDestroyed();
        }
    }
}
