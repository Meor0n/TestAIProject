using UnityEngine;

// Screen-center crosshair: four bars with a gap and a dot, white with a dark outline. Hidden while input is blocked (menu open).
public class CrosshairHud : MonoBehaviour
{
    [SerializeField] PlayerInputReader input;
    [SerializeField] float gap = 7f;
    [SerializeField] float length = 12f;
    [SerializeField] float thickness = 4f;

    void OnGUI()
    {
        if (input != null && input.Blocked) return;
        Hud.Begin();
        Vector2 c = new(Hud.Width * 0.5f, Hud.Height * 0.5f);

        for (int pass = 0; pass < 2; pass++)
        {
            float o = pass == 0 ? 2f : 0f; // outline pass is 2 px bigger on every side
            Color color = pass == 0 ? new Color(Hud.Ink.r, Hud.Ink.g, Hud.Ink.b, 0.8f) : Color.white;
            float t = thickness + 2f * o, l = length + 2f * o, g = gap - o;
            Hud.Box(new Rect(c.x - t / 2, c.y - g - l, t, l), color, t / 2); // up
            Hud.Box(new Rect(c.x - t / 2, c.y + g, t, l), color, t / 2); // down
            Hud.Box(new Rect(c.x - g - l, c.y - t / 2, l, t), color, t / 2); // left
            Hud.Box(new Rect(c.x + g, c.y - t / 2, l, t), color, t / 2); // right
            Hud.Box(new Rect(c.x - t / 2, c.y - t / 2, t, t), color, t / 2); // dot
        }
    }
}
