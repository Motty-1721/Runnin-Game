using UnityEngine;

public class NPCRacer : MonoBehaviour
{
    [Header("NPC Settings")]
    public string npcName = "Racer";             // Name of this NPC
    public float minRunSpeed = 0.8f;              // Minimum movement speed
    public float maxRunSpeed = 1.5f;              // Maximum movement speed
    public float speedChangeInterval = 2f;        // How often to change speed (seconds)

    [Header("Animation Settings")]
    public float animationSpeedMultiplier = 1f;   // Adjust animation speed to match movement

    [Header("Stumble Settings")]
    public bool canStumble = true;                // Can this NPC stumble?
    public float stumbleChance = 0.05f;           // Chance to stumble per second (5% = 0.05)
    public float stumbleDuration = 0.8f;          // How long stumble lasts
    public float stumbleRecoverySpeed = 0.3f;     // Speed during stumble recovery

    [Header("Start Settings")]
    public float startDelay = 0f;                 // Delay before NPC starts running (sync with player)

    private Animator animator;
    private RacerMovement racerMovement;          // Reference to movement script
    private float currentSpeed = 1f;
    private float targetSpeed = 1f;
    private float speedChangeTimer = 0f;
    private bool isStumbling = false;
    private float stumbleTimer = 0f;
    private bool hasStarted = false;
    private float startTimer = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        racerMovement = GetComponent<RacerMovement>();

        if (animator == null)
        {
            Debug.LogError("NPCRacer needs an Animator component on " + gameObject.name);
            return;
        }

        // Set initial speed
        currentSpeed = Random.Range(minRunSpeed, maxRunSpeed);
        targetSpeed = currentSpeed;

        // Start with animation paused if there's a delay
        if (startDelay > 0f)
        {
            animator.speed = 0f;
            startTimer = startDelay;
        }
        else
        {
            hasStarted = true;
            UpdateAnimationSpeed();
        }

        Debug.Log(npcName + " initialized. Will start in " + startDelay + " seconds");
    }

    void Update()
    {
        if (animator == null) return;

        // Handle start delay
        if (!hasStarted)
        {
            startTimer -= Time.deltaTime;
            if (startTimer <= 0f)
            {
                hasStarted = true;
                Debug.Log(npcName + " started racing!");
            }
            else
            {
                return; // Don't do anything until race starts
            }
        }

        // Handle stumbling
        if (isStumbling)
        {
            stumbleTimer -= Time.deltaTime;
            if (stumbleTimer <= 0f)
            {
                isStumbling = false;
                Debug.Log(npcName + " recovered from stumble!");
            }
            else
            {
                // Keep stumble animation speed
                animator.speed = stumbleRecoverySpeed;
                return;
            }
        }

        // Random stumble chance
        if (canStumble && Random.value < stumbleChance * Time.deltaTime)
        {
            TriggerStumble();
            return;
        }

        // Change speed periodically for variety
        speedChangeTimer -= Time.deltaTime;
        if (speedChangeTimer <= 0f)
        {
            targetSpeed = Random.Range(minRunSpeed, maxRunSpeed);
            speedChangeTimer = speedChangeInterval;
        }

        // Smoothly transition to target speed
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, 2f * Time.deltaTime);

        // Update animation speed to match movement speed
        UpdateAnimationSpeed();
    }

    void UpdateAnimationSpeed()
    {
        // Animation speed should match movement speed
        // currentSpeed is the movement speed (units per second)
        // Multiply by animationSpeedMultiplier to fine-tune
        animator.speed = currentSpeed * animationSpeedMultiplier;
    }

    void TriggerStumble()
    {
        if (isStumbling) return; // Already stumbling

        Debug.Log(npcName + " stumbled!");

        isStumbling = true;
        stumbleTimer = stumbleDuration;

        // Slow down animation
        animator.speed = stumbleRecoverySpeed;

        // Trigger stumble animation if you have one
        if (animator.parameters.Length > 0)
        {
            // Check if "Stumble" trigger exists
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "Stumble" && param.type == AnimatorControllerParameterType.Trigger)
                {
                    animator.SetTrigger("Stumble");
                    break;
                }
            }
        }
    }

    // Public method to make NPC start racing (called externally if needed)
    public void StartRacing()
    {
        hasStarted = true;
        startTimer = 0f;
        Debug.Log(npcName + " forced to start!");
    }

    // Public method to check if stumbling (for other systems)
    public bool IsStumbling()
    {
        return isStumbling;
    }

    // Public method to get current speed (for RacerMovement to use)
    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }
}