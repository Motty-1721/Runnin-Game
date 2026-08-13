using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PostRace3IntroAnimator : MonoBehaviour
{
    [Header("Cinematic Images")]
    public Image image1_RunningToFinish;
    public Image image2_Dumbfounded;
    public Image image3_POVLookingUp;
    public Image regularBackground;

    [Header("Image Sizes (Width x Height)")]
    public Vector2 image1Size = new Vector2(1920, 1080);
    public Vector2 image2Size = new Vector2(1920, 1080);
    public Vector2 image3Size = new Vector2(1920, 1080);

    [Header("Dialogue System")]
    public CanvasGroup dialoguePanelCanvasGroup;
    public GameObject dialogueManager;

    [Header("Audio")]
    public AudioSource dramaticMusic;
    public AudioSource crowdCheers;

    [Header("Timing")]
    public float imageFadeDuration = 2f;
    public float imageHoldDuration = 3f;
    public float transitionDuration = 1.5f;
    public float finalImageHoldDuration = 4f;
    public float backgroundFadeDuration = 2f;

    void Start()
    {
        // Apply image sizes
        ApplyImageSize(image1_RunningToFinish, image1Size);
        ApplyImageSize(image2_Dumbfounded, image2Size);
        ApplyImageSize(image3_POVLookingUp, image3Size);

        // Start everything invisible
        SetAlpha(image1_RunningToFinish, 0f);
        SetAlpha(image2_Dumbfounded, 0f);
        SetAlpha(image3_POVLookingUp, 0f);
        SetAlpha(regularBackground, 0f);

        if (dialoguePanelCanvasGroup != null)
            dialoguePanelCanvasGroup.alpha = 0f;

        // Disable dialogue initially
        if (dialogueManager != null)
        {
            dialogueManager.SetActive(false);
        }

        StartCoroutine(PlayCinematicSequence());
    }

    IEnumerator PlayCinematicSequence()
    {
        // === PART 1: DRAMATIC CINEMATIC MONTAGE ===

        // 1. Fade in Image 1 (Running to finish)
        yield return StartCoroutine(FadeInImage(image1_RunningToFinish, imageFadeDuration));

        // Hold
        yield return new WaitForSeconds(imageHoldDuration);

        // Transition to Image 2 (crossfade)
        yield return StartCoroutine(CrossfadeImages(image1_RunningToFinish, image2_Dumbfounded, transitionDuration));

        // Hold
        yield return new WaitForSeconds(imageHoldDuration);

        // Transition to Image 3 (crossfade)
        yield return StartCoroutine(CrossfadeImages(image2_Dumbfounded, image3_POVLookingUp, transitionDuration));

        // Hold final image longer
        yield return new WaitForSeconds(finalImageHoldDuration);

        // Fade out Image 3
        yield return StartCoroutine(FadeOutImage(image3_POVLookingUp, imageFadeDuration));

        // === PART 2: TRANSITION TO REGULAR POST-RACE ===

        // Fade in regular background
        yield return StartCoroutine(FadeInImage(regularBackground, backgroundFadeDuration));

        // Fade in dialogue panel
        yield return StartCoroutine(FadeInDialoguePanel());

        // Wait a moment
        yield return new WaitForSeconds(1f);

        // Start dialogue
        if (dialogueManager != null)
        {
            dialogueManager.SetActive(true);
        }
    }

    IEnumerator FadeInImage(Image image, float duration)
    {
        if (image == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            SetAlpha(image, elapsed / duration);
            yield return null;
        }
        SetAlpha(image, 1f);
    }

    IEnumerator FadeOutImage(Image image, float duration)
    {
        if (image == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            SetAlpha(image, 1f - (elapsed / duration));
            yield return null;
        }
        SetAlpha(image, 0f);
    }

    IEnumerator CrossfadeImages(Image fromImage, Image toImage, float duration)
    {
        if (fromImage == null || toImage == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            SetAlpha(fromImage, 1f - progress);
            SetAlpha(toImage, progress);

            yield return null;
        }

        SetAlpha(fromImage, 0f);
        SetAlpha(toImage, 1f);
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

    void ApplyImageSize(Image image, Vector2 size)
    {
        if (image != null)
        {
            RectTransform rect = image.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.sizeDelta = size;
            }
        }
    }
}