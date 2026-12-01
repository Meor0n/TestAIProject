using UnityEngine;

// Bobs this transform's local position while the body moves horizontally (walk/run head bob, weapon bob).
public class MoveBob : MonoBehaviour
{
    [SerializeField] Rigidbody body;
    [SerializeField] Vector2 amplitude = new Vector2(0.03f, 0.04f); // x sway, y bounce (metres)
    [SerializeField] float cyclesPerMeter = 0.35f; // one step cycle per ~3 m; faster running = faster bob
    [SerializeField] float fullSpeed = 4f; // speed at which amplitude is full
    [SerializeField] float smoothing = 8f;

    Vector3 basePosition;
    float phase, weight;

    void Awake() => basePosition = transform.localPosition;

    void LateUpdate()
    {
        Vector3 v = body.linearVelocity;
        float speed = new Vector2(v.x, v.z).magnitude;
        // shortcut: vertical speed as airborne check, use a shared grounded flag if bob looks wrong on slopes
        if (Mathf.Abs(v.y) > 1f) speed = 0f;

        phase += speed * cyclesPerMeter * 2f * Mathf.PI * Time.deltaTime;
        weight = Mathf.Lerp(weight, Mathf.Clamp01(speed / fullSpeed), smoothing * Time.deltaTime);
        Vector3 offset = new Vector3(Mathf.Sin(phase) * amplitude.x, Mathf.Sin(phase * 2f) * amplitude.y, 0f);
        transform.localPosition = basePosition + offset * weight;
    }
}
