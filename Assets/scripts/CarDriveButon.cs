using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CarDriveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("UI Effect")]
    public float shrinkFactor = 0.85f; 
    private Vector3 originalScale;

    [Header("Button Settings")]
    public bool isGasButton; 

    private Player_controller player; 
    
    private InputAction moveAction;
    private bool isKeyboardPressed = false;

    void Start()
    {
        originalScale = transform.localScale;
        
        moveAction = InputSystem.actions.FindAction("Move"); 
    }

    void Update()
    {

        if (moveAction != null)
        {
            float keyboardInput = moveAction.ReadValue<Vector2>().x;
            

            bool currentlyPressed = (isGasButton && keyboardInput > 0) || (!isGasButton && keyboardInput < 0);

            if (currentlyPressed && !isKeyboardPressed)
            {
                transform.localScale = originalScale * shrinkFactor;
                isKeyboardPressed = true;
            }
            else if (!currentlyPressed && isKeyboardPressed)
            {
                transform.localScale = originalScale;
                isKeyboardPressed = false;
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = originalScale * shrinkFactor;

        if (player == null) player = FindFirstObjectByType<Player_controller>();

        if (player != null)
        {
            if (isGasButton) player.PressRightButton();
            else player.PressLeftButton();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = originalScale;

        if (player != null)
        {
            if (isGasButton) player.ReleaseRightButton();
            else player.ReleaseLeftButton();
        }
    }
}