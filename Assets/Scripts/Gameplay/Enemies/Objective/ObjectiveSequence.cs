using UnityEngine;

// The first objective that still exists. Objectives with Health are destroyed at zero HP,
// so when the gate falls the next one (the flag) becomes Current automatically.
public class ObjectiveSequence : MonoBehaviour
{
    [SerializeField] Transform[] objectives;

    // Spawned enemies get the scene objectives from their spawner.
    public void SetObjectives(Transform[] value) => objectives = value;

    public Transform Current
    {
        get
        {
            foreach (Transform t in objectives)
                if (t != null) return t;
            return null;
        }
    }
}
