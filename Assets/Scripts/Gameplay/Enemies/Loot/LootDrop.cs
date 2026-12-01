using UnityEngine;

// On death spawns a loot prefab at the body (Hips if set: the root stays where the ragdoll fell from).
[RequireComponent(typeof(Health))]
public class LootDrop : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] Transform dropPoint;
    [SerializeField, Range(0f, 1f)] float chance = 1f;
    [SerializeField] float minHeight = 0.5f;

    void Awake() => GetComponent<Health>().Died += _ => Drop();

    void Drop()
    {
        if (prefab == null || Random.value > chance) return;
        Vector3 pos = (dropPoint ? dropPoint : transform).position + Vector3.up * 0.5f;
        // shortcut: assumes flat ground at y 0 (a zombie killed while emerging is still underground), raycast if terrain gets height
        pos.y = Mathf.Max(pos.y, minHeight);
        Instantiate(prefab, pos, Random.rotation);
    }
}
