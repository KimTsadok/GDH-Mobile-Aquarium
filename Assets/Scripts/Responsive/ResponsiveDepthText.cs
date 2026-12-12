
using UnityEngine;

[ExecuteAlways]
public class ResponsiveDepthText : MonoBehaviour
{
    public RectTransform depthText;

    [Header("Portrait Position")]
    public Vector2 portraitPosition;

    [Header("Landscape Position")]
    public Vector2 landscapePosition;

    [Header("Portrait Height")]
    public float portraitHeight = 1f;

    [Header("Landscape Height")]
    public float landscapeHeight = 1f;

    void Awake()
    {
        UpdateDepthTextPosition();
    }

    void Update()
    {
        UpdateDepthTextPosition();
    }

    void UpdateDepthTextPosition()
    {
        if (depthText == null)
            return;

        bool isLandscape = Screen.width > Screen.height;

        depthText.anchoredPosition = isLandscape
            ? landscapePosition
            : portraitPosition;

        Vector2 size = depthText.sizeDelta;

        size.y = isLandscape
            ? landscapeHeight
            : portraitHeight;

        depthText.sizeDelta = size;
    }
}
