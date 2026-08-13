using UnityEngine;
using TMPro;

public class FinishLineDetector : MonoBehaviour
{
    [Header("Finish Line Settings")]
    public float finishLineX = 57f;          // X position where race ends
    public float checkDistance = 1f;         // How close to check for racers
    public float raceStartDelay = 3f;        // When race actually starts (UPDATE THIS!)
    public float resultsDelay = 2f;          // Delay before showing results (seconds)

    [Header("UI Elements")]
    public GameObject resultsPanel;          // Panel to show results
    public TextMeshProUGUI positionText;     // Text showing "1st Place!" etc.
    public TextMeshProUGUI timeText;         // Text showing race time
    public GameObject restartButton;         // Button to restart (for losing)
    public GameObject continueButton;        // Button to continue (for winning)

    private Transform playerTransform;
    private bool raceEnded = false;
    private int playerPosition = 0;
    private float raceTime = 0f;
    private bool raceStarted = false;
    private float startTimer = 0f;

    void Start()
    {
        // Find player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            player = GameObject.Find("Player");
        }

        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure player has 'Player' tag or is named 'Player'");
        }

        // Hide results panel at start
        if (resultsPanel != null)
        {
            resultsPanel.SetActive(false);
        }

        startTimer = raceStartDelay;
    }

    void Update()
    {
        // Start counting race time after delay
        if (!raceStarted)
        {
            startTimer -= Time.deltaTime;
            if (startTimer <= 0f)
            {
                raceStarted = true;
                Debug.Log("Race timer started!");
            }
            return;
        }

        if (raceEnded) return;
        if (playerTransform == null) return;

        // Count race time
        raceTime += Time.deltaTime;

        // Check if player crossed finish line
        if (playerTransform.position.x >= finishLineX)
        {
            raceEnded = true;
            CalculatePosition();
            // Show results after delay
            Invoke("ShowResults", resultsDelay);
        }
    }

    void CalculatePosition()
    {
        // Find all racers (NPCs + Player)
        GameObject[] allNPCs = GameObject.FindGameObjectsWithTag("NPC");

        // Count how many NPCs finished before player
        int npcsAhead = 0;
        foreach (GameObject npc in allNPCs)
        {
            if (npc.transform.position.x >= finishLineX)
            {
                npcsAhead++;
            }
        }

        playerPosition = npcsAhead + 1; // 1st, 2nd, 3rd, 4th

        // Stop footsteps
        if (playerTransform != null)
        {
            AudioManager audioManager = playerTransform.GetComponent<AudioManager>();
            if (audioManager != null)
            {
                audioManager.StopFootsteps();
            }
        }

        // Stop crowd scrolling
        ScrollingCrowd crowd = FindFirstObjectByType<ScrollingCrowd>();
        if (crowd != null)
        {
            crowd.StopScrolling();
        }

        Debug.Log("Race finished! Position: " + playerPosition + ", Time: " + raceTime.ToString("F2") + "s");
    }

    void ShowResults()
    {
        if (resultsPanel != null)
        {
            resultsPanel.SetActive(true);
        }

        // Show position
        if (positionText != null)
        {
            string positionString = GetPositionString(playerPosition);

            if (playerPosition == 1)
            {
                positionText.text = positionString + " PLACE!\nYOU WIN!";
            }
            else
            {
                positionText.text = positionString + " Place\nTry Again!";
            }
        }

        // Show time
        if (timeText != null)
        {
            timeText.text = "Time: " + raceTime.ToString("F2") + "s";
        }

        // Show appropriate button based on result
        if (playerPosition == 1)
        {
            // Player won - show Continue button
            if (restartButton != null) restartButton.SetActive(false);
            if (continueButton != null) continueButton.SetActive(true);
        }
        else
        {
            // Player lost - show Restart button
            if (restartButton != null) restartButton.SetActive(true);
            if (continueButton != null) continueButton.SetActive(false);
        }

        // Pause game
        Time.timeScale = 0f;
    }

    string GetPositionString(int position)
    {
        switch (position)
        {
            case 1: return "1st";
            case 2: return "2nd";
            case 3: return "3rd";
            default: return position + "th";
        }
    }

    // Call this to restart race (when player loses)
    public void RestartRace()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    // Call this to continue to next scene (when player wins)
    public void ContinueToNextScene(string sceneName)
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    // Legacy function (kept for compatibility)
    public void NextScene(string sceneName)
    {
        ContinueToNextScene(sceneName);
    }
}