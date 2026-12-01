using UnityEngine;

// Caps the speed the GravityGun gives this body on shot or throw, so a light object can still be easy to carry.
public class LaunchSpeedLimit : MonoBehaviour
{
    [SerializeField] float maxSpeed = 5f;

    public float MaxSpeed => maxSpeed;
}
