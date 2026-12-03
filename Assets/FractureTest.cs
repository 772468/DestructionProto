using UnityEngine;
using UnityEngine.InputSystem;

public class FractureTest : MonoBehaviour
{
    public InputActionReference playerInput;
    [SerializeField] GameObject currentCube;
    [SerializeField] GameObject fracturedCube;
    public GameObject PlayerCapsule;
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, PlayerCapsule.layer))
        {
            Debug.Log("Hitting Player");
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            currentCube.SetActive(false);   
            fracturedCube.SetActive(true);
        }
        
    }
}
