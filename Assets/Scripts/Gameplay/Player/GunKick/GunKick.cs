using UnityEngine;

// Pulls the gun model back while the grab button is held and eases it forward on release; punches on shot.
public class GunKick : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] Vector3 holdOffset = new Vector3(0f, 0f, -0.08f);
    [SerializeField] float holdPitch = -4f; // degrees, muzzle up
    [SerializeField] float shotPunch = 0.12f; // extra pull-back on shot, metres
    [SerializeField] float smoothing = 12f;

    Vector3 basePosition;
    Quaternion baseRotation;
    float hold, punch;

    void Awake()
    {
        basePosition = transform.localPosition;
        baseRotation = transform.localRotation;
    }

    void Update()
    {
        if (input.ShootPressed && input.GrabHeld) punch = 1f;
        hold = Mathf.Lerp(hold, input.GrabHeld ? 1f : 0f, smoothing * Time.deltaTime);
        punch = Mathf.Lerp(punch, 0f, smoothing * 0.5f * Time.deltaTime);

        transform.localPosition = basePosition + holdOffset * hold + Vector3.back * (shotPunch * punch);
        transform.localRotation = baseRotation * Quaternion.Euler(holdPitch * (hold + punch * 2f), 0f, 0f);
    }
}
