using System;
using System.Collections;
using UnityEngine;

// Hits whatever the mover walks to (player, gate, flag) once it is within range in front of it: freezes for windUp so the
// player can dodge, then deals damage only if the target is still in range. One attack per windUp at most.
[RequireComponent(typeof(KinematicMover))]
public class MeleeAttack : MonoBehaviour
{
    [SerializeField] float range = 1.8f;
    [SerializeField] float angle = 45f; // full width of the frontal attack cone
    [SerializeField] float damage = 10f;
    [SerializeField] float windUp = 1f;
    [SerializeField] float swingTime = 0.38f; // Punch clip: fist lands this long after the swing starts

    public event Action AttackStarted; // the swing animation starts here, swingTime before the damage

    KinematicMover mover;
    Knockdown knockdown;
    bool attacking;

    void Awake()
    {
        mover = GetComponent<KinematicMover>();
        knockdown = GetComponent<Knockdown>();
    }

    // Disabled mid-swing (death): drop the swing so it never lands.
    void OnDisable()
    {
        StopAllCoroutines();
        attacking = false;
    }

    void Update()
    {
        if (!attacking && !IsDown() && InRange(mover.Target)) StartCoroutine(Attack(mover.Target));
    }

    IEnumerator Attack(Transform target)
    {
        attacking = true;
        mover.enabled = false;
        yield return new WaitForSeconds(windUp - swingTime);
        if (!IsDown()) AttackStarted?.Invoke();
        yield return new WaitForSeconds(swingTime);
        mover.enabled = true;
        attacking = false;

        if (IsDown() || !InRange(target)) yield break; // dodged, or knocked over mid-swing
        Health health = target.GetComponentInParent<Health>();
        if (health != null) health.TakeDamage(damage);
    }

    bool IsDown() => knockdown != null && knockdown.IsDown;

    // Nearest point of the target's collider (so wide gates count from their surface) must be within range
    // and inside the frontal cone of `angle` degrees.
    bool InRange(Transform target)
    {
        if (target == null) return false;
        Collider c = target.GetComponentInChildren<Collider>();
        Vector3 point = c != null ? c.ClosestPoint(transform.position) : target.position;
        Vector3 to = Vector3.ProjectOnPlane(point - transform.position, Vector3.up);
        if (to.magnitude > range) return false;
        return to.sqrMagnitude < 0.0001f || Vector3.Angle(transform.forward, to) <= angle * 0.5f; // point inside us: no direction, count as hit
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 left = Quaternion.Euler(0f, -angle * 0.5f, 0f) * transform.forward * range;
        Vector3 right = Quaternion.Euler(0f, angle * 0.5f, 0f) * transform.forward * range;
        Gizmos.DrawLine(transform.position, transform.position + left);
        Gizmos.DrawLine(transform.position, transform.position + right);
        Gizmos.DrawLine(transform.position + left, transform.position + right);
    }
}
