using UnityEngine;

// Shared IMGUI drawing for the HUD: 1080p virtual canvas, rounded boxes, outlined text, heart and coin icons.
// shortcut: IMGUI, move to uGUI / UI Toolkit if the HUD needs animations or sprites from artists.
public static class Hud
{
    const float ReferenceHeight = 1080f;

    public static readonly Color Ink = new(0.07f, 0.06f, 0.14f);
    public static readonly Color PanelFill = new(0.11f, 0.13f, 0.27f, 0.88f);
    public static readonly Color PanelEdge = new(0.33f, 0.45f, 0.85f);

    static Font font;
    static Texture2D heart;

    public static float Width => Screen.width / Scale;
    public static float Height => ReferenceHeight;
    static float Scale => Screen.height / ReferenceHeight;

    // Call first in OnGUI: all HUD rects are in a 1080-high virtual screen.
    public static void Begin() => GUI.matrix = Matrix4x4.Scale(Vector3.one * Scale);

    public static GUIStyle Style(int size, TextAnchor anchor = TextAnchor.MiddleCenter, string fontName = "Roboto-Black")
    {
        if (font == null) font = Resources.Load<Font>("Fonts/Roboto-Black");
        Font f = fontName == "Roboto-Black" ? font : Resources.Load<Font>("Fonts/" + fontName);
        return new GUIStyle { font = f, fontSize = size, alignment = anchor, clipping = TextClipping.Overflow };
    }

    public static void Box(Rect r, Color color, float radius, float border = 0f) =>
        GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, border, radius);

    public static Rect Inset(Rect r, float d) => new(r.x + d, r.y + d, r.width - 2f * d, r.height - 2f * d);

    public static void Panel(Rect r)
    {
        Box(r, PanelEdge, 20f);
        Box(Inset(r, 3f), PanelFill, 17f);
    }

    // Text with an outline made of copies shifted around a circle.
    public static void Text(Rect r, string text, GUIStyle style, Color fill, Color outline, float width, int steps = 8)
    {
        if (width > 0f)
        {
            style.normal.textColor = outline;
            for (int i = 0; i < steps; i++)
            {
                float a = i * Mathf.PI * 2f / steps;
                GUI.Label(new Rect(r.x + Mathf.Cos(a) * width, r.y + Mathf.Sin(a) * width, r.width, r.height), text, style);
            }
        }
        style.normal.textColor = fill;
        GUI.Label(r, text, style);
    }

    public static void Heart(Rect r)
    {
        if (heart == null) heart = MakeHeart(128);
        GUI.DrawTexture(r, heart, ScaleMode.ScaleToFit, true, 0f, Ink, 0f, 0f);
        GUI.DrawTexture(Inset(r, r.width * 0.09f), heart, ScaleMode.ScaleToFit, true, 0f, new Color(0.95f, 0.18f, 0.25f), 0f, 0f);
        float s = r.width * 0.17f;
        Box(new Rect(r.x + r.width * 0.25f, r.y + r.height * 0.26f, s, s), new Color(1f, 1f, 1f, 0.7f), s * 0.5f);
    }

    public static void Coin(Rect r)
    {
        float h = r.width * 0.5f;
        Box(r, new Color(0.45f, 0.24f, 0.02f), h);
        Box(Inset(r, 3f), new Color(1f, 0.74f, 0.1f), h - 3f);
        Rect face = Inset(r, r.width * 0.2f);
        Box(face, new Color(1f, 0.86f, 0.32f), face.width * 0.5f);
        Box(face, new Color(0.85f, 0.52f, 0.04f), face.width * 0.5f, 2.5f);
        float s = r.width * 0.16f;
        Box(new Rect(r.x + r.width * 0.24f, r.y + r.height * 0.2f, s, s), new Color(1f, 1f, 1f, 0.8f), s * 0.5f);
    }

    // White heart from the implicit curve (x²+y²-1)³ - x²y³ ≤ 0, 4×4 supersampled for smooth edges.
    static Texture2D MakeHeart(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color32[size * size];
        for (int py = 0; py < size; py++)
        for (int px = 0; px < size; px++)
        {
            int hits = 0;
            for (int sy = 0; sy < 4; sy++)
            for (int sx = 0; sx < 4; sx++)
            {
                float x = ((px + (sx + 0.5f) / 4f) / size - 0.5f) * 2.5f;
                float y = ((py + (sy + 0.5f) / 4f) / size - 0.55f) * 2.5f;
                float a = x * x + y * y - 1f;
                if (a * a * a - x * x * y * y * y <= 0f) hits++;
            }
            pixels[py * size + px] = new Color32(255, 255, 255, (byte)(hits * 255 / 16));
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        return tex;
    }
}
