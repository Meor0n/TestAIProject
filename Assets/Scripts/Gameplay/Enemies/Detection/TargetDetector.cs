using UnityEngine;

// Notices the object with targetTag inside detectRadius and keeps it as Target until it gets
// farther than loseRadius (larger than detectRadius, so the target doesn't flicker at the edge).
public class TargetDetector : MonoBehaviour
{
    [SerializeField] string targetTag = "Player";
    [SerializeField] float detectRadius = 8f;
    [SerializeField] float loseRadius = 12f;

    Transform candidate;
    float ignoreUntil;

    public Transform Target { get; private set; }

    // Drop the current target and don't notice it again for the given time.
    public void Ignore(float seconds)
    {
        Target = null;
        ignoreUntil = Time.time + seconds;
    }

    void Start()
    {
        GameObject found = GameObject.FindWithTag(targetTag);
        if (found != null) candidate = found.transform;
    }

    void Update()
    {
        if (candidate == null || Time.time < ignoreUntil) { Target = null; return; }
        float distance = Vector3.Distance(transform.position, candidate.position);
        if (Target == null && distance <= detectRadius) Target = candidate;
        else if (Target != null && distance > loseRadius) Target = null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, loseRadius);
    }
}
