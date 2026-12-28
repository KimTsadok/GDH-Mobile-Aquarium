
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class DecorationSpawner : MonoBehaviour
{
    private int lastSpriteIndex = -1;

    [Header("References")]
    public RectTransform leftContainer;
    public RectTransform rightContainer;
    public GameObject decorationPrefab;
    public Sprite[] decorationLibrary;

    [Header("Spawn Settings")]
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 5f;
    public int maxDecorations = 20;

    [Header("Appearance")]
    public float decorationSize = 96f;
    public float randomSpacing = 8f;
    public float scrollSpeed = 96f;

    private float spawnTimer;

    private List<RectTransform> leftDecorations =
    new List<RectTransform>();

    private List<RectTransform> rightDecorations =
    new List<RectTransform>();

    void Start()
{
    Canvas.ForceUpdateCanvases();

    SpawnStartingDecorations(leftContainer, leftDecorations);
    SpawnStartingDecorations(rightContainer, rightDecorations);

    SetNextSpawnTime();
}

void Update()
{
    leftDecorations.RemoveAll(item => item == null);
    rightDecorations.RemoveAll(item => item == null);

    spawnTimer -= Time.deltaTime;

    if (spawnTimer <= 0f)
    {
        TrySpawnDecoration(leftContainer, leftDecorations, false);
        TrySpawnDecoration(rightContainer, rightDecorations, false);

        SetNextSpawnTime();
    }
}

void SpawnStartingDecorations(RectTransform targetContainer,List<RectTransform> activeDecorations)

{
    int startingDecorations = 8;
    int attempts = 0;
    int maxAttempts = startingDecorations * 10;

    while (activeDecorations.Count < startingDecorations && attempts < maxAttempts)
    {
        TrySpawnDecoration(targetContainer,activeDecorations,true);

        attempts++;
    }
}
    void SetNextSpawnTime()
    {
        spawnTimer = Random.Range(minSpawnInterval,maxSpawnInterval);
    }

    void TrySpawnDecoration(
    RectTransform targetContainer,
    List<RectTransform> activeDecorations,
    bool initialPlacement)
    {
        if (activeDecorations.Count >= maxDecorations)
            return;

        if (decorationLibrary == null ||
            decorationLibrary.Length == 0 ||
            decorationPrefab == null ||
            targetContainer == null)
            return;

        float radius = decorationSize * 0.7071f;

        float availableWidth =
            targetContainer.rect.width / 2f - radius;

        if (availableWidth <= 0f)
            return;

        float randomX = Random.Range(-availableWidth,availableWidth);

        float spawnY;

        if (initialPlacement)
        {
            spawnY = Random.Range(-targetContainer.rect.height / 2f + radius,targetContainer.rect.height / 2f - radius);
        }

        else
        {
            spawnY = -targetContainer.rect.height / 2f - radius;
        }

        Vector2 spawnPosition = new Vector2(randomX, spawnY);

        foreach (RectTransform existing in activeDecorations)
        {
            float distance = Vector2.Distance(spawnPosition,existing.anchoredPosition);

            if (distance < radius * 2f + randomSpacing)
                return;
        }

        GameObject newDecoration =Instantiate(decorationPrefab, targetContainer, false);

        newDecoration.SetActive(true);

        RectTransform rect = newDecoration.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.sizeDelta = new Vector2(decorationSize,decorationSize);

        rect.anchoredPosition = spawnPosition;

        rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

        Image image = newDecoration.GetComponent<Image>();

        int spriteIndex = Random.Range(0,decorationLibrary.Length);

        if (decorationLibrary.Length > 1 &&
            spriteIndex == lastSpriteIndex)
        {
            spriteIndex =
                (spriteIndex + Random.Range(1,decorationLibrary.Length)) % decorationLibrary.Length;
        }

        lastSpriteIndex = spriteIndex;

        image.sprite = decorationLibrary[spriteIndex];
        image.preserveAspect = true;
        image.raycastTarget = false;

        DecorationScroll scroll =
            newDecoration.GetComponent<DecorationScroll>();

        if (scroll == null)
            scroll = newDecoration.AddComponent<DecorationScroll>();

        scroll.SetSpeed(scrollSpeed);

        activeDecorations.Add(rect);
    }
}
