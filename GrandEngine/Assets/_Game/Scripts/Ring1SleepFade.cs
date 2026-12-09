using UnityEngine;

namespace GrandEngine
{
    // PLAY-2 item 1 (director 12-09: "sleep is not working yet"; Lead call 12-09). Behind ring1_sleep_fx (1).
    //   Sleeping at the bunk (hold E, the one save) now shows: the screen is black at once and comes back over ring1_sleep_fade_s (1 s)
    //   with the line "Slept. The world is kept."; sleeping heals you to full; E must be let go before the next sleep; a raider
    //   alive gives the loud refusal "Not while they are out there". Passing the night and warmth stay open (not built).
    public class SleepFade : MonoBehaviour
    {
        public const string Line = "Slept. The world is kept.";
        // Coder 3 (12-09): the wake reason (WeatherSleep.LastWoke), plain words, no numbers
        public static string LineFor(WeatherSleep.Woke why) => why == WeatherSleep.Woke.Dawn ? "Dawn. The world is kept."
            : why == WeatherSleep.Woke.Raid || why == WeatherSleep.Woke.Warning ? "Something woke you. The world is kept."
            : why == WeatherSleep.Woke.FireOut ? "The fire is out. The world is kept." : Line;
        public static string LineNow(WeatherSleep.Woke why) => HudLean.On ? HudLean.SleepLine(why) : LineFor(why); // UI-TRIM-1 item 7
        public static string Shows = Line; // the line of the last sleep (tests / stills)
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
        static void OnSlept() { at = Time.unscaledTime; Shown++; Shows = LineNow(WeatherSleep.LastWoke); Telemetry.Log("sleep_fx", "why", WeatherSleep.LastWoke.ToString()); }

        // UI-TRIM-1 item 8: true while the black fade or the sleep line is on screen (the prompt band stays quiet then)
        public static bool Up { get { float t = Time.unscaledTime - at; return t >= 0f && t <= Mathf.Max(0.1f, Knobs.Get("ring1_sleep_fade_s", 1f)) + 2f; } }

        void OnGUI()
        {
            float fade = Mathf.Max(0.1f, Knobs.Get("ring1_sleep_fade_s", 1f)), t = Time.unscaledTime - at, lineS = fade + 2f;
            if (t < 0f || t > lineS) return;
            var old = GUI.color;
            if (t < fade) // Coder 3 (12-09): full black the moment the sleep lands (the night has already jumped), then back over the fade
            {
                float a = 1f - t / fade;
                GUI.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 1f, a));
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            }
            float s = Screen.height / 1080f;
            if (style == null) style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            style.fontSize = Mathf.RoundToInt(30f * s);
            float la = Mathf.Clamp01((lineS - t) / 0.6f);
            var r = new Rect(0, Screen.height * 0.42f, Screen.width, 60f * s);
            GUI.color = new Color(0f, 0f, 0f, la * 0.8f); GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), Shows, style);
            GUI.color = new Color(0.92f, 0.88f, 0.8f, la); GUI.Label(r, Shows, style);
            GUI.color = old;
        }
    }
}
