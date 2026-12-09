using UnityEngine;
using UnityEngine.InputSystem;

public class FractureTest : MonoBehaviour
{
    public InputActionReference playerInput;
    [SerializeField] GameObject currentObject;
    [SerializeField] GameObject fracturedObject;
    [SerializeField] Component HitBox;

   

    public void FractureObject()
    {
        currentObject.SetActive(false);
        fracturedObject.SetActive(true);
        BoxCollider.Destroy(HitBox);
    }
}
