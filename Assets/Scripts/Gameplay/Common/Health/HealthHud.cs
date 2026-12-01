using UnityEngine;

// Screen label with the player's hit points (a world-space HealthBar is invisible from first person).
// shortcut: IMGUI like UpgradeMenu, move to uGUI / UI Toolkit together with it.
public class HealthHud : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] float uiScale = 1.5f;

    void OnGUI()
    {
        if (health == null) return;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * uiScale);
        GUI.Label(new Rect(10, 35, 300, 25), $"HP: {Mathf.CeilToInt(health.Current)}");
    }
}
