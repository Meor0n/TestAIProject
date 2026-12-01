using UnityEngine;

// World-space bar: scales the fill along X (anchored to the left edge) and faces the camera.
// Damage slides the fill down smoothly; the optional white trail holds the lost chunk for a moment, then catches up.
public class HealthBar : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Transform fill; // child quad, full width = 1 at localScale.x = 1
    [SerializeField] Transform trail; // optional quad behind the fill, same layout
    [SerializeField] Transform follow; // optional: track this horizontally (e.g. ragdoll hips), else the parent
    [SerializeField] float fillSharpness = 12f; // exponential approach rate of the fill
    [SerializeField] float trailDelay = 0.4f;
    [SerializeField] float trailSpeed = 0.8f; // bar widths per second

    float height; // stays above the owner even when it lies on the ground
    float target, shown, trailShown, trailWait;

    void Awake() => height = transform.localPosition.y;
    void OnEnable() { health.Changed += Refresh; Refresh(health); }
    void Start() => Refresh(health); // OnEnable can run before Health.OnEnable sets Current, leaving the bar empty
    void OnDisable() => health.Changed -= Refresh;

    void Refresh(Health h)
    {
        target = h.Normalized;
        if (target >= shown) shown = trailShown = target; // heal / pooled reset: snap
        else trailWait = trailDelay;
    }

    void LateUpdate()
    {
        shown = Mathf.Lerp(shown, target, 1f - Mathf.Exp(-fillSharpness * Time.deltaTime));
        if (trailWait > 0f) trailWait -= Time.deltaTime;
        else trailShown = Mathf.MoveTowards(trailShown, shown, trailSpeed * Time.deltaTime);
        SetWidth(fill, shown);
        if (trail != null) SetWidth(trail, Mathf.Max(trailShown, shown));

        Vector3 p = follow != null ? follow.position : transform.parent.position;
        transform.position = new Vector3(p.x, transform.parent.position.y + height, p.z);
        Camera cam = Camera.main;
        if (cam != null) transform.rotation = cam.transform.rotation;
    }

    static void SetWidth(Transform bar, float p)
    {
        Vector3 s = bar.localScale;
        bar.localScale = new Vector3(p, s.y, s.z);
        bar.localPosition = new Vector3((p - 1f) * 0.5f, bar.localPosition.y, bar.localPosition.z);
    }
}
