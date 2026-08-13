using UnityEngine;

public class CameraFollowRacer : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform playerTransform;         // The player to follow
    public float smoothSpeed = 5f;            // How smoothly camera follows
    public Vector3 offset = new Vector3(0, 0, -10); // Camera offset from player

    [Header("Start Settings")]
    public float startDelay = 31f;            // Don't follow until race starts

    [Header("Finish Line Settings")]
    public float finishLineX = 165f;          // X position of finish line
    public bool stopAtFinish = true;          // Stop following at finish?

    [Header("Bounds (Optional)")]
    public bool useBounds = false;            // Limit camera movement?
    public float minX = 0f;                   // Minimum X position
    public float maxX = 100f;                 // Maximum X position

    private Vector3 velocity = Vector3.zero;
    private bool followStarted = false;
    private float startTimer = 0f;
    private Vector3 startingPosition;
    private bool raceEnded = false;

    void Start()
    {
        // Find player if not assigned
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        // Remember starting camera position
        startingPosition = transform.position;
        startTimer = startDelay;
    }

    void LateUpdate()
    {
        if (playerTransform == null) return;

        // Handle start delay
        if (!followStarted)
        {
            startTimer -= Time.deltaTime;
            if (startTimer <= 0f)
            {
                followStarted = true;
                Debug.Log("Camera started following player!");
            }
            else
            {
                // Stay at starting position during countdown
                return;
            }
        }

        // Check if player crossed finish line
        if (stopAtFinish && !raceEnded && playerTransform.position.x >= finishLineX)
        {
            raceEnded = true;
            Debug.Log("Camera stopped at finish line!");
        }

        // If race ended, focus on finish line position
        if (raceEnded)
        {
            Vector3 finishPosition = new Vector3(finishLineX, offset.y, offset.z);
            transform.position = Vector3.SmoothDamp(transform.position, finishPosition, ref velocity, 1f / smoothSpeed);
            return;
        }

        // Calculate desired position
        Vector3 desiredPosition = playerTransform.position + offset;

        // Limit to bounds if enabled
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
        }

        // Smoothly move camera
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, 1f / smoothSpeed);
    }
}