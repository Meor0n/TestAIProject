using UnityEngine;

// Bottom-left panel with a heart and the player's HP bar (a world-space HealthBar is invisible from first person).
// A white trail holds the lost chunk and shrinks after it, like the world-space bar.
public class HealthHud : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] float trailSpeed = 0.6f; // fraction of the bar per second

    GUIStyle style;
    float trail = 1f;

    void OnGUI()
    {
        if (health == null) return;
        Hud.Begin();
        style ??= Hud.Style(24);

        float hp = health.Normalized;
        if (Event.current.type == EventType.Repaint)
            trail = trail < hp ? hp : Mathf.MoveTowards(trail, hp, trailSpeed * Time.unscaledDeltaTime);

        Rect panel = new(24, Hud.Height - 24 - 76, 400, 76);
        Hud.Panel(panel);

        Rect bar = new(panel.x + 84, panel.y + 22, panel.width - 104, 32);
        Hud.Box(bar, Hud.Ink, 16f);
        Rect inner = Hud.Inset(bar, 4f);
        Hud.Box(new Rect(inner.x, inner.y, inner.width * trail, inner.height), new Color(1f, 1f, 1f, 0.85f), 12f);
        Hud.Box(new Rect(inner.x, inner.y, inner.width * hp, inner.height), new Color(0.93f, 0.2f, 0.27f), 12f);
        Hud.Box(new Rect(inner.x + 6, inner.y + 3, Mathf.Max(0f, inner.width * hp - 12), 6), new Color(1f, 1f, 1f, 0.3f), 3f);
        Hud.Text(bar, $"{Mathf.CeilToInt(health.Current)} / {Mathf.CeilToInt(health.Max)}", style, Color.white, Hud.Ink, 2f);

        Hud.Heart(new Rect(panel.x + 6, panel.y + 4, 74, 68));
    }
}
