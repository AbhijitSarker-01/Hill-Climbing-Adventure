using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class NitroBoostController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody2D carRigidbody; 
    public Slider boostSlider;
    public ParticleSystem boostParticles;
    public AudioSource boostSound;

    [Header("Proper Nitro Settings")]
    public float boostThrustForce = 30000f; 
    public float maxBoostValue = 100f;
    public float boostDrainSpeed = 35f;
    public float boostRefillSpeed = 25f;
    public float refillDelayTime = 2f; 

    private float currentBoostValue;
    private bool isBoostBtnPressed = false;
    private float refillTimer = 0f;
    
    private bool isBoostReady = true; 
    private bool isCurrentlyBoosting = false;

    void Start()
    {
        if (carRigidbody == null) carRigidbody = GetComponent<Rigidbody2D>();

        if (boostSlider == null) 
        {
            GameObject sliderObj = GameObject.Find("NitroBar"); 
            if(sliderObj != null) boostSlider = sliderObj.GetComponent<Slider>();
        }

        currentBoostValue = maxBoostValue;
        if (boostSlider != null)
        {
            boostSlider.maxValue = maxBoostValue;
            boostSlider.value = currentBoostValue;
        }

        if (boostParticles != null) boostParticles.Stop();
        if (boostSound != null) boostSound.Stop();
    }

    public void PressBoostButton() { isBoostBtnPressed = true; }
    public void ReleaseBoostButton() { isBoostBtnPressed = false; }

    void Update()
    {
        bool pcBoostInput = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
        bool isTryingToBoost = isBoostBtnPressed || pcBoostInput;

        if (currentBoostValue >= maxBoostValue)
        {
            currentBoostValue = maxBoostValue;
            isBoostReady = true;
        }

        if (isTryingToBoost && isBoostReady)
        {
            isCurrentlyBoosting = true;
        }


        if (!isTryingToBoost)
        {
            isCurrentlyBoosting = false;
            
            if (currentBoostValue < maxBoostValue)
            {
                isBoostReady = false; 
            }
        }

        if (currentBoostValue <= 0)
        {
            currentBoostValue = 0;
            isCurrentlyBoosting = false;
            isBoostReady = false; 
        }

        if (isCurrentlyBoosting)
        {
            currentBoostValue -= boostDrainSpeed * Time.deltaTime;
            refillTimer = refillDelayTime; 

            if (boostParticles != null && !boostParticles.isPlaying) boostParticles.Play();
            
            if (boostSound != null && !boostSound.isPlaying) boostSound.Play(); 
        }
        else
        {

            if (currentBoostValue < maxBoostValue)
            {
                if (refillTimer > 0)
                {
                    refillTimer -= Time.deltaTime;
                }
                else
                {
                    currentBoostValue += boostRefillSpeed * Time.deltaTime;
                }
            }

            if (boostParticles != null && boostParticles.isPlaying) boostParticles.Stop();
            

            if (boostSound != null && boostSound.isPlaying) boostSound.Stop(); 
        }


        if (boostSlider != null)
        {
            boostSlider.value = currentBoostValue;
        }
    }

    void FixedUpdate()
    {

        if (isCurrentlyBoosting && carRigidbody != null)
        {
            carRigidbody.AddForce(transform.right * boostThrustForce * Time.fixedDeltaTime, ForceMode2D.Impulse);
        }
    }
}