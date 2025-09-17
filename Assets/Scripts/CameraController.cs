using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Input Actions")]
    public InputActionReference lookAction;       // Vector2 (Mouse Delta)
    public InputActionReference rightClickAction; // Button (Right Mouse Button)

    [Header("Settings")]
    public float sensitivityX = 300f;
    public float sensitivityY = 2.5f;
    public float minY = -30f;
    public float maxY = 70f;

    [Header("Camera Offset")]
    public float distance = 5f;     // ideal distance behind player
    public float height = 2f;       // vertical offset from player

    [Header("Collision")]
    public float collisionRadius = 0.3f; // size of spherecast
    public LayerMask collisionMask;      // layers camera should collide with
    public float smoothSpeed = 10f;      // how smoothly camera moves

    private float yaw;
    private float pitch;
    private Vector3 currentPosition;
    private Quaternion currentRotation;

    private Vector3 smoothedPlayerPos;
    private Rigidbody playerRb;

    void Start()
    {
        // Cache rigidbody if player has one
        playerRb = player.GetComponent<Rigidbody>();
        if (playerRb != null)
        {
            // Enable interpolation to reduce jitter
            playerRb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        // Initialize camera orientation
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        currentPosition = transform.position;
        currentRotation = transform.rotation;

        smoothedPlayerPos = player.position;
    }

    void FixedUpdate()
    {
        // Cache the player position during physics updates
        smoothedPlayerPos = player.position;
    }

    void LateUpdate()
    {
        // Handle rotation when right click is held
        if (rightClickAction.action.IsPressed())
        {
            Vector2 mouseDelta = lookAction.action.ReadValue<Vector2>();
            yaw += mouseDelta.x * sensitivityX * Time.deltaTime;
            pitch -= mouseDelta.y * sensitivityY * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, minY, maxY);
        }

        // Build desired rotation
        Quaternion targetRotation = Quaternion.Euler(pitch, yaw, 0);

        // Use smoothed physics position instead of raw
        Vector3 targetOffset = Vector3.up * height;
        Vector3 camTargetPos = smoothedPlayerPos + targetOffset;

        // Ideal camera position
        Vector3 desiredPosition = camTargetPos - targetRotation * Vector3.forward * distance;

        // Collision handling
        if (Physics.SphereCast(camTargetPos, collisionRadius, - (targetRotation * Vector3.forward), out RaycastHit hit, distance, collisionMask))
        {
            float hitDistance = Mathf.Clamp(hit.distance, 0.5f, distance);
            desiredPosition = camTargetPos - targetRotation * Vector3.forward * hitDistance;
        }

        // Smooth position and rotation
        currentPosition = Vector3.Lerp(currentPosition, desiredPosition, Time.deltaTime * smoothSpeed);
        currentRotation = Quaternion.Slerp(currentRotation, targetRotation, Time.deltaTime * smoothSpeed);

        // Apply to transform
        transform.position = currentPosition;
        transform.rotation = currentRotation;
    }
}
