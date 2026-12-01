using UnityEngine;

// Flickering jagged arcs radiating from this point; each arc is re-randomised every refreshInterval.
public class LightningArcs : MonoBehaviour
{
    [SerializeField] Material material;
    [SerializeField] int arcCount = 6;
    [SerializeField] int segments = 7;
    [SerializeField] Vector2 length = new Vector2(0.08f, 0.22f);
    [SerializeField] float jitter = 0.025f; // sideways offset of each kink
    [SerializeField] float width = 0.008f;
    [SerializeField] Color color = new Color(0.5f, 0.9f, 1f);
    [SerializeField] float refreshInterval = 0.05f;

    LineRenderer[] arcs;
    float nextRefresh;

    void Awake()
    {
        arcs = new LineRenderer[arcCount];
        for (int i = 0; i < arcCount; i++)
        {
            var line = new GameObject("Arc").AddComponent<LineRenderer>();
            line.transform.SetParent(transform, false);
            line.useWorldSpace = false;
            line.sharedMaterial = material;
            line.positionCount = segments + 1;
            line.widthCurve = AnimationCurve.Linear(0f, width, 1f, 0f); // thick at the core, thin at the tip
            line.startColor = Color.white;
            line.endColor = color;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            arcs[i] = line;
        }
    }

    void OnEnable() => nextRefresh = 0f;

    void Update()
    {
        if (Time.time < nextRefresh) return;
        nextRefresh = Time.time + refreshInterval;
        foreach (var line in arcs) Randomise(line);
    }

    void Randomise(LineRenderer line)
    {
        Vector3 dir = Random.onUnitSphere;
        float len = Random.Range(length.x, length.y);
        line.enabled = Random.value > 0.25f; // some arcs blink out for a crackling look
        line.SetPosition(0, Vector3.zero);
        for (int i = 1; i <= segments; i++)
        {
            float t = (float)i / segments;
            Vector3 kink = i == segments ? Vector3.zero : Vector3.ProjectOnPlane(Random.insideUnitSphere, dir) * jitter;
            line.SetPosition(i, dir * (len * t) + kink);
        }
    }
}
