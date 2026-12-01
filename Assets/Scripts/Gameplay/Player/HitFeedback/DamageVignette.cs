using UnityEngine;
using UnityEngine.Rendering;

// Pulses a local post-process Volume (bruise-coloured vignette) when the player takes damage.
[RequireComponent(typeof(Volume))]
public class DamageVignette : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] float weightPerDamage = 0.08f;
    [SerializeField] float maxWeight = 1f;
    [SerializeField] float fadeSpeed = 1.5f; // weight per second

    Volume volume;

    void Awake() { volume = GetComponent<Volume>(); volume.weight = 0f; }
    void OnEnable() => health.Damaged += OnDamaged;
    void OnDisable() => health.Damaged -= OnDamaged;

    void OnDamaged(float amount) => volume.weight = Mathf.Min(maxWeight, volume.weight + amount * weightPerDamage);

    void Update() => volume.weight = Mathf.MoveTowards(volume.weight, 0f, fadeSpeed * Time.deltaTime);
}
