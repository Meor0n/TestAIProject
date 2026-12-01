using System.Collections;
using UnityEngine;

// Sinks the corpse into the ground, then returns it to the pool.
public class CorpseSink : MonoBehaviour
{
    [SerializeField] float maxDelay = 1f; // random start so corpses don't sink in sync
    [SerializeField] float depth = 2f;
    [SerializeField] float duration = 3f;
    [SerializeField] GameObject vfx;      // pooled one-shot, same dirt burst GroundEmerge uses
    [SerializeField] Transform vfxPoint;  // body (Hips): the root can be far from where the ragdoll lies
    [SerializeField] float vfxInterval = 0.5f; // = VFX_ZombieEmerge emission length

    public void Sink() => StartCoroutine(SinkRoutine());

    IEnumerator SinkRoutine()
    {
        yield return new WaitForSeconds(Random.Range(0f, maxDelay));
        if (TryGetComponent(out Ragdoll ragdoll)) ragdoll.Freeze(); // bones must follow the root down
        Vector3 vfxPos = (vfxPoint ? vfxPoint : transform).position;
        vfxPos.y = 0f; // shortcut: flat ground at y 0, raycast if terrain gets height
        Vector3 from = transform.position;
        float nextVfx = 0f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            // the dirt burst emits only briefly, so re-trigger it to keep the ground boiling for the whole sink
            if (vfx != null && t * duration >= nextVfx)
            {
                PrefabPool.Get(vfx, vfxPos, Quaternion.identity);
                nextVfx += vfxInterval;
            }
            transform.position = from + Vector3.down * (depth * t);
            yield return null;
        }
        PrefabPool.Release(gameObject);
    }
}
