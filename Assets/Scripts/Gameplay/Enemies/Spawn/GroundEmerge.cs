using System.Collections;
using UnityEngine;

// Every (re)spawn crawls out of the ground: starts below it in the Crawl pose and rises while crossfading into Idle.
// AI and the body collider stay off until it is up, so it can't act or be hit mid-rise. Optional dirt effect at ground level.
public class GroundEmerge : MonoBehaviour
{
    static readonly int Crawl = Animator.StringToHash("Crawl");
    static readonly int Idle = Animator.StringToHash("Idle");

    [SerializeField] Behaviour[] disableWhileEmerging;
    [SerializeField] float depth = 1f;
    [SerializeField] float duration = 1.5f;
    [SerializeField] GameObject vfx; // pooled one-shot, spawned where the body breaks the ground

    Animator animator;
    Collider body;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        body = GetComponent<Collider>();
    }

    // Runs after the other components' OnEnable (it is last on the prefab), so they've already reset.
    void OnEnable() => StartCoroutine(Emerge());

    IEnumerator Emerge()
    {
        SetAwake(false);
        Vector3 up = transform.position;
        Vector3 from = up + Vector3.down * depth;
        if (vfx != null) PrefabPool.Get(vfx, GroundBelow(up), Quaternion.identity);
        transform.position = from + Vector3.down * 2f; // fully hidden until the child Animator is running
        yield return null;

        animator.Play(Crawl, 0, 0f);
        animator.Update(0f);
        animator.CrossFadeInFixedTime(Idle, duration);
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            transform.position = Vector3.Lerp(from, up, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.position = up;
        SetAwake(true);
    }

    // Own colliders are off right now, so the ray only finds the ground.
    static Vector3 GroundBelow(Vector3 p) =>
        Physics.Raycast(p, Vector3.down, out RaycastHit hit, 5f, ~0, QueryTriggerInteraction.Ignore) ? hit.point : p + Vector3.down;

    void SetAwake(bool on)
    {
        foreach (Behaviour b in disableWhileEmerging) b.enabled = on;
        if (body != null) body.enabled = on;
    }
}
