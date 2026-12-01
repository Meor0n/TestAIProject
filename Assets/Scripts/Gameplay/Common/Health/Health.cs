using System;
using UnityEngine;

// Hit points. Destroys the object when they reach zero.
public class Health : MonoBehaviour
{
    [SerializeField] float max = 100f;

    public float Current { get; private set; }
    public float Normalized => Current / max;
    public event Action<Health> Changed;

    void Awake() => Current = max;

    public void TakeDamage(float amount)
    {
        if (amount <= 0f || Current <= 0f) return;
        Current = Mathf.Max(0f, Current - amount);
        Changed?.Invoke(this);
        if (Current <= 0f) Destroy(gameObject);
    }
}
