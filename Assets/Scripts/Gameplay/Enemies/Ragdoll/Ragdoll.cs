using UnityEngine;

// Switches the model between animation and physics. Bone bodies (built into the prefab) stay kinematic with
// colliders off while animated; Enable hands the bones to physics, StandUp blends the fallen pose back into the animation.
public class Ragdoll : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Rigidbody hips; // the root is moved under it on stand up
    [SerializeField] float maxPushSpeed = 8f; // the hit's impulse is measured off a kinematic body (≈2·m·v), far too much

    Rigidbody[] bones;
    Collider[] boneColliders;
    Transform[] pose;
    Vector3[] fromPos, toPos, restPos;
    Quaternion[] fromRot, toRot, restRot;
    Collider body;
    Rigidbody rb;
    float totalMass, blend = 1f, blendTime;

    public bool IsActive { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        body = GetComponent<Collider>();
        bones = animator.GetComponentsInChildren<Rigidbody>();
        boneColliders = animator.GetComponentsInChildren<Collider>(true);
        foreach (Rigidbody b in bones) totalMass += b.mass;
        // the chibi head and arms overlap the torso; joints only ignore their direct pairs
        for (int i = 0; i < boneColliders.Length; i++)
            for (int j = i + 1; j < boneColliders.Length; j++)
                Physics.IgnoreCollision(boneColliders[i], boneColliders[j]);

        pose = animator.GetComponentsInChildren<Transform>();
        fromPos = new Vector3[pose.Length];
        toPos = new Vector3[pose.Length];
        fromRot = new Quaternion[pose.Length];
        toRot = new Quaternion[pose.Length];
        restPos = new Vector3[pose.Length];
        restRot = new Quaternion[pose.Length];
        for (int i = 0; i < pose.Length; i++) { restPos[i] = pose[i].localPosition; restRot[i] = pose[i].localRotation; }
    }

    void OnEnable() => SetPhysics(false); // pooled reuse: back to animation

    public void Enable()
    {
        if (!IsActive) SetPhysics(true);
    }

    // The whole body takes the hit's momentum; the bone nearest the hit gets the same kick again so it spins and flails.
    public void Push(Vector3 point, Vector3 impulse)
    {
        Vector3 kick = Vector3.ClampMagnitude(impulse / totalMass, maxPushSpeed);
        Rigidbody nearest = null;
        float best = float.MaxValue;
        foreach (Rigidbody b in bones)
        {
            b.AddForce(kick, ForceMode.VelocityChange);
            float d = (b.worldCenterOfMass - point).sqrMagnitude;
            if (d < best) { best = d; nearest = b; }
        }
        if (nearest != null) nearest.AddForceAtPosition(kick, point, ForceMode.VelocityChange);
    }

    // Corpse cleanup: bones stop simulating and follow the root again.
    public void Freeze()
    {
        foreach (Rigidbody b in bones) b.isKinematic = true;
        foreach (Collider c in boneColliders) c.enabled = false;
    }

    // Moves the root under the lying body at standHeight and blends from the fallen pose into the animation over duration.
    public void StandUp(float duration, float standHeight)
    {
        for (int i = 0; i < pose.Length; i++) { fromPos[i] = pose[i].position; fromRot[i] = pose[i].rotation; }
        Vector3 under = new Vector3(hips.position.x, standHeight, hips.position.z);
        SetPhysics(false);
        rb.position = under;
        transform.position = under;
        blend = 0f;
        blendTime = duration;
    }

    void SetPhysics(bool on)
    {
        IsActive = on;
        blend = 1f;
        foreach (Rigidbody b in bones)
        {
            b.isKinematic = !on;
            // interpolating kinematic bones would pin them to their last physics pose instead of following the animation
            b.interpolation = on ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
        }
        foreach (Collider c in boneColliders) c.enabled = on;
        if (body != null) body.enabled = !on;
        if (!on) RestorePose();
        animator.enabled = !on;
    }

    // Clips don't key every bone's position (the free hips above all), so undo what physics or blending moved.
    void RestorePose()
    {
        for (int i = 0; i < pose.Length; i++) pose[i].SetLocalPositionAndRotation(restPos[i], restRot[i]);
    }

    // Before the Animator runs: start the blend target from the rest pose, not from last frame's blended one.
    void Update()
    {
        if (blend < 1f) RestorePose();
    }

    // After the Animator wrote this frame's pose: blend it with the fallen pose in world space.
    void LateUpdate()
    {
        if (blend >= 1f) return;
        blend = Mathf.Min(1f, blend + Time.deltaTime / blendTime);
        float t = Mathf.SmoothStep(0f, 1f, blend);
        // read every animated pose first: writing a parent moves its children
        for (int i = 0; i < pose.Length; i++) { toPos[i] = pose[i].position; toRot[i] = pose[i].rotation; }
        for (int i = 0; i < pose.Length; i++)
            pose[i].SetPositionAndRotation(Vector3.Lerp(fromPos[i], toPos[i], t), Quaternion.Slerp(fromRot[i], toRot[i], t));
    }
}
