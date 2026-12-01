using UnityEngine;

// Spawns a hit effect at the contact point of hits strong enough to matter; bigger hits get a bigger burst.
// Particle systems in the prefab must use Hierarchy scaling.
[RequireComponent(typeof(ImpactSensor))]
public class ImpactVfx : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] float minForce = 300f; // same as ImpactDamage: no burst without damage
    [SerializeField] float fullSizeForce = 2500f; // knockdown threshold
    [SerializeField] Vector2 scaleRange = new(0.3f, 0.7f);
    [SerializeField] float towardCamera = 0.4f; // contact is on the surface: pull out so the body doesn't hide half the burst
    [SerializeField] float lifetime = 1f;

    void Awake() => GetComponent<ImpactSensor>().Hit += OnHit;

    void OnHit(Collision collision, float force)
    {
        if (force < minForce) return;
        float scale = Mathf.Lerp(scaleRange.x, scaleRange.y, Mathf.InverseLerp(minForce, fullSizeForce, force));
        Vector3 point = collision.GetContact(0).point;
        Camera cam = Camera.main;
        if (cam != null) point = Vector3.MoveTowards(point, cam.transform.position, towardCamera);
        GameObject vfx = Instantiate(prefab, point, Quaternion.identity);
        vfx.transform.localScale = Vector3.one * scale;
        Destroy(vfx, lifetime);
    }
}
