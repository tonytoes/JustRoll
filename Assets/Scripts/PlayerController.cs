using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction jump;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float groundCheckDistance = 0.6f;
    [SerializeField] private float rotationSpeed = 10f;

    private Rigidbody rb;
    private float movementX;
    private float movementY;

    private bool isGrounded = true;
    private bool jumpPressed = false;

    void OnEnable()
    {
        jump.Enable();
    }

    void OnDisable()
    {
        jump.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void Update()
    {
        if (jump.WasPressedThisFrame() && isGrounded)
        {
            jumpPressed = true;
        }
    }

    private void FixedUpdate()
    {
        // --- Camera-relative movement ---
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        // Flatten so movement is only XZ
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // Build movement vector relative to camera
        Vector3 movement = (camForward * movementY + camRight * movementX).normalized;

        // Apply movement force
        rb.AddForce(movement * speed, ForceMode.Force);

        // Rotate player to face movement direction (if moving)
        if (movement.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }

        // Ground check
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);

        // Jump
        if (jumpPressed)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            jumpPressed = false;
        }
    }
}
