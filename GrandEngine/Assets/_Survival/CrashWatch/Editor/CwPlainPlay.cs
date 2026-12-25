using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 item 1 (Lead 12-25, the director: "one proper combined world"): the plain Play button starts the sleeper world, not the old camp.
    // With the one world's scene open (Survival_Loop), pressing Play throws the same switches as the menu "GE > Play the sleeper world"
    // (Coder 5's SleeperStart.Set), for that Play only; nothing on disk changes. SleeperStart's own hook takes them off again after the Play.
    // NOT done in batch mode and NOT under -executeMethod: every gate and probe throws its own switches and stays as it was.
    // Off for one editor: the menu tick "GE > Plain Play starts the sleeper world".
    [InitializeOnLoad]
    public static class CwPlainPlay
    {
        const string Pref = "GE.CwPlainPlay.On", Menu = "GE/Plain Play starts the sleeper world", SleeperKey = "GE.SleeperStart.PlayOn"; // SleeperStart's own session key: its hook re-throws after the domain reload and takes the switches off after the Play
        public static bool On { get => EditorPrefs.GetBool(Pref, true); set => EditorPrefs.SetBool(Pref, value); }
        public static bool UnderAGate => Application.isBatchMode || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-executeMethod") >= 0;
        static CwPlainPlay() { EditorApplication.playModeStateChanged += Changed; ApplyHour(); /* also after the domain reload on Play */ }
        [MenuItem(Menu, priority = -99)] static void Toggle() { On = !On; Debug.Log($"PLAIN PLAY: the Play button {(On ? "starts the sleeper world" : "plays the scene as it is on disk (the old camp)")}"); }
        [MenuItem(Menu, true)] static bool ToggleShown() { UnityEditor.Menu.SetChecked(Menu, On); return true; }
        // ONE-WORLD-1 item 2 (Lead 12-25): the start hour as a switch. Ticked: the crash's own 20:00 wake, the first night at the hull. Not ticked: the noon start of the director's first play.
        // One editor's choice (EditorPrefs); the gates and probes set the hour themselves and are not touched. Noon stays the default until the night gate (cw34) has passed and the Lead says so.
        const string NightPref = "GE.CwPlainPlay.NoonStart", NightMenu = "GE/Sleeper world starts at noon (tests)"; // Lead 12-25: 20:00 is the default start; the tick is noon, for tests
        public static bool NoonStart { get => EditorPrefs.GetBool(NightPref, false); set => EditorPrefs.SetBool(NightPref, value); }
        static void ApplyHour() { if (!UnderAGate) CrashWatchRig.DayStartHour = NoonStart ? 12f : 0f; }
        [MenuItem(NightMenu, priority = -98)] static void ToggleNight() { NoonStart = !NoonStart; ApplyHour(); Debug.Log($"SLEEPER start: the next Play begins at {(NoonStart ? "noon (tests)" : "20:00, the first night at the crash")}"); }
        [MenuItem(NightMenu, true)] static bool ToggleNightShown() { UnityEditor.Menu.SetChecked(NightMenu, NoonStart); return true; }
        static void Changed(PlayModeStateChange st)
        {
            if (st == PlayModeStateChange.ExitingEditMode) ApplyHour();
            if (st != PlayModeStateChange.ExitingEditMode || !On || UnderAGate) return;
            if (EditorSceneManager.GetActiveScene().path != GE.Survival.Loop.EditorTools.SleeperStart.LoopScene) return;
            if (SessionState.GetBool(SleeperKey, false)) return; // the menu already did it
            SessionState.SetBool(SleeperKey, true); int n = GE.Survival.Loop.EditorTools.SleeperStart.Set(true, false);
            Debug.Log($"PLAIN PLAY: the Play button starts the sleeper world ({n} of {GE.Survival.Loop.EditorTools.SleeperStart.Switches.Length} switches on for this Play). Menu tick '{Menu}' turns this off");
        }
    }
}
