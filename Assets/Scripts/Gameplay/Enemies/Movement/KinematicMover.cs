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

    Rigidbody rb;
    Knockdown knockdown;
    HeavyPusher pusher;
    Transform target;
    Collider targetCollider;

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

    void FixedUpdate()
    {
        if (target == null || (knockdown != null && knockdown.IsDown)) return;

        Vector3 point = targetCollider != null ? targetCollider.ClosestPoint(rb.position) : target.position;
        Vector3 to = Vector3.ProjectOnPlane(point - rb.position, Vector3.up);
        float distance = to.magnitude;
        if (distance < 0.01f) return;

        Vector3 dir = to / distance;
        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.fixedDeltaTime));
        float step = Mathf.Min(speed * Time.fixedDeltaTime, distance - stopDistance);
        if (step > 0f && pusher != null) step = pusher.Limit(dir, step);
        if (step > 0f) rb.MovePosition(rb.position + dir * step);
    }
}
