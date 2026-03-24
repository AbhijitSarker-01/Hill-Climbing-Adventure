// using UnityEngine;
// using UnityEngine.SceneManagement;
// public class crashdetector : MonoBehaviour
// {
//     [SerializeField] ParticleSystem crashparticles;
//     [SerializeField] float resetdelay = 1f;
//     Player_controller playercontroller;
//     void Start()
//     {
//         playercontroller = FindFirstObjectByType<Player_controller>();   
//     }

//    void OnTriggerEnter2D(Collider2D collision)
//     {
//         int layerindex = LayerMask.NameToLayer("floor");

//         if(collision.gameObject.layer == layerindex)
//         {
//             playercontroller.DisableControl();
//             crashparticles.Play();
//             Invoke("reloadscene", resetdelay);
//         }
//     }
//     void reloadscene(){
//     SceneManager.LoadScene(0);
//     }
// }


using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections; 

public class crashdetector : MonoBehaviour
{
    [SerializeField] ParticleSystem crashparticles;
    [Header("Audio")]
    [SerializeField] AudioClip crashSound;
    [Header("End Screen UI")]
    public GameObject gameOverPanel; 
    public TMP_Text totalCoinText; 

    Player_controller playercontroller;
    bool isCrashed = false; 
    
    private int scoreAtCrashTime = 0; 

    void Start()
    {
        playercontroller = FindFirstObjectByType<Player_controller>();   
        
        if (gameOverPanel == null) gameOverPanel = GameObject.Find("GameOverPanel");
        if (totalCoinText == null && gameOverPanel != null) 
            totalCoinText = gameOverPanel.GetComponentInChildren<TMP_Text>();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

   void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCrashed) return;

        if(collision.gameObject.layer == LayerMask.NameToLayer("floor"))
        {
            isCrashed = true;

            if (crashSound != null) AudioSource.PlayClipAtPoint(crashSound, Camera.main.transform.position, 1f);


            if (ScoreManager.instance != null)
            {
                scoreAtCrashTime = ScoreManager.instance.GetDisplayScore();
                ScoreManager.instance.SaveTotalCoins(false); 
            }

            if (playercontroller != null) playercontroller.DisableControl();
            if (crashparticles != null) crashparticles.Play();


            StartCoroutine(ShowPanelAfterDelay(2f));
        }
    }

    IEnumerator ShowPanelAfterDelay(float delayTime)
    {

        yield return new WaitForSeconds(delayTime);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); 
            Time.timeScale = 0f; 

            if (totalCoinText != null) 
            {

                totalCoinText.text = "Score Before Crash: " + scoreAtCrashTime.ToString();
            }
        }
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(1); 
    }
}