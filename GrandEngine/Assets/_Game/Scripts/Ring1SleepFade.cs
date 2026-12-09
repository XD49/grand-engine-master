using UnityEngine;

namespace GrandEngine
{
    // PLAY-2 item 1 (director 12-09: "sleep is not working yet"; Lead call 12-09). Behind ring1_sleep_fx (1).
    //   Sleeping at the bunk (hold E, the one save) now shows: the screen goes to black and back over ring1_sleep_fade_s (1 s)
    //   with the line "Slept. The world is kept."; sleeping heals you to full; E must be let go before the next sleep; a raider
    //   alive gives the loud refusal "Not while they are out there". Passing the night and warmth stay open (not built).
    public class SleepFade : MonoBehaviour
    {
        public const string Line = "Slept. The world is kept.";
        static float at = -99f;
        public static int Shown; // tests / stills
        GUIStyle style;

        public static SleepFade Make(Transform parent)
        {
            var g = new GameObject("SleepFade"); g.transform.SetParent(parent, false);
            return g.AddComponent<SleepFade>();
        }
        void OnEnable() { Ring1Save.Slept += OnSlept; }
        void OnDisable() { Ring1Save.Slept -= OnSlept; }
        static void OnSlept() { at = Time.unscaledTime; Shown++; Telemetry.Log("sleep_fx"); }

        void OnGUI()
        {
            float fade = Mathf.Max(0.1f, Knobs.Get("ring1_sleep_fade_s", 1f)), t = Time.unscaledTime - at, lineS = fade + 2f;
            if (t < 0f || t > lineS) return;
            var old = GUI.color;
            if (t < fade) // to black at the middle, back by the end
            {
                float a = 1f - Mathf.Abs(t / fade * 2f - 1f);
                GUI.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 1f, a));
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            }
            float s = Screen.height / 1080f;
            if (style == null) style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            style.fontSize = Mathf.RoundToInt(30f * s);
            float la = t < fade * 0.5f ? 0f : Mathf.Clamp01((lineS - t) / 0.6f);
            var r = new Rect(0, Screen.height * 0.42f, Screen.width, 60f * s);
            GUI.color = new Color(0f, 0f, 0f, la * 0.8f); GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), Line, style);
            GUI.color = new Color(0.92f, 0.88f, 0.8f, la); GUI.Label(r, Line, style);
            GUI.color = old;
        }
    }
}
