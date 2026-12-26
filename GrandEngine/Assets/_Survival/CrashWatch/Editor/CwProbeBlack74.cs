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
    // OFFICE-RETEST-5 step 1 (the Lead, 12-26): the REAL cursor lock when the black lifts. An office test, not a gate. Bugs only.
    // CW63_MODE "mouseblack", one seed. NO left click and no other button anywhere in this mode: any lock is the game's own.
    //   a  a death, no input in the fall
    //   b  a death, Alt+R pressed 2 s into its black
    //   c  Alt+R alive, Alt+R pressed again 2 s into its black
    // In each, the mouse moves (5 px a frame, no button) from 1 s before the black ends until the view turns or 5 s after it.
    // Logged: Cursor.lockState, Cursor.visible at the black's last frame, its first frame after, and the first turn;
    // the real time AND the game time (Time.time) from the black's end and from the keys' return to the first frame the view turns.
    // FORCED: the deaths (warmth 0, health 3, as Die64); warmth and health held at 100 outside the deaths (hold63).
    public static partial class CwProbe
    {
        sealed class Lift74 { public string name; public bool blackSeen, lifted, turned; public float realBlack, gameBlack, realEnd, gameEnd, realKeys = -1f, gameKeys = -1f, realTurn, gameTurn, turnedInBlack; public int altInBlack, restarts; public string atLast = "", atEnd = "", atTurn = "", altNote = ""; }

        static string Now74() => $"real {Time.realtimeSinceStartup:0.000}, game {Time.time:0.000}, frame {Time.frameCount}";

        static IEnumerator Black74(Lift74 L, bool death, bool altInBlack)
        {
            int n0 = CrashWatchRestart.Count;
            Say($"  {L.name}: before: {Cur66()}; {Focus66()}; {Now74()}");
            if (death)
            {
                var cb = Body64(); if (!cb) { Say($"  {L.name}: no body"); yield break; }
                hold63 = false; cb.Warmth = 0f; cb.Health = 3f;
                Say($"  {L.name}: FORCED: the hold let go, warmth 0 and health 3, warmth kept at 0 until he falls (as Die64)");
                float tw = Time.realtimeSinceStartup;
                while (!(cb && cb.Dying) && !CrashWatchDeath.Down && Time.realtimeSinceStartup - tw < 120f) { if (cb) { cb.Warmth = 0f; if (cb.Health > 3f) cb.Health = 3f; } yield return null; }
            }
            else yield return AltKey64(Key.R);
            { float tw = Time.realtimeSinceStartup; while (!CrashWatchRestart.BlackUp && Time.realtimeSinceStartup - tw < 60f) yield return null; }
            if (!CrashWatchRestart.BlackUp) { Say($"  {L.name}: NO BLACK within 60 s; {Cur66()}"); hold63 = true; yield break; }
            L.blackSeen = true; L.realBlack = Time.realtimeSinceStartup; L.gameBlack = Time.time;
            Say($"  {L.name}: THE BLACK'S FIRST FRAME: {Cur66()}; {Now74()}");
            if (altInBlack)
            {
                float t2 = Time.realtimeSinceStartup; while (CrashWatchRestart.BlackUp && Time.realtimeSinceStartup - t2 < 2f) yield return null;
                if (!CrashWatchRestart.BlackUp) L.altNote = "the black ended before 2 s: Alt+R NOT pressed in it";
                else { int c0 = CrashWatchRestart.Count; yield return AltKey64(Key.R); L.altInBlack = 1; for (int i = 0; i < 10; i++) yield return null;
                    L.altNote = $"Alt+R pressed 2 s into the black: restarts counted {c0} -> {CrashWatchRestart.Count}, the black still up {CrashWatchRestart.BlackUp}, keys dead {CrashWatchRestart.KeysDead}; {Cur66()}"; }
                Say($"  {L.name}: {L.altNote}");
            }
            // the mouse from 1 s before the end: the black's length is not known ahead, so the mouse moves through the whole rest of the black
            var c = T ? T.Camera : null; float lastYaw = c ? c.Yaw : 0f; Object camRef = c;
            In64.Delta = new Vector2(5f, 0f);
            float tb = Time.realtimeSinceStartup;
            while (CrashWatchRestart.BlackUp && Time.realtimeSinceStartup - tb < 150f)
            {
                L.atLast = $"{Cur66()}; {Now74()}"; yield return null;
                c = T ? T.Camera : null; if (c) { if (c != camRef) { camRef = c; lastYaw = c.Yaw; } else { L.turnedInBlack += Mathf.Abs(Mathf.DeltaAngle(lastYaw, c.Yaw)); lastYaw = c.Yaw; } }
            }
            if (CrashWatchRestart.BlackUp) { In64.Delta = Vector2.zero; Say($"  {L.name}: the black did NOT end within 150 s"); hold63 = true; yield break; }
            L.lifted = true; L.realEnd = Time.realtimeSinceStartup; L.gameEnd = Time.time; L.atEnd = $"{Cur66()}; {Now74()}";
            float tEnd = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - tEnd < 5f)
            {
                if (L.realKeys < 0f && !CrashWatchRestart.KeysDead) { L.realKeys = Time.realtimeSinceStartup; L.gameKeys = Time.time; }
                c = T ? T.Camera : null;
                if (c) { if (c != camRef) { camRef = c; lastYaw = c.Yaw; } else if (Mathf.Abs(Mathf.DeltaAngle(lastYaw, c.Yaw)) > 0.05f) { L.turned = true; L.realTurn = Time.realtimeSinceStartup; L.gameTurn = Time.time; L.atTurn = $"{Cur66()}; {Now74()}"; break; } else lastYaw = c.Yaw; }
                yield return null;
            }
            In64.Delta = Vector2.zero;
            L.restarts = CrashWatchRestart.Count - n0;
            Say($"  {L.name}: THE BLACK'S LAST FRAME: {L.atLast}");
            Say($"  {L.name}: THE FIRST FRAME AFTER THE BLACK: {L.atEnd}");
            Say($"  {L.name}: the view turned {L.turnedInBlack:0.0} deg IN THE BLACK while the mouse moved");
            Say($"  {L.name}: the keys live again {(L.realKeys >= 0f ? $"{L.realKeys - L.realEnd:0.000} real s / {L.gameKeys - L.gameEnd:0.000} game s after the black's end" : "NOT within 5 s")}");
            Say(L.turned
                ? $"  {L.name}: THE FIRST TURN, no click: {L.realTurn - L.realEnd:0.000} real s / {L.gameTurn - L.gameEnd:0.000} game s after the black's end{(L.realKeys >= 0f ? $" ({L.realTurn - L.realKeys:0.000} real s after the keys came back)" : "")}; at it: {L.atTurn}"
                : $"  {L.name}: THE VIEW DID NOT TURN within 5 s after the black, no click; {Cur66()}");
            Say($"  {L.name}: restarts {L.restarts}; {Lift64()}");
            yield return Settle55(60f); yield return Seconds(1.5f); hold63 = true;
        }

        static IEnumerator Run74()
        {
            dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-5/{Game64}/mouse_black/seed{seed}/")); Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0;
            curLog66.Clear(); curLast66 = ""; cur0_66 = Time.realtimeSinceStartup; EditorApplication.update -= CurWatch66; EditorApplication.update += CurWatch66;
            Say($"=== OFFICE-RETEST-5 the cursor when the black lifts, seed {seed}, game {Game64}: scripted input events, NOT a hand play; NO button pressed in this mode; the test never sets lockState or CursorGate.Driven ===");
            FocusGame66();
            yield return First63("first_play", false);
            In64.Begin(); FocusGame66(); yield return null;
            Say($"  the first start: {Cur66()}; {Focus66()} (no click: the first start's own lock is the mouse test's matter)");
            hold63 = true; Say("  FORCED from here on, except in the deaths: his warmth and health held at 100 every frame");
            yield return Settle55(60f); yield return Seconds(1f);
            var all = new List<Lift74>();
            foreach (var (nm, death, alt) in new[] { ("a, a death", true, false), ("b, a death, Alt+R in its black", true, true), ("c, Alt+R alive, Alt+R again in its black", false, true) })
            {
                var L = new Lift74 { name = nm }; all.Add(L); FocusGame66(); yield return null;
                yield return Black74(L, death, alt); FocusGame66(); yield return Seconds(1f);
            }
            In64.End(); EditorApplication.update -= CurWatch66;
            Say("  SUMMARY (lockState and visible at the first frame after the black; the first turn with no click, real / game s after the black's end):");
            foreach (var L in all) Say($"    {L.name}: {(L.lifted ? L.atEnd : "no lift")}; first turn {(L.turned ? $"{L.realTurn - L.realEnd:0.000} / {L.gameTurn - L.gameEnd:0.000} s" : "NONE in 5 s")}; turned in the black {L.turnedInBlack:0.0} deg; {L.altNote}");
            Say($"  THE CURSOR WATCH (every change of lockState, visible, the black and the dead keys; real s from the test's start): {curLog66.Count} changes");
            foreach (var l in curLog66.Take(120)) Say($"    {l}");
            Say($"RESULT cw63 mouseblack seed {seed}: done; game {Game64}");
            Done(0);
        }
    }
}
