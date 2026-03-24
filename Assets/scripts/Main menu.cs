// using UnityEngine;
// using UnityEngine.SceneManagement;
// using UnityEngine.UI;
// using TMPro;

// public class MainMenuController : MonoBehaviour
// {
//     [Header("Panels ")]
//     public GameObject menuPanel;
//     public GameObject optionsPanel;
//     public GameObject levelsPanel;
//     public GameObject highScorePanel;

//     [Header("Level Select")]
//     public Button[] levelButtons; 
//     public GameObject[] lockIcons;

//     [Header("Options & Score")]
//     public Slider volumeSlider;
//     public TextMeshProUGUI highScoreText;

//     private int unlockedLevel;

//     [Header("UI Audio")]
//     public AudioSource uiAudioSource;
//     public AudioClip clickSound;

//     void Start()
//     {
//       
//         unlockedLevel = PlayerPrefs.GetInt("ReachedLevel", 1); 
//         float savedVolume = PlayerPrefs.GetFloat("GameVolume", 1f);
//         int highScore = PlayerPrefs.GetInt("HighScore", 0);

//         AudioListener.volume = savedVolume;
//         if (volumeSlider != null)
//         {
//             volumeSlider.value = savedVolume;
//             volumeSlider.onValueChanged.AddListener(SetVolume);
//         }

//         if (highScoreText != null) highScoreText.text = "Top Score: " + highScore;

//         SetupLevelButtons();

//         ShowPanel(menuPanel); 
//     }

//     public void PlayButtonSound()
//     {
//         if (uiAudioSource != null && clickSound != null)
//         {
//             uiAudioSource.PlayOneShot(clickSound);
//         }
//     }

//     public void PlayGame()
//     {
//         SceneManager.LoadScene("Level" + unlockedLevel);
//     }


//     void SetupLevelButtons()
//     {
//         for (int i = 0; i < levelButtons.Length; i++)
//         {
//             int levelNumber = i + 1; 
            
//             if (levelNumber <= unlockedLevel)
//             {
//                 levelButtons[i].interactable = true;
//                 if (i < lockIcons.Length && lockIcons[i] != null) 
//                     lockIcons[i].SetActive(false);
//             }
//             else
//             {
//                 levelButtons[i].interactable = false;
//                 if (i < lockIcons.Length && lockIcons[i] != null) 
//                     lockIcons[i].SetActive(true);
//             }
//         }
//     }

//     public void LoadSpecificLevel(int levelNumber)
//     {
//         SceneManager.LoadScene("Level" + levelNumber);
//     }

//     public void SetVolume(float volume)
//     {
//         AudioListener.volume = volume;
//         PlayerPrefs.SetFloat("GameVolume", volume);
//     }

//     public void ShowPanel(GameObject panelToShow)
//     {
//         menuPanel.SetActive(false);
//         optionsPanel.SetActive(false);
//         levelsPanel.SetActive(false);
//         highScorePanel.SetActive(false);

//         panelToShow.SetActive(true);
//     }

//     // ৪. Exit Game
//     public void QuitGame()
//     {
//         Application.Quit();
//         Debug.Log("Game Exited!");
//     }
// }




using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject menuPanel;
    public GameObject optionsPanel;
    public GameObject levelsPanel;
    public GameObject highScorePanel;

    [Header("Level Select")]
    public Button[] levelButtons; 
    public GameObject[] lockIcons; 

    [Header("Options & Score")]
    public Slider volumeSlider;
    public TextMeshProUGUI highScoreText;

    private int unlockedLevel;

    [Header("UI Audio")]
    public AudioSource uiAudioSource; 
    public AudioClip clickSound;      

    void Start()
    {
        unlockedLevel = PlayerPrefs.GetInt("ReachedLevel", 1); 
        float savedVolume = PlayerPrefs.GetFloat("GameVolume", 1f);
        
        int highestScore = PlayerPrefs.GetInt("HighScore", 0);

        AudioListener.volume = savedVolume;
        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (highScoreText != null) 
        {
            highScoreText.text = "Top Score: " + highestScore;
        }

        SetupLevelButtons();
        ShowPanel(menuPanel); 
    }

    public void PlayButtonSound()
    {
        if (uiAudioSource != null && clickSound != null)
        {
            uiAudioSource.PlayOneShot(clickSound);
        }
    }

    public void PlayGame()
    {
        Time.timeScale = 1f; 

        PlayerPrefs.SetInt("SessionScore", 0); 
        
        SceneManager.LoadScene("Level" + unlockedLevel);
    }

    void SetupLevelButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1; 
            
            if (levelNumber <= unlockedLevel)
            {
                levelButtons[i].interactable = true; 
                if (i < lockIcons.Length && lockIcons[i] != null) 
                    lockIcons[i].SetActive(false); 
            }
            else
            {
                levelButtons[i].interactable = false; 
                if (i < lockIcons.Length && lockIcons[i] != null) 
                    lockIcons[i].SetActive(true); 
            }
        }
    }


    public void LoadSpecificLevel(int levelNumber)
    {
        Time.timeScale = 1f; 
        
        PlayerPrefs.SetInt("SessionScore", 0); 
        SceneManager.LoadScene("Level" + levelNumber);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("GameVolume", volume);
    }

    public void ShowPanel(GameObject panelToShow)
    {
        menuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        levelsPanel.SetActive(false);
        highScorePanel.SetActive(false);

        panelToShow.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}