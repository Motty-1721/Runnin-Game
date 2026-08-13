using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SplashScreenAnimator : MonoBehaviour
{
    [Header("UI Elements")]
    public Image backgroundImage;
    public Image logoImage;
    public GameObject playButton;
    public GameObject settingsButton;
    public GameObject quitButton;

    [Header("Fade Settings")]
    public float backgroundFadeDuration = 1.5f;
    public float logoFadeDuration = 1f;
    public float delayBeforeLogo = 0.5f;
    public float delayBeforeButton = 0.5f;

    [Header("Audio")]
    public AudioSource backgroundMusic;
    public float musicFadeDuration = 2f;
    public float targetMusicVolume = 0.4f;

    void Start()
    {
        // Start everything invisible
        SetAlpha(backgroundImage, 0f);
        SetAlpha(logoImage, 0f);

        // Hide all buttons
        if (playButton != null) playButton.SetActive(false);
        if (settingsButton != null) settingsButton.SetActive(false);
        if (quitButton != null) quitButton.SetActive(false);

        // Start music at 0 volume if assigned
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = 0f;
        }

        // Start the animation sequence
        StartCoroutine(PlaySplashSequence());
    }

    IEnumerator PlaySplashSequence()
    {
        // 1. Fade in background
        yield return StartCoroutine(FadeIn(backgroundImage, backgroundFadeDuration));

        // 2. Start fading in music
        if (backgroundMusic != null)
        {
            StartCoroutine(FadeInMusic());
        }

        // 3. Wait a bit
        yield return new WaitForSeconds(delayBeforeLogo);

        // 4. Fade in logo
        yield return StartCoroutine(FadeIn(logoImage, logoFadeDuration));

        // 5. Wait a bit
        yield return new WaitForSeconds(delayBeforeButton);

        // 6. Show all menu buttons
        if (playButton != null) playButton.SetActive(true);
        if (settingsButton != null) settingsButton.SetActive(true);
        if (quitButton != null) quitButton.SetActive(true);
    }

    IEnumerator FadeIn(Image image, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            SetAlpha(image, alpha);
            yield return null;
        }

        SetAlpha(image, 1f);
    }

    IEnumerator FadeInMusic()
    {
        float elapsed = 0f;

        while (elapsed < musicFadeDuration)
        {
            elapsed += Time.deltaTime;
            backgroundMusic.volume = Mathf.Lerp(0f, targetMusicVolume, elapsed / musicFadeDuration);
            yield return null;
        }

        backgroundMusic.volume = targetMusicVolume;
    }

    void SetAlpha(Image image, float alpha)
    {
        if (image != null)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}