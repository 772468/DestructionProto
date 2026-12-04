using UnityEngine;
using UnityEngine.InputSystem;

public class FractureTest : MonoBehaviour
{
    public InputActionReference playerInput;
    [SerializeField] GameObject currentObject;
    [SerializeField] GameObject fracturedObject;
    public LayerMask LayerToHit;
    
    void Update()
    {
        new Ray(transform.position, transform.forward);
        Clicked();
    }

    void Clicked()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            currentObject.SetActive(false);
            fracturedObject.SetActive(true);
        }
    }
}
