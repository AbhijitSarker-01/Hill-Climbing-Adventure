// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class finish_line : MonoBehaviour
// {
//     [SerializeField] float resetdelay = 1f;
//     [SerializeField] ParticleSystem finishparticles;
//     void OnTriggerEnter2D(Collider2D collision)
//     {
//         int layerindex = LayerMask.NameToLayer("player");

//         if(collision.gameObject.layer == layerindex)
//         {
//             finishparticles.Play();
//             Invoke("reloadscene" , resetdelay);
//         }
//     }
//     void reloadscene(){
//         SceneManager.LoadScene(0);
//     }
// }


// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class finish_line : MonoBehaviour
// {
//     [SerializeField] float resetdelay = 1f;
//     [SerializeField] ParticleSystem finishparticles;
    
//     [Header("Audio")]
//     [SerializeField] AudioClip winSound;

//     void OnTriggerEnter2D(Collider2D collision)
//     {
//         int layerindex = LayerMask.NameToLayer("player");

//         if (collision.gameObject.layer == layerindex)
//         {
//             if (winSound != null)
//             {
//                 AudioSource.PlayClipAtPoint(winSound, Camera.main.transform.position, 1f);
//             }

//             finishparticles.Play();
//             Invoke("CompleteLevelAndShowPanel", resetdelay);
//         }
//     }

//     void CompleteLevelAndShowPanel()
//     {
//         if (ScoreManager.instance != null)
//         {
//             ScoreManager.instance.SaveTotalCoins();
//             Debug.Log("Coin Saved");
//         }

//         int currentLevel = SceneManager.GetActiveScene().buildIndex; 
//         int reachedLevel = PlayerPrefs.GetInt("ReachedLevel", 1); 

//         if (reachedLevel <= currentLevel)
//         {
//             PlayerPrefs.SetInt("ReachedLevel", currentLevel + 1); 
//             PlayerPrefs.Save(); 
//             Debug.Log((currentLevel + 1));
//         }

//         PauseManager pauseManager = FindFirstObjectByType<PauseManager>();
        
//         if (pauseManager != null)
//         {
//             pauseManager.LevelCompleted(); 
//         }
//         else
//         {
//             Debug.LogWarning("PauseManager not founf");
//             SceneManager.LoadScene(0);
//         }
//     }
// }



// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class finish_line : MonoBehaviour
// {
//     [SerializeField] float resetdelay = 1f;
//     [SerializeField] ParticleSystem finishparticles;
    
//     [Header("Audio")]
//     [SerializeField] AudioClip winSound; 

//     bool hasFinished = false; 

//     void OnTriggerEnter2D(Collider2D collision)
//     {
//         if (hasFinished) return; 

//         if (collision.gameObject.layer == LayerMask.NameToLayer("player") || collision.gameObject.layer == LayerMask.NameToLayer("Player"))
//         {
//             hasFinished = true; 

//             if (winSound != null) AudioSource.PlayClipAtPoint(winSound, Camera.main.transform.position, 1f);
//             if (finishparticles != null) finishparticles.Play(); 
            
//             Invoke("CompleteLevelAndShowPanel", resetdelay); 
//         }
//     }

//     void CompleteLevelAndShowPanel()
//     {
//         if (ScoreManager.instance != null)
//         {
//             ScoreManager.instance.SaveTotalCoins(true); 
//         }

//         int buildIndex = SceneManager.GetActiveScene().buildIndex; 
        
//         int actualLevel = buildIndex - 1; 

//         int reachedLevel = PlayerPrefs.GetInt("ReachedLevel", 1); 

//         if (reachedLevel <= actualLevel)
//         {
//             PlayerPrefs.SetInt("ReachedLevel", actualLevel + 1); 
//             PlayerPrefs.Save(); 
//             Debug.Log("Level saved successfully! Next unlock: " + (actualLevel + 1));
//         }

//         PauseManager pauseManager = FindFirstObjectByType<PauseManager>();
        
//         if (pauseManager != null) pauseManager.LevelCompleted(); 
//         else SceneManager.LoadScene(1);
//     }
// }

using UnityEngine;
using UnityEngine.SceneManagement;

public class finish_line : MonoBehaviour
{
    [SerializeField] float resetdelay = 1f;
    [SerializeField] ParticleSystem finishparticles;
    
    [Header("--- Audio ---")]
    [SerializeField] AudioClip winSound; 
    [SerializeField] AudioSource winAudioSource;

    bool hasFinished = false; 

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasFinished) return; 

        if (collision.gameObject.layer == LayerMask.NameToLayer("player") || collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            hasFinished = true; 

            if (winAudioSource != null && winSound != null) 
            {
                winAudioSource.PlayOneShot(winSound);
            }

            if (finishparticles != null) finishparticles.Play(); 
            
            Invoke("CompleteLevelAndShowPanel", resetdelay); 
        }
    }

    void CompleteLevelAndShowPanel()
    {
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.SaveTotalCoins(true); 
        }

        int buildIndex = SceneManager.GetActiveScene().buildIndex; 
        int actualLevel = buildIndex - 1; 
        int reachedLevel = PlayerPrefs.GetInt("ReachedLevel", 1); 

        if (reachedLevel <= actualLevel)
        {
            PlayerPrefs.SetInt("ReachedLevel", actualLevel + 1); 
            PlayerPrefs.Save(); 
            Debug.Log("Level saved successfully! Next unlock: " + (actualLevel + 1));
        }

        PauseManager pauseManager = FindFirstObjectByType<PauseManager>();
        
        if (pauseManager != null) pauseManager.LevelCompleted(); 
        else SceneManager.LoadScene(1); 
    }
}