using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PauseManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject pausePanel;
    public Button nextLevelButton;
    public Button resumeButton; 
    public TextMeshProUGUI collectedCoinsText; 

    [Header("Audio")]
    public AudioSource uiAudioSource; 
    public AudioClip clickSound; 

    [Header("Music Control")]
    public AudioSource mainBGM;       
    public AudioSource pauseMusic;    
    [Header("Volume Control")]
    public GameObject volumePanel;
    public Slider inGameVolumeSlider;
    void Start()
    {
        pausePanel.SetActive(false);
        nextLevelButton.gameObject.SetActive(false); 
        resumeButton.gameObject.SetActive(true); 
        Time.timeScale = 1f; 
        if (volumePanel != null) volumePanel.SetActive(false);

        float savedVolume = PlayerPrefs.GetFloat("GameVolume", 1f);
        AudioListener.volume = savedVolume;

        if (inGameVolumeSlider != null)
    {
        inGameVolumeSlider.value = savedVolume;
        inGameVolumeSlider.onValueChanged.AddListener(UpdateVolume);
    }
    }

    public void PlayButtonSound()
    {
        if(uiAudioSource != null && clickSound != null)
        {
            uiAudioSource.PlayOneShot(clickSound);
        }
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        resumeButton.gameObject.SetActive(true);
        nextLevelButton.gameObject.SetActive(false);
        Time.timeScale = 0f; 

        if (mainBGM != null) mainBGM.Pause();
        if (pauseMusic != null) pauseMusic.Play();
    }
    
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f; 

        if (pauseMusic != null) pauseMusic.Stop();
        if (mainBGM != null) mainBGM.UnPause();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; 
        PlayerPrefs.SetInt("SessionScore", 0); 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1); 
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);
    }

    public void LevelCompleted()
    {
        pausePanel.SetActive(true);
        nextLevelButton.gameObject.SetActive(true); 
        resumeButton.gameObject.SetActive(false); 
        
        if (collectedCoinsText != null && ScoreManager.instance != null)
        {
            int totalCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
            int currentSessionScore = ScoreManager.instance.GetDisplayScore(); 
            
            collectedCoinsText.text = "Session Score: " + currentSessionScore + "\nTotal Coins in Bank: " + totalCoins;
        }

        Time.timeScale = 0f; 
        if (mainBGM != null) mainBGM.Stop();
    }
    public void OpenVolumePanel()
{
    if (volumePanel != null)
    {
        volumePanel.SetActive(true);
    }
}

public void CloseVolumePanel()
{
    if (volumePanel != null)
    {
        volumePanel.SetActive(false);
    }
}


public void UpdateVolume(float volume)
{
    AudioListener.volume = volume;
    PlayerPrefs.SetFloat("GameVolume", volume);
}
}