using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic backgroundMusic;
    private AudioSource audioSource;
    
    [Header("Escape Sound")]
    public AudioClip escapeSound; // Drag your audio clip here in Inspector
    
    void Awake()
    {
        if (backgroundMusic == null)
        {
            backgroundMusic = this;
            DontDestroyOnLoad(backgroundMusic);
        }
        else
        {
            Destroy(gameObject);
        }
        
        audioSource = GetComponent<AudioSource>();
        
        // Make sure it doesn't play on start
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
        }
    }
    
    // Play sound when player escapes obstacle
    public void PlayEscapeSound()
    {
        if (audioSource != null && escapeSound != null)
        {
            audioSource.PlayOneShot(escapeSound);
        }
    }
    
    public void StopMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}