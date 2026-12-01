using System.Collections;
using UnityEngine;

// A hit stronger than knockdownForce turns the kinematic body dynamic so it topples over,
// then after downTime it smoothly stands back up where it fell.
// Force is computed like ImpactDamage: impulse / dt = mass * acceleration of the hit.
[RequireComponent(typeof(Rigidbody))]
public class Knockdown : MonoBehaviour
{
    [SerializeField] float knockdownForce = 2500f;
    [SerializeField] float downTime = 3f;
    [SerializeField] float getUpTime = 0.6f;

    Rigidbody rb;
    float standHeight;
    bool down;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        standHeight = transform.position.y; // shortcut: assumes flat ground, raycast down if terrain gets uneven
    }

    void OnCollisionEnter(Collision collision)
    {
        if (down || collision.rigidbody == null) return;
        float force = collision.impulse.magnitude / Time.fixedDeltaTime;
        if (force < knockdownForce) return;

        down = true;
        rb.isKinematic = false;
        Vector3 point = collision.GetContact(0).point;
        Vector3 dir = Vector3.ProjectOnPlane(transform.position - point, Vector3.up).normalized;
        // push at the top of the body so it tips over instead of sliding
        Vector3 top = new Vector3(point.x, collision.GetContact(0).thisCollider.bounds.max.y, point.z);
        rb.AddForceAtPosition(dir * collision.impulse.magnitude, top, ForceMode.Impulse);
        StartCoroutine(GetUp());
    }

    IEnumerator GetUp()
    {
        yield return new WaitForSeconds(downTime);
        rb.isKinematic = true;

        Vector3 fromPos = transform.position;
        Quaternion fromRot = transform.rotation;
        Vector3 toPos = new Vector3(fromPos.x, standHeight, fromPos.z);
        Quaternion toRot = Quaternion.Euler(0f, fromRot.eulerAngles.y, 0f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / getUpTime)
        {
            rb.MovePosition(Vector3.Lerp(fromPos, toPos, t));
            rb.MoveRotation(Quaternion.Slerp(fromRot, toRot, t));
            yield return null;
        }
        rb.MovePosition(toPos);
        rb.MoveRotation(toRot);
        down = false;
    }
}
