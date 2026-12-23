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
