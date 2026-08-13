using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndingScreenAnimator : MonoBehaviour
{
    [Header("Visual Elements")]
    public TextMeshProUGUI titleText;

    [Header("Timing")]
    public float titleFadeDuration = 2f;
    public float titleHoldDuration = 5f;
    public float titleFadeOutDuration = 2f;

    [Header("Next Scene")]
    public string nextSceneName = "SplashScreen";

    void Start()
    {
        // Start invisible
        if (titleText != null)
            titleText.alpha = 0f;

        StartCoroutine(PlayEndingSequence());
    }

    IEnumerator PlayEndingSequence()
    {
        // 1. Fade in title
        yield return StartCoroutine(FadeInTitle());

        // 2. Hold title
        yield return new WaitForSeconds(titleHoldDuration);

        // 3. Fade out title
        yield return StartCoroutine(FadeOutTitle());

        // 4. Go to next scene
        SceneManager.LoadScene(nextSceneName);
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
        while (elapsed < titleFadeOutDuration)
        {
            elapsed += Time.deltaTime;
            titleText.alpha = 1f - (elapsed / titleFadeOutDuration);
            yield return null;
        }
        titleText.alpha = 0f;
    }
}