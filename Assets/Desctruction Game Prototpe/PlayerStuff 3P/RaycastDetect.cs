using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastDetect : MonoBehaviour
{
    [SerializeField] private float detectionDistance = 2f;
    
    void Update()
    {
        RaycastHit hit;
        if(Physics.Raycast(transform.position, transform.forward, out hit, detectionDistance, 7))
        {
            Debug.Log(hit.transform.name);

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                hit.transform.GetComponent<FractureTest>().FractureObject();
            }
        }
    }
}
