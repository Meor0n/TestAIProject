using System.Collections.Generic;
using UnityEngine;

// Reuses instances of a prefab instead of Instantiate/Destroy. Released objects are deactivated and parked;
// Get moves one into place before activating it, so OnEnable sees the new position.
// Pooled components reset their state in OnEnable/OnDisable.
public static class PrefabPool
{
    static readonly Dictionary<GameObject, Stack<GameObject>> free = new();  // prefab -> parked instances
    static readonly Dictionary<GameObject, GameObject> prefabOf = new();     // instance -> its prefab

    public static GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (free.TryGetValue(prefab, out Stack<GameObject> stack))
            while (stack.Count > 0)
            {
                GameObject parked = stack.Pop();
                if (parked == null) continue; // destroyed with its scene
                parked.transform.SetPositionAndRotation(position, rotation);
                parked.SetActive(true);
                return parked;
            }

        GameObject created = Object.Instantiate(prefab, position, rotation);
        prefabOf[created] = prefab;
        return created;
    }

    // Objects that did not come from the pool are destroyed.
    public static void Release(GameObject instance)
    {
        if (!prefabOf.TryGetValue(instance, out GameObject prefab))
        {
            Object.Destroy(instance);
            return;
        }
        instance.SetActive(false);
        if (!free.TryGetValue(prefab, out Stack<GameObject> stack)) free[prefab] = stack = new Stack<GameObject>();
        stack.Push(instance);
    }
}
