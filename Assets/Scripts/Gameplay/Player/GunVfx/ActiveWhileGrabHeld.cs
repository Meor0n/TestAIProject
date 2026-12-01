using UnityEngine;

// Keeps the target object active only while the grab button is held (e.g. gun muzzle VFX).
public class ActiveWhileGrabHeld : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] GameObject target;

    void Update()
    {
        if (target.activeSelf != input.GrabHeld) target.SetActive(input.GrabHeld);
    }
}
