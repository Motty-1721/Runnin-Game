using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PostRace1IntroAnimator : MonoBehaviour
{
    [Header("Visual Elements")]
    public Image background;
    public CanvasGroup dialoguePanelCanvasGroup;
    public TextMeshProUGUI atmosphereText;

    [Header("Audio")]
    public AudioSource crowdCheering;
    public AudioSource breathingSound;

    [Header("Timing")]
    public float backgroundFadeDuration = 2f;
    public float gaspingTextDuration = 3f;
    public float delayBeforeDialogue = 1f;

    [Header("Dialogue System")]
    public GameObject dialogueManager;

    void Start()
    {
        // Start background invisible
        SetAlpha(background, 0f);

        // Start dialogue panel invisible
        if (dialoguePanelCanvasGroup != null)
        {
            dialoguePanelCanvasGroup.alpha = 0f;
        }

        // Disable dialogue manager initially
        if (dialogueManager != null)
        {
            dialogueManager.SetActive(false);
        }

        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        // 1. Fade in background
        yield return StartCoroutine(FadeInBackground());

        // 2. Fade in dialogue panel
        yield return StartCoroutine(FadeInDialoguePanel());

        // 3. Show gasping text
        if (atmosphereText != null)
        {
            atmosphereText.text = "*gasping*";
        }

        // 4. Wait while gasping
        yield return new WaitForSeconds(gaspingTextDuration);

        // 5. Fade out atmosphere text
        yield return StartCoroutine(FadeOutAtmosphereText());

        // 6. Wait a moment
        yield return new WaitForSeconds(delayBeforeDialogue);

        // 7. Start dialogue
        if (dialogueManager != null)
        {
            dialogueManager.SetActive(true);
        }
    }

    IEnumerator FadeInBackground()
    {
        float elapsed = 0f;
        while (elapsed < backgroundFadeDuration)
        {
            elapsed += Time.deltaTime;
            SetAlpha(background, elapsed / backgroundFadeDuration);
            yield return null;
        }
        SetAlpha(background, 1f);
    }

    IEnumerator FadeInDialoguePanel()
    {
        float elapsed = 0f;
        float duration = 1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            dialoguePanelCanvasGroup.alpha = elapsed / duration;
            yield return null;
        }
        dialoguePanelCanvasGroup.alpha = 1f;
    }

    IEnumerator FadeOutAtmosphereText()
    {
        if (atmosphereText == null) yield break;

        float elapsed = 0f;
        float duration = 0.5f;
        Color startColor = atmosphereText.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - (elapsed / duration);
            atmosphereText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        atmosphereText.gameObject.SetActive(false);
    }

    void SetAlpha(Image image, float alpha)
    {
        if (image != null)
        {
            Color c = image.color;
            c.a = alpha;
            image.color = c;
        }
    }
}