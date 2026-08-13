using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PostRace2IntroAnimator : MonoBehaviour
{
    [Header("Visual Elements")]
    public Image background;
    public CanvasGroup dialoguePanelCanvasGroup;

    [Header("Audio")]
    public AudioSource victoryCrowd;

    [Header("Timing")]
    public float backgroundFadeDuration = 2f;
    public float dialoguePanelFadeDuration = 1f;
    public float delayBeforeDialogue = 1f;

    [Header("Dialogue System")]
    public GameObject dialogueManager;

    void Start()
    {
        // Start invisible
        SetAlpha(background, 0f);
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
        // 1. Fade in background
        yield return StartCoroutine(FadeInBackground());

        // 2. Fade in dialogue panel
        yield return StartCoroutine(FadeInDialoguePanel());

        // 3. Wait before dialogue
        yield return new WaitForSeconds(delayBeforeDialogue);

        // 4. Start dialogue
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