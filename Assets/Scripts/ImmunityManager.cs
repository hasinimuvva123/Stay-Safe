using UnityEngine;
using UnityEngine.UI;

public class ImmunityManager : MonoBehaviour
{
    [Header("Immunity Settings")]
    public float maxImmunity = 100f;
    public float currentImmunity = 0f;
    public float immunityDecayRate = 2f; // Decreases by 2 per second
    
    [Header("UI References")]
    public Slider immunitySlider; // Drag your immunity bar slider here
    public Image fillImage; // The fill image of the slider
    public Color lowImmunityColor = Color.red;
    public Color mediumImmunityColor = Color.yellow;
    public Color highImmunityColor = Color.green;
    
    [Header("Effects")]
    public GameObject glowEffect; // Optional: glow effect on player when high immunity
    
    private bool isInvincible = false;
    
    void Start()
    {
        currentImmunity = 0f;
        UpdateImmunityBar();
    }
    
    void Update()
    {
        // Gradually decrease immunity over time
        if (currentImmunity > 0)
        {
            currentImmunity -= immunityDecayRate * Time.deltaTime;
            currentImmunity = Mathf.Clamp(currentImmunity, 0f, maxImmunity);
            UpdateImmunityBar();
        }
        
        // Check if player is invincible (immunity > 80%)
        isInvincible = currentImmunity >= (maxImmunity * 0.8f);
        
        // Toggle glow effect based on invincibility
        if (glowEffect != null)
        {
            glowEffect.SetActive(isInvincible);
        }
    }
    
    public void AddImmunity(float amount)
    {
        currentImmunity += amount;
        currentImmunity = Mathf.Clamp(currentImmunity, 0f, maxImmunity);
        UpdateImmunityBar();
    }
    
    void UpdateImmunityBar()
    {
        if (immunitySlider != null)
        {
            immunitySlider.value = currentImmunity / maxImmunity;
            
            // Change color based on immunity level
            if (fillImage != null)
            {
                if (currentImmunity < maxImmunity * 0.33f)
                    fillImage.color = lowImmunityColor;
                else if (currentImmunity < maxImmunity * 0.66f)
                    fillImage.color = mediumImmunityColor;
                else
                    fillImage.color = highImmunityColor;
            }
        }
    }
    
    public bool IsInvincible()
    {
        return isInvincible;
    }
    
    public float GetImmunityPercentage()
    {
        return (currentImmunity / maxImmunity) * 100f;
    }
}