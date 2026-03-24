using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelUnlocker : MonoBehaviour
{
    public void OnLevelComplete()
    {

        if (ScoreManager.instance != null)
        {

            ScoreManager.instance.SaveTotalCoins(true);
        }

        int currentLevel = SceneManager.GetActiveScene().buildIndex;
        int reachedLevel = PlayerPrefs.GetInt("ReachedLevel", 1);

        if (reachedLevel <= currentLevel)
        {
            PlayerPrefs.SetInt("ReachedLevel", currentLevel + 1);
            PlayerPrefs.Save();
            Debug.Log((currentLevel + 1));
        }

        SceneManager.LoadScene("Main menu");
    }
}