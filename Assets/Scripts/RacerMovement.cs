using UnityEngine;

public class RacerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float baseSpeed = 3f;              // Base forward movement speed (only used as fallback)

    [Header("Race Settings")]
    public bool isPlayer = false;             // Is this the player?
    public float startDelay = 3f;            // When to start moving forward

    private NPCRacer npcRacer;
    private PlayerController playerController;
    private bool raceStarted = false;
    private float startTimer = 0f;
    private float currentForwardSpeed = 0f;

    void Start()
    {
        npcRacer = GetComponent<NPCRacer>();
        playerController = GetComponent<PlayerController>();
        startTimer = startDelay;
    }

    void Update()
    {
        // Handle start delay
        if (!raceStarted)
        {
            startTimer -= Time.deltaTime;
            if (startTimer <= 0f)
            {
                raceStarted = true;
                Debug.Log(gameObject.name + " started racing forward!");
            }
            else
            {
                return; // Don't move until race starts
            }
        }

        // Get speed from the appropriate source
        if (npcRacer != null)
        {
            // For NPCs: use the speed from NPCRacer
            currentForwardSpeed = npcRacer.GetCurrentSpeed();
        }
        else if (playerController != null)
        {
            // For Player: use the speed from PlayerController directly
            currentForwardSpeed = playerController.GetCurrentSpeed();
        }
        else
        {
            // Fallback (shouldn't happen)
            currentForwardSpeed = baseSpeed;
        }

        // Move forward (to the right, positive X direction)
        transform.position += Vector3.right * currentForwardSpeed * Time.deltaTime;
    }

    // Get current speed (for camera to follow)
    public float GetCurrentSpeed()
    {
        return currentForwardSpeed;
    }
}