using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Built
{
    // BUILD-READY-1: what the game needs only when it runs as a built game, outside the editor. In the editor this object is never made.
    //   - Full screen at the screen's own size. Started with -window: a window of 1600 x 900.
    //   - The quit key: hold Escape. A tap of Escape does what it does today (it frees the mouse, it closes the pack or the hammer's menu).
    // The keys are read here only; the quit itself goes through ONE call, Quit(player): with more players the game decides there who may end what.
    public sealed class BuiltGame : MonoBehaviour
    {
        // STAND-IN numbers: how long Escape is held before the line shows, and before the game ends (seconds)
        public const float ShowS = 0.4f;
        public const float QuitS = 1.5f;
        const int WindowW = 1600;
        const int WindowH = 900;

        static BuiltGame one;
        float heldS;
        bool quitting;
        GUIStyle line;

        static bool Has(string a) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), a) >= 0;

#if !UNITY_EDITOR
        // a restart runs the start-up methods again: the object lives through it, so a second one is never made
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            if (one || Application.isBatchMode) return;
            var g = new GameObject("Built game");
            DontDestroyOnLoad(g);
            one = g.AddComponent<BuiltGame>();
            // the timing runs set their own picture
            if (!Has("-lag")) Picture(Has("-window"));
        }
#endif

        static void Picture(bool window)
        {
            var d = Display.main;
            if (window) Screen.SetResolution(WindowW, WindowH, FullScreenMode.Windowed);
            else Screen.SetResolution(d.systemWidth, d.systemHeight, FullScreenMode.FullScreenWindow);
            Debug.Log($"BUILT picture: {(window ? $"a window, {WindowW} x {WindowH}" : $"full screen, {d.systemWidth} x {d.systemHeight}")}");
        }

        /// <summary>The one way out of the built game. player: who asks (0 = the one who plays on this PC)</summary>
        public static void Quit(int player)
        {
            if (!one || one.quitting) return;
            one.quitting = true;
            Debug.Log($"BUILT quit: player {player} held Escape");
            Application.Quit();
        }

        void Update()
        {
            var kb = Keyboard.current;
            bool down = kb != null && kb.escapeKey.isPressed && Application.isFocused;
            // real time: the question at the start holds the game's own time
            heldS = down ? heldS + Mathf.Min(Time.unscaledDeltaTime, 0.1f) : 0f;
            if (heldS >= QuitS) Quit(0);
        }

        void OnGUI()
        {
            if (heldS < ShowS || Event.current.type != EventType.Repaint) return;
            if (line == null)
            {
                line = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
                line.normal.textColor = new Color(0.9f, 0.9f, 0.88f);
            }
            line.fontSize = Mathf.Max(16, Screen.height / 40);
            GUI.depth = -2000;
            float w = line.fontSize * 18f;
            float h = line.fontSize * 2.6f;
            var r = new Rect((Screen.width - w) * 0.5f, Screen.height * 0.42f, w, h);
            Fill(r, new Color(0.03f, 0.04f, 0.05f, 0.85f));
            GUI.Label(r, quitting ? "Closing the game" : "Keep holding Esc to close the game", line);
            float share = Mathf.Clamp01((heldS - ShowS) / (QuitS - ShowS));
            Fill(new Rect(r.x, r.yMax - 4f, w * share, 4f), new Color(0.9f, 0.9f, 0.88f, 1f));
        }
        static void Fill(Rect r, Color c)
        {
            var was = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = was;
        }
    }
}
