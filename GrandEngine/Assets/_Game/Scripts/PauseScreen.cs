using UnityEngine;

namespace GrandEngine
{
    // Build A (roadmap M1-12): a plain pause screen, only in a Build A player (BuildStamp.IsBuild; the editor and bot runs never
    // see it). Esc with nothing else to close (no window, not at the lever, nothing in hand, no build mode) pauses: time stops,
    // the screen dims; Esc again resumes, Quit leaves. The build stamp sits small in its bottom-right corner, never on the HUD.
    public class PauseScreen : MonoBehaviour
    {
        public static bool On { get; private set; }
        static PauseScreen I;
        bool busy; float scaleWas = 1f; GUIStyle big, small, btn;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I || !BuildStamp.IsBuild) return; var go = new GameObject("PauseScreen"); DontDestroyOnLoad(go); I = go.AddComponent<PauseScreen>(); }

        // was anything using Esc at the end of last frame? (Esc closes a window / steps off the lever / empties the hand first)
        static bool Busy => Hud.WindowOpen || Hud.Typing || Engineer.Seated || RevScreen.On || (Builder.I && Builder.I.on) || Quick.HeldItem >= 0 || (Shift.I && Shift.I.Modal);

        void Update()
        {
            if (!Engineer.I) return;
            if (In.Down(K.Esc) && (On || !busy)) Set(!On);
        }
        void LateUpdate() { busy = Busy; }

        void Set(bool on)
        {
            On = on;
            if (on) { scaleWas = Time.timeScale > 0f ? Time.timeScale : 1f; Time.timeScale = 0f; }
            else Time.timeScale = scaleWas;
            Telemetry.Log(on ? "pause" : "resume");
        }

        void OnGUI()
        {
            if (!On) return;
            GUI.depth = -1000;
            float W = Screen.width, H = Screen.height, s = H / 1080f;
            if (big == null)
            {
                big = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                small = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
                btn = new GUIStyle(GUI.skin.button);
            }
            big.fontSize = Mathf.RoundToInt(56 * s); small.fontSize = Mathf.RoundToInt(24 * s); btn.fontSize = Mathf.RoundToInt(26 * s);
            GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(new Rect(0, H * 0.36f, W, 80 * s), "PAUSED", big);
            GUI.Label(new Rect(0, H * 0.36f + 84 * s, W, 36 * s), "Esc: back to the game", small);
            if (GUI.Button(new Rect(W / 2 - 110 * s, H * 0.36f + 150 * s, 220 * s, 52 * s), "Quit", btn)) { Telemetry.Log("quit", "from", "pause"); Application.Quit(); }
            // the build stamp, small, bottom right
            var st = new GUIStyle(small) { alignment = TextAnchor.LowerRight, fontSize = Mathf.RoundToInt(16 * s) };
            st.normal.textColor = new Color(1f, 1f, 1f, 0.55f);
            GUI.Label(new Rect(0, 0, W - 14 * s, H - 10 * s), BuildStamp.Text, st);
        }
    }
}
