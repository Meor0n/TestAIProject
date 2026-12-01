using UnityEngine;

// Walks a kinematic Rigidbody straight toward Target on the ground plane, stopping stopDistance
// from the nearest point of the target's collider (so a wide gate is approached head-on, not at its pivot).
// shortcut: straight line, no obstacle avoidance; switch to NavMeshAgent if the level gets walls.
[RequireComponent(typeof(Rigidbody))]
public class KinematicMover : MonoBehaviour
{
    [SerializeField] float speed = 2.5f;
    [SerializeField] float turnSpeed = 360f;
    [SerializeField] float stopDistance = 1.2f;
    [SerializeField] float detourDelay = 1.5f;  // s stuck at a heavy body (car) before walking around it
    [SerializeField] float detourProbe = 0.6f;  // m ahead checked to decide the way is clear again
    [SerializeField] float detourExtra = 0.75f; // s of extra sidestep after the way clears

    Rigidbody rb;
    Knockdown knockdown;
    HeavyPusher pusher;
    Transform target;
    Collider targetCollider;
    float blockedTime;
    float detourLeft;
    int detourSide; // 0 = straight, ±1 = sidestepping left/right of the target direction

    public Transform Target
    {
        get => target;
        set
        {
            if (target == value) return;
            target = value;
            targetCollider = value != null ? value.GetComponentInChildren<Collider>() : null;
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        knockdown = GetComponent<Knockdown>();
        pusher = GetComponent<HeavyPusher>();
    }

    // pooled: a respawned zombie starts walking straight
    void OnEnable()
    {
        blockedTime = 0f;
        detourSide = 0;
    }

    void FixedUpdate()
    {
        if (target == null || (knockdown != null && knockdown.IsDown)) return;

        Vector3 point = targetCollider != null ? targetCollider.ClosestPoint(rb.position) : target.position;
        Vector3 to = Vector3.ProjectOnPlane(point - rb.position, Vector3.up);
        float distance = to.magnitude;
        if (distance < 0.01f) return;

        Vector3 dir = to / distance;
        Vector3 move = dir;
        if (detourSide != 0)
        {
            // sidestep along the obstacle until the straight way is clear, then a bit more so it doesn't clip the corner
            if (pusher.IsBlocked(dir, detourProbe)) detourLeft = detourExtra;
            else detourLeft -= Time.fixedDeltaTime;
            if (detourLeft > 0f) move = Vector3.Cross(dir, Vector3.up) * detourSide;
            else detourSide = 0;
        }

        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, Quaternion.LookRotation(move), turnSpeed * Time.fixedDeltaTime));
        float step = Mathf.Min(speed * Time.fixedDeltaTime, distance - stopDistance);
        if (step > 0f && pusher != null)
        {
            float wanted = step;
            step = pusher.Limit(move, step);
            blockedTime = step < wanted * 0.5f ? blockedTime + Time.fixedDeltaTime : 0f;
            if (blockedTime > detourDelay && pusher.Blocker != null)
            {
                blockedTime = 0f;
                detourLeft = detourExtra;
                // first detour: go the side away from the obstacle's centre; stuck again while sidestepping: flip
                Vector3 toBlocker = pusher.Blocker.worldCenterOfMass - rb.position;
                detourSide = detourSide == 0 ? (Vector3.Cross(dir, toBlocker).y >= 0f ? 1 : -1) : -detourSide;
            }
        }
        if (step > 0f) rb.MovePosition(rb.position + move * step);
    }
}
