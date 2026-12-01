using UnityEngine;

// While the gravity gun holds a SpinCharge body, counts the circles the aim draws in the air
// (either direction) and charges the body after `turns` full circles.
public class SpinGesture : MonoBehaviour
{
    [SerializeField] GravityGun gun;
    [SerializeField] Transform aim; // usually the camera
    [SerializeField] float turns = 2f;
    [SerializeField] float centerFollow = 3f; // 1/s: how fast the circle centre trails the aim
    [SerializeField] float minRadius = 2f; // degrees: smaller wobbles are not circling
    [SerializeField] float idleReset = 0.5f; // s without circling drops the count

    SpinCharge target;
    Vector3 center, lastOffset;
    float angle, idle;

    void Update()
    {
        Rigidbody held = gun.Held;
        SpinCharge charge = held != null && held.TryGetComponent(out SpinCharge c) && !c.Charged ? c : null;
        if (charge != target) { target = charge; center = aim.forward; lastOffset = Vector3.zero; angle = idle = 0f; }
        if (target == null) return;

        // the aim circles around a lagging centre: the offset from it sweeps the angle
        Vector3 dir = aim.forward;
        center = Vector3.Slerp(center, dir, 1f - Mathf.Exp(-centerFollow * Time.deltaTime));
        Vector3 offset = Vector3.ProjectOnPlane(dir, center);
        if (offset.magnitude < Mathf.Sin(minRadius * Mathf.Deg2Rad))
        {
            lastOffset = Vector3.zero; // restart the sweep, so a back-and-forth swipe can't jump 180°
            idle += Time.deltaTime;
            if (idle > idleReset) angle = 0f;
            return;
        }
        idle = 0f;
        if (lastOffset != Vector3.zero) angle += Vector3.SignedAngle(lastOffset, offset, center);
        lastOffset = offset;

        if (Mathf.Abs(angle) >= turns * 360f) target.Charge();
    }
}
