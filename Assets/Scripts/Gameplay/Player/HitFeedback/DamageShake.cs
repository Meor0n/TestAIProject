using UnityEngine;

// Tilts this transform once when the player takes damage and eases it back. Put it on the camera pivot (Head):
// MouseLook sets the pivot's rotation every Update, so the offset applied in LateUpdate never accumulates.
public class DamageShake : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] float degreesPerDamage = 0.15f;
    [SerializeField] float maxDegrees = 2.5f;
    [SerializeField] float peakTime = 0.06f; // fast kick, then ~5x as long to settle

    float strength, time = float.MaxValue;
    Vector3 axis;

    void OnEnable() => health.Damaged += OnDamaged;
    void OnDisable() => health.Damaged -= OnDamaged;

    void OnDamaged(float amount)
    {
        strength = Mathf.Min(maxDegrees, amount * degreesPerDamage);
        axis = new Vector3(-1f, 0f, Random.Range(-0.5f, 0.5f)).normalized; // nod up with a little roll
        time = 0f;
    }

    void LateUpdate()
    {
        float x = time / peakTime;
        if (x > 8f) return;
        time += Time.deltaTime;
        // x·e^(1-x): rises to 1 at peakTime and returns to 0 without overshoot
        transform.localRotation *= Quaternion.AngleAxis(strength * x * Mathf.Exp(1f - x), axis);
    }
}
