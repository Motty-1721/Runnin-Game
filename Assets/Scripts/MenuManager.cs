using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    public string playSceneName = "Race1";  // Change to "StoryIntro" later

    [Header("Panels")]
    public GameObject settingsPanel;  // For settings UI (create later)

    // Called by PLAY button
    public void PlayGame()
    {
        Debug.Log("Loading " + playSceneName + "...");
        SceneManager.LoadScene(playSceneName);
    }

    // Called by SETTINGS button
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            Debug.Log("Settings opened!");
        }
        else
        {
            Debug.Log("Settings panel not set up yet! Will add later.");
        }
    }

    // Close settings panel
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    // Called by QUIT button
    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();

        // For testing in Unity editor (stops play mode)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}