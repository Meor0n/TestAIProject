using UnityEngine;

// Tab toggles the upgrade shop: frees the cursor, blocks gameplay input, one buy button per upgrade.
// shortcut: IMGUI (OnGUI) has no styling, move to uGUI / UI Toolkit when the game needs a real look.
public class UpgradeMenu : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] Wallet wallet;
    [SerializeField] StatUpgrade[] upgrades;
    [SerializeField] float uiScale = 1.5f;

    bool open;

    void Update()
    {
        if (!input.MenuPressed) return;
        open = !open;
        input.Blocked = open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
    }

    void OnGUI()
    {
        GUI.matrix = Matrix4x4.Scale(Vector3.one * uiScale);
        GUI.Label(new Rect(10, 10, 300, 25), $"Coins: {wallet.Coins}    [Tab] Upgrades");
        if (!open) return;

        GUILayout.BeginArea(new Rect(10, 40, 320, 20 + upgrades.Length * 25), GUI.skin.box);
        foreach (StatUpgrade u in upgrades)
        {
            string label = u.IsMaxed
                ? $"{u.Title}  Lv {u.Level}/{u.MaxLevel}  (MAX)"
                : $"{u.Title}  Lv {u.Level}/{u.MaxLevel}  —  {u.NextCost} coins";
            GUI.enabled = !u.IsMaxed && wallet.Coins >= u.NextCost;
            if (GUILayout.Button(label)) u.TryBuy();
        }
        GUI.enabled = true;
        GUILayout.EndArea();
    }
}
