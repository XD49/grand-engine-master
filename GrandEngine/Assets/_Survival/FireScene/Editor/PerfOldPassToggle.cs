using GE.Survival.Fire;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // PERF S1 A/B by hand: a checked menu item that runs the wood fire on the old all-pairs pass (WoodFire.OldPass) in Play,
    // to compare with the new grid. Kept across sessions (EditorPrefs); applied to every WoodFire the rig makes (Setup makes a new one).
    // Left alone while the STRESS gate runs (its SHORT mode sets the pass itself, leg by leg).
    [InitializeOnLoad]
    public static class PerfOldPassToggle
    {
        const string Menu = "Survival/PERF: wood fire on the OLD pass (A/B)", Key = "GE.Survival.PerfOldPass";
        static double next;
        static PerfOldPassToggle() { EditorApplication.update += Apply; }

        public static bool On { get => EditorPrefs.GetBool(Key, false); set => EditorPrefs.SetBool(Key, value); }

        [MenuItem(Menu)] static void Toggle() { On = !On; Debug.Log($"PERF: wood fire on the {(On ? "OLD all-pairs pass" : "GRID")} (takes effect in Play)"); next = 0; }
        [MenuItem(Menu, true)] static bool ToggleCheck() { UnityEditor.Menu.SetChecked(Menu, On); return true; }

        static void Apply()
        {
            if (!EditorApplication.isPlaying || StressGate.Busy || EditorApplication.timeSinceStartup < next) return;
            next = EditorApplication.timeSinceStartup + 0.25;
            bool on = On;
            foreach (var rig in Object.FindObjectsByType<WoodFireRig>(FindObjectsSortMode.None)) if (rig.W != null && rig.W.OldPass != on) rig.W.OldPass = on;
        }
    }
}
