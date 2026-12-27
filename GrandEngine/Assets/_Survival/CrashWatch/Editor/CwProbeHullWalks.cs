using System.Collections;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1, the Lead 12-28: ten walks from where he wakes to his place in the hull. -cw34 -cwHull10 [-cwHullNoRifle]
    //   Walk 1 is the game's own first walk (the night gate's walk, as it is). Walks 2 to 10: FORCED, he is put back where he woke.
    //   Walks 1 to 5 at a sprint (Left Shift held), 6 to 10 at a walk. The rifle is in his hands in the whole run, or not (-cwHullNoRifle).
    //   A STOP: W held and under 0.3 m in 3 s. A HANG: the free climber had him on the wall in those 3 s. A STAND: on his feet all of them.
    //   No help for 8 s after a stop (how long it lasts is read); then D for 0.9 s, as the night gate does, and that is said.
    //   Red only for a hang, or a walk that does not arrive. Stands are counted and told, not judged (the Lead: STAND-1 is Coder 6's).
    public static partial class CwProbe
    {
        static bool CwHull10 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHull10") >= 0;
        static int hull10Fails; static bool CwHullNoRifle => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHullNoRifle") >= 0;
        static IEnumerator Hull10(CrashWatchRig r, Vector3 wake, float wakeYaw, Vector3 goal, float yawAtEnd)
        {
            var pl = O.Valley.Player.transform; var cb = Object.FindAnyObjectByType<ColdBody>(); var mb = pl.GetComponentInChildren<MoveBody>(); if (!mb) mb = Object.FindAnyObjectByType<MoveBody>();
            var pat = CrashWatchPatrol.I; int hangs = walkHangs34, stands = walkStuck34 - walkHangs34, arrived = walk34Ok ? 1 : 0; string told = "";
            Say($"=== ONE-WORLD-1 ten walks into the hull (-cwHull10), seed {T.Seed}: the rifle {(pat && pat.RifleOut ? "in his hands" : pat && pat.Armed ? "handed to him, not out" : "NOT in his hands")}{(CwHullNoRifle ? " (-cwHullNoRifle)" : "")} ===");
            Say($"  walk 1 was the game's own first walk above (the night gate's walk, its side step after 2.5 s): stuck {walkStuck34} times, of them on the wall {walkHangs34}; arrived {walk34Ok}");
            for (int w = 2; w <= 10; w++)
            {
                bool sprint = w <= 5; if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
                O.Move.Place(wake, wakeYaw); yield return Seconds(1.5f);
                var from = pl.position; var way = r.WayOnFoot(from, goal); float st0 = mb ? mb.Stamina : -1f;
                In5.Begin(); int k = 0, wHang = 0, wStand = 0; float t0 = Time.time, progT = Time.time, sideUntil = -1f, stopT = -1f; Vector3 progAt = from, stopAt = from; bool ok = false, wall = false, stopWall = false, helped = false; float stopSt = 0f; string stopWhy = "";
                while (Time.time - t0 < 90f)
                {
                    var me = pl.position; float dg = Flat(goal - me).magnitude; if (dg < 0.35f) { ok = true; break; }
                    if (cb && cb.Dying) break;
                    var aim = goal; if (way != null) { while (k < way.Count && Flat(way[k] - me).magnitude < 0.4f) k++; if (k < way.Count && dg > 1.3f) aim = way[k]; }
                    var dd = Flat(aim - me); if (T.Camera && dd.magnitude > 0.05f) { T.Camera.Yaw = Mathf.Atan2(dd.x, dd.z) * Mathf.Rad2Deg; T.Camera.Pitch = 12f; }
                    In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, sprint && dg > 1.5f); In5.Hold(Key.D, Time.time < sideUntil);
                    var fr = WorldPlayer.I && WorldPlayer.I.Rig ? WorldPlayer.I.Rig.Free : null; if (fr && fr.OnWall) wall = true;
                    if (stopT >= 0f)
                    {   // in a stop: how long until he is 0.3 m from where he stopped
                        if (fr && fr.OnWall) stopWall = true;
                        bool free = Flat(me - stopAt).magnitude >= 0.3f; float lasted = Time.time - stopT + 3f;
                        if (!free && !helped && Time.time - stopT > 8f) { helped = true; sideUntil = Time.time + 0.9f; if (way != null && k < way.Count - 1) k++; }
                        if (free || Time.time - stopT > 20f)
                        {
                            if (stopWall) { wHang++; hangs++; } else { wStand++; stands++; }
                            string line = $"walk {w} ({(sprint ? "sprint" : "walk")}): a {(stopWall ? "HANG (on the wall)" : "STAND (on his feet)")} at ({stopAt.x:0.0}, {stopAt.z:0.0}), {Flat(goal - stopAt).magnitude:0.0} m to go, stamina {stopSt:0}, it lasted {(free ? $"{lasted:0.0} s" : "over 23 s, NOT freed")}, {(helped ? "freed only after the probe pressed D (FORCED, after 8 s)" : "he came free by himself with W held")}";
                            Say($"  {O.Clock.Face}  {line}; {stopWhy}"); told += " [" + line + "]";
                            stopT = -1f; helped = false; stopWall = false; progT = Time.time; progAt = me; wall = false;
                        }
                    }
                    else if (Time.time - progT > 3f)
                    {
                        if (Flat(me - progAt).magnitude < 0.3f) { stopT = Time.time; stopAt = me; stopWall = wall; stopSt = mb ? mb.Stamina : -1f; stopWhy = Why34(pl, aim); }
                        progT = Time.time; progAt = me; wall = false;
                    }
                    In5.Tick(); yield return null;
                }
                In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.Hold(Key.D, false); In5.Tick(); yield return null; In5.End();
                if (ok) arrived++;
                Say($"  {O.Clock.Face}  walk {w} ({(sprint ? "sprint" : "walk")}, FORCED: put back where he woke): {(ok ? "arrived" : $"did NOT arrive ({Flat(goal - pl.position).magnitude:0.0} m off)")} in {Time.time - t0:0} s; hangs {wHang}, stands {wStand}; stamina {st0:0} -> {(mb ? mb.Stamina : -1f):0}");
                yield return Seconds(1f);
            }
            if (T.Camera) T.Camera.Yaw = yawAtEnd;
            int fails = 0; void Check(bool okk, string what) { if (!okk) fails++; Say($"  {(okk ? "ok  " : "FAIL")} {what}"); }
            Check(hangs == 0, $"ten walks into the hull, he never hangs on the wall: hangs {hangs} (wanted 0)");
            Check(arrived == 10, $"ten walks into the hull, he arrives every time: {arrived} of 10");
            Say($"  not a check, for the reader (STAND-1 is Coder 6's): stands on his feet {stands} in ten walks{(told.Length > 0 ? ":" + told : "")}");
            Say($"RESULT cwHull10 seed {T.Seed}{(CwHullNoRifle ? " no rifle" : " rifle in hand")}: {(fails == 0 ? "PASS" : fails + " FAILED")}; hangs {hangs}, stands {stands}, arrived {arrived} of 10"); hull10Fails = fails;
        }
    }
}
