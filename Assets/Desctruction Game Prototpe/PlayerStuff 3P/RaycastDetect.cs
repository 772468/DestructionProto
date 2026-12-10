using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastDetect : MonoBehaviour
{
    [SerializeField] private float detectionDistance = 4f;
    [SerializeField] LayerMask layerMask;
    [SerializeField] Transform raycastPos;
    
    void Update()
    {
        RaycastHit hit;
        if(Physics.Raycast(transform.position, transform.forward, out hit, detectionDistance, layerMask ))
        {
            Debug.Log("Raycast has hit"+ hit.transform.name);
            
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                hit.transform.GetComponent<FractureScript>().FractureObject();
            }
        }
    }
}
