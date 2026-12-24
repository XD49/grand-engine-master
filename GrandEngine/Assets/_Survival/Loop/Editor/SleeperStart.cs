using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // SLEEPER-1 (Lead 12-24, the director: "We need to prove sleeper is fun first"): ONE start for the director.
    //   Menu:          GE > Play the sleeper world        (the top line of the GE menu)
    //   Command line:  Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.Loop.EditorTools.SleeperStart.Play
    // It opens the one world (Survival_Loop) and plays it with every switch the sleeper play needs on, for THIS Play only:
    // no asset on disk changes, so the scene is as before for everyone else and for any other Play.
    // The switches are named here, by type and field, and thrown by name: a switch whose code is not on this branch yet
    // (the Watcher's light, the gaze) is reported as "not on this branch" and comes on by itself once that code is merged.
    public static class SleeperStart
    {
        public const string LoopScene = "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity"; const string PlayKey = "GE.SleeperStart.PlayOn";
        // what it is for the director, the type, its static switch
        public static readonly (string what, string type, string field)[] Switches =
        {
            ("the one player (new body, crouch, climbs)", "GE.Survival.Loop.WorldPlayer", "PlayOn"),
            ("the crash site and the Watcher", "GE.Survival.CrashWatch.CrashWatchRig", "PlayOn"),
            ("the Watcher's light on him", "GE.Survival.WatchBeam.WatchBeamRig", "ForceOn"),
            ("the Watcher's gaze (found, locked, lost)", "GE.Survival.WatchGaze.GazeRig", "ForceOn"),
            ("the placeholder things on the ground (BEAT-PLACE-1)", "GE.Survival.Beat.BeatRig", "PlayOn"),
        };
        static Type Find(string full) { foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType(full, false); if (t != null) return t; } return null; }
        /// <summary>Throws every switch; returns how many are on this branch</summary>
        public static int Set(bool on, bool say = true)
        {
            int n = 0; var sb = new System.Text.StringBuilder();
            foreach (var (what, type, field) in Switches)
            {
                var f = Find(type)?.GetField(field, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (f == null || f.FieldType != typeof(bool)) { sb.Append($"\n   NOT ON THIS BRANCH: {what} ({type}.{field})"); continue; }
                f.SetValue(null, on); n++; sb.Append($"\n   {(on ? "on" : "off")}: {what}");
            }
            if (say) Debug.Log($"SLEEPER start: {n} of {Switches.Length} switches {(on ? "on for this Play" : "off again")}{sb}");
            return n;
        }

        [MenuItem("GE/Play the sleeper world", priority = -100)]
        public static void Play()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("SLEEPER start: stop Play first, then pick the menu again"); return; }
            if (EditorSceneManager.GetActiveScene().path != LoopScene)
            {
                if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                EditorSceneManager.OpenScene(LoopScene);
            }
            SessionState.SetBool(PlayKey, true); Set(true); EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void HookPlay()
        {
            if (SessionState.GetBool(PlayKey, false) && EditorApplication.isPlayingOrWillChangePlaymode) Set(true, false); // a domain reload on Play
            EditorApplication.playModeStateChanged += st => { if (st == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(PlayKey, false)) { Set(false); SessionState.SetBool(PlayKey, false); } };
        }
    }
}
