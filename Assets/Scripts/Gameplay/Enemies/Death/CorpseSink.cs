using System.Collections;
using UnityEngine;

// Sinks the corpse into the ground, then returns it to the pool.
public class CorpseSink : MonoBehaviour
{
    [SerializeField] float maxDelay = 1f; // random start so corpses don't sink in sync
    [SerializeField] float depth = 2f;
    [SerializeField] float duration = 3f;

    public void Sink() => StartCoroutine(SinkRoutine());

    IEnumerator SinkRoutine()
    {
        yield return new WaitForSeconds(Random.Range(0f, maxDelay));
        if (TryGetComponent(out Ragdoll ragdoll)) ragdoll.Freeze(); // bones must follow the root down
        Vector3 from = transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            transform.position = from + Vector3.down * (depth * t);
            yield return null;
        }
        PrefabPool.Release(gameObject);
    }
}
