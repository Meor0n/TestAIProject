using UnityEngine;

// Tab toggles the upgrade shop: frees the cursor, blocks gameplay input, one row per upgrade
// (title, level pips, buy button with cost / MAX). Drawn with Hud like the rest of the HUD.
public class UpgradeMenu : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] Wallet wallet;
    [SerializeField] StatUpgrade[] upgrades;

    static readonly Color Orange = new(1f, 0.5f, 0.12f);
    static readonly Color Green = new(0.25f, 0.78f, 0.3f);
    static readonly Color Grey = new(0.35f, 0.37f, 0.48f);
    static readonly Color RowFill = new(0.07f, 0.08f, 0.18f, 0.75f);
    static readonly Color PipOn = new(1f, 0.75f, 0.15f);
    static readonly Color PipOff = new(0.22f, 0.25f, 0.42f);

    bool open;
    GUIStyle hint, closeHint, header, rowTitle, button, invisible;

    void Update()
    {
        if (!input.MenuPressed) return;
        open = !open;
        input.Blocked = open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
    }

    void OnGUI()
    {
        Hud.Begin();
        if (hint == null)
        {
            hint = Hud.Style(22, TextAnchor.MiddleRight);
            closeHint = Hud.Style(22);
            header = Hud.Style(40);
            rowTitle = Hud.Style(30, TextAnchor.MiddleLeft);
            button = Hud.Style(28);
            invisible = new GUIStyle();
        }
        Hud.Text(new Rect(Hud.Width - 264, 106, 230, 30), "[Tab] Upgrades", hint, Color.white, Hud.Ink, 2f);
        if (!open) return;

        Hud.Box(new Rect(0, 0, Hud.Width, Hud.Height), new Color(0f, 0f, 0f, 0.45f), 0f);

        const float rowH = 96f, width = 760f;
        Rect panel = new((Hud.Width - width) * 0.5f, 220, width, 60 + upgrades.Length * (rowH + 12) + 56);
        Hud.Panel(panel);

        Rect title = new(panel.center.x - 190, panel.y - 34, 380, 68);
        Hud.Box(title, Hud.Ink, 34f);
        Hud.Box(Hud.Inset(title, 4f), Orange, 30f);
        Hud.Text(title, "UPGRADES", header, Color.white, Hud.Ink, 3f);

        float y = panel.y + 60;
        foreach (StatUpgrade u in upgrades)
        {
            DrawRow(new Rect(panel.x + 24, y, panel.width - 48, rowH), u);
            y += rowH + 12;
        }

        Hud.Text(new Rect(panel.x, panel.yMax - 56, panel.width, 36), "[Tab] Close", closeHint, new Color(1f, 1f, 1f, 0.7f), Hud.Ink, 2f);
    }

    void DrawRow(Rect row, StatUpgrade u)
    {
        Hud.Box(row, RowFill, 16f);
        Hud.Text(new Rect(row.x + 24, row.y + 8, 320, 44), u.Title.ToUpper(), rowTitle, Color.white, Hud.Ink, 2f);

        for (int i = 0; i < u.MaxLevel; i++)
            Hud.Box(new Rect(row.x + 26 + i * 34, row.y + 58, 26, 18), i < u.Level ? PipOn : PipOff, 9f);

        Rect btn = new(row.xMax - 220, row.y + 16, 200, row.height - 32);
        bool affordable = !u.IsMaxed && wallet.Coins >= u.NextCost;
        bool hover = affordable && btn.Contains(Event.current.mousePosition);
        Color fill = u.IsMaxed ? Grey : affordable ? Green : Grey;
        if (hover) fill = Color.Lerp(fill, Color.white, 0.2f);

        Hud.Box(btn, Hud.Ink, 30f);
        Rect body = Hud.Inset(btn, 4f);
        Hud.Box(body, fill, 26f);
        Hud.Box(new Rect(body.x + 14, body.y + 4, body.width - 28, body.height * 0.35f), new Color(1f, 1f, 1f, 0.22f), 8f);

        if (u.IsMaxed)
            Hud.Text(btn, "MAX", button, Color.white, Hud.Ink, 2f);
        else
        {
            Hud.Coin(new Rect(btn.x + 26, btn.center.y - 18, 36, 36));
            Color costColor = affordable ? Color.white : new Color(1f, 0.55f, 0.55f);
            Hud.Text(new Rect(btn.x + 60, btn.y, btn.width - 70, btn.height), u.NextCost.ToString(), button, costColor, Hud.Ink, 2f);
        }

        if (GUI.Button(btn, GUIContent.none, invisible) && affordable) u.TryBuy();
    }
}
