using UnityEngine;

// Damage from objects hitting us. collision.impulse = mass * Δv, so impulse / dt = mass * acceleration
// (the impact force): heavier and faster objects hit harder. Weak touches below minForce are ignored.
[RequireComponent(typeof(Health))]
public class ImpactDamage : MonoBehaviour
{
    [SerializeField] float damagePerNewton = 0.01f;
    [SerializeField] float minForce = 300f;

    Health health;

    void Awake() => health = GetComponent<Health>();

    void OnCollisionEnter(Collision collision)
    {
        if (collision.rigidbody == null) return; // only thrown physics objects, not the floor
        float force = collision.impulse.magnitude / Time.fixedDeltaTime;
        if (force >= minForce) health.TakeDamage(force * damagePerNewton);
    }
}
