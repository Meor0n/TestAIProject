using UnityEngine;

// Top-right panel: coin icon and the wallet balance.
public class WalletHud : MonoBehaviour
{
    [SerializeField] Wallet wallet;

    GUIStyle style;

    void OnGUI()
    {
        if (wallet == null) return;
        Hud.Begin();
        style ??= Hud.Style(38, TextAnchor.MiddleRight);

        Rect panel = new(Hud.Width - 24 - 240, 24, 240, 76);
        Hud.Panel(panel);
        Hud.Coin(new Rect(panel.x + 12, panel.y + 12, 52, 52));
        Hud.Text(new Rect(panel.x + 70, panel.y, panel.width - 90, panel.height), wallet.Coins.ToString(), style,
            new Color(1f, 0.9f, 0.55f), Hud.Ink, 2.5f);
    }
}
