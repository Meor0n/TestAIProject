using UnityEngine;
using UnityEngine.SceneManagement;

// Lose screen: when any watched Health dies (player, flag) pauses the game, frees the cursor
// and shows a Hud panel with Restart (reload scene) and Quit.
public class GameOver : MonoBehaviour
{
    [SerializeField] Health[] loseOnDeath;
    [SerializeField] PlayerInputReader input;
    [SerializeField] Behaviour[] disableOnLose; // e.g. UpgradeMenu, so Tab can't relock the cursor

    static readonly Color Red = new(0.9f, 0.2f, 0.22f);
    static readonly Color Green = new(0.25f, 0.78f, 0.3f);
    static readonly Color Grey = new(0.35f, 0.37f, 0.48f);

    bool lost;
    string reason;
    GUIStyle header, text, button, invisible;

    void Awake()
    {
        foreach (Health h in loseOnDeath)
            h.Died += dead => Lose(dead.CompareTag("Player") ? "YOU DIED" : "THE FLAG IS DESTROYED");
    }

    void Lose(string why)
    {
        if (lost) return;
        lost = true;
        reason = why;
        Time.timeScale = 0f;
        if (input != null) input.Blocked = true;
        foreach (Behaviour b in disableOnLose) if (b != null) b.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnGUI()
    {
        if (!lost) return;
        Hud.Begin();
        if (header == null)
        {
            header = Hud.Style(44);
            text = Hud.Style(30);
            button = Hud.Style(30);
            invisible = new GUIStyle();
        }

        Hud.Box(new Rect(0, 0, Hud.Width, Hud.Height), new Color(0f, 0f, 0f, 0.6f), 0f);

        Rect panel = new((Hud.Width - 640f) * 0.5f, 340, 640, 300);
        Hud.Panel(panel);

        Rect title = new(panel.center.x - 200, panel.y - 36, 400, 72);
        Hud.Box(title, Hud.Ink, 36f);
        Hud.Box(Hud.Inset(title, 4f), Red, 32f);
        Hud.Text(title, "GAME OVER", header, Color.white, Hud.Ink, 3f);

        Hud.Text(new Rect(panel.x, panel.y + 60, panel.width, 60), reason, text, Color.white, Hud.Ink, 2f);

        if (Button(new Rect(panel.x + 50, panel.yMax - 120, 250, 84), "RESTART", Green))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (Button(new Rect(panel.xMax - 300, panel.yMax - 120, 250, 84), "QUIT", Grey))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    // Same pill look as the upgrade shop's buy button.
    bool Button(Rect r, string label, Color fill)
    {
        if (r.Contains(Event.current.mousePosition)) fill = Color.Lerp(fill, Color.white, 0.2f);
        Hud.Box(r, Hud.Ink, 34f);
        Rect body = Hud.Inset(r, 4f);
        Hud.Box(body, fill, 30f);
        Hud.Box(new Rect(body.x + 14, body.y + 4, body.width - 28, body.height * 0.35f), new Color(1f, 1f, 1f, 0.22f), 8f);
        Hud.Text(r, label, button, Color.white, Hud.Ink, 2f);
        return GUI.Button(r, GUIContent.none, invisible);
    }
}
