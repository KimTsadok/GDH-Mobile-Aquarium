
using UnityEngine;

[ExecuteAlways]
public class ResponsiveForeground : MonoBehaviour
{
    public RectTransform leftForeground;
    public RectTransform rightForeground;

    public float portraitWidth = 260.1f;
    public float landscapeWidth = 400f;

    private RectTransform canvasRect;

    void Awake()
    {
        canvasRect = GetComponent<RectTransform>();
        UpdateForegrounds();
    }

void Update()
{
    if (canvasRect == null)
        canvasRect = GetComponent<RectTransform>();

    UpdateForegrounds();
}

    void OnRectTransformDimensionsChange()
    {
        UpdateForegrounds();
    }

    void UpdateForegrounds()
    {
        if (canvasRect == null) return;

        float screenWidth = canvasRect.rect.width;
        float screenHeight = canvasRect.rect.height;

        float foregroundWidth = screenWidth > screenHeight ? landscapeWidth : portraitWidth;

        SetForegroundWidth(leftForeground, 0f, foregroundWidth);
        SetForegroundWidth(rightForeground, 1f, foregroundWidth);
    }

    void SetForegroundWidth(RectTransform foreground, float side, float width)
    {
        if (foreground == null) return;

        foreground.anchorMin = new Vector2(side, 0f);
        foreground.anchorMax = new Vector2(side, 1f);
        foreground.pivot = new Vector2(side, 0.5f);

        foreground.sizeDelta = new Vector2(width, 0f);
        foreground.anchoredPosition = Vector2.zero;
    }


    public void GetGameplayScreenBounds(out float minX, out float maxX)
    { // retrieve the current horizontal boundaries of the gameplay area, regardless of screen resolution or orientation
        Canvas canvas = GetComponent<Canvas>();
        Camera uiCamera = canvas.worldCamera;

        Vector3 leftEdge = leftForeground.TransformPoint(new Vector3(leftForeground.rect.xMax, leftForeground.rect.center.y, 0));

        Vector3 rightEdge = rightForeground.TransformPoint(new Vector3(rightForeground.rect.xMin, rightForeground.rect.center.y, 0));

        minX = uiCamera.WorldToScreenPoint(leftEdge).x;
        maxX = uiCamera.WorldToScreenPoint(rightEdge).x;
    }
}
