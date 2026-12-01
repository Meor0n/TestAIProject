using UnityEngine;

// Trigger volume: any Valuable that enters (thrown in, or riding in the cart) is sold and removed.
[RequireComponent(typeof(Collider))]
public class SellZone : MonoBehaviour
{
    [SerializeField] Wallet wallet;

    void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        Valuable v = rb != null ? rb.GetComponent<Valuable>() : null;
        // disabled = already sold: an object with several colliders fires this once per collider
        if (v == null || !v.enabled) return;
        v.enabled = false;
        wallet.Add(v.Price);
        Destroy(v.gameObject);
    }
}
