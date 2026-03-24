// using UnityEngine;
// using TMPro;

// public class ScoreManager : MonoBehaviour
// {
//     public static ScoreManager instance;
//     public TextMeshProUGUI scoreText;
//     public int score = 0;

//     void Awake()
//     {
//         if (instance == null) instance = this;
//     }

//     // প্রতিবার কয়েন ধরলে এই ফাংশনটি কল হবে
//     public void AddPoints(int points)
//     {
//         score += points;
//         if (scoreText != null)
//         {
//             scoreText.text = "Score : " + score;
//         }
//     }

//     public void SaveTotalCoins()
//     {
//         int totalCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        
//         totalCoins += score;
        
//         PlayerPrefs.SetInt("PlayerCoins", totalCoins);
        
//         int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);
        
//         if (score > currentHighScore)
//         {
//             PlayerPrefs.SetInt("HighScore", score);
//             Debug.Log("High score: " + score);
//         }

//         PlayerPrefs.Save();
        
//         Debug.Log("Total Coins Saved: " + totalCoins);
//     }
// }


using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TextMeshProUGUI scoreText;
    
    public int score = 0;
    private int previousSessionScore = 0;
    
    private bool hasSaved = false;

    void Awake()
    {
        instance = this; 
    }

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetScoreForNewLevel();
    }

    void Start()
    {
    }

    void ResetScoreForNewLevel()
    {
        score = 0; 
        hasSaved = false; 
        

        previousSessionScore = PlayerPrefs.GetInt("SessionScore", 0);
        UpdateScoreUI();
    }

    public void AddPoints(int points)
    {
        if (hasSaved) return;

        score += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {

            scoreText.text = "Score : " + GetDisplayScore();
        }
    }


    public int GetDisplayScore()
    {
        return previousSessionScore + score;
    }

    public void SaveTotalCoins(bool isLevelCompleted)
    {
        if (!hasSaved) 
        {
            hasSaved = true; 

            int totalCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
            totalCoins += score;
            PlayerPrefs.SetInt("PlayerCoins", totalCoins);
            
            int currentSessionScore = previousSessionScore + score;
            
            int currentHighScore = PlayerPrefs.GetInt("HighScore", 0); 
            if (currentSessionScore > currentHighScore)
            {
                PlayerPrefs.SetInt("HighScore", currentSessionScore);
            }

            if (isLevelCompleted)
            {

                PlayerPrefs.SetInt("SessionScore", currentSessionScore);
            }
            else
            {

                PlayerPrefs.SetInt("SessionScore", 0);
            }

            PlayerPrefs.Save(); 
            Debug.Log("Total Coins Saved: " + totalCoins);
        }
    }
}