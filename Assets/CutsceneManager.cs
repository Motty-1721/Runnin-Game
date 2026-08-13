using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class CutsceneManager : MonoBehaviour
{
    [Header("Timing")]
    public float delayAfterGunshot = 2f;      // Seconds after gunshot before cutscene
    public float cutsceneDuration = 2.5f;      // How long the cutscene shows
    public float fadeInDuration = 0.3f;        // Fade in animation time
    public float fadeOutDuration = 0.3f;       // Fade out animation time

    [Header("UI Elements")]
    public GameObject cutscenePanel;           // The entire cutscene UI panel
    public Image girlfriendImage;              // The girlfriend's image
    public Image dialogueBox;                  // Dialogue box background (semi-transparent)
    public TextMeshProUGUI cheerText;          // The text inside the dialogue box

    [Header("Cheer Messages")]
    public string[] cheerMessages = new string[]
    {
        "GO BABY GO!",
        "YOU GOT THIS!",
        "RUN FASTER!",
        "COME ON, HONEY!",
        "BEAT THAT RECORD!"
    };

    private CanvasGroup cutsceneCanvasGroup;
    private bool cutscenePlayed = false;

    void Start()
    {
        // Get or add CanvasGroup for fading
        cutsceneCanvasGroup = cutscenePanel.GetComponent<CanvasGroup>();
        if (cutsceneCanvasGroup == null)
        {
            cutsceneCanvasGroup = cutscenePanel.AddComponent<CanvasGroup>();
        }

        // Hide the cutscene at start
        cutscenePanel.SetActive(false);
        cutsceneCanvasGroup.alpha = 0f;
    }

    // Call this from PlayerController after the gunshot
    public void TriggerCutscene()
    {
        if (!cutscenePlayed)
        {
            cutscenePlayed = true;
            StartCoroutine(PlayCutsceneSequence());
        }
    }

    private IEnumerator PlayCutsceneSequence()
    {
        // Wait a bit after gunshot
        yield return new WaitForSeconds(delayAfterGunshot);

        // Pick a random cheer message
        string randomCheer = cheerMessages[Random.Range(0, cheerMessages.Length)];
        cheerText.text = randomCheer;

        // Show the panel
        cutscenePanel.SetActive(true);

        // Pause the game
        Time.timeScale = 0f;

        // Fade in
        yield return StartCoroutine(FadeIn());

        // Wait for cutscene duration (using unscaled time since game is paused)
        yield return new WaitForSecondsRealtime(cutsceneDuration);

        // Fade out
        yield return StartCoroutine(FadeOut());

        // Hide the panel
        cutscenePanel.SetActive(false);

        // Resume the game
        Time.timeScale = 1f;

        Debug.Log("Cutscene finished! Game resumed.");
    }

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            cutsceneCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
            yield return null;
        }
        cutsceneCanvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        float elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            cutsceneCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
            yield return null;
        }
        cutsceneCanvasGroup.alpha = 0f;
    }
}