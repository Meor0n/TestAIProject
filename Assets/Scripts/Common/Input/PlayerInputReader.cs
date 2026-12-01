using UnityEngine;

// Single source of player input; gameplay components read from here instead of Input directly.
public class PlayerInputReader : MonoBehaviour
{
    public Vector2 Move => new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    public Vector2 Look => new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
    public bool RunHeld => Input.GetKey(KeyCode.LeftShift);
    public bool JumpPressed => Input.GetKeyDown(KeyCode.Space);
    public bool GrabHeld => Input.GetMouseButton(0);
    public bool ShootPressed => Input.GetMouseButtonDown(1);
}
