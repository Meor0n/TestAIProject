using System.Collections;
using UnityEngine;

// A hit stronger than knockdownForce drops the body into ragdoll; after downTime it stands back up, blending
// the fallen pose into the animation. Death drops it for good, and the killing hit still pushes the corpse.
[RequireComponent(typeof(Ragdoll), typeof(ImpactSensor), typeof(Health))]
public class Knockdown : MonoBehaviour
{
    [SerializeField] float knockdownForce = 2500f;
    [SerializeField] float downTime = 3f;
    [SerializeField] float getUpTime = 0.6f;

    Ragdoll ragdoll;
    Health health;
    float standHeight;
    bool down;

    public bool IsDown => down;

    void Awake()
    {
        ragdoll = GetComponent<Ragdoll>();
        health = GetComponent<Health>();
        GetComponent<ImpactSensor>().Hit += OnHit;
        health.Died += _ => { StopAllCoroutines(); Fall(); };
    }

    void OnEnable()
    {
        standHeight = transform.position.y; // shortcut: assumes flat ground, raycast down if terrain gets uneven
        down = false;
    }

    void OnDisable() => StopAllCoroutines();

    void OnHit(Collision collision, float force)
    {
        if (!health.IsDead && force < knockdownForce) return;

        Fall();
        Vector3 point = collision.GetContact(0).point;
        Vector3 dir = Vector3.ProjectOnPlane(transform.position - point, Vector3.up).normalized;
        ragdoll.Push(point, dir * collision.impulse.magnitude);
        if (health.IsDead) return;
        StopAllCoroutines();
        StartCoroutine(GetUp());
    }

    void Fall()
    {
        down = true;
        ragdoll.Enable();
    }

    IEnumerator GetUp()
    {
        yield return new WaitForSeconds(downTime);
        ragdoll.StandUp(getUpTime, standHeight);
        yield return new WaitForSeconds(getUpTime);
        down = false;
    }
}
