using UnityEngine;

// A light throwable that can be spun up by the gravity gun (SpinGesture): it squeezes into a spinning spear
// pointing along the aim (while held) or its flight, shows a swirl,
// flies faster when shot (GravityGun reads ShotSpeedMultiplier) and hits harder (ImpactDamage reads DamageMultiplier).
// After launch the first hit returns it to normal.
[RequireComponent(typeof(Rigidbody))]
public class SpinCharge : MonoBehaviour
{
    [SerializeField] Vector3 spearScale = new Vector3(0.45f, 0.45f, 2.2f); // multiplies the normal scale: thin across, long along local Z
    [SerializeField] float scaleTime = 0.08f; // s: easing time constant of squeeze / restore
    [SerializeField] float spinSpeed = 1080f; // deg/s around the spear axis
    [SerializeField] float shotSpeedMultiplier = 2.5f;
    [SerializeField] float damageMultiplier = 3f;
    [SerializeField] GameObject swirl; // child VFX, saved inactive

    Rigidbody rb;
    Vector3 normalScale;
    CollisionDetectionMode normalDetection;
    bool charged, launched, dischargeQueued;
    Vector3 pointDir;
    float spinAngle;

    public bool Charged => charged;
    public float ShotSpeedMultiplier => charged ? shotSpeedMultiplier : 1f;
    public float DamageMultiplier => charged ? damageMultiplier : 1f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        normalScale = transform.localScale;
        normalDetection = rb.collisionDetectionMode;
    }

    public void Charge()
    {
        if (charged) return;
        charged = true;
        launched = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // charged shots are fast enough to tunnel
        if (swirl != null) swirl.SetActive(true);
    }

    // Called by the gun every physics step while held: the spear points along the aim. Otherwise it follows its flight.
    public void Point(Vector3 direction) => pointDir = direction;

    // Called by the gun on shot or throw: from now on the next hit discharges.
    public void Launch() => launched = charged;

    // Deferred to the next physics step: the body we hit reads DamageMultiplier in this same collision callback.
    void OnCollisionEnter(Collision collision)
    {
        if (launched) dischargeQueued = true;
    }

    void FixedUpdate()
    {
        if (dischargeQueued)
        {
            dischargeQueued = launched = charged = false;
            rb.collisionDetectionMode = normalDetection;
            if (swirl != null) swirl.SetActive(false);
        }
        if (!charged) return;

        Vector3 dir = pointDir != Vector3.zero ? pointDir : rb.linearVelocity;
        pointDir = Vector3.zero; // consumed: once the gun stops sending it, the flight direction takes over
        if (dir.sqrMagnitude < 0.01f) return; // at rest: nothing to point along
        spinAngle = (spinAngle + spinSpeed * Time.fixedDeltaTime) % 360f;
        rb.MoveRotation(Quaternion.LookRotation(dir) * Quaternion.Euler(0f, 0f, spinAngle));
        rb.angularVelocity = Vector3.zero;
    }

    void Update()
    {
        Vector3 target = charged ? Vector3.Scale(normalScale, spearScale) : normalScale;
        if (transform.localScale != target)
            transform.localScale = Vector3.Lerp(transform.localScale, target, 1f - Mathf.Exp(-Time.deltaTime / scaleTime));
    }
}
