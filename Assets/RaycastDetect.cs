using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastDetect : MonoBehaviour
{
    [SerializeField] private float detectionDistance = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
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
