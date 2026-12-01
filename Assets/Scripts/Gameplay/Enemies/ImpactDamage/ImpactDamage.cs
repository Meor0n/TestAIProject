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
        if (force >= minForce) health.TakeDamage(force * damagePerNewton);
    }
}
