using UnityEngine;

// Accelerates horizontal Rigidbody velocity toward the input direction (walk / run).
[RequireComponent(typeof(Rigidbody))]
public class RigidbodyMovement : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] float walkSpeed = 4f;
    [SerializeField] float runSpeed = 7f;
    [SerializeField] float acceleration = 20f;
    [SerializeField] float deceleration = 25f;

    float speedMultiplier = 1f;
    Rigidbody body;

    void Awake() => body = GetComponent<Rigidbody>();

    public void SetSpeedMultiplier(float value) => speedMultiplier = value;

    void FixedUpdate()
    {
        Vector2 move = Vector2.ClampMagnitude(input.Move, 1f);
        Vector3 dir = transform.right * move.x + transform.forward * move.y;
        Vector3 target = dir * (input.RunHeld ? runSpeed : walkSpeed) * speedMultiplier;

        Vector3 v = body.linearVelocity;
        Vector3 horizontal = new Vector3(v.x, 0f, v.z);
        float rate = dir.sqrMagnitude > 0f ? acceleration : deceleration;
        horizontal = Vector3.MoveTowards(horizontal, target, rate * Time.fixedDeltaTime);

        body.linearVelocity = new Vector3(horizontal.x, v.y, horizontal.z);
    }
}
