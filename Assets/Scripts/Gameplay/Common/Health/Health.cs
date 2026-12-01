using System;
using UnityEngine;

// Hit points. At zero raises Died and, if destroyOnDeath, destroys the object (gate/flag/player rely on that).
public class Health : MonoBehaviour
{
    [SerializeField] float max = 100f;
    [SerializeField] bool destroyOnDeath = true;

    public float Current { get; private set; }
    public float Max => max;
    public float Normalized => Current / max;
    public bool IsDead => Current <= 0f;
    public event Action<Health> Changed;
    public event Action<Health> Died;
    public event Action<float> Damaged; // amount actually taken

    // Full HP again when a pooled object is reused; Changed lets an already enabled HealthBar refresh.
    void OnEnable()
    {
        Current = max;
        Changed?.Invoke(this);
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f || Current <= 0f) return;
        float before = Current;
        Current = Mathf.Max(0f, Current - amount);
        Damaged?.Invoke(before - Current);
        Changed?.Invoke(this);
        if (Current > 0f) return;
        Died?.Invoke(this);
        if (destroyOnDeath) Destroy(gameObject);
    }
}
