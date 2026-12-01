using UnityEngine;

// Damage from objects hitting us: heavier and faster objects hit harder. Weak touches below minForce are ignored.
[RequireComponent(typeof(Health), typeof(ImpactSensor))]
public class ImpactDamage : MonoBehaviour
{
    [SerializeField] float damagePerNewton = 0.01f;
    [SerializeField] float minForce = 300f;

    Health health;

    void Awake()
    {
        health = GetComponent<Health>();
        GetComponent<ImpactSensor>().Hit += OnHit;
    }

    void OnHit(Collision collision, float force)
    {
        if (force < minForce) return;
        float multiplier = collision.rigidbody.TryGetComponent(out SpinCharge charge) ? charge.DamageMultiplier : 1f;
        health.TakeDamage(force * damagePerNewton * multiplier);
    }
}
