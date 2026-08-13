using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AtmosphericIntro : MonoBehaviour
{
    [Header("Visual Elements")]
    public Image background;
    public GameObject dialogueBox;  // Semi-transparent box at bottom
    public TextMeshProUGUI atmosphereText;

    [Header("Audio")]
    public AudioClip cricketClip;
    public AudioClip footstepsClip;
    public AudioClip whistleClip;  // Karylle's whistle

    private AudioSource cricketSource;
    private AudioSource footstepsSource;
    private AudioSource whistleSource;

    [Header("Timing")]
    public float cricketTextDuration = 3f;  // Show cricket text for 3 seconds
    public float backgroundFadeDuration = 2f;
    public float waitBeforeFootsteps = 2f;  // Wait after background before footsteps
    public float footstepTextDuration = 2f;

    [Header("Next Step")]
    public GameObject dialogueSystem;  // Enable this when intro finishes

    void Start()
    {
        // Create audio sources
        cricketSource = gameObject.AddComponent<AudioSource>();
        cricketSource.clip = cricketClip;
        cricketSource.loop = true;
        cricketSource.playOnAwake = false;
        cricketSource.volume = 0.3f;

        footstepsSource = gameObject.AddComponent<AudioSource>();
        footstepsSource.clip = footstepsClip;
        footstepsSource.loop = true;
        footstepsSource.playOnAwake = false;
        footstepsSource.volume = 0.5f;

        whistleSource = gameObject.AddComponent<AudioSource>();
        whistleSource.clip = whistleClip;
        whistleSource.playOnAwake = false;
        whistleSource.volume = 0.7f;

        // Start with black screen
        SetAlpha(background, 0f);

        // Show dialogue box immediately
        if (dialogueBox != null)
            dialogueBox.SetActive(true);

        // Start with text invisible
        if (atmosphereText != null)
            atmosphereText.alpha = 0f;

        // Disable dialogue system initially
        if (dialogueSystem != null)
            dialogueSystem.SetActive(false);

        // Start the intro sequence
        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        // 1. Start cricket sounds
        if (cricketSource != null)
        {
            cricketSource.Play();
        }

        // 2. Show cricket text
        yield return StartCoroutine(ShowText("*cricket noises*"));

        // 3. Hold with cricket text (3 seconds)
        yield return new WaitForSeconds(cricketTextDuration);

        // 4. Fade in background (while cricket text still showing)
        yield return StartCoroutine(FadeInBackground());

        // 5. Wait a bit after background appears
        yield return new WaitForSeconds(waitBeforeFootsteps);

        // 6. Start footsteps sound
        if (footstepsSource != null)
        {
            footstepsSource.Play();
        }

        // 7. Change text to footsteps
        yield return StartCoroutine(ShowText("*thump-thump-thump*"));

        // 8. Hold footstep text
        yield return new WaitForSeconds(footstepTextDuration);

        // 9. Fade out text
        yield return StartCoroutine(FadeOutText());

        // 10. Stop footsteps (Carl stopped running)
        if (footstepsSource != null)
        {
            footstepsSource.Stop();
        }

        // 11. Play whistle sound
        if (whistleSource != null)
        {
            whistleSource.Play();
            yield return new WaitForSeconds(whistleClip.length); // Wait for whistle to finish
        }

        // 12. Enable dialogue system
        if (dialogueSystem != null)
        {
            dialogueSystem.SetActive(true);
        }
    }

    IEnumerator FadeInBackground()
    {
        float elapsed = 0f;

        while (elapsed < backgroundFadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = elapsed / backgroundFadeDuration;
            SetAlpha(background, alpha);
            yield return null;
        }

        SetAlpha(background, 1f);
    }

    IEnumerator ShowText(string text)
    {
        if (atmosphereText == null) yield break;

        atmosphereText.text = text;

        // Fade in text
        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            atmosphereText.alpha = elapsed / duration;
            yield return null;
        }

        atmosphereText.alpha = 1f;
    }

    IEnumerator FadeOutText()
    {
        if (atmosphereText == null) yield break;

        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            atmosphereText.alpha = 1f - (elapsed / duration);
            yield return null;
        }

        atmosphereText.alpha = 0f;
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