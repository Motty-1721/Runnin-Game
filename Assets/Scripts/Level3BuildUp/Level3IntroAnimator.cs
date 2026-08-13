using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Level3IntroAnimator : MonoBehaviour
{
    [Header("Visual Elements")]
    public Image background;
    public TextMeshProUGUI titleText;  // "NATIONALS"
    public CanvasGroup dialoguePanelCanvasGroup;

    [Header("Audio")]
    public AudioSource massiveCrowd;

    [Header("Timing")]
    public float titleFadeDuration = 1f;
    public float titleHoldDuration = 2.5f;
    public float backgroundFadeDuration = 2f;
    public float dialoguePanelFadeDuration = 1f;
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
        // 1. Fade in "NATIONALS" title (crowd already playing from Start)
        yield return StartCoroutine(FadeInTitle());

        // 2. Hold title
        yield return new WaitForSeconds(titleHoldDuration);

        // 3. Fade out title (crowd continues)
        yield return StartCoroutine(FadeOutTitle());

        // 4. Fade in background (crowd continues)
        yield return StartCoroutine(FadeInBackground());

        // 5. Fade in dialogue panel
        yield return StartCoroutine(FadeInDialoguePanel());

        // 6. Wait before dialogue
        yield return new WaitForSeconds(delayBeforeDialogue);

        // 7. Start dialogue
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
        while (elapsed < dialoguePanelFadeDuration)
        {
            elapsed += Time.deltaTime;
            dialoguePanelCanvasGroup.alpha = elapsed / dialoguePanelFadeDuration;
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