using UnityEngine;
using UnityEngine.EventSystems;

public class BoostButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("--- Link Other UI Element ---")]
    public Transform linkedUIElement;

    [Header("--- Effect Settings ---")]
    public float shrinkFactor = 0.85f;
    
    private Vector3 myOriginalScale;
    private Vector3 linkedOriginalScale;
    private NitroBoostController nitroController;

    void Start()
    {

        myOriginalScale = transform.localScale;
        
        if (linkedUIElement != null)
        {
            linkedOriginalScale = linkedUIElement.localScale;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {

        transform.localScale = myOriginalScale * shrinkFactor; 


        if (linkedUIElement != null)
        {
            linkedUIElement.localScale = linkedOriginalScale * shrinkFactor;
        }


        if (nitroController == null) nitroController = Object.FindFirstObjectByType<NitroBoostController>();
        if (nitroController != null) nitroController.PressBoostButton();
    }

    public void OnPointerUp(PointerEventData eventData)
    {

        transform.localScale = myOriginalScale; 

        if (linkedUIElement != null)
        {
            linkedUIElement.localScale = linkedOriginalScale;
        }


        if (nitroController != null) nitroController.ReleaseBoostButton();
    }
}