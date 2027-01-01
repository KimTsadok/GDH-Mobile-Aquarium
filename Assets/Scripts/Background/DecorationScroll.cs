using UnityEngine;

public class DecorationScroll : MonoBehaviour
{
    private float moveSpeed;

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }

    void Update()
    {
        RectTransform rect = GetComponent<RectTransform>();

        rect.anchoredPosition +=
            Vector2.up * moveSpeed * Time.deltaTime;

        RectTransform container = transform.parent
            .GetComponent<RectTransform>();

        if (rect.anchoredPosition.y >
            container.rect.height / 2f + 100f)
        {
            Destroy(gameObject);
        }
    }
}
