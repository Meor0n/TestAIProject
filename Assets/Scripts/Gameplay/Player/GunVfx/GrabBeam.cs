using UnityEngine;

// Energy beam from this point (the muzzle) to the gun's held object.
// Bezier curve: leaves straight along the muzzle's forward, then bends toward the object if it's off-axis.
// Drawn as a soft halo + bright core + several wavy strands twisting around the curve.
public class GrabBeam : MonoBehaviour
{
    [SerializeField] GravityGun gun;
    [SerializeField] Material material;
    [SerializeField] int points = 64;
    [SerializeField, Range(0f, 1f)] float straightness = 0.5f; // share of the distance the beam keeps the muzzle direction
    [SerializeField] int strands = 4;
    [SerializeField] float strandAmplitude = 0.09f;
    [SerializeField] float wavesPerMeter = 0.7f;
    [SerializeField] float waveSpeed = 14f;
    [SerializeField] float twistSpeed = 3f;
    [SerializeField] float jitter = 0.003f;
    [SerializeField] Color color = new Color(0.35f, 0.85f, 1f);
    [SerializeField] float coreWidth = 0.012f;
    [SerializeField] float strandWidth = 0.01f;
    [SerializeField] float haloWidth = 0.07f;
    [SerializeField] GameObject endEffect; // placed where the beam touches the object's surface
    [SerializeField] float endEffectLift = 0.12f; // pulled back toward the gun so the object doesn't hide half of it

    Rigidbody lastHeld;
    Collider[] heldColliders;

    LineRenderer halo, core;
    LineRenderer[] strandLines;
    Vector3[] curve, offsetBuffer;

    void Awake()
    {
        curve = new Vector3[points];
        offsetBuffer = new Vector3[points];
        halo = CreateLine("Halo", haloWidth, new Color(color.r, color.g, color.b, 0.15f));
        core = CreateLine("Core", coreWidth, Color.Lerp(color, Color.white, 0.3f));
        strandLines = new LineRenderer[strands];
        for (int i = 0; i < strands; i++) strandLines[i] = CreateLine("Strand", strandWidth, color);
        SetVisible(false);
    }

    LineRenderer CreateLine(string name, float width, Color c)
    {
        var line = new GameObject(name).AddComponent<LineRenderer>();
        line.transform.SetParent(transform, false);
        line.sharedMaterial = material;
        line.positionCount = points;
        line.widthMultiplier = width;
        line.startColor = line.endColor = c;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return line;
    }

    void OnDisable() => SetVisible(false);

    void LateUpdate()
    {
        Rigidbody held = gun.Held;
        SetVisible(held != null);
        if (held == null) return;
        if (held != lastHeld) { lastHeld = held; heldColliders = held.GetComponentsInChildren<Collider>(); }

        Vector3 start = transform.position;
        Vector3 center = held.worldCenterOfMass;
        float distance = Vector3.Distance(start, center);
        Vector3 control = start + transform.forward * (distance * straightness);
        Vector3 end = SurfacePoint(control, center);
        if (endEffect != null) endEffect.transform.position = end - (center - control).normalized * endEffectLift;
        for (int i = 0; i < points; i++)
        {
            float t = (float)i / (points - 1);
            curve[i] = (1 - t) * (1 - t) * start + 2 * (1 - t) * t * control + t * t * end;
        }
        halo.SetPositions(curve);
        core.SetPositions(curve);

        for (int s = 0; s < strands; s++)
        {
            float strandPhase = s * 2.1f;
            for (int i = 0; i < points; i++)
            {
                float t = (float)i / (points - 1);
                Vector3 tangent = (i < points - 1 ? curve[i + 1] - curve[i] : curve[i] - curve[i - 1]).normalized;
                Vector3 right = Vector3.Cross(tangent, Vector3.up);
                if (right.sqrMagnitude < 0.001f) right = Vector3.right; // beam pointing straight up/down
                right.Normalize();
                Vector3 up = Vector3.Cross(right, tangent);

                float wave = distance * t * wavesPerMeter * 2f * Mathf.PI - Time.time * waveSpeed + strandPhase;
                float twist = Time.time * twistSpeed + s * 2f * Mathf.PI / strands;
                float amp = strandAmplitude * Mathf.Sin(Mathf.PI * t) * (Mathf.Sin(wave) + 0.35f * Mathf.Sin(wave * 2.3f));
                offsetBuffer[i] = curve[i] + (right * Mathf.Cos(twist + t * 4f) + up * Mathf.Sin(twist + t * 4f)) * amp
                                  + Random.insideUnitSphere * (jitter * Mathf.Sin(Mathf.PI * t));
            }
            strandLines[s].SetPositions(offsetBuffer);
        }
    }

    // Where the beam's last stretch (control -> centre) enters the held body; centre if it starts inside.
    Vector3 SurfacePoint(Vector3 from, Vector3 center)
    {
        var ray = new Ray(from, center - from);
        float best = Vector3.Distance(from, center);
        Vector3 point = center;
        foreach (Collider col in heldColliders)
            if (col != null && col.attachedRigidbody == lastHeld && col.Raycast(ray, out RaycastHit hit, best)) { best = hit.distance; point = hit.point; }
        return point;
    }

    void SetVisible(bool visible)
    {
        if (endEffect != null && endEffect.activeSelf != visible) endEffect.SetActive(visible);
        if (core == null || core.enabled == visible) return;
        halo.enabled = core.enabled = visible;
        foreach (var line in strandLines) line.enabled = visible;
    }
}
