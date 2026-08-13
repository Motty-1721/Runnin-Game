using UnityEngine;

public class PlayerPositionAdjuster : MonoBehaviour
{
    [Header("Movement Settings")]
    public float targetXPosition = 0f;           // Where to move to (0 = center, positive = right)
    public float movementSpeed = 2f;             // How fast to move
    public float delayBeforeMoving = 0f;         // Delay before starting movement (seconds)
    
    [Header("Auto-Start Settings")]
    public bool startMovingAutomatically = false; // Move automatically after delay?
    
    private float startXPosition;
    private bool isMoving = false;
    private bool hasReachedTarget = false;
    private float moveTimer = 0f;

    void Start()
    {
        // Remember starting position
        startXPosition = transform.position.x;
        
        // Start moving automatically if set
        if (startMovingAutomatically && delayBeforeMoving > 0f)
        {
            moveTimer = delayBeforeMoving;
        }
        else if (startMovingAutomatically && delayBeforeMoving == 0f)
        {
            isMoving = true;
        }
    }

    // Call this to start moving the player
    public void StartMoving()
    {
        isMoving = true;
        Debug.Log("Player started moving to position: " + targetXPosition);
    }

    // Call this to start moving after a delay
    public void StartMovingWithDelay(float delay)
    {
        moveTimer = delay;
        Debug.Log("Player will start moving in " + delay + " seconds");
    }

    void Update()
    {
        // Handle delay timer
        if (!isMoving && moveTimer > 0f)
        {
            moveTimer -= Time.deltaTime;
            if (moveTimer <= 0f)
            {
                isMoving = true;
                Debug.Log("Player movement started!");
            }
        }

        // Move the player if active and hasn't reached target
        if (isMoving && !hasReachedTarget)
        {
            float currentX = transform.position.x;
            
            // Check if we've reached the target
            if (Mathf.Abs(currentX - targetXPosition) < 0.01f)
            {
                // Snap to exact position and stop
                transform.position = new Vector3(targetXPosition, transform.position.y, transform.position.z);
                hasReachedTarget = true;
                isMoving = false;
                Debug.Log("Player reached target position!");
            }
            else
            {
                // Move towards target
                float newX = Mathf.MoveTowards(currentX, targetXPosition, movementSpeed * Time.deltaTime);
                transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            }
        }
    }
}
