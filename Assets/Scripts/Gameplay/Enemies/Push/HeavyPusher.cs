using UnityEngine;

// Stops a kinematic walker at heavy rigidbodies and pushes them with a limited force instead of
// shoving them with infinite kinematic mass. One zombie can't beat a car's ground friction
// (measured: an 80 kg car starts sliding between 600 and 800 N); forces add up, so only a group moves it.
[RequireComponent(typeof(Rigidbody))]
public class HeavyPusher : MonoBehaviour
{
    [SerializeField] float heavyMass = 50f;      // lighter bodies are still shoved as before
    [SerializeField] float pushForce = 300f;     // N per zombie: 2 zombies (600 N) stall, 3 (900 N) move a car
    [SerializeField] float maxPushSpeed = 1.1f;  // m/s, about 3x slower than the zombie's walk
    [SerializeField] float skin = 0.05f;

    Rigidbody rb;

    // Heavy body that limited the last Limit call, null if the way was free.
    public Rigidbody Blocker { get; private set; }

    void Awake() => rb = GetComponent<Rigidbody>();

    // Returns how far the walker may move along dir this step.
    public float Limit(Vector3 dir, float step)
    {
        Blocker = null;
        // SweepTestAll: the ground touching the capsule must not hide the obstacle behind it
        foreach (RaycastHit hit in rb.SweepTestAll(dir, step + skin, QueryTriggerInteraction.Ignore))
        {
            if (!IsHeavy(hit.rigidbody)) continue;

            Rigidbody body = hit.rigidbody;
            if (Vector3.Dot(body.linearVelocity, dir) < maxPushSpeed)
                body.AddForce(dir * pushForce, ForceMode.Force); // at the centre of mass: no tipping/twisting into extra friction
            step = Mathf.Min(step, Mathf.Max(0f, hit.distance - skin));
            Blocker = body;
        }
        return step;
    }

    // True if a heavy body lies within distance along dir (no pushing).
    public bool IsBlocked(Vector3 dir, float distance)
    {
        foreach (RaycastHit hit in rb.SweepTestAll(dir, distance, QueryTriggerInteraction.Ignore))
            if (IsHeavy(hit.rigidbody)) return true;
        return false;
    }

    bool IsHeavy(Rigidbody body) => body != null && !body.isKinematic && body.mass >= heavyMass;
}
