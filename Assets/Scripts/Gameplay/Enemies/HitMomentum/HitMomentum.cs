using UnityEngine;

// The enemy root is kinematic (infinite mass), so physics stops or bounces any hitter the same way.
// On a hit, give the hitter the speed of a plastic collision with a body of bodyMass:
// heavy objects plough on. Lighter than minMass keep the normal physics bounce.
[RequireComponent(typeof(ImpactSensor))]
public class HitMomentum : MonoBehaviour
{
    [SerializeField] float bodyMass = 72f; // ragdoll total
    [SerializeField] float minMass = 20f;

    ImpactSensor sensor;

    void Awake()
    {
        sensor = GetComponent<ImpactSensor>();
        sensor.Hit += OnHit;
    }

    void OnHit(Collision collision, float force)
    {
        Rigidbody hitter = collision.rigidbody;
        if (hitter.mass < minMass) return;
        Vector3 before = collision.relativeVelocity + sensor.Velocity; // relativeVelocity = v_hitter - v_self, pre-solve
        float m = hitter.mass;
        hitter.linearVelocity = (m * before + bodyMass * sensor.Velocity) / (m + bodyMass);
    }
}
