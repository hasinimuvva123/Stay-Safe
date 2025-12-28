using UnityEngine;

public class VitaminCollectible : MonoBehaviour
{
    public float immunityAmount = 20f;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Find the immunity manager and add immunity
            ImmunityManager immunityManager = FindAnyObjectByType<ImmunityManager>();
            if (immunityManager != null)
            {
                immunityManager.AddImmunity(immunityAmount);
            }
            
            // Destroy the vitamin
            Destroy(gameObject);
        }
    }
}