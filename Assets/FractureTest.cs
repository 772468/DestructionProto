using UnityEngine;
using UnityEngine.InputSystem;

public class FractureTest : MonoBehaviour
{
    public InputActionReference playerInput;
    [SerializeField] GameObject currentCube;
    [SerializeField] GameObject fracturedCube;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            currentCube.SetActive(false);   
            fracturedCube.SetActive(true);
        }
        
    }
}
