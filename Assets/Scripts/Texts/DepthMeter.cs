
using UnityEngine;
using TMPro;

public class DepthMeter : MonoBehaviour
{
    [Header("Depth Settings")]
    public float descentSpeed = 5f;

    [Header("UI References")]
    public TextMeshProUGUI depthText;

    private float currentDepth = 0f;

    void Update()
    {
        currentDepth += descentSpeed * Time.deltaTime;

        depthText.text = "-" + Mathf.FloorToInt(currentDepth) + " m";
    }

    public void ResetDepth()
    {
        currentDepth = 0f;
        depthText.text = "0 m";
    }
}
