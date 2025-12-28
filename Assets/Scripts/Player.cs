using UnityEngine;
using UnityEngine.InputSystem; // Add this

public class Player : MonoBehaviour
{
    public float playerSpeed;
    private Rigidbody2D rb;
    private Vector2 playerDirection;
    private BackgroundMusic musicPlayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        musicPlayer = FindAnyObjectByType<BackgroundMusic>();
    }

    void Update()
    {
        // New Input System way
        float directionY = 0;
        
        // Check for key press and play sound
        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            directionY = 1;
            PlayMovementSound();
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            directionY = -1;
            PlayMovementSound();
        }
        
        // Keep holding detection for continuous movement
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            directionY = 1;
        else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            directionY = -1;
            
        playerDirection = new Vector2(0, directionY).normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(0, playerDirection.y * playerSpeed);
    }
    
    void PlayMovementSound()
    {
        if (musicPlayer != null)
        {
            musicPlayer.PlayEscapeSound();
        }
    }
}