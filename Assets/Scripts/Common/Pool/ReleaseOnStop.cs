using UnityEngine;

// Returns a pooled one-shot effect to PrefabPool when its particle system finishes (main.stopAction = Callback).
[RequireComponent(typeof(ParticleSystem))]
public class ReleaseOnStop : MonoBehaviour
{
    void OnParticleSystemStopped() => PrefabPool.Release(gameObject);
}
