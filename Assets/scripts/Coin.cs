// using UnityEngine;

// public class Coin : MonoBehaviour
// {
//     void OnTriggerEnter2D(Collider2D other)
//     {
//         Debug.Log("Coin touched by: " + other.gameObject.name + " with tag: " + other.tag);

//         if (other.CompareTag("Player")) 
//         {
//             ScoreManager.instance.AddPoints(1);
//             Destroy(gameObject);
//         }
//     }
// }


using UnityEngine;
using System.Collections;

public class Coin : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Collider2D coinCollider;

    [Header("Audio")]
    [SerializeField] private AudioClip coinSound;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        coinCollider = GetComponent<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {

            if (coinSound != null)
            {

                AudioSource.PlayClipAtPoint(coinSound, Camera.main.transform.position, 1f);
            }

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddPoints(1);
            }


            if (coinCollider != null) 
            {
                coinCollider.enabled = false;
            }


            StartCoroutine(FloatAndFade());
        }
    }

    IEnumerator FloatAndFade()
    {
        float duration = 1.8f; 
        float floatSpeed = 3.6f; 
        float elapsedTime = 0f;
        Color originalColor = spriteRenderer.color;

        while (elapsedTime < duration)
        {
            transform.Translate(Vector2.up * floatSpeed * Time.deltaTime);
            float newAlpha = Mathf.Lerp(1f, 0f, elapsedTime / duration);
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, newAlpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }
}