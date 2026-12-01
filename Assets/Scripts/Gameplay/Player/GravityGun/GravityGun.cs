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
    [SerializeField] float aimRadius = 0.5f;
    [SerializeField] LayerMask grabMask = ~0;
    [SerializeField] bool debugLog = true;

    Rigidbody held;
    Rigidbody owner; // the player's body; transform.root is the scene folder, so it can't be used for this check
    bool shootQueued, waitForGrabRelease;
    string lastInputLog, lastGrabLog;

    public Rigidbody Held => held;
    public void SetRange(float value) => range = value;
    // Shoot impulse scales with lift capacity: after doubling it, 40 kg flies like 20 kg did before.
    public void SetMaxLiftMass(float value)
    {
        shootImpulse *= value / maxLiftMass;
        maxLiftMass = value;
    }

    void Awake() => owner = GetComponentInParent<Rigidbody>();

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
        if (held.isKinematic) { held = null; return; } // taken over by its owner, e.g. a ragdoll standing up

        Vector3 target = transform.position + aim.forward * holdDistance;
        Vector3 toTarget = target - held.position;
        if (toTarget.magnitude > range) { Release(); return; }

        Vector3 desiredVelocity = Vector3.ClampMagnitude(toTarget / Time.fixedDeltaTime, pullSpeed);
        // force needed to reach desired velocity this step while cancelling gravity
        Vector3 force = held.mass * ((desiredVelocity - held.linearVelocity) / Time.fixedDeltaTime - Physics.gravity);
        float maxForce = maxLiftMass * -Physics.gravity.y;
        held.AddForce(Vector3.ClampMagnitude(force, maxForce));
        held.angularVelocity *= 0.95f;
        if (held.TryGetComponent(out FaceHolder face)) face.FaceToward(transform.position);
    }

    void TryGrab()
    {
        Rigidbody rb = FindTarget();
        if (rb == null) { Log(ref lastGrabLog, "no grabbable body near crosshair"); return; }
        held = rb;
        Log(ref lastGrabLog, $"grabbed {rb.name} (mass {rb.mass})");
    }

    // Aim assist: the body whose centre is nearest the crosshair line within aimRadius,
    // searched up to the first obstacle + 1 m (reaches over the cart rim, not through walls).
    Rigidbody FindTarget()
    {
        Ray ray = new Ray(aim.position, aim.forward);
        float maxDist = Physics.Raycast(ray, out RaycastHit first, range, grabMask, QueryTriggerInteraction.Ignore)
            ? Mathf.Min(first.distance + 1f, range) : range;

        Rigidbody best = null;
        float bestOffset = float.MaxValue;
        foreach (RaycastHit hit in Physics.SphereCastAll(ray, aimRadius, maxDist, grabMask, QueryTriggerInteraction.Ignore))
        {
            Rigidbody rb = hit.rigidbody;
            if (rb == null || rb.isKinematic || rb == owner) continue;
            float offset = Vector3.Cross(ray.direction, rb.worldCenterOfMass - ray.origin).magnitude;
            if (offset < bestOffset) { bestOffset = offset; best = rb; }
        }
        return best;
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
