using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Level2IntroAnimator : MonoBehaviour
{
    [Header("Visual Elements")]
    public Image background;
    public TextMeshProUGUI titleText;  // "REGIONALS"
    public CanvasGroup dialoguePanelCanvasGroup;  // Dialogue panel to fade in

    [Header("Audio")]
    public AudioSource stadiumCrowd;

    [Header("Timing")]
    public float titleFadeDuration = 1f;
    public float titleHoldDuration = 2f;
    public float backgroundFadeDuration = 2f;
    public float delayBeforeDialogue = 1f;

    [Header("Dialogue System")]
    public GameObject dialogueManager;

    void Start()
    {
        // Start everything invisible
        SetAlpha(background, 0f);
        if (titleText != null)
            titleText.alpha = 0f;
        if (dialoguePanelCanvasGroup != null)
            dialoguePanelCanvasGroup.alpha = 0f;

        // Disable dialogue initially
        if (dialogueManager != null)
        {
            dialogueManager.SetActive(false);
        }

        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        // 1. Start crowd sound immediately
        if (stadiumCrowd != null)
        {
            stadiumCrowd.Play();
        }

        // 2. Fade in "REGIONALS" title
        yield return StartCoroutine(FadeInTitle());

        // 3. Hold title
        yield return new WaitForSeconds(titleHoldDuration);

        // 4. Fade out title (crowd continues playing)
        yield return StartCoroutine(FadeOutTitle());

        // 5. Fade in background (crowd continues playing)
        yield return StartCoroutine(FadeInBackground());

        // 6. Fade in dialogue panel
        yield return StartCoroutine(FadeInDialoguePanel());

        // 7. Wait before dialogue
        yield return new WaitForSeconds(delayBeforeDialogue);

        // 8. Start dialogue
        if (dialogueManager != null)
        {
            dialogueManager.SetActive(true);
        }
    }

    IEnumerator FadeInTitle()
    {
        if (titleText == null) yield break;

        float elapsed = 0f;
        while (elapsed < titleFadeDuration)
        {
            elapsed += Time.deltaTime;
            titleText.alpha = elapsed / titleFadeDuration;
            yield return null;
        }
        titleText.alpha = 1f;
    }

    IEnumerator FadeOutTitle()
    {
        if (titleText == null) yield break;

        float elapsed = 0f;
        while (elapsed < titleFadeDuration)
        {
            elapsed += Time.deltaTime;
            titleText.alpha = 1f - (elapsed / titleFadeDuration);
            yield return null;
        }
        titleText.alpha = 0f;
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
        if (dialoguePanelCanvasGroup == null) yield break;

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