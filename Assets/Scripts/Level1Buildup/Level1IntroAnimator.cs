using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Level1IntroAnimator : MonoBehaviour
{
    [Header("Visual Elements")]
    public Image background;

    [Header("Audio")]
    public AudioSource crowdAmbience;
    public AudioSource backgroundMusic;

    [Header("Timing")]
    public float backgroundFadeDuration = 2f;
    public float musicFadeDuration = 3.4f;
    public float delayBeforeDialogue = 1.5f;
    public float targetMusicVolume = 0.2f;

    [Header("Dialogue System")]
    public GameObject dialogueManager;

    void Start()
    {
        // Start background invisible
        SetAlpha(background, 0f);

        // Start music at 0
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = 0f;
        }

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

        // 2. Start music fade
        if (backgroundMusic != null)
        {
            backgroundMusic.Play();
            StartCoroutine(FadeInMusic());
        }

        // 3. Wait before showing dialogue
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

    IEnumerator FadeInMusic()
    {
        float elapsed = 0f;
        while (elapsed < musicFadeDuration)
        {
            elapsed += Time.deltaTime;
            backgroundMusic.volume = (elapsed / musicFadeDuration) * targetMusicVolume;
            yield return null;
        }
        backgroundMusic.volume = targetMusicVolume;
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