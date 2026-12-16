using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastDetect : MonoBehaviour
{
    [SerializeField] private float detectionDistance = 4f;
    [SerializeField] LayerMask layerMask;
    [SerializeField] RaycastHit hit;
    [SerializeField] GameObject origin;

    void Update()
    {
        Debug.DrawRay(origin.transform.position, transform.forward * detectionDistance, Color.red);
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("Ray was sent");
            if (Physics.Raycast(origin.transform.position, transform.forward, out hit, detectionDistance, layerMask))
            {
                Debug.Log("Raycast has hit" + hit.transform.name);
                hit.transform.GetComponent<FractureScript>().FractureObject();
            }
        }
    }
}
