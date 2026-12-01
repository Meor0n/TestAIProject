using System;
using UnityEngine;

// Reports hits from other rigidbodies with their impact force: impulse / dt = mass * acceleration of the hit.
// Only the hitter's share of the closing speed counts, so walking into a resting box is not a hit,
// while a box thrown at a standing body hits with full force.
[RequireComponent(typeof(Rigidbody))]
public class ImpactSensor : MonoBehaviour
{
    // Below the slowest gravity-gun shot (300 N·s / 100 kg = 3 m/s). Zombies now run at 3.5, so a box one zombie
    // shoves into another can count as a hit; shortcut: accepted (rare), check the shover if it starts to matter.
    [SerializeField] float minHitterSpeed = 2.8f;

    public event Action<Collision, float> Hit;
    public Vector3 Velocity => velocity;

    Rigidbody rb;
    Vector3 lastPosition, velocity;

    void Awake() => rb = GetComponent<Rigidbody>();

    void OnEnable() => lastPosition = rb.position; // pooled reuse teleports the body

    // Tracked from position because a kinematic body reports zero linearVelocity.
    void FixedUpdate()
    {
        velocity = (rb.position - lastPosition) / Time.fixedDeltaTime;
        lastPosition = rb.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!enabled) return; // collision messages reach disabled scripts too
        if (collision.rigidbody == null) return; // only physics objects, not the floor

        Vector3 n = collision.GetContact(0).normal; // points from the hitter to us
        float closing = Vector3.Dot(collision.relativeVelocity, n);
        if (closing <= 0f) return;
        float hitterSpeed = Vector3.Dot(collision.relativeVelocity + velocity, n); // relativeVelocity = v_other - v_self
        if (hitterSpeed < minHitterSpeed) return;
        float share = Mathf.Clamp01(hitterSpeed / closing);

        Hit?.Invoke(collision, share * collision.impulse.magnitude / Time.fixedDeltaTime);
    }
}
