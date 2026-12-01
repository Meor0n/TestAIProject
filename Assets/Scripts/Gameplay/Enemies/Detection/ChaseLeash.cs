using UnityEngine;

// Loses interest in the chased target when it lures the enemy too far off its route: the route is the
// segment from where the chase started to the current objective. Chasing the player toward the base is fine,
// being dragged sideways or back is not. The detector then ignores the target for ignoreTime.
[RequireComponent(typeof(TargetDetector), typeof(ObjectiveSequence))]
public class ChaseLeash : MonoBehaviour
{
    [SerializeField] float leashDistance = 6f;
    [SerializeField] float ignoreTime = 5f;

    TargetDetector detector;
    ObjectiveSequence objectives;
    Vector3? chaseStart;

    void Awake()
    {
        detector = GetComponent<TargetDetector>();
        objectives = GetComponent<ObjectiveSequence>();
    }

    void OnDisable() => chaseStart = null;

    void Update()
    {
        Transform objective = objectives.Current;
        if (detector.Target == null || objective == null) { chaseStart = null; return; }
        chaseStart ??= transform.position;

        if (DistanceToSegment(transform.position, chaseStart.Value, objective.position) > leashDistance)
        {
            detector.Ignore(ignoreTime);
            chaseStart = null;
        }
    }

    // Horizontal distance from p to segment ab.
    static float DistanceToSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector3 ab = Vector3.ProjectOnPlane(b - a, Vector3.up);
        Vector3 ap = Vector3.ProjectOnPlane(p - a, Vector3.up);
        float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector3.Dot(ap, ab) / ab.sqrMagnitude) : 0f;
        return Vector3.Distance(ap, ab * t);
    }
}
