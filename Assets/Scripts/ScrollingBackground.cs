using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [Header("Scrolling Settings")]
    public float baseScrollSpeed = 2f;           // Base speed of scrolling
    public float speedMultiplier = 1f;           // How much player speed affects scrolling
    public bool linkToPlayerSpeed = true;        // Should track speed match player animation?
    
    [Header("Stumble Settings")]
    public float stumbleSlowdownSpeed = 3f;      // How fast to slow down when stumbling (higher = faster slowdown)
    
    [Header("Start Settings")]
    public bool startScrollingImmediately = false; // Start scrolling right away?
    public float delayBeforeScrolling = 0f;       // Delay in seconds before scrolling starts

    [Header("References")]
    public PlayerController playerController;    // Reference to your player

    private Material trackMaterial;
    private Vector2 offset;
    private Animator playerAnimator;
    private bool isScrolling = false;            // Track if we're currently scrolling
    private float scrollTimer = 0f;              // Timer for delay
    private float currentScrollSpeed = 0f;       // Current actual scroll speed (for smooth transitions)

    void Start()
    {
        Debug.Log("ScrollingBackground Start() called");
        
        // Try to get material from Sprite Renderer first
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            trackMaterial = spriteRenderer.material;
            Debug.Log("Material found from SpriteRenderer: " + trackMaterial.name);
        }
        else
        {
            // Try Mesh Renderer (for Quad)
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                trackMaterial = meshRenderer.material;
                Debug.Log("Material found from MeshRenderer: " + trackMaterial.name);
            }
            else
            {
                Debug.LogError("No SpriteRenderer or MeshRenderer found on " + gameObject.name);
                return;
            }
        }

        // Find the player if not assigned
        if (playerController == null)
        {
            playerController = FindFirstObjectByType<PlayerController>();
            if (playerController != null)
            {
                Debug.Log("Player controller found!");
            }
        }

        // Get player's animator
        if (playerController != null)
        {
            playerAnimator = playerController.GetComponent<Animator>();
        }

        // Initialize offset
        offset = trackMaterial.mainTextureOffset;
        
        // Start scrolling immediately if set (and no delay)
        if (startScrollingImmediately && delayBeforeScrolling == 0f)
        {
            isScrolling = true;
        }
        else if (startScrollingImmediately && delayBeforeScrolling > 0f)
        {
            // Will start after delay
            scrollTimer = delayBeforeScrolling;
        }
        
        Debug.Log("ScrollingBackground initialized successfully!");
    }

    // Call this to start scrolling manually
    public void StartScrolling()
    {
        isScrolling = true;
        Debug.Log("Track scrolling started!");
    }

    // Call this to start scrolling after a delay
    public void StartScrollingWithDelay(float delay)
    {
        scrollTimer = delay;
        Debug.Log("Track will start scrolling in " + delay + " seconds");
    }

    // Call this to stop scrolling
    public void StopScrolling()
    {
        isScrolling = false;
        Debug.Log("Track scrolling stopped!");
    }

    void Update()
    {
        // Handle delay timer
        if (!isScrolling && scrollTimer > 0f)
        {
            scrollTimer -= Time.deltaTime;
            if (scrollTimer <= 0f)
            {
                isScrolling = true;
                Debug.Log("DELAY FINISHED - SCROLLING STARTED!");
            }
        }
        
        // Don't scroll if not started
        if (!isScrolling) return;
        
        if (trackMaterial == null) return;

        // Calculate TARGET scroll speed
        float targetScrollSpeed = baseScrollSpeed;

        if (linkToPlayerSpeed && playerAnimator != null)
        {
            // Check if player is stumbling - if so, target is 0 (will slow down gradually)
            if (playerController != null && playerController.IsStumbling())
            {
                targetScrollSpeed = 0f; // Target is 0, but we'll slow down smoothly
                Debug.Log("PLAYER STUMBLING - Slowing down track...");
            }
            else
            {
                // Match target speed to player animation speed
                float animSpeed = playerAnimator.speed;
                targetScrollSpeed = baseScrollSpeed * animSpeed * speedMultiplier;
            }
        }

        // Smoothly transition current speed toward target speed
        currentScrollSpeed = Mathf.Lerp(currentScrollSpeed, targetScrollSpeed, stumbleSlowdownSpeed * Time.deltaTime);

        // Scroll the texture to the LEFT (positive X direction)
        offset.x += currentScrollSpeed * Time.deltaTime;

        // Apply the offset to the material
        trackMaterial.mainTextureOffset = offset;
    }
}
