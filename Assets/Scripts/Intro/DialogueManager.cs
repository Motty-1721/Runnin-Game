using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

[System.Serializable]
public class DialogueLine
{
    public string speaker;           // Speaker name (leave empty for no speaker)
    [TextArea(3, 6)]
    public string text;              // What they say (or atmospheric text like "*cricket noises*")
    public bool showCarl = false;    // Show Carl portrait?
    public bool showKarylle = false; // Show Karylle portrait?

    [Header("Character Expressions")]
    public Sprite carlExpression;    // Carl's expression for this line (optional)
    public Sprite karylleExpression; // Karylle's expression for this line (optional)

    [Header("Portrait Scale")]
    public float carlScale = 1f;     // Scale for Carl portrait (1 = normal)
    public float karylleScale = 1f;  // Scale for Karylle portrait (1 = normal)
}

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI speakerNameText;
    public TextMeshProUGUI dialogueText;
    public GameObject continueButton;
    public Image carlPortrait;
    public Image karyllePortrait;

    [Header("Auto Advance")]
    public bool autoAdvance = true;
    public float autoAdvanceDelay = 4f;  // Seconds before auto-advancing

    [Header("Typewriter Effect")]
    public bool useTypewriter = true;
    public float typewriterSpeed = 0.03f;  // Seconds per character

    [Header("Dialogue Lines")]
    public DialogueLine[] dialogueLines;

    [Header("Scene Settings")]
    public string nextSceneName = "HowToPlay";  // Next scene after dialogue

    private int currentLineIndex = 0;
    private float autoAdvanceTimer = 0f;
    private bool isTyping = false;
    private Coroutine typewriterCoroutine;

    void OnEnable()
    {
        // When this script is enabled, show first line
        currentLineIndex = 0;
        autoAdvanceTimer = 0f;
        if (dialogueLines.Length > 0)
        {
            ShowDialogueLine(0);
        }
    }

    void Update()
    {
        // Check for input
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                // Skip typewriter effect - show full text immediately
                if (typewriterCoroutine != null)
                {
                    StopCoroutine(typewriterCoroutine);
                }
                CompleteCurrentLine();
            }
            else
            {
                // Text is fully shown - advance to next line
                NextLine();
            }
        }

        // Auto-advance timer (only when text is fully shown)
        if (autoAdvance && !isTyping)
        {
            autoAdvanceTimer += Time.deltaTime;
            if (autoAdvanceTimer >= autoAdvanceDelay)
            {
                NextLine();
            }
        }
    }

    public void NextLine()
    {
        currentLineIndex++;
        autoAdvanceTimer = 0f;  // Reset timer

        if (currentLineIndex < dialogueLines.Length)
        {
            ShowDialogueLine(currentLineIndex);
        }
        else
        {
            // Dialogue finished, go to next scene
            LoadNextScene();
        }
    }

    void ShowDialogueLine(int index)
    {
        DialogueLine line = dialogueLines[index];

        // Update dialogue text with typewriter effect
        if (dialogueText != null)
        {
            dialogueText.alpha = 1f;  // Make sure it's visible
            dialogueText.gameObject.SetActive(true);

            if (useTypewriter)
            {
                // Start typewriter effect
                if (typewriterCoroutine != null)
                {
                    StopCoroutine(typewriterCoroutine);
                }
                typewriterCoroutine = StartCoroutine(TypewriterEffect(line.text));
            }
            else
            {
                // Show full text immediately
                dialogueText.text = line.text;
                isTyping = false;
            }
        }

        // Show/hide speaker name
        if (speakerNameText != null)
        {
            if (string.IsNullOrEmpty(line.speaker))
            {
                // No speaker - hide speaker name
                speakerNameText.gameObject.SetActive(false);
            }
            else
            {
                // Has speaker - show name
                speakerNameText.gameObject.SetActive(true);
                speakerNameText.text = line.speaker;
                speakerNameText.alpha = 1f;  // Make sure it's visible
            }
        }

        // Handle Carl portrait
        if (carlPortrait != null)
        {
            if (line.showCarl)
            {
                carlPortrait.gameObject.SetActive(true);

                // Apply scale
                carlPortrait.transform.localScale = new Vector3(line.carlScale, line.carlScale, 1f);

                // Change expression if provided
                if (line.carlExpression != null)
                {
                    carlPortrait.sprite = line.carlExpression;
                }

                // Highlight if speaking
                if (line.speaker == "Carl")
                {
                    carlPortrait.color = new Color(1f, 1f, 1f, 1f);  // Full brightness
                }
                else
                {
                    carlPortrait.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);  // Dimmed
                }
            }
            else
            {
                carlPortrait.gameObject.SetActive(false);
            }
        }

        // Handle Karylle portrait
        if (karyllePortrait != null)
        {
            if (line.showKarylle)
            {
                karyllePortrait.gameObject.SetActive(true);

                // Apply scale
                karyllePortrait.transform.localScale = new Vector3(line.karylleScale, line.karylleScale, 1f);

                // Change expression if provided
                if (line.karylleExpression != null)
                {
                    karyllePortrait.sprite = line.karylleExpression;
                }

                // Highlight if speaking
                if (line.speaker == "Karylle")
                {
                    karyllePortrait.color = new Color(1f, 1f, 1f, 1f);  // Full brightness
                }
                else
                {
                    karyllePortrait.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);  // Dimmed
                }
            }
            else
            {
                karyllePortrait.gameObject.SetActive(false);
            }
        }
    }

    void CompleteCurrentLine()
    {
        // Show full text immediately
        if (dialogueText != null && currentLineIndex < dialogueLines.Length)
        {
            dialogueText.text = dialogueLines[currentLineIndex].text;
        }
        isTyping = false;
    }

    IEnumerator TypewriterEffect(string fullText)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in fullText)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typewriterSpeed);
        }

        isTyping = false;
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}