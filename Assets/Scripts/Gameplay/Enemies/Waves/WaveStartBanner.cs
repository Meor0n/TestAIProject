using UnityEngine;

// Big "FIGHT!" that slams onto the screen when a wave starts, then fades out.
// Look: dark outer outline, cream inner outline, red→orange gradient fill (horizontal clipped bands).
public class WaveStartBanner : MonoBehaviour
{
    [SerializeField] WaveSpawner spawner;
    [SerializeField] string text = "FIGHT!";
    [SerializeField] float duration = 1.6f;
    [SerializeField] float slamTime = 0.2f;
    [SerializeField] float fadeTime = 0.4f;

    static readonly Color Dark = new(0.22f, 0.03f, 0.02f);
    static readonly Color Cream = new(1f, 0.94f, 0.76f);
    static readonly Color Top = new(0.78f, 0.02f, 0.02f);
    static readonly Color Bottom = new(1f, 0.6f, 0.08f);
    const int Bands = 12;

    GUIStyle style;
    int shownWave;
    float shownAt = float.NegativeInfinity;

    void Update()
    {
        if (spawner == null || spawner.CurrentWave == shownWave) return;
        shownWave = spawner.CurrentWave;
        shownAt = Time.time;
    }

    void OnGUI()
    {
        float t = Time.time - shownAt;
        if (t > duration) return;

        Hud.Begin();
        style ??= Hud.Style(190, TextAnchor.MiddleCenter, "Roboto-BlackItalic");

        float scale = 1f + 1.5f * Mathf.Pow(1f - Mathf.Clamp01(t / slamTime), 3f);
        Vector2 c = new(Hud.Width * 0.5f, Hud.Height * 0.3f);
        GUI.matrix *= Matrix4x4.Translate(c) * Matrix4x4.Scale(Vector3.one * scale) * Matrix4x4.Translate(-c);
        GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(t / 0.06f) * Mathf.Clamp01((duration - t) / fadeTime));

        Rect r = new(c.x - 600, c.y - 120, 1200, 240);
        Hud.Text(new Rect(r.x + 8, r.y + 10, r.width, r.height), text, style, Dark, Dark, 12f, 16); // drop shadow
        Hud.Text(r, text, style, Dark, Dark, 12f, 16);
        Hud.Text(r, text, style, Cream, Cream, 6f, 16);

        // Gradient fill: the glyphs span roughly the middle 70% of the rect.
        float y0 = r.y + r.height * 0.15f, h = r.height * 0.7f / Bands;
        for (int i = 0; i < Bands; i++)
        {
            float bandY = i == 0 ? r.y : y0 + i * h;
            float bandEnd = i == Bands - 1 ? r.yMax : y0 + (i + 1) * h; // first/last bands cover the rest
            GUI.BeginGroup(new Rect(r.x, bandY, r.width, bandEnd - bandY));
            style.normal.textColor = Color.Lerp(Top, Bottom, i / (Bands - 1f));
            GUI.Label(new Rect(0, r.y - bandY, r.width, r.height), text, style);
            GUI.EndGroup();
        }
        GUI.color = Color.white;
    }
}
