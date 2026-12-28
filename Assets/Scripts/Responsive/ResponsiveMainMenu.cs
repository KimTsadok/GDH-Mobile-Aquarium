
using UnityEngine;

[ExecuteAlways]
public class ResponsiveMainMenu : MonoBehaviour
{
    [System.Serializable]
    public class ResponsiveElement
    {
        public RectTransform element;

        [Header("Portrait")]
        public Vector2 portraitPosition;

        [Header("Landscape")]
        public Vector2 landscapePosition;

        [Header("Optional Size Adjustment")]
        public bool adjustSize = false;

        public Vector2 portraitSize;
        public Vector2 landscapeSize;
    }

    [Header("Main Menu Elements")]
    public ResponsiveElement title;
    public ResponsiveElement buttonContainer;

    [Header("Individual Buttons")]
    public ResponsiveElement playButton;
    public ResponsiveElement settingsButton;
    public ResponsiveElement exitButton;

    private bool wasLandscape;

    void OnEnable()
    {
        UpdateLayout();
    }

    void Update()
    {
        UpdateLayout();
    }

    void UpdateLayout()
    {
        bool isLandscape = Screen.width > Screen.height;
        wasLandscape = isLandscape;

        ApplyLayout(title, isLandscape);
        ApplyLayout(buttonContainer, isLandscape);
        ApplyLayout(playButton, isLandscape);
        ApplyLayout(settingsButton, isLandscape);
        ApplyLayout(exitButton, isLandscape);
    }

    void ApplyLayout(ResponsiveElement item, bool isLandscape)
    {
        if (item == null || item.element == null)
            return;

        item.element.anchoredPosition = isLandscape
            ? item.landscapePosition
            : item.portraitPosition;

        if (item.adjustSize)
        {
            item.element.sizeDelta = isLandscape
                ? item.landscapeSize
                : item.portraitSize;
        }
    }
}
