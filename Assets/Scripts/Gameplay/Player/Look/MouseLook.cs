using UnityEngine;

// First-person look: yaw rotates the body, pitch rotates the camera.
public class MouseLook : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] Rigidbody body;
    [SerializeField] Transform cameraPivot;
    [SerializeField] float sensitivity = 2f;
    [SerializeField] float maxPitch = 85f;

    float pitch;

    void Start() => Cursor.lockState = CursorLockMode.Locked;

    void Update()
    {
        Vector2 look = input.Look * sensitivity;
        pitch = Mathf.Clamp(pitch - look.y, -maxPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        // set rotation directly: MoveRotation called per-frame would drop input between physics steps
        body.rotation *= Quaternion.Euler(0f, look.x, 0f);
    }
}
