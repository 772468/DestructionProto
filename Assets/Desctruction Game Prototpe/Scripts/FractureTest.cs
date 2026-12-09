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


    }

    public void FractureObject()
    {
        currentObject.SetActive(false);
        fracturedObject.SetActive(true);

    }
}
