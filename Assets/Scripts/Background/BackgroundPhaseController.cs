
using UnityEngine;

public class BackgroundPhaseController : MonoBehaviour
{
    [Header("Background Reference")]
    [SerializeField] private SpriteRenderer backgroundRenderer;

    [Header("Phase Colours")]
    [SerializeField] private Color lightColour = new Color(0.96f, 0.76f, 0.48f, 1f);
    [SerializeField] private Color darkColour = new Color(0.25f, 0.25f, 0.45f, 1f);
    [SerializeField] private Color blackColour = new Color(0.03f, 0.03f, 0.05f, 1f);

    [Header("Timing Settings")]
    [SerializeField] private float timeBeforeFirstTransition = 30f;
    [SerializeField] private float timeBeforeSecondTransition = 50f;
    [SerializeField] private float transitionDuration = 10f;

    private float transitionTimer = 0f;
    private float waitingTimer = 0f;

    private int currentPhase = 0;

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
        if (currentPhase == 0)
        {
            waitingTimer += Time.deltaTime;

            if (waitingTimer >= timeBeforeFirstTransition)
            {
                currentPhase = 1;
                transitionTimer = 0f;
            }
        }

        else if (currentPhase == 1)
        {
            transitionTimer += Time.deltaTime;

            float progress = 1f;

            if (transitionDuration > 0f)
            {
                progress = Mathf.Clamp01(transitionTimer / transitionDuration);
            }

            backgroundMaterial.SetFloat("_Progress", progress);

            if (progress >= 1f)
            {
                currentPhase = 2;
                waitingTimer = 0f;

                backgroundMaterial.SetColor("_FromColor", darkColour);
                backgroundMaterial.SetColor("_ToColor", blackColour);
                backgroundMaterial.SetFloat("_Progress", 0f);
            }
        }

        else if (currentPhase == 2)
        {
            waitingTimer += Time.deltaTime;

            if (waitingTimer >= timeBeforeSecondTransition)
            {
                currentPhase = 3;
                transitionTimer = 0f;
            }
        }

        else if (currentPhase == 3)
        {
            transitionTimer += Time.deltaTime;

            float progress = 1f;

            if (transitionDuration > 0f)
            {
                progress = Mathf.Clamp01(transitionTimer / transitionDuration);
            }

            backgroundMaterial.SetFloat("_Progress", progress);

            if (progress >= 1f)
            {
                currentPhase = 4;
            }
        }
    }
}
