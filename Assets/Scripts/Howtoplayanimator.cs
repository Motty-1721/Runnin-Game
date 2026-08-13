using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HowToPlayAnimator : MonoBehaviour
{
    [Header("UI Elements to Fade In")]
    public CanvasGroup titleCanvasGroup;
    public CanvasGroup instructionsPanelCanvasGroup;
    public CanvasGroup continueButtonCanvasGroup;

    [Header("Fade Timing")]
    public float titleFadeDuration = 1f;
    public float delayBeforeInstructions = 0.3f;
    public float instructionsFadeDuration = 1f;
    public float delayBeforeButton = 0.5f;
    public float buttonFadeDuration = 0.8f;

    [Header("Background Music")]
    public AudioSource backgroundMusic;
    public float musicFadeDuration = 2f;
    public float targetMusicVolume = 0.4f;

    void Start()
    {
        // Start everything invisible
        if (titleCanvasGroup != null)
            titleCanvasGroup.alpha = 0f;
        if (instructionsPanelCanvasGroup != null)
            instructionsPanelCanvasGroup.alpha = 0f;
        if (continueButtonCanvasGroup != null)
            continueButtonCanvasGroup.alpha = 0f;

        // Start music at 0 volume
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = 0f;
            backgroundMusic.Play();
        }

        // Start the fade-in sequence
        StartCoroutine(FadeInSequence());
    }

    IEnumerator FadeInSequence()
    {
        // 1. Fade in title
        yield return StartCoroutine(FadeIn(titleCanvasGroup, titleFadeDuration));

        // Start music fade simultaneously with instructions
        if (backgroundMusic != null)
        {
            StartCoroutine(FadeInMusic());
        }

        // 2. Wait a bit
        yield return new WaitForSeconds(delayBeforeInstructions);

        // 3. Fade in instructions panel
        yield return StartCoroutine(FadeIn(instructionsPanelCanvasGroup, instructionsFadeDuration));

        // 4. Wait a bit
        yield return new WaitForSeconds(delayBeforeButton);

        // 5. Fade in continue button
        yield return StartCoroutine(FadeIn(continueButtonCanvasGroup, buttonFadeDuration));
    }

    IEnumerator FadeIn(CanvasGroup canvasGroup, float duration)
    {
        if (canvasGroup == null) yield break;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = elapsed / duration;
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    IEnumerator FadeInMusic()
    {
        if (backgroundMusic == null) yield break;

        float elapsed = 0f;

        while (elapsed < musicFadeDuration)
        {
            elapsed += Time.deltaTime;
            backgroundMusic.volume = (elapsed / musicFadeDuration) * targetMusicVolume;
            yield return null;
        }

        backgroundMusic.volume = targetMusicVolume;
    }
}