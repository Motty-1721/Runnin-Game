using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Audio clips you can assign in Inspector
    public AudioClip gunshotClip;
    public AudioClip stumbleClip;
    public AudioClip backgroundMusicClip;
    public AudioClip crowdCheerClip;
    public AudioClip footstepClip;

    // Audio sources
    private AudioSource sfxSource;      // For sound effects (gunshot, stumble, etc.)
    private AudioSource musicSource;    // For background music (we'll add this later)
    private AudioSource footstepSource; // For looping footsteps

    void Start()
    {
        // Get existing audio sources or create new ones
        AudioSource[] sources = GetComponents<AudioSource>();

        if (sources.Length > 0)
        {
            sfxSource = sources[0];
        }

        // Create footstep audio source
        footstepSource = gameObject.AddComponent<AudioSource>();
        footstepSource.clip = footstepClip;
        footstepSource.loop = true;
        footstepSource.playOnAwake = false;
        footstepSource.volume = 0.5f;
    }

    // Play the starting gunshot
    public void PlayGunshot()
    {
        if (gunshotClip != null)
        {
            sfxSource.PlayOneShot(gunshotClip);
            Debug.Log("Playing gunshot sound");
        }
        else
        {
            Debug.LogWarning("Gunshot clip not assigned!");
        }
    }

    // Play stumble sound effect
    public void PlayStumble()
    {
        if (stumbleClip != null)
        {
            sfxSource.PlayOneShot(stumbleClip);
            Debug.Log("Playing stumble sound");
        }
    }

    // Start footstep loop
    public void StartFootsteps()
    {
        if (footstepSource != null && footstepClip != null && !footstepSource.isPlaying)
        {
            footstepSource.Play();
            Debug.Log("Footsteps started");
        }
    }

    // Stop footstep loop
    public void StopFootsteps()
    {
        if (footstepSource != null && footstepSource.isPlaying)
        {
            footstepSource.Stop();
            Debug.Log("Footsteps stopped");
        }
    }

    // Adjust footstep speed based on player speed
    public void SetFootstepPitch(float speed)
    {
        if (footstepSource != null)
        {
            // Pitch ranges from 0.8 to 1.5 based on speed
            footstepSource.pitch = Mathf.Lerp(0.8f, 1.5f, speed / 6f);
        }
    }
}