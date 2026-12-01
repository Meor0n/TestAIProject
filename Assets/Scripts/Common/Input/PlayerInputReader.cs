using UnityEngine;

// Single source of player input; gameplay components read from here instead of Input directly.
public class PlayerInputReader : MonoBehaviour
{
    // Set while a menu is open: gameplay input reads as idle.
    public bool Blocked { get; set; }

    public Vector2 Move => Blocked ? Vector2.zero : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    public Vector2 Look => Blocked ? Vector2.zero : new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
    public bool RunHeld => !Blocked && Input.GetKey(KeyCode.LeftShift);
    public bool JumpPressed => !Blocked && Input.GetKeyDown(KeyCode.Space);
    public bool GrabHeld => !Blocked && Input.GetMouseButton(0);
    public bool ShootPressed => !Blocked && Input.GetMouseButtonDown(1);
    public bool MenuPressed => Input.GetKeyDown(KeyCode.Tab);
}
