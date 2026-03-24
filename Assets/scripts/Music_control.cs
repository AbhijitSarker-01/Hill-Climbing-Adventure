using UnityEngine;

public class MusicController : MonoBehaviour
{
    public GameObject musicSettingsPanel; 
    private bool isMusicOn = true;

    void Start()
    {
        if (musicSettingsPanel != null) musicSettingsPanel.SetActive(false);
    }

    public void OpenMusicPanel()
    {
        if (musicSettingsPanel != null) musicSettingsPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CloseMusicPanel()
    {
        if (musicSettingsPanel != null) musicSettingsPanel.SetActive(false);
        Time.timeScale = 1f;
    }


    public void ToggleMusic()
    {
        isMusicOn = !isMusicOn;

        if (isMusicOn)
        {
            AudioListener.volume = 1f;
            Debug.Log("Music ON");
        }
        else
        {
            AudioListener.volume = 0f;
            Debug.Log("Music OFF");
        }
    }
}