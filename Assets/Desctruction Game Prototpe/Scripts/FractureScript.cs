using UnityEngine;
using UnityEngine.InputSystem;

public class FractureScript : MonoBehaviour
{
    public InputActionReference playerInput;
    [SerializeField] GameObject currentObject;
    [SerializeField] GameObject fracturedObject;
    [SerializeField] Component HitBox;



    public void FractureObject()
    {
        Destroy(HitBox);
        currentObject.SetActive(false);
        fracturedObject.SetActive(true);
    }    
    
}
