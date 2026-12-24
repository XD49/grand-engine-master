using System.Collections;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 item 2 (Lead 12-25): the real first night as a bot gate, start to end. -cw34 -cwSeed N
    //   The sleeper world's own start (the start line's switches, nothing else), the clock left at the crash's own 20:00.
    //   He walks from where he wakes to his place in the hull on his own feet (W, Left Shift, the view turned to the way),
    //   then lives the night of WORLD-CW-12 "worked": he goes for a piece of the pile whenever the fire is low, on his own feet,
    //   sets it down by the game's own set-down. The patrol, the Watcher's light and gaze, the sleepers are all live.
    //   FORCED, and said in the facts: the probe shoots the patrol for him inside 10 m (the fight itself is cw19 / cw30's).
    //   Red if: he does not reach his place by himself, he is dead before the morning, or the probe had to put him anywhere.
    public static partial class CwProbe
    {
        static bool Cw34 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw34") >= 0;
        static bool walk34Ok; static int locks34, founds34, lost34; static string gaze34Log = ""; static GazeRig gaze34; static float start34Hour = -1f; static string start34Face = "";
        static IEnumerator Walk34(CrashWatchRig r, Vector3 goal, float yawAtEnd)
        {
            walk34Ok = false; locks34 = founds34 = lost34 = 0; gaze34Log = "";
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig) && Time.time - t < 60f) yield return null; }
            { float t = Time.time; gaze34 = GazeRig.I; while ((gaze34 == null || !gaze34.Ready) && Time.time - t < 60f) { gaze34 = GazeRig.I; yield return null; } }
            var pl = O.Valley.Player.transform; var cb = Object.FindAnyObjectByType<ColdBody>(); var pat = CrashWatchPatrol.I;
            start34Hour = O.Clock.HourNow; start34Face = O.Clock.Face;
            if (gaze34 != null)
            {
                gaze34.OnFound += at => { founds34++; if (gaze34Log.Length < 500) gaze34Log += $" found {O.Clock.Face};"; };
                gaze34.OnLocked += () => { locks34++; if (gaze34Log.Length < 500) gaze34Log += $" LOCKED {O.Clock.Face};"; };
                gaze34.OnLostHim += () => { lost34++; if (gaze34Log.Length < 500) gaze34Log += $" lost {O.Clock.Face};"; };
            }
            Say($"=== ONE-WORLD-1 the first night as a gate (cw34), seed {T.Seed}: the sleeper world's own start, the clock as the crash sets it ===");
            Say($"  he wakes at {start34Face}, {Flat(pl.position - r.SpawnAt).magnitude:0.0} m from the wake spot; warmth {cb.Warmth:0}, health {cb.Health:0}; the one player (new body) {(WorldPlayer.I && WorldPlayer.I.Rig ? "is up" : "is NOT up")}; the Watcher's gaze {(gaze34 != null && gaze34.Ready ? "is up" : "is NOT up")}; the patrol part {(pat ? "is there" : "is NOT there")}, the rifle {(pat && pat.Armed ? "in his hands" : "not handed to him")}");
            Say("  FORCED for this gate: the probe shoots the patrol for him inside 10 m (he does not aim or fire by himself here; the fight by real keys is the walk gate's and cw19's)");
            yield return Seconds(2f);
            var from = pl.position; var way = r.WayOnFoot(from, goal); float len = 0f; if (way != null) for (int i = 1; i < way.Count; i++) len += Flat(way[i] - way[i - 1]).magnitude;
            Say(way != null ? $"  the way on foot from where he wakes to his place in the hull: {len:0.0} m (straight {Flat(goal - from).magnitude:0.0} m)" : $"  !! NO way on foot from where he wakes to his place in the hull by the way rule (straight {Flat(goal - from).magnitude:0.0} m): he walks the straight line");
            In5.Begin(); int k = 0, stuck = 0; float t0 = Time.time, progT = Time.time, sideUntil = -1f, walked = 0f; Vector3 progAt = from, last = from; float w0 = cb.Warmth;
            while (Time.time - t0 < 90f)
            {
                var me = pl.position; walked += Flat(me - last).magnitude; last = me; float dg = Flat(goal - me).magnitude; if (dg < 0.35f) { walk34Ok = true; break; }
                if (cb.Dying) break;
                var aim = goal; if (way != null) { while (k < way.Count && Flat(way[k] - me).magnitude < 0.4f) k++; if (k < way.Count && dg > 1.3f) aim = way[k]; }
                var dd = Flat(aim - me); if (T.Camera && dd.magnitude > 0.05f) { T.Camera.Yaw = Mathf.Atan2(dd.x, dd.z) * Mathf.Rad2Deg; T.Camera.Pitch = 12f; }
                In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, dg > 1.5f); In5.Hold(Key.D, Time.time < sideUntil);
                if (Time.time - progT > 2.5f) { if (Flat(me - progAt).magnitude < 0.3f) { stuck++; sideUntil = Time.time + 0.9f; if (way != null && k < way.Count - 1) k++; Say($"  {O.Clock.Face}  he is STUCK on the way to the hull at ({me.x:0.0}, {me.z:0.0}), {dg:0.0} m to go"); } progT = Time.time; progAt = me; }
                In5.Tick(); yield return null;
            }
            In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.Hold(Key.D, false); In5.Tick(); yield return null; In5.End();
            float took = Time.time - t0, off = Flat(goal - pl.position).magnitude;
            if (walk34Ok) { if (T.Camera) T.Camera.Yaw = yawAtEnd; Say($"  {O.Clock.Face}  he is at his place in the hull: {walked:0.0} m on his own feet in {took:0} s, stuck {stuck} times; warmth {w0:0} -> {cb.Warmth:0}"); }
            else { Say($"  !! {O.Clock.Face}  he did NOT reach his place in the hull by himself ({off:0.0} m off after {took:0} s, stuck {stuck} times{(cb.Dying ? ", he died on the way" : "")}). FORCED: the probe puts him there so the night is still measured; the gate is red"); O.Move.Place(goal, yawAtEnd); }
            yield return Seconds(1.5f);
        }
        static string Gaze34() => gaze34 == null ? "" : $" | the Watcher: {gaze34.State}{(gaze34.Found ? ", he is FOUND" : "")}, locked {locks34} times so far";
        // the verdict; returns the exit code
        static int End34(string deadAt, int helped, int moved, int fed, int missed, float minW, float minHealth, int stuck, int exceptions0)
        {
            int fails = 0; void Ck(bool ok, string what) { if (!ok) fails++; Say($"  {(ok ? "ok  " : "FAIL")} {what}"); }
            var pat = CrashWatchPatrol.I;
            Say($"  the Watcher over the night: found him {founds34} times, locked {locks34} times, lost him {lost34} times{(gaze34Log.Length > 0 ? ":" + gaze34Log : "")}");
            Say($"  the patrol over the night: {(pat ? pat.Spawned : 0)} came; the probe shot {guardKills} for him (FORCED)");
            Ck(start34Hour >= 19.9f && start34Hour < 20.6f, $"1: the world starts at the crash's own hour, 20:00 (he woke at {start34Face})");
            Ck(walk34Ok, "2: he reaches his place in the hull from where he wakes, on his own feet");
            Ck(deadAt == null, $"3: he is alive in the morning (dead at {deadAt ?? "never"}; lowest warmth {minW:0}, lowest health {minHealth:0})");
            Ck(helped == 0 && moved == 0, $"4: the probe never had to put him at his place (helped {helped}, put back {moved})");
            Ck(fed > 0 && missed == 0, $"5: he fed the fire from the pile by himself ({fed} pieces, {missed} missed)");
            Say($"  not a check, for the reader: stuck on the trips {stuck} times");
            Say($"RESULT cw34 seed {T.Seed}: {(fails == 0 ? "PASS" : fails + " FAILED")}");
            return fails == 0 ? 0 : 1;
        }
    }
}
