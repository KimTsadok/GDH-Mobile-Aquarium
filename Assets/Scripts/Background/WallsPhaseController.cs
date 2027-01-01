using UnityEngine;
using UnityEngine.UI;

public class WallsPhaseController : MonoBehaviour
{
    [Header("Background Reference")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private DepthMeter depthMeter;

    [Header("Phase Colours")]
    [SerializeField] private Color lightColour = new Color(0.145f, 0.290f, 0.533f, 1f);
    [SerializeField] private Color darkColour = new Color(0f, 0.129f, 0.267f, 1f);
    [SerializeField] private Color blackColour = new Color(0.031f, 0.071f, 0.161f, 1f);

    private void Update()
    {
        float depth = depthMeter.CurrentDepth;

        if (depth < 100f)
        {
            backgroundImage.color = lightColour;
        }
        else if (depth < 200f)
        {
            backgroundImage.color = darkColour;
        }
        else
        {
            backgroundImage.color = blackColour;
        }
    }
}
