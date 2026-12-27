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
            SessionState.SetBool(PlayKey, true); Set(true); View(); EditorApplication.EnterPlaymode();
        }
        // START-VIEW-1 (Coder 3, the Lead 12-27): the Lead's hand gate found the Game view left at a fixed size ("HUD1 1920x1080") by a gate, so the picture was a crop and the HUD fell off.
        //   The start sets the Game view to Free Aspect, scale 1x and Play Mode maximized, and says the picture's size once the Play is up. The Game view is the editor's own
        //   (no public way), so each step goes by name and says so if this Unity does not have it. A batch run has no Game view: nothing is set there.
        static void View()
        {
            var sb = new System.Text.StringBuilder(); const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            if (Application.isBatchMode)
            {   // no Game view in batch: nothing is set; only said: does this Unity have the names the windowed start goes by
                var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); var bp = t?.GetProperty("enterPlayModeBehavior", F); var zf = t?.GetField("m_ZoomArea", F);
                Debug.Log($"SLEEPER start: batch, no Game view: its size is not set. The names in this Unity: GameView {t != null}, selectedSizeIndex {t?.GetProperty("selectedSizeIndex", F)?.CanWrite == true}, enterPlayModeBehavior {bp?.CanWrite == true} (PlayMaximized {(bp != null && System.Enum.IsDefined(bp.PropertyType, "PlayMaximized"))}), maximizeOnPlay {t?.GetProperty("maximizeOnPlay", F)?.CanWrite == true}, m_ZoomArea {zf != null} (m_Scale {zf?.FieldType.GetField("m_Scale", F) != null})");
                return;
            }
            try
            {
                var gt = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); var gv = gt != null ? EditorWindow.GetWindow(gt, false, null, true) : null;
                if (gv == null) { Debug.LogWarning("SLEEPER start: no Game view found; its size is NOT set (pick Free Aspect and Maximized by hand)"); return; }
                var size = gt.GetProperty("selectedSizeIndex", F);
                if (size != null && size.CanWrite) { int was = (int)size.GetValue(gv); size.SetValue(gv, 0); sb.Append($"size index {was} -> 0 (Free Aspect)"); } else sb.Append("Free Aspect NOT set (no selectedSizeIndex)");
                var beh = gt.GetProperty("enterPlayModeBehavior", F); var max = gt.GetProperty("maximizeOnPlay", F);
                if (beh != null && beh.CanWrite && System.Enum.IsDefined(beh.PropertyType, "PlayMaximized")) { var was = beh.GetValue(gv); beh.SetValue(gv, System.Enum.Parse(beh.PropertyType, "PlayMaximized")); sb.Append($"; Play Mode {was} -> PlayMaximized"); }
                else if (max != null && max.CanWrite) { max.SetValue(gv, true); sb.Append("; maximize on Play on"); }
                else sb.Append("; Play Mode maximized NOT set (no enterPlayModeBehavior, no maximizeOnPlay)");
                var area = gt.GetField("m_ZoomArea", F)?.GetValue(gv); var scale = area?.GetType().GetField("m_Scale", F);
                if (scale != null) { var was = (Vector2)scale.GetValue(area); scale.SetValue(area, Vector2.one); sb.Append($"; scale {was.x:0.##}x -> 1x"); } else sb.Append("; scale NOT set (no m_ZoomArea.m_Scale)");
                gv.Repaint();
            }
            catch (Exception e) { sb.Append("; STOPPED by " + e.GetType().Name + ": " + e.Message); }
            Debug.Log("SLEEPER start: the Game view: " + sb);
        }
        static void SayPicture()
        {   // a few editor ticks after the Play is up, so a maximize has been laid out
            int n = 0; void Tick() { if (!EditorApplication.isPlaying) { EditorApplication.update -= Tick; return; } if (++n < 30) return; EditorApplication.update -= Tick;
                string own = ""; try { var gt = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); var gvs = gt != null ? Resources.FindObjectsOfTypeAll(gt) : null; if (gvs != null && gvs.Length > 0) { var w = (EditorWindow)gvs[0]; own = $"; the Game view's window {w.position.width:0} x {w.position.height:0}, maximized {w.maximized}"; } } catch (Exception) { }
                Debug.Log($"SLEEPER start: the picture is {Screen.width} x {Screen.height}{own}"); }
            EditorApplication.update += Tick;
        }
        [InitializeOnLoadMethod]
        static void HookPlay()
        {
            if (SessionState.GetBool(PlayKey, false) && EditorApplication.isPlayingOrWillChangePlaymode) Set(true, false); // a domain reload on Play
            EditorApplication.playModeStateChanged += st => { if (st == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(PlayKey, false) && !Application.isBatchMode) SayPicture(); if (st == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(PlayKey, false)) { Set(false); SessionState.SetBool(PlayKey, false); } };
        }
    }
}
