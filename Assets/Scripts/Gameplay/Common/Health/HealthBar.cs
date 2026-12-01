using UnityEngine;

// World-space bar: scales the fill along X (anchored to the left edge) and faces the camera.
public class HealthBar : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Transform fill; // child quad, full width = 1 at localScale.x = 1

    float height; // stays above the owner even when it lies on the ground

    void Awake() => height = transform.localPosition.y;
    void OnEnable() { health.Changed += Refresh; Refresh(health); }
    void Start() => Refresh(health); // OnEnable can run before Health.Awake sets Current, leaving the bar empty
    void OnDisable() => health.Changed -= Refresh;

    void Refresh(Health h)
    {
        float p = h.Normalized;
        Vector3 s = fill.localScale;
        fill.localScale = new Vector3(p, s.y, s.z);
        fill.localPosition = new Vector3((p - 1f) * 0.5f, fill.localPosition.y, fill.localPosition.z);
    }

    void LateUpdate()
    {
        transform.position = transform.parent.position + Vector3.up * height;
        Camera cam = Camera.main;
        if (cam != null) transform.rotation = cam.transform.rotation;
    }
}
