using UnityEngine;
using TMPro;

public class DepthMeter : MonoBehaviour
{
    [Header("Depth Settings")]
    public float descentSpeed = 5f;

    [Header("UI References")]
    public TextMeshProUGUI depthText;

    public float CurrentDepth { get; private set; }

    void Update()
    {
        CurrentDepth += descentSpeed * Time.deltaTime;

        depthText.text = "-" + Mathf.FloorToInt(CurrentDepth) + " m";
    }

    public void ResetDepth()
    {
        CurrentDepth = 0f;
        depthText.text = "0 m";
    }
}
