using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Speed Settings")]
    public float minRunSpeed = 6f;
    public float maxRunSpeed = 15f;
    public float speedDecay = 0.4f;
    public float speedBoost = 0.2f;

    [Header("Animation Settings")]
    public float animationSpeedMultiplier = 0.18f;

    [Header("Stumble Settings")]
    public float stumbleDuration = 1f;
    public float stumbleRecoverySpeed = 4f;

    [Header("Race Start")]
    public float gunshotDelay = 3f;

    [Header("Audio")]
    public AudioManager audioManager;

    private float currentSpeed = 1f;
    private string lastKeyPressed = "";
    private Animator animator;
    private CutsceneManager cutsceneManager;
    private bool isStumbling = false;
    private float stumbleTimer = 0f;
    private bool raceStarted = false;

    public bool IsStumbling()
    {
        return isStumbling;
    }

    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        cutsceneManager = FindFirstObjectByType<CutsceneManager>();

        if (audioManager == null)
        {
            audioManager = GetComponent<AudioManager>();
        }

        currentSpeed = 0f;
        animator.speed = 1f;

        Invoke("PlayDelayedGunshot", gunshotDelay);

        Debug.Log("Ready... Set...");
    }

    void PlayDelayedGunshot()
    {
        if (audioManager != null)
        {
            audioManager.PlayGunshot();
        }
        Debug.Log("*BANG*");

        if (cutsceneManager != null)
        {
            cutsceneManager.TriggerCutscene();
        }

        // Pause footsteps during cutscene
        if (audioManager != null)
        {
            audioManager.StopFootsteps();
        }

        // Start race immediately
        StartRace();
    }

    void StartRace()
    {
        raceStarted = true;
        currentSpeed = minRunSpeed;
        UpdateAnimationSpeed();

        // Start footsteps after cutscene delay (cutscene is 2.5s)
        if (audioManager != null)
        {
            Invoke("StartFootstepsDelayed", 2.5f);
        }

        Debug.Log("GO!!! Start running!");
    }

    void StartFootstepsDelayed()
    {
        if (audioManager != null)
        {
            audioManager.StartFootsteps();
        }
    }

    void Update()
    {
        if (!raceStarted)
        {
            return;
        }

        if (cutsceneManager != null && Time.timeScale == 0f)
        {
            return;
        }

        if (isStumbling)
        {
            stumbleTimer -= Time.deltaTime;
            if (stumbleTimer <= 0)
            {
                isStumbling = false;
                lastKeyPressed = "";
                Debug.Log("Recovered from stumble!");
            }
            else
            {
                animator.speed = stumbleRecoverySpeed * animationSpeedMultiplier;
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (lastKeyPressed == "left")
            {
                TriggerStumble();
            }
            else
            {
                currentSpeed += speedBoost;
                lastKeyPressed = "left";
                Debug.Log("Left pressed correctly! Speed: " + currentSpeed);
            }
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (lastKeyPressed == "right")
            {
                TriggerStumble();
            }
            else
            {
                currentSpeed += speedBoost;
                lastKeyPressed = "right";
                Debug.Log("Right pressed correctly! Speed: " + currentSpeed);
            }
        }

        currentSpeed -= speedDecay * Time.deltaTime;

        currentSpeed = Mathf.Clamp(currentSpeed, minRunSpeed, maxRunSpeed);

        UpdateAnimationSpeed();

        // Update footstep pitch based on speed
        if (audioManager != null)
        {
            audioManager.SetFootstepPitch(currentSpeed);
        }
    }

    void UpdateAnimationSpeed()
    {
        animator.speed = currentSpeed * animationSpeedMultiplier;
    }

    void TriggerStumble()
    {
        Debug.Log("STUMBLED! Speed reset to 0");

        if (audioManager != null)
        {
            audioManager.PlayStumble();
        }

        currentSpeed = 0f;
        animator.speed = 0.5f;
        animator.SetTrigger("Stumble");

        isStumbling = true;
        stumbleTimer = stumbleDuration;
    }
}