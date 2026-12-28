using UnityEngine;
using UnityEngine.UI;

public class DepthTextureSwitcher : MonoBehaviour
{
    [Header("References")]
    public DepthMeter depthMeter;
    public RawImage leftPattern;
    public RawImage rightPattern;

    [Header("Zone Textures")]
    public Texture zone1Texture;
    public Texture zone2Texture;
    public Texture zone3Texture;

    void Update()
    {
        float depth = depthMeter.CurrentDepth;

        Texture selectedTexture;

        if (depth < 100f)
            selectedTexture = zone1Texture;

        else if (depth < 200f)
            selectedTexture = zone2Texture;

        else
            selectedTexture = zone3Texture;

        leftPattern.texture = selectedTexture;
        rightPattern.texture = selectedTexture;
    }
}
