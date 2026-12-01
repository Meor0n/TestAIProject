using UnityEngine;

// Jumps when grounded (sphere check under the capsule).
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class RigidbodyJump : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] float jumpHeight = 1.2f;
    [SerializeField] float groundCheckDistance = 0.1f;
    [SerializeField] LayerMask groundMask = ~0;

    Rigidbody body;
    CapsuleCollider capsule;
    bool jumpQueued;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        if (input.JumpPressed) jumpQueued = true;
    }

    void FixedUpdate()
    {
        if (jumpQueued && IsGrounded())
        {
            Vector3 v = body.linearVelocity;
            v.y = Mathf.Sqrt(2f * jumpHeight * -Physics.gravity.y);
            body.linearVelocity = v;
        }
        jumpQueued = false;
    }

    bool IsGrounded()
    {
        float radius = capsule.radius * 0.95f;
        Vector3 origin = transform.TransformPoint(capsule.center) + Vector3.down * (capsule.height * 0.5f - capsule.radius);
        return Physics.SphereCast(origin + Vector3.up * 0.05f, radius, Vector3.down, out _, groundCheckDistance + 0.05f, groundMask, QueryTriggerInteraction.Ignore);
    }
}
