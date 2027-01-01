
using UnityEngine;

public class BackgroundPhaseController : MonoBehaviour
{
    [Header("Background Reference")]
    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private DepthMeter depthMeter;

    [Header("Phase Colours")]
    [SerializeField] private Color lightColour = new Color(0.96f, 0.76f, 0.48f, 1f);
    [SerializeField] private Color darkColour = new Color(0.25f, 0.25f, 0.45f, 1f);
    [SerializeField] private Color blackColour = new Color(0.03f, 0.03f, 0.05f, 1f);

    [Header("Transition Settings")]
    [SerializeField] private float firstTransitionDistance = 20f;
    [SerializeField] private float secondTransitionDistance = 20f;

    private Material backgroundMaterial;

    private void Start()
    {
        backgroundMaterial = backgroundRenderer.material;

        backgroundMaterial.SetColor("_FromColor", lightColour);
        backgroundMaterial.SetColor("_ToColor", darkColour);
        backgroundMaterial.SetFloat("_Progress", 0f);
    }

    private void Update()
    {
        float depth = depthMeter.CurrentDepth;

        if (depth < 100f - firstTransitionDistance)
        {
            SetColours(lightColour, darkColour, 0f);
        }

        else if (depth < 100f)
        {
        float progress = Mathf.InverseLerp(100f - firstTransitionDistance,100f,depth);

            SetColours(lightColour, darkColour, progress);
        }

        else if (depth < 200f - secondTransitionDistance)
        {
            SetColours(darkColour, blackColour, 0f);
        }

        else if (depth < 200f)
        {
        float progress = Mathf.InverseLerp(200f - secondTransitionDistance,200f,depth);

        SetColours(darkColour, blackColour, progress);
        }

        else
        {
            SetColours(darkColour, blackColour, 1f);
        }
    }
    private void SetColours(Color from, Color to, float progress)
    
    {
    backgroundMaterial.SetColor("_FromColor", from);
    backgroundMaterial.SetColor("_ToColor", to);
    backgroundMaterial.SetFloat("_Progress", progress);
    }
}
