using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Loop;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // OFFICE-RETEST-5 on 3c907c0f7 (the Lead, 12-26): the mouse with no button. An office test, not a gate. Bugs only.
    // CW63_MODE "mouse", one seed:
    //   1 the first start, no input until the lift; then the mouse moved 1 s, no button: the degrees and Cursor.lockState
    //   2 one left click, then the mouse 1 s: the degrees, lockState, and what the click did
    //   3 the mouse proved to turn the view; he dies (no input in the fall); after the lift the same two steps
    //   4 the mouse proved to turn the view; Alt+R alive; lockState in the black; after the lift the same two steps
    // The test never sets Cursor.lockState or CursorGate.Driven: the cursor is locked only by the game, on the test's left click.
    // The keys and mouse come from the test's own devices (In64), as state events queued to the input system.
    // A cursor watch logs every change of lockState, the black and the dead keys, with the time.
    public static partial class CwProbe
    {
        static readonly List<string> curLog66 = new List<string>(); static string curLast66 = ""; static float cur0_66;
        static void CurWatch66()
        {
            if (!EditorApplication.isPlaying) return;
            string s = $"lockState {Cursor.lockState}, visible {Cursor.visible}, Driven {GE.Survival.Core.CursorGate.Driven}, black {CrashWatchRestart.BlackUp}, KeysDead {CrashWatchRestart.KeysDead}";
            if (s != curLast66) { curLast66 = s; curLog66.Add($"{Time.realtimeSinceStartup - cur0_66:0.00} s (frame {Time.frameCount}): {s}"); }
        }
        static string Cur66() => $"Cursor.lockState {Cursor.lockState}, visible {Cursor.visible}, CursorGate.Locked {GE.Survival.Core.CursorGate.Locked}, Driven {GE.Survival.Core.CursorGate.Driven}";
        static string Focus66()
        {
            var fw = EditorWindow.focusedWindow; var gvT = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            return $"the focused editor window '{(fw ? fw.GetType().Name : "none")}'{(fw && gvT != null && fw.GetType() == gvT ? " (the Game view)" : "")}, Application.isFocused {Application.isFocused}";
        }
        static void FocusGame66() { var gvT = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"); if (gvT != null) { var w = EditorWindow.GetWindow(gvT, false, null, true); if (w) w.Focus(); } }
        static string Panels66()
        {
            var inv = Object.FindAnyObjectByType<LoopInventory>();
            return $"the pack {(inv ? (inv.PackShown ? "OPEN" : "closed") : "-")}, timeScale {Time.timeScale:0.0}";
        }

        // the mouse moved 1 s, no button: the view's turn
        static IEnumerator Turn66(string step)
        {
            var c = T ? T.Camera : null; if (!c) { Say($"  {step}: no camera"); yield break; }
            string before = Cur66(); float y0 = c.Yaw, p0 = c.Pitch, t = Time.realtimeSinceStartup;
            In64.Delta = new Vector2(5f, 0f); while (Time.realtimeSinceStartup - t < 1f) yield return null; In64.Delta = Vector2.zero; for (int i = 0; i < 3; i++) yield return null;
            c = T ? T.Camera : c;
            Say($"  {step}: THE MOUSE MOVED 1 s, NO BUTTON: the view turned {Mathf.Abs(Mathf.DeltaAngle(y0, c.Yaw)):0.0} deg (pitch {Mathf.DeltaAngle(p0, c.Pitch):0.0}); before: {before}; after: {Cur66()}");
        }
        // one left click: what it did
        static IEnumerator Click66(string step)
        {
            var W0 = W; string say0 = W0 != null ? W0.LastSay : ""; string st0 = St64(); string cur0 = Cur66();
            logs63.Clear(); keepLogs63 = true;
            In64.Buttons = 1; for (int i = 0; i < 3; i++) yield return null; In64.Buttons = 0; for (int i = 0; i < 3; i++) yield return null;
            string curAt = Cur66(); yield return Seconds(0.8f); keepLogs63 = false;
            W0 = W; string say1 = W0 != null ? W0.LastSay : "";
            Say($"  {step}: ONE LEFT CLICK: the cursor before {cur0}; 3 frames after the button went up {curAt}; the line before '{say0}', after '{say1}'{(say1 != say0 ? " (NEW)" : " (no new line)")}; before {st0}; 0.8 s after {St64()}; the game's log lines {logs63.Count}: {string.Join(" / ", logs63.Take(12))}");
            yield return Snap63($"{step.Replace(' ', '_')}_after_click", $"{step}: 0.8 s after one left click; {Cur66()}");
        }
        static IEnumerator Steps66(string when)
        {
            Say($"  {when}: {Focus66()}; {Panels66()}; {Cur66()}");
            yield return Turn66($"{when}, 1");
            yield return Click66($"{when}, 2");
            yield return Turn66($"{when}, 2");
        }

        static IEnumerator Run66()
        {
            dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-5/{Game64}/mouse/seed{seed}/")); Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0;
            curLog66.Clear(); curLast66 = ""; cur0_66 = Time.realtimeSinceStartup; EditorApplication.update -= CurWatch66; EditorApplication.update += CurWatch66;
            Say($"=== OFFICE-RETEST-5 the mouse with no button, seed {seed}, game {Game64}: scripted input events, NOT a hand play; the test never sets lockState or CursorGate.Driven ===");
            FocusGame66(); Say($"  the Game view focused by the test (EditorWindow.Focus on the Game view, before the first frame's input): {Focus66()}");
            // 1: the first start, no input
            yield return First63("first_play", false);
            float lift = Time.realtimeSinceStartup; In64.Begin(); FocusGame66(); yield return null;
            Say($"  1: {Time.realtimeSinceStartup - lift:0.00} s after the first start's lift (3 s after the lift by First63); no key or button before");
            yield return Steps66("first start");
            hold63 = true; Say("  FORCED from here on, except in the death: his warmth and health held at 100 every frame");

            // 3: a death, no input in the fall
            yield return Settle55(60f); yield return Seconds(1f);
            yield return Turn66("before the death (the proof)");
            yield return Die64("the death (no input)", null, false); FocusGame66(); yield return null;
            Say($"  death: the test's first step after Die64 ({CrashWatchRestart.LastHeldOk}): it waits for the world to settle and 1.5 s more after the lift");
            yield return Steps66("after the death");

            // 4: Alt+R alive
            yield return Seconds(1f);
            yield return Turn66("before Alt+R (the proof)");
            Say($"  Alt+R: just before the key: {Cur66()}");
            int n1 = CrashWatchRestart.Count; yield return AltKey64(Key.R);
            { float tw = Time.realtimeSinceStartup; while (!CrashWatchRestart.BlackUp && Time.realtimeSinceStartup - tw < 20f) yield return null; }
            Say($"  Alt+R: THE BLACK'S FIRST FRAME: {Cur66()}");
            { float tb = Time.realtimeSinceStartup; bool mid = false; while (CrashWatchRestart.BlackUp && Time.realtimeSinceStartup - tb < 150f) { if (!mid && Time.realtimeSinceStartup - tb > 2f) { mid = true; Say($"  Alt+R: IN THE BLACK, 2 s in: {Cur66()}"); } yield return null; }
              float tl = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tl < 20f) yield return null;
              Say($"  Alt+R: {(CrashWatchRestart.Count > n1 ? "a restart" : "NO restart")}; the black lasted {Time.realtimeSinceStartup - tb:0.0} s; the game: ready {CrashWatchRestart.LastHeldOk}; at the lift {Cur66()}; {Lift64()}"); }
            yield return Settle55(60f); FocusGame66(); yield return Seconds(1f);
            yield return Steps66("after Alt+R");
            In64.End();
            EditorApplication.update -= CurWatch66;
            Say($"  THE CURSOR WATCH (every change of lockState, the black and the dead keys; real s from the test's start): {curLog66.Count} changes");
            foreach (var l in curLog66.Take(80)) Say($"    {l}");
            Say($"RESULT cw63 mouse seed {seed}: done; {shots55} stills; game {Game64}");
            Done(0);
        }
    }
}
