using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player_script : MonoBehaviour
{
    public Transform cam;
    public float moveSpeed = 6f;
    public float jumpForce = 7f;

    public float mouseSensitivity = 0.12f;
    public float cameraDistance = 5f;
    public float cameraHeight = 10f;

    private float yaw;
    private float pitch;
    private Rigidbody rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Look();
        Jump();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void LateUpdate ()
    {
        PositionCamera();
    }

    void Look ()
    {
        Vector2 mousedelta = Mouse.current.delta.ReadValue();
        yaw += mousedelta.x * mouseSensitivity;
        pitch -= mousedelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -40f, 70f);
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    Vector3 GetMoveInput()
    {
        var kb = Keyboard.current;

        float x = 0f, z = 0f;
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;
        return new Vector3(x, 0f, z).normalized;
    }

    void Jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded())
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

    }

    bool isGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }
    void PositionCamera()
    {
        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = transform.position + Vector3.up * cameraHeight;

        cam.position = focusPoint - camRotation * Vector3.forward * cameraDistance;
        cam.rotation = camRotation;

    }

    void Move()
    {
        Vector3 input = GetMoveInput();
        Vector3 moveDir = transform.forward * input.z + transform.right * input.x;

        Vector3 Velocity = moveDir * moveSpeed;
        Velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = Velocity;
    }

}