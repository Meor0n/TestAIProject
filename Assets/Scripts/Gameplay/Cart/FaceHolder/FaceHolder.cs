using UnityEngine;

// While held by the GravityGun, turns around Y so the chosen local side faces the holder.
[RequireComponent(typeof(Rigidbody))]
public class FaceHolder : MonoBehaviour
{
    [SerializeField] Vector3 localSide = Vector3.left; // this side ends up facing the player
    [SerializeField] float turnRate = 8f; // turn speed (rad/s) per radian of error

    Rigidbody body;

    void Awake() => body = GetComponent<Rigidbody>();

    // Called every physics step by the holder.
    public void FaceToward(Vector3 holder)
    {
        Vector3 side = transform.TransformDirection(localSide);
        Vector3 toHolder = holder - body.position;
        side.y = 0f;
        toHolder.y = 0f;
        float error = Vector3.SignedAngle(side, toHolder, Vector3.up) * Mathf.Deg2Rad;
        body.angularVelocity = new Vector3(0f, error * turnRate, 0f);
    }
}
