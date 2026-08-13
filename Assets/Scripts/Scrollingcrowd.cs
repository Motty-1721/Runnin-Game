using UnityEngine;

public class ScrollingCrowd : MonoBehaviour
{
    [Header("Crowd Images")]
    public Sprite crowdSprite1;  // People_3.png
    public Sprite crowdSprite2;  // People2.png

    [Header("Scroll Settings")]
    public float scrollSpeed = 2f;
    public float spriteWidth = 10f;  // Width of each crowd sprite in Unity units
    public float startDelay = 3f;    // Delay before crowd starts scrolling

    [Header("Position")]
    public float yPosition = -3f;  // Bottom of screen
    public float crowdHeight = 1f; // Scale height (1 = normal, 0.5 = half height)
    public int sortingOrder = -10;  // Behind everything

    [Header("Camera")]
    public Camera mainCamera;

    private GameObject[] crowdSprites;
    private int poolSize = 10; // Number of crowd sprites to create
    private bool isScrolling = false;
    private float startTimer = 0f;
    private float lastCameraX = 0f; // Track camera position

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        CreateCrowdPool();
        startTimer = startDelay;
        lastCameraX = mainCamera.transform.position.x;
    }

    void CreateCrowdPool()
    {
        crowdSprites = new GameObject[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            // Alternate between the two sprites
            Sprite sprite = (i % 2 == 0) ? crowdSprite1 : crowdSprite2;
            crowdSprites[i] = CreateCrowdObject("Crowd" + i, i * spriteWidth, sprite);
        }
    }

    GameObject CreateCrowdObject(string name, float xOffset, Sprite sprite)
    {
        GameObject crowdObj = new GameObject(name);
        crowdObj.transform.parent = transform;

        // Position relative to camera
        float cameraX = mainCamera.transform.position.x;
        crowdObj.transform.position = new Vector3(cameraX + xOffset - (poolSize * spriteWidth / 2f), yPosition, 0);
        crowdObj.transform.localScale = new Vector3(1f, crowdHeight, 1f);

        SpriteRenderer sr = crowdObj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;

        return crowdObj;
    }

    void Update()
    {
        // Handle start delay
        if (!isScrolling)
        {
            startTimer -= Time.deltaTime;
            if (startTimer <= 0f)
            {
                isScrolling = true;
                Debug.Log("Crowd started scrolling!");
            }
            else
            {
                return;
            }
        }

        float cameraX = mainCamera.transform.position.x;

        // Check if camera is moving
        bool cameraIsMoving = Mathf.Abs(cameraX - lastCameraX) > 0.001f;

        // Update last camera position
        lastCameraX = cameraX;

        // Don't scroll crowd if camera stopped moving
        if (!cameraIsMoving)
        {
            return;
        }

        float cameraLeftEdge = cameraX - (mainCamera.orthographicSize * mainCamera.aspect);
        float cameraRightEdge = cameraX + (mainCamera.orthographicSize * mainCamera.aspect);

        // Scroll all crowd sprites
        foreach (GameObject crowd in crowdSprites)
        {
            crowd.transform.position += Vector3.left * scrollSpeed * Time.deltaTime;

            // If sprite went off left side of camera, move it to the right
            if (crowd.transform.position.x + spriteWidth < cameraLeftEdge)
            {
                // Find rightmost crowd sprite
                float rightmostX = cameraLeftEdge;
                foreach (GameObject other in crowdSprites)
                {
                    if (other.transform.position.x > rightmostX)
                    {
                        rightmostX = other.transform.position.x;
                    }
                }

                // Position this sprite to the right of the rightmost
                crowd.transform.position = new Vector3(rightmostX + spriteWidth, yPosition, 0);

                // Alternate sprite
                SpriteRenderer sr = crowd.GetComponent<SpriteRenderer>();
                sr.sprite = (sr.sprite == crowdSprite1) ? crowdSprite2 : crowdSprite1;
            }
        }
    }

    // Call this to stop crowd when race ends
    public void StopScrolling()
    {
        isScrolling = false;
        Debug.Log("Crowd stopped scrolling!");
    }
}