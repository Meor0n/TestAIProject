using UnityEngine;

// Rolls this transform toward the body's sideways movement (camera lean, weapon lean while strafing).
public class StrafeTilt : MonoBehaviour
{
    [SerializeField] Rigidbody body;
    [SerializeField] float maxAngle = 2f; // degrees at fullSpeed; negative = lean the other way
    [SerializeField] float fullSpeed = 4f;
    [SerializeField] float smoothing = 8f;

    Quaternion baseRotation;
    float roll;

    void Awake() => baseRotation = transform.localRotation;

    void LateUpdate()
    {
        float side = Vector3.Dot(body.linearVelocity, body.transform.right) / fullSpeed;
        roll = Mathf.Lerp(roll, -Mathf.Clamp(side, -1f, 1f) * maxAngle, smoothing * Time.deltaTime);
        transform.localRotation = baseRotation * Quaternion.Euler(0f, 0f, roll);
    }
}
