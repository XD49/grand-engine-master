using System;
using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // SHEPHERD-FIGHT-1, the close attack: he stands in it, he rolls with his own keys at different moments, he walks away
    static partial class RoomGate
    {
        const float StandM = 4.6f; static StaffCombo C => Q.Combo; static WalkFilm swingFilm;
        static void Roll5(Vector3 way) { Q.Rollers.Clear(); { var mb = R.Rig.Player.GetComponent<GE.Survival.Move.MoveBody>(); if (mb) mb.Stamina = 100f; } var p = Q.At + way * StandM; Stand(p, Quaternion.LookRotation(-way).eulerAngles.y); }
        static float ToStrike => C.Phase == SwingPhase.Winds ? (1f - C.Share) * C.Move.WindupS : C.Phase == SwingPhase.Strikes ? -C.Share * C.Move.StrikeS : 99f;
        static bool Moving => C.Phase == SwingPhase.Strikes || C.Phase == SwingPhase.Follows;
        static void FilmSwing() { var side = new Vector3(C.Way.z, 0f, -C.Way.x); swingFilm?.Tick(Q.At + side * 9f + C.Way * 8f + Vector3.up * 3.2f, Q.At + C.Way * 2.5f + Vector3.up * 1.7f); }
        static IEnumerator Eight()
        {
            var n = ShepherdNumbers.Now; yield return Fresh(-R.Forward * StandM, "the staff's three swings: he stands"); Q.Rollers.Clear(); yield return Until(() => Q.State == ShepherdState.Swings, 40f); Check(Q.State == ShepherdState.Swings, $"he stands {StandM} m off: it is {Q.State}"); if (Q.State != ShepherdState.Swings) yield break;
            swingFilm = new WalkFilm(Path.Combine(outDir, "film_swing")); F.Shake.Most = 0f; R.GateSafe = false; R.Body.Health = 100f; float h0 = R.Body.Health; bool pic = false;
            for (int i = 0; i < 3; i++)
            {
                int was = F.StaffHits; yield return WhileFilm(() => C.Swing == i && C.Phase == SwingPhase.Winds && !C.Holds, 9f); float cocked = Time.time; yield return Look($"8_swing{i + 1}_cocked", By(8f, 3f, 8f), By(0f, 2f, 2f)); yield return WhileFilm(() => C.Phase == SwingPhase.Winds, 6f); float t0 = Time.time;
                while (C.Phase == SwingPhase.Strikes && C.Share < 0.8f) { FilmSwing(); yield return null; } if (!pic) { pic = true; yield return Pic("8_his_view"); } yield return WhileFilm(() => C.Phase == SwingPhase.Strikes, 2f); float t1 = Time.time; yield return Look($"8_swing{i + 1}_end", By(8f, 3f, 8f), By(0f, 1f, 3f)); yield return WhileFilm(() => C.Phase == SwingPhase.Follows, 4f);
                Check(F.StaffHits == was + 1, $"swing {i + 1}, {C.Set.Moves[i].Name}: he stands there and it hits him {F.StaffHits - was} time(s), health {R.Body.Health:0}; struck in {t1 - t0:0.00} s"); if (i == 0) { Check(Mathf.Abs(h0 - n.swingHarm - R.Body.Health) < 2f, $"one hit took {h0 - R.Body.Health:0}"); R.GateSafe = true; }
            }
            Check(F.Shake.Most > 0.3f, $"the camera shook: {F.Shake.Most:0.00} of 1"); yield return WhileFilm(() => C.Phase == SwingPhase.Rests, 5f); Check(C.On && C.Swing == 0, "he is still in reach: it begins again");
            // what saves him at 4.6 m, measured with his own keys: a roll to his right, or a run straight back, by when he presses (seconds before the strike begins; under 0 = after it)
            foreach (int which in new[] { 0, 1, 2 }) foreach (bool run in new[] { false, true })
            {
                string row = ""; int clear = 0, tries = 0; thrown = 0f; foreach (float before in run ? new[] { 1.2f, 0.8f, 0.4f, 0f } : new[] { 0.5f, 0.2f, 0f, -0.2f, -0.35f })
                {
                    tries++; yield return Until(() => C.Phase == SwingPhase.Winds && C.Swing == which && C.Share < 0.25f, 30f); Roll5(C.Way); if (run) { var me = R.Me; Stand(me, Quaternion.LookRotation(C.Way).eulerAngles.y); } int hits = F.StaffHits, dives = R.Rig.Act.Dives; yield return Until(() => { KeepOn(); return ToStrike <= before; }, 9f); var key = run ? Key.W : Key.D; var with = run ? Key.LeftShift : Key.LeftCtrl; GateInput.Hold(key, true); yield return null; GateInput.Hold(with, true); var p0 = R.Me;
                    yield return UntilF(() => C.Phase != SwingPhase.Winds && !Moving || C.Swing != which, 9f, which, run ? 99f : before); GateInput.Hold(with, false); GateInput.Hold(key, false); bool hit = F.StaffHits > hits; if (!hit) clear++; row += $"{before:0.00} s {(!run && R.Rig.Act.Dives == dives ? "NO ROLL" : hit ? "hit" : "clear")} ({Flat2(R.Me - p0):0.0} m), "; yield return Secs(0.1f); Roll5(C.Way); // back in reach, so the combo goes on
                }
                Debug.Log($"ROOMGATE measured swing {which + 1}, {(run ? "he runs straight back" : "he rolls to his right")} so long before the strike: {row}{clear} of {tries} clear"); Check(thrown < 0.7f, $"the staff never throws him up: {thrown:0.00} m over the snow at most"); any[which] |= clear > 0;
            }
            for (int i = 0; i < 3; i++) Check(any[i], $"swing {i + 1} can be dodged at {StandM} m");
            // close in: what the slope of the staff leaves free
            foreach (float down in new[] { 0f, 2.2f }) foreach (float m in new[] { 2f, 3f, 4f }) { n.swingHandDownM = down; string row = ""; for (int i = 0; i < 3; i++) { int w3 = i; yield return Until(() => C.Phase == SwingPhase.Winds && C.Swing == w3 && C.Share < 0.25f, 30f); int h3 = F.StaffHits; var p = Q.At + C.Way * m; Stand(p, Quaternion.LookRotation(-C.Way).eulerAngles.y); yield return Until(() => { KeepOn(); return Moving; }, 9f); if (i == 0) { yield return Until(() => C.Share > 0.75f, 1f); yield return Look($"8_near_{m:0}m_down{down:0}", By(7f, 2.5f, 5f), By(0f, 1.5f, 2f)); } yield return Until(() => !Moving || C.Swing != w3, 4f); row += F.StaffHits > h3 ? "hit " : "free "; } Debug.Log($"ROOMGATE measured he stands {m:0} m from its middle, its hand {down:0.0} m lower than Art's: {row}"); n.swingHandDownM = 0f; }
            yield return Until(() => C.Phase == SwingPhase.Winds && C.Swing == 1, 30f); R.Rig.Player.Teleport(new Vector3((Q.At - R.Forward * 11f).x, R.Me.y, (Q.At - R.Forward * 11f).z), R.StartYaw); int s0 = F.Strikes, hh = F.StaffHits; yield return WhileFilm(() => Q.State == ShepherdState.Swings, 12f); Check(Q.State == ShepherdState.Plants && F.Strikes <= s0 + 1 && F.StaffHits == hh, $"he goes 11 m off: it ends after {F.Strikes - s0} more strike(s), hits none, and {Q.State}");
            int b = F.Blows, w = F.Woke; yield return WhileFilm(() => F.Blows < b + 2, 30f); yield return Secs(0.2f); Check(F.Blows >= b + 2 && F.Woke - w == 4, $"it hammers again: {F.Blows - b} blows, {F.Woke - w} woken"); Roll5(C.Way); yield return WhileFilm(() => Q.State != ShepherdState.Swings, 3f); Check(Q.State == ShepherdState.Swings, "he comes near while it hammers: it pulls the staff out and swings"); yield return WhileFilm(() => C.Phase == SwingPhase.Winds, 5f);
            // behind a wall
            var wall = R.Pieces.First(p => p.name.StartsWith("hide wall")).transform; wall.SetPositionAndRotation(Q.At + C.Way * 3.5f + Vector3.up * 1f, Quaternion.LookRotation(C.Way)); wall.localScale = new Vector3(8f, 1.5f, 0.2f); Physics.SyncTransforms(); Roll5(C.Way); hh = F.StaffHits; int st = F.StaffStopped; yield return Secs(8f); Check(F.StaffHits == hh && F.StaffStopped > st, $"a wall to his chest between: {F.StaffHits - hh} hits, the wall took {F.StaffStopped - st}"); yield return Look("8_wall", By(8f, 3f, 8f), By(0f, 1.5f, 3f)); swingFilm.End(); Debug.Log($"ROOMGATE swing film {swingFilm.Frames} frames");
        }
        static float thrown; static readonly bool[] any = new bool[3]; /// <summary>No roller disturbs the measure</summary>
        static void KeepOn() { if (Q.Rollers.Count > 0) Q.Rollers.Clear(); }
        static IEnumerator WhileFilm(Func<bool> f, float s) { float t = Time.time + s; while (f() && Time.time < t) { FilmSwing(); yield return null; } }
        static IEnumerator UntilF(Func<bool> f, float s, int which, float before) { bool film = Mathf.Abs(before - 0.25f) < 0.01f, pic = false; float t = Time.time + s; while (!f() && Time.time < t) { thrown = Mathf.Max(thrown, R.Me.y - R.T.Ground.SurfaceHeight(R.Me.x, R.Me.z)); if (film) { FilmSwing(); if (!pic && C.Phase == SwingPhase.Strikes && C.Share > 0.6f) { pic = true; ScreenCapture.CaptureScreenshot(Path.GetFullPath(Path.Combine(outDir, $"8_roll{which + 1}.png"))); } } yield return null; } }
    }
}
