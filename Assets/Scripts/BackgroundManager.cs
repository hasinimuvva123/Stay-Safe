using UnityEngine;
using System.Collections;

public class BackgroundManager : MonoBehaviour
{
    [Header("Background Textures")]
    public Texture[] backgroundThemes; // Drag your different background textures here
    
    [Header("Background Objects")]
    public MeshRenderer backgroundRenderer; // Your background object with MeshRenderer
    
    [Header("Theme Change Settings")]
    public float themeChangeInterval = 20f; // Change theme every 20 seconds
    public bool changeThemesAutomatically = true;
    public bool useFadeTransition = true;
    
    private int currentThemeIndex = 0;
    private float themeTimer = 0f;
    private Material backgroundMaterial;
    
    void Start()
    {
        if (backgroundRenderer != null)
        {
            backgroundMaterial = backgroundRenderer.material;
        }
        
        if (backgroundThemes.Length > 0)
        {
            SetTheme(0); // Start with first theme
        }
        else
        {
            Debug.LogWarning("No background themes assigned!");
        }
    }
    
    void Update()
    {
        if (changeThemesAutomatically && backgroundThemes.Length > 1)
        {
            themeTimer += Time.deltaTime;
            
            if (themeTimer >= themeChangeInterval)
            {
                themeTimer = 0f;
                NextTheme();
            }
        }
    }
    
    public void SetTheme(int themeIndex)
    {
        if (themeIndex >= 0 && themeIndex < backgroundThemes.Length)
        {
            currentThemeIndex = themeIndex;
            
            if (backgroundMaterial != null && backgroundThemes[currentThemeIndex] != null)
            {
                backgroundMaterial.mainTexture = backgroundThemes[currentThemeIndex];
            }
        }
    }
    
    public void NextTheme()
    {
        currentThemeIndex = (currentThemeIndex + 1) % backgroundThemes.Length;
        
        if (useFadeTransition)
        {
            StartCoroutine(FadeToNextTheme());
        }
        else
        {
            SetTheme(currentThemeIndex);
        }
    }
    
    // Smooth fade transition between themes
    private IEnumerator FadeToNextTheme()
    {
        float fadeDuration = 1f;
        float elapsed = 0f;
        
        Color startColor = backgroundMaterial.color;
        
        // Fade out
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            backgroundMaterial.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }
        
        // Change texture at the darkest point
        SetTheme(currentThemeIndex);
        
        // Fade back in
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            backgroundMaterial.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }
        
        // Ensure color is fully restored
        backgroundMaterial.color = startColor;
    }
}