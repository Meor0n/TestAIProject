using UnityEngine;

// Hold LMB: pull the aimed rigidbody to a point in front of the gun with a limited force,
// so light objects fly in fast, heavy ones (> maxLiftMass) can only be dragged along the ground.
// Release: the object keeps its velocity (throw).
public class GravityGun : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] Transform aim; // usually the camera
    [SerializeField] float range = 20f;
    [SerializeField] float holdDistance = 2f;
    [SerializeField] float maxLiftMass = 60f; // heavier objects can't be lifted, only dragged
    [SerializeField] float pullSpeed = 20f;
    [SerializeField] float maxThrowSpeed = 25f;
    [SerializeField] float shootImpulse = 300f; // N·s; launch speed = impulse / mass
    [SerializeField] float maxShootSpeed = 40f;
    [SerializeField] LayerMask grabMask = ~0;
    [SerializeField] bool debugLog = true;

    Rigidbody held;
    bool shootQueued, waitForGrabRelease;
    string lastInputLog, lastGrabLog;

    void Update()
    {
        if (input.ShootPressed) shootQueued = true;
    }

    void FixedUpdate()
    {
        if (shootQueued) { shootQueued = false; Shoot(); }

        Log(ref lastInputLog, input.GrabHeld ? "input: grab held" : "input: grab released");
        if (!input.GrabHeld) { Release(); waitForGrabRelease = false; return; }
        if (held == null && !waitForGrabRelease) TryGrab();
        if (held == null) return;

        Vector3 target = transform.position + aim.forward * holdDistance;
        Vector3 toTarget = target - held.position;
        if (toTarget.magnitude > range) { Release(); return; }

        Vector3 desiredVelocity = Vector3.ClampMagnitude(toTarget / Time.fixedDeltaTime, pullSpeed);
        // force needed to reach desired velocity this step while cancelling gravity
        Vector3 force = held.mass * ((desiredVelocity - held.linearVelocity) / Time.fixedDeltaTime - Physics.gravity);
        float maxForce = maxLiftMass * -Physics.gravity.y;
        held.AddForce(Vector3.ClampMagnitude(force, maxForce));
        held.angularVelocity *= 0.95f;
    }

    void TryGrab()
    {
        if (!Physics.Raycast(aim.position, aim.forward, out RaycastHit hit, range, grabMask, QueryTriggerInteraction.Ignore)) { Log(ref lastGrabLog, "ray: nothing hit"); return; }
        Rigidbody rb = hit.rigidbody;
        if (rb == null) { Log(ref lastGrabLog, $"ray: hit {hit.collider.name}, no rigidbody"); return; }
        if (rb.isKinematic) { Log(ref lastGrabLog, $"ray: hit {rb.name}, kinematic"); return; }
        if (rb.transform.IsChildOf(transform.root)) { Log(ref lastGrabLog, $"ray: hit {rb.name}, own body"); return; }
        held = rb;
        Log(ref lastGrabLog, $"grabbed {rb.name} (mass {rb.mass})");
    }

    // Logs only when this stage's message changes, so per-physics-step calls don't spam the console.
    void Log(ref string last, string msg)
    {
        if (!debugLog || msg == last) return;
        last = msg;
        Debug.Log($"[GravityGun] {msg}", this);
    }

    // Same impulse for every object, so heavy ones launch slower.
    void Shoot()
    {
        if (held == null) return;
        float speed = Mathf.Min(shootImpulse / held.mass, maxShootSpeed);
        held.linearVelocity = aim.forward * speed;
        Log(ref lastGrabLog, $"shot {held.name}, speed {speed:F1}");
        held = null;
        waitForGrabRelease = true; // don't re-grab the shot object while LMB is still down
    }

    void Release()
    {
        if (held == null) return;
        Log(ref lastGrabLog, $"released {held.name}, speed {held.linearVelocity.magnitude:F1}");
        held.linearVelocity = Vector3.ClampMagnitude(held.linearVelocity, maxThrowSpeed);
        held = null;
    }
}
