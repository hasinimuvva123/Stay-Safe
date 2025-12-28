using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private float score = 0f;

    void Start()
    {
        // Initialize score display
        if (scoreText != null)
        {
            scoreText.text = "0";
            Debug.Log("ScoreManager initialized");
        }
        else
        {
            Debug.LogError("ScoreText is not assigned!");
        }
    }

    void Update()
    {
        // Check if player exists
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        if (player != null && scoreText != null)
        {
            // Increment score by time
            score += Time.deltaTime;
            
            // Update text to show seconds (rounded down)
            scoreText.text = Mathf.FloorToInt(score).ToString();
        }
    }
}