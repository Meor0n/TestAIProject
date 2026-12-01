using UnityEngine;

// Top of the screen: current wave out of total, plus a countdown while waiting for the next wave.
// shortcut: IMGUI like HealthHud / UpgradeMenu, move to uGUI / UI Toolkit together with them.
public class WaveTimerHud : MonoBehaviour
{
    [SerializeField] WaveSpawner spawner;
    [SerializeField] float uiScale = 1.5f;

    GUIStyle style;

    void OnGUI()
    {
        if (spawner == null) return;

        style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontStyle = FontStyle.Bold };
        GUI.matrix = Matrix4x4.Scale(Vector3.one * uiScale);
        float width = Screen.width / uiScale;

        float y = 10f;
        if (spawner.CurrentWave > 0)
        {
            GUI.Label(new Rect(0, y, width, 25), $"Wave {spawner.CurrentWave}/{spawner.WaveCount}", style);
            y += 25f;
        }

        float time = spawner.TimeToNextWave;
        if (spawner.HasNextWave && time > 0f)
            GUI.Label(new Rect(0, y, width, 25), $"Next wave in {Mathf.CeilToInt(time)}s", style);
    }
}
