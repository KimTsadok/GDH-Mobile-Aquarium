using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class ScrollingWallPattern : MonoBehaviour
{
    [SerializeField] private int tileSize = 32;
    [SerializeField] private float scrollSpeed = 0.5f;
    [SerializeField] private bool flipHorizontally = false;
    

    private RawImage pattern;
    private Rect uvRect;
    private Vector2 previousSize;

    private void Awake()
    {
        pattern = GetComponent<RawImage>();
    }

    private void Start()
    {
        UpdateTiling();
    }

    private void Update()
    {
        Vector2 currentSize = GetComponent<RectTransform>().rect.size;

        if (currentSize != previousSize)
        {
            UpdateTiling();
        }

        uvRect.y = Mathf.Repeat(uvRect.y - scrollSpeed * Time.deltaTime, 1f);

        pattern.uvRect = uvRect;
    }

    private void UpdateTiling()
{
    Vector2 size = GetComponent<RectTransform>().rect.size;

    previousSize = size;

    // Repeat according to the available dimensions
    uvRect.width = size.x / tileSize;
    uvRect.height = size.y / tileSize;

    if (flipHorizontally)
    {
        uvRect.x = uvRect.width;
        uvRect.width = -uvRect.width;
    }
    else
    {
        uvRect.x = 0f;
    }

    pattern.uvRect = uvRect;
}
}