using UnityEngine;

public class EnemyScroll : MonoBehaviour
{
    public float moveSpeed = 3f;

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

        float leftEdge = mainCamera.WorldToScreenPoint
        (
            leftCorners[2]
        ).x;

        float rightEdge = mainCamera.WorldToScreenPoint
        (
            rightCorners[0]
        ).x;

        float leftWorld = mainCamera.ScreenToWorldPoint(
            new Vector3(leftEdge, 0f, 0f)
        ).x;

        float rightWorld = mainCamera.ScreenToWorldPoint(
            new Vector3(rightEdge, 0f, 0f)
        ).x;

        float enemyWidth = GetComponent<Renderer>().bounds.extents.x;

        float minX = leftWorld + enemyWidth;
        float maxX = rightWorld - enemyWidth;

        float randomX = Random.Range(minX, maxX);

        float screenBottom = mainCamera.transform.position.y - mainCamera.orthographicSize;

        transform.position = new Vector3(
            randomX,
            screenBottom - 1f,
            transform.position.z
        );
    }

    void Update()
    {
        transform.Translate(
            Vector3.up * moveSpeed * Time.deltaTime
        );

        float screenTop = mainCamera.transform.position.y
                          + mainCamera.orthographicSize;

        if (transform.position.y > screenTop + 1f)
        {
            Destroy(gameObject);
        }
    }
}
