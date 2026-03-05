using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TextMeshProUGUI scoreText; // koppel je TMP Text element hier
    public int score = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        UpdateScoreUI(); 
    }

  
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI(); // update TMP element
    }

    public int GetScore()
    {
        return score;
    }

    // Optioneel: reset score bij nieuw spel
    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    }

    // Update het TMP Text element
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}