using UnityEngine;

// Top-center: "WAVE n / total" over a pill that counts down to the next wave (orange)
// or shows the zombies left while a wave runs (red).
public class WaveTimerHud : MonoBehaviour
{
    [SerializeField] WaveSpawner spawner;

    static readonly Color Orange = new(1f, 0.5f, 0.12f);
    static readonly Color Red = new(0.86f, 0.14f, 0.16f);

    GUIStyle small, big;

    void OnGUI()
    {
        if (spawner == null) return;
        bool fighting = spawner.InWave;
        float time = spawner.TimeToNextWave;
        if (!fighting && !(spawner.HasNextWave && time > 0f)) return;

        Hud.Begin();
        small ??= Hud.Style(28);
        big ??= Hud.Style(34);
        float cx = Hud.Width * 0.5f;

        int wave = fighting ? spawner.CurrentWave : spawner.CurrentWave + 1;
        Hud.Text(new Rect(cx - 200, 22, 400, 36), $"WAVE {wave} / {spawner.WaveCount}", small, Color.white, Hud.Ink, 2.5f);

        Rect pill = new(cx - 190, 62, 380, 68);
        Hud.Box(pill, Hud.Ink, 34f);
        Rect body = Hud.Inset(pill, 4f);
        Hud.Box(body, fighting ? Red : Orange, 30f);
        Hud.Box(new Rect(body.x + 16, body.y + 5, body.width - 32, body.height * 0.35f), new Color(1f, 1f, 1f, 0.25f), 10f);

        int s = Mathf.CeilToInt(time);
        string text = fighting ? $"ZOMBIES LEFT  {spawner.ZombiesLeft}" : $"NEXT WAVE  {s / 60}:{s % 60:00}";
        Hud.Text(pill, text, big, Color.white, Hud.Ink, 2.5f);
    }
}
