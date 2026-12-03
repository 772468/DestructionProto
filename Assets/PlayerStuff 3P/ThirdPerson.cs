using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]   

public class ThirdPerson : MonoBehaviour
{
    public Transform cam;
    public float moveSpeed = 6f;
    public float jumpForce = 7f;
    public float mouseSens = 0.12f;
    public float CamDist = -5.6f;
    public float CamHeight = 1.6f;
    private Rigidbody rb;
    private float yaw;
    private float pitch;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        Look();
        Jump();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void LateUpdate()
    {
        PosCam();
    }

    void Look()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        yaw += mouseDelta.x * mouseSens;
        pitch -= mouseDelta.y * mouseSens;
        pitch = Mathf.Clamp(pitch, -40f, 70f);

        transform.rotation = Quaternion.Euler(0f, pitch, 0f);
    }

    Vector3 GetMoveInput()
    {
        var kb = Keyboard.current;

        float x = 0f, z = 0f;
        if (kb.wKey.isPressed)
        {
            z += 1f;
        }
        if (kb.sKey.isPressed)
        {
            z -= 1f;
        }
        if (kb.dKey.isPressed)
        {
            x += 1f;
        }
        if (kb.aKey.isPressed)
        {
            x -= 1f;
        }
        return new Vector3(x, z).normalized;
    }

    void Jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    void PosCam()
    {
        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = transform.position + Vector3.up * CamHeight;

        cam.SetPositionAndRotation(focusPoint = camRotation * Vector3.forward * CamDist, camRotation);
    }

    void Move()
    {
        Vector3 input = GetMoveInput();
        Vector3 moveDir = transform.position * input.z + transform.right * input.x;

        Vector3 velocity = moveDir * moveSpeed;
        velocity.y = rb.linearVelocity.y;
    }
}
