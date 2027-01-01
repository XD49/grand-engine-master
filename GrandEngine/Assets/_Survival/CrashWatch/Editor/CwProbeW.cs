using System.Collections;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 (Lead 12-25, Coder 2's report): W alone on plain snow from the wake spot toward (21, -123), 40 m.
    // -cw37 goes with -cw31: the plain Play start of the sleeper world at its own 20:00 (-cw37day: at noon), then only this walk.
    // FORCED: the camera's turn is set by a call (the mouse is not moved). W is a real key through the input system.
    public static partial class CwProbe
    {
        static bool Cw37 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw37") >= 0 || Cw37Day;
        static bool Cw37Day => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw37day") >= 0;
        static IEnumerator W37()
        {
            var r = CrashWatchRig.I; var wp = WorldPlayer.I; var pl = T.Player.transform; var cam = T.Camera; var mb = wp && wp.Rig ? wp.Rig.Mix : null; In5.Begin();
            var fc = Object.FindAnyObjectByType<GE.Survival.AnimMix.FreeClimber>(); var cb = Object.FindAnyObjectByType<ColdBody>();
            { float t = Time.time; while (Time.timeSinceLevelLoad < 8f && Time.time - t < 20f) yield return null; }
            var from = pl.position; var to = new Vector3(21f, 0f, -123f); var d = Flat(to - from); float far = d.magnitude; var h = far > 1f ? d / far : Vector3.forward;
            // JOINT-17 (the Lead 1 Jan): (21, -123) was the plain snow of the old start; where his rows wake him far from it (over 200 m: the line met the wreck's nose) he walks his way out, the heading the world wakes him facing. The claim (40 m on W alone, no climb) is as before
            string toSaid = "toward (21, -123)"; if (far > 200f && r) { h = Flat(r.WakeView).normalized; toSaid = $"his way out (the wake view; (21, -123) is {far:0} m off, not this start)"; far = 40f; }
            float yaw = Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg;
            Say($"=== cw37, seed {T.Seed}: W alone from where he woke ({from.x:0.0}, {from.y:0.0}, {from.z:0.0}) {toSaid}, {far:0.0} m off; heading {yaw:0} degrees; the clock {(O && O.Clock != null ? O.Clock.Face : "-")}; the body {(mb ? "the new one" : "NOT found")}, the free climber {(fc ? "found" : "NOT found")} ===");
            string Line() { var p = pl.position; float g = r.GroundY(p.x, p.z); return $"({p.x:0.0}, {p.y:0.00}, {p.z:0.0}) feet {p.y - g:+0.00;-0.00} m from the snow top, {Flat(p - from).magnitude:0.0} m out; state '{(mb ? mb.State : "-")}'{(mb && mb.Climbing ? $", CLIMB '{(mb.ClimbNow != null ? mb.ClimbNow.name : "?")}' for {mb.ClimbTime:0.0} s" : "")}{(fc ? $", free climb {fc.Now}{(fc.Note != "" ? " (" + fc.Note + ")" : "")}" : "")}{(mb && mb.Walker ? (mb.Walker.Grounded ? ", on the ground" : ", OFF the ground") : "")}"; }
            float t0 = Time.time, logT = -9f, markT = Time.time; var mark = pl.position; bool hung = false; string hungWhy = ""; int climbFrames = 0, frames = 0;
            In5.Hold(Key.W, true);
            while (Time.time - t0 < 90f)
            {
                cam.Yaw = yaw; In5.Tick(); frames++;
                bool climbing = (mb && mb.Climbing) || (fc && fc.OnWall); if (climbing) climbFrames++;
                if (Time.time - logT > 1f) { logT = Time.time; Say($"  {Time.time - t0,5:0.0} s  {Line()}"); }
                if (cb && cb.Dying) { hungWhy = "he died"; break; }
                if (Flat(pl.position - from).magnitude >= 40f) break;
                if (climbing && Time.time - t0 > 1f) { hung = true; hungWhy = "a climb began on the walk"; break; }
                if (Time.time - markT > 3f) { if ((pl.position - mark).magnitude < 0.3f) { hung = true; hungWhy = "W held, less than 0.3 m in 3 s"; break; } mark = pl.position; markT = Time.time; }
                yield return null;
            }
            float outM = Flat(pl.position - from).magnitude;
            if (!hung) { In5.Hold(Key.W, false); In5.Tick(); Check22(outM >= 40f, $"W alone for 40 m: he walked {outM:0.0} m in {Time.time - t0:0} s, no climb began ({climbFrames} of {frames} frames in a climb){(hungWhy != "" ? "; " + hungWhy : "")}"); yield break; }
            Say($"  HUNG after {Time.time - t0:0.0} s, {outM:0.0} m out: {hungWhy}. {Line()}");
            // what frees him: 4 s more of W, then S, then W again, then Left Ctrl, then W
            IEnumerator Try(string what, Key k, float s, bool tap)
            {
                var p0 = pl.position; float t = Time.time; In5.Hold(Key.W, false); In5.Hold(Key.S, false);
                if (tap) { yield return Tap5(k); t = Time.time; In5.Hold(Key.W, true); } else In5.Hold(k, true);
                float lg = -9f; while (Time.time - t < s) { cam.Yaw = yaw; In5.Tick(); if (Time.time - lg > 1f) { lg = Time.time; Say($"    {what} {Time.time - t,4:0.0} s  {Line()}"); } yield return null; }
                Say($"  {what} for {s:0} s: he moved {(pl.position - p0).magnitude:0.00} m ({Flat(pl.position - p0).magnitude:0.00} m flat, {pl.position.y - p0.y:+0.00;-0.00} m up). {Line()}");
            }
            yield return Try("W held on", Key.W, 4f, false); yield return Try("S", Key.S, 3f, false); yield return Try("W again", Key.W, 3f, false);
            var before = pl.position; yield return Try("Left Ctrl tapped, then W", Key.LeftCtrl, 5f, true);
            In5.Hold(Key.W, false); In5.Hold(Key.S, false); In5.Tick();
            Check22(false, $"W alone for 40 m: he HUNG {outM:0.0} m out ({hungWhy}); after Left Ctrl and W he moved {Flat(pl.position - before).magnitude:0.0} m");
        }
    }
}
