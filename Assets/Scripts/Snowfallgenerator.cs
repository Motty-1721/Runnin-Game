using UnityEngine;
using UnityEngine.UI;

public class SnowfallGenerator : MonoBehaviour
{
    [Header("Snowflake Settings")]
    public GameObject snowflakePrefab;  // Drag your snowflake UI Image here
    public int numberOfSnowflakes = 30;
    public float minFallSpeed = 20f;
    public float maxFallSpeed = 60f;
    public float minSize = 0.3f;
    public float maxSize = 1f;

    [Header("Spawn Area")]
    public RectTransform spawnArea;  // Usually the Canvas

    void Start()
    {
        if (snowflakePrefab == null || spawnArea == null)
        {
            Debug.LogError("Please assign Snowflake Prefab and Spawn Area!");
            return;
        }

        GenerateSnowflakes();
    }

    void GenerateSnowflakes()
    {
        for (int i = 0; i < numberOfSnowflakes; i++)
        {
            // Instantiate snowflake
            GameObject snowflake = Instantiate(snowflakePrefab, spawnArea);

            // Random position at top
            RectTransform rect = snowflake.GetComponent<RectTransform>();
            float randomX = Random.Range(-spawnArea.rect.width / 2, spawnArea.rect.width / 2);
            float randomY = Random.Range(0, spawnArea.rect.height / 2);
            rect.anchoredPosition = new Vector2(randomX, randomY + spawnArea.rect.height / 2);

            // Random size
            float randomScale = Random.Range(minSize, maxSize);
            rect.localScale = new Vector3(randomScale, randomScale, 1f);

            // Random rotation
            rect.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

            // Add falling behavior
            SnowflakeFall fall = snowflake.AddComponent<SnowflakeFall>();
            fall.fallSpeed = Random.Range(minFallSpeed, maxFallSpeed);
            fall.canvasRect = spawnArea;
            fall.driftAmount = Random.Range(10f, 30f);
            fall.rotationSpeed = Random.Range(-20f, 20f);
        }
    }
}

public class SnowflakeFall : MonoBehaviour
{
    public float fallSpeed = 40f;
    public float driftAmount = 20f;
    public float rotationSpeed = 10f;
    public RectTransform canvasRect;

    private RectTransform rect;
    private float driftOffset;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        driftOffset = Random.Range(0f, 100f);
    }

    void Update()
    {
        // Fall down
        rect.anchoredPosition += Vector2.down * fallSpeed * Time.deltaTime;

        // Drift side to side
        float drift = Mathf.Sin(Time.time + driftOffset) * driftAmount * Time.deltaTime;
        rect.anchoredPosition += Vector2.right * drift;

        // Rotate
        rect.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        // Reset when off screen
        if (rect.anchoredPosition.y < -canvasRect.rect.height / 2 - 100)
        {
            float newX = Random.Range(-canvasRect.rect.width / 2, canvasRect.rect.width / 2);
            rect.anchoredPosition = new Vector2(newX, canvasRect.rect.height / 2 + 100);
        }
    }
}