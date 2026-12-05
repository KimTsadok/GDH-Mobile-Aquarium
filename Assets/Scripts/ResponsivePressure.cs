
using UnityEngine;

[ExecuteAlways]
public class ResponsivePressure : MonoBehaviour
{
    public RectTransform pressure;

    [Header("Portrait Position")]
    public Vector2 portraitPosition;

    [Header("Landscape Position")]
    public Vector2 landscapePosition;

    [Header("Portrait Height")]
public float portraitHeight = 300f;

[Header("Landscape Height")]
public float landscapeHeight = 200f;

    void Awake()
    {
        UpdatePressurePosition();
    }

    void Update()
    {
        UpdatePressurePosition();
    }

    void UpdatePressurePosition()
    {
        if (pressure == null)
            return;

        bool isLandscape = Screen.width > Screen.height;

        pressure.anchoredPosition = isLandscape
            ? landscapePosition
            : portraitPosition;

            Vector2 size = pressure.sizeDelta;

size.y = isLandscape
    ? landscapeHeight
    : portraitHeight;

pressure.sizeDelta = size;
    }
}
