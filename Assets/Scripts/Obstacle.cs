
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private GameObject player;
    
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Border")
        {
            Destroy(this.gameObject);
        }
        else if(collision.tag == "Player")
        {
            // Check if player has immunity
            ImmunityManager immunityManager = FindAnyObjectByType<ImmunityManager>();
            
            if (immunityManager != null && immunityManager.IsInvincible())
            {
                // Player is invincible! Don't destroy them
                Debug.Log("Player is immune! Virus destroyed!");
                Destroy(this.gameObject); // Destroy the virus instead
            }
            else
            {
                // Player is not immune, game over
                Destroy(player.gameObject);
            }
        }
    }
}