// using UnityEngine;
// using UnityEngine.InputSystem;
// public class Player_controller : MonoBehaviour
// {
//     InputAction moveaction;
//     Rigidbody2D myregidbody;
//     [SerializeField] float torqueamaount = 10f;
//     void Start()
//     {
//         moveaction = InputSystem.actions.FindAction("Move");
//         myregidbody = GetComponent <Rigidbody2D>();
//     }
//     void Update()
//     {
//         // vector2 in the move action properties include (x, y) y is for up and down movement and x is for left and write
//         Vector2 movevector;
//         movevector = moveaction.ReadValue<Vector2>();
//         if(movevector.x < 0){
//         myregidbody.AddTorque(torqueamaount);
//     }
//     else if(movevector.x > 0)
//         {
//              myregidbody.AddTorque(-torqueamaount);
//         }
//     }
// }



using UnityEngine;
using UnityEngine.InputSystem; 

public class Player_controller : MonoBehaviour
{
    Rigidbody2D myRigidbody;
    InputAction moveAction; 

    public float backFlipTorque = 300f; 
    public float frontFlipTorque = 200f; 
    public Transform centerOfMass; 
    public LayerMask groundLayer; 
    public float groundCheckRadius = 0.3f; 
    public WheelJoint2D backWheel;
    public WheelJoint2D frontWheel;
    public float maxSpeed = 3000f;       
    public float accelerationRate = 1500f;
    public float decelerationRate = 1500f;
    public float motorPower = 50000f; 

    private float currentSpeed = 0f;     
    private float uiInput = 0f;
    private bool isGrounded = false; 
    public bool cancontrolplayer = true;
    public GameObject[] carPrefabs; 
    public Transform spawnPoint;    

    [Header("--- Audio Setup ---")]
    public AudioSource engineAudioSource; 
    public AudioClip boostSound;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move"); 
        if(moveAction != null) moveAction.Enable(); 

        if (centerOfMass != null)
        {
            myRigidbody.centerOfMass = centerOfMass.localPosition;
        }
        

        int selectedIndex = PlayerPrefs.GetInt("SelectedCar", 0); 

        if (selectedIndex >= 0 && selectedIndex < carPrefabs.Length)
        {

            GameObject selectedCar = Instantiate(carPrefabs[selectedIndex], spawnPoint.position, spawnPoint.rotation);
        }
    }

    public void PressRightButton()   { uiInput = 1f; }  
    public void ReleaseRightButton() { uiInput = 0f; }  
    public void PressLeftButton()    { uiInput = -1f; } 
    public void ReleaseLeftButton()  { uiInput = 0f; }  

    void FixedUpdate()
    {
        if(cancontrolplayer == true)
        {
            float keyboardInput = 0f;
            if (moveAction != null) keyboardInput = moveAction.ReadValue<Vector2>().x;

            float finalInput = uiInput != 0 ? uiInput : keyboardInput;


            if (engineAudioSource != null && boostSound != null)
            {
                if (finalInput != 0)
                {
                    if (!engineAudioSource.isPlaying)
                    {
                        engineAudioSource.clip = boostSound;
                        engineAudioSource.Play();
                    }
                }
                else
                {
                    if (engineAudioSource.isPlaying)
                    {
                        engineAudioSource.Stop();
                    }
                }
            }


            bool isBackWheelGrounded = Physics2D.OverlapCircle(backWheel.connectedBody.position, groundCheckRadius, groundLayer);
            bool isFrontWheelGrounded = Physics2D.OverlapCircle(frontWheel.connectedBody.position, groundCheckRadius, groundLayer);
            isGrounded = isBackWheelGrounded || isFrontWheelGrounded;

            if (finalInput > 0) 
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, accelerationRate * Time.fixedDeltaTime);
            }
            else if (finalInput < 0) 
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, -maxSpeed, decelerationRate * Time.fixedDeltaTime);
            }
            else 
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, decelerationRate * Time.fixedDeltaTime);
            }

            if (currentSpeed == 0) 
            {
            //     backWheel.useMotor = false;
            // }
            // else 
            // {
            //     backWheel.useMotor = true;
            //     JointMotor2D motor = backWheel.motor;
            //     motor.motorSpeed = -currentSpeed; 
            //     motor.maxMotorTorque = motorPower;
            //     backWheel.motor = motor; 


            backWheel.useMotor = false;
                frontWheel.useMotor = false;
            }
            else 
            {

                backWheel.useMotor = true;
                frontWheel.useMotor = true;

                JointMotor2D motor = backWheel.motor;
                motor.motorSpeed = -currentSpeed; 
                motor.maxMotorTorque = motorPower;
                
                backWheel.motor = motor; 
                frontWheel.motor = motor;
            }

            if (!isGrounded) 
            {
                if (finalInput < 0) myRigidbody.AddTorque(backFlipTorque);         
                else if (finalInput > 0) myRigidbody.AddTorque(-frontFlipTorque);  
            }
        }
    }
    
    public void DisableControl()
    {
        cancontrolplayer = false;
        
        if (engineAudioSource != null && engineAudioSource.isPlaying)
        {
            engineAudioSource.Stop();
        }
    }
}