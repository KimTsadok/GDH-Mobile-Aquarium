using UnityEngine;
using UnityEngine.UI;

public class DepthMeterAnimator : MonoBehaviour
{
    public Image targetImage;
    public Sprite[] frames;
    public float framesPerSecond = 8f;
    private int currentFrame = 0;
    private int direction = 1;
    private float timer = 0f;

    void Start()
    {
        targetImage.sprite = frames[0];
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f / framesPerSecond)
        {
            timer -= 1f / framesPerSecond;

            currentFrame += direction;

            if (currentFrame >= frames.Length - 1)
                direction = -1;
            else if (currentFrame <= 0)
                direction = 1;

            targetImage.sprite = frames[currentFrame];
        }
    }
}
