using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 (Lead 12-25): the restart gate. -cw36 goes with -cw31 (then cw31's own checks run in the restarted world)
    // or with -cw29 (then the thaw, the Watcher's lock and the raid run in the restarted world).
    //   the first start's facts -> FORCED: he is moved, the clock turned, his warmth cut, and he is killed by a call
    //   -> the world must stop with the line -> the old wake-up must not come -> Alt+R (the key, through the input system)
    //   -> the scene is in again -> the same facts as at the first start.
    public static partial class CwProbe
    {
        static bool Cw36 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw36") >= 0;
        static int fails36;
        static void Ck36(bool ok, string what) { if (!ok) fails36++; Say($"  {(ok ? "ok  " : "FAIL")} {what}"); }

        struct Facts36
        {
            public Vector3 At, Spawn; public float Hour, Warmth, Health, CampKw, SinceLoad; public string Face, Gaze, Pack; public int Deaths, PackN, Sleepers, Rocks, Pieces, Alive, Ones, Crashes, Cams, Ears, Gazes, Bodies, Maze, Banks; public List<Vector3> SleeperAt, Fires; public float Yaw; public Vector3 Wreck, HullBody, HullFire, Pile; public bool PatrolHere; public float PatrolSince; public int PatrolsHeld;
            public string Line => $"he stands {Flat(At - Spawn).magnitude:0.00} m from the wake spot; the clock {Face}; warmth {Warmth:0.0}, health {Health:0.0}, deaths {Deaths}; pack {PackN} things ({Pack}); {Sleepers} sleepers, {Rocks} cover rocks, {Pieces} wood pieces, start fire {CampKw:0.0} kW; machines alive {Alive}; the gaze {Gaze}; the patrol's clock {PatrolSince:0} s since he woke, {PatrolsHeld} held; the wreck at ({Wreck.x:0.00}, {Wreck.y:0.00}, {Wreck.z:0.00}) turned {Yaw:0.0} degrees, his hull place ({HullBody.x:0.00}, {HullBody.z:0.00}), the hull fire ({HullFire.x:0.00}, {HullFire.z:0.00}), the wood pile ({Pile.x:0.00}, {Pile.z:0.00}), {Fires.Count} fires; maze boulders out {Maze}, rock bank out {Banks}; in the scene: {Ones} world rig, {Crashes} crash rig, {Gazes} gaze, {Bodies} cold body, {Cams} camera, {Ears} listener; {SinceLoad:0.0} s after the scene came in";
        }
        static Facts36 Read36()
        {
            var r = CrashWatchRig.I; var cb = Object.FindAnyObjectByType<ColdBody>(); var inv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); var pat = CrashWatchPatrol.I; var g = GE.Survival.WatchGaze.GazeRig.I;
            var f = new Facts36 { At = T.Player.transform.position, Spawn = r.SpawnAt, Hour = O.Clock.HourNow, Face = O.Clock.Face, Warmth = cb ? cb.Warmth : -1f, Health = cb ? cb.Health : -1f, Deaths = cb ? cb.Deaths : -1, CampKw = N ? N.CampKw() : -1f, SinceLoad = Time.timeSinceLevelLoad };
            var sb = new System.Text.StringBuilder(); if (inv && inv.Inv != null) { f.PackN = inv.Inv.Total; var seen = new SortedDictionary<string, int>(); foreach (var s in inv.Inv.Slots) if (s.Id != null) { seen.TryGetValue(s.Id, out int n); seen[s.Id] = n + s.Count; } foreach (var kv in seen) sb.Append(sb.Length > 0 ? ", " : "").Append(kv.Value).Append(' ').Append(kv.Key); } else f.PackN = -1;
            f.Pack = sb.Length > 0 ? sb.ToString() : "nothing";
            f.SleeperAt = new List<Vector3>(); foreach (var m in CrashWatchSleepers.Made) if (m) f.SleeperAt.Add(m.transform.position); f.Sleepers = f.SleeperAt.Count; f.Rocks = CrashWatchRocks.Rocks.Count; f.Pieces = W && W.W != null ? W.W.Pieces.Count : -1;
            f.Alive = pat && pat.Swarm ? pat.Swarm.Alive : 0; f.Gaze = g ? g.State.ToString() : "none"; f.PatrolHere = pat; f.PatrolSince = pat ? Time.time - pat.WokeAt : -1f; f.PatrolsHeld = pat ? pat.PatrolsHeld : -1; f.Yaw = r.CrashYaw; f.Wreck = r.CrashRoot ? r.CrashRoot.position : Vector3.zero; f.HullBody = r.HullBodyAt; f.HullFire = r.HullFireAt; f.Pile = r.PileAt; f.Fires = new List<Vector3>(r.FirePoints); f.Maze = r.MazeRemoved; f.Banks = CrashWatchRig.BanksRemoved;
            f.Ones = Object.FindObjectsByType<GE.Survival.One.OneRig>(FindObjectsSortMode.None).Length; f.Crashes = Object.FindObjectsByType<CrashWatchRig>(FindObjectsSortMode.None).Length; f.Gazes = Object.FindObjectsByType<GE.Survival.WatchGaze.GazeRig>(FindObjectsSortMode.None).Length; f.Bodies = Object.FindObjectsByType<ColdBody>(FindObjectsSortMode.None).Length;
            f.Cams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length; f.Ears = Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length;
            return f;
        }
        static IEnumerator Real36(float s) { double until = UnityEditor.EditorApplication.timeSinceStartup + s; while (UnityEditor.EditorApplication.timeSinceStartup < until) yield return null; }
        static IEnumerator Settle36()
        {
            yield return Up6();
            { float t = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || CrashWatchPatrol.I == null || CrashWatchRocks.Rocks.Count == 0) && Time.time - t < 90f) yield return null; }
            while (Time.timeSinceLevelLoad < 8f) yield return null; // the same moment after each start
        }
        static IEnumerator AltR36() { In5.Hold(Key.LeftAlt, true); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; } yield return Tap5(Key.R); In5.Hold(Key.LeftAlt, false); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; } }
        static void Same36(Facts36 a, Facts36 b, string when)
        {
            float dSl = 0f; for (int i = 0; i < Mathf.Min(a.SleeperAt.Count, b.SleeperAt.Count); i++) dSl = Mathf.Max(dSl, Flat(a.SleeperAt[i] - b.SleeperAt[i]).magnitude);
            Ck36(Flat(b.Spawn - a.Spawn).magnitude < 0.05f && (b.At - a.At).magnitude < 0.3f, $"{when}: he is back where he woke at the first start ({(b.At - a.At).magnitude:0.00} m from it; the wake spot itself moved {Flat(b.Spawn - a.Spawn).magnitude:0.00} m; he wakes {Flat(b.At - b.Spawn).magnitude:0.00} m from that spot, at the first start {Flat(a.At - a.Spawn).magnitude:0.00} m)");
            { float dF = a.Fires.Count == b.Fires.Count ? 0f : 99f; for (int i = 0; i < Mathf.Min(a.Fires.Count, b.Fires.Count); i++) dF = Mathf.Max(dF, (a.Fires[i] - b.Fires[i]).magnitude);
              Ck36(Mathf.Abs(Mathf.DeltaAngle(a.Yaw, b.Yaw)) < 0.01f && (a.Wreck - b.Wreck).magnitude < 0.01f && (a.HullBody - b.HullBody).magnitude < 0.01f && (a.HullFire - b.HullFire).magnitude < 0.01f && (a.Pile - b.Pile).magnitude < 0.01f && dF < 0.01f, $"{when}: the wreck lies exactly as before: turned {b.Yaw:0.0} degrees (first {a.Yaw:0.0}), moved {(a.Wreck - b.Wreck).magnitude:0.000} m; his hull place moved {(a.HullBody - b.HullBody).magnitude:0.000} m, the hull fire {(a.HullFire - b.HullFire).magnitude:0.000} m, the wood pile {(a.Pile - b.Pile).magnitude:0.000} m, the {b.Fires.Count} fires (first {a.Fires.Count}) at most {dF:0.000} m"); }
            Ck36(Mathf.Abs(Mathf.DeltaAngle(a.Hour * 15f, b.Hour * 15f)) / 15f < 0.1f, $"{when}: the clock is at the world's start time ({b.Face}; the first start read {a.Face} at the same moment)");
            Ck36(Mathf.Abs(a.Warmth - b.Warmth) < 1.5f && Mathf.Abs(a.Health - b.Health) < 0.5f && b.Deaths == 0, $"{when}: warmth {b.Warmth:0.0} and health {b.Health:0.0} as at the first start ({a.Warmth:0.0}, {a.Health:0.0}); deaths counted {b.Deaths}");
            Ck36(a.PackN == b.PackN && a.Pack == b.Pack, $"{when}: the pack is as at the first start ({b.PackN} things: {b.Pack}; first {a.PackN}: {a.Pack})");
            Ck36(a.Sleepers == b.Sleepers && dSl < 0.05f && a.Rocks == b.Rocks, $"{when}: the same world: {b.Sleepers} sleepers for {a.Sleepers}, moved at most {dSl:0.00} m; cover rocks {b.Rocks} for {a.Rocks}");
            Ck36(Mathf.Abs(a.Pieces - b.Pieces) <= 0 && Mathf.Abs(a.CampKw - b.CampKw) < 0.5f, $"{when}: the wood and the fire are fresh: {b.Pieces} wood pieces for {a.Pieces}, the start fire {b.CampKw:0.0} kW for {a.CampKw:0.0}");
            Ck36(b.Alive == 0 && b.Gaze == a.Gaze && b.PatrolHere && Mathf.Abs(b.PatrolSince - a.PatrolSince) < 3f && b.PatrolsHeld == a.PatrolsHeld, $"{when}: no machine walks ({b.Alive} alive), the gaze is {b.Gaze} (first {a.Gaze}), the patrol's clock starts again ({b.PatrolSince:0} s since he woke; first {a.PatrolSince:0} s)");
            Ck36(b.Maze == a.Maze && b.Banks >= 1, $"{when}: the maze and the rock bank are out again ({b.Maze} boulders for {a.Maze}; the bank taken out {b.Banks} times in this start)");
            Ck36(b.Ones == 1 && b.Crashes == 1 && b.Gazes == a.Gazes && b.Bodies == 1 && b.Cams == a.Cams && b.Ears == a.Ears, $"{when}: nothing is doubled: {b.Ones} world rig, {b.Crashes} crash rig, {b.Gazes} gaze (first {a.Gazes}), {b.Bodies} cold body, {b.Cams} cameras (first {a.Cams}), {b.Ears} listeners (first {a.Ears})");
            Ck36(Mathf.Approximately(Time.timeScale, 1f) && !CrashWatchDeath.Stopped && !CrashWatchRestart.Busy, $"{when}: the world runs (time scale {Time.timeScale:0.##}, the death stop {(CrashWatchDeath.Stopped ? "still on" : "off")})");
        }

        // noonAfter: one more restart, by the key while he lives, into a noon start (cw31's checks need noon)
        static IEnumerator Restart36(bool noonAfter)
        {
            fails36 = 0; yield return Settle36(); var r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { Say("the crash world did not come up"); Done(2); yield break; }
            In5.Begin();
            Say($"=== ONE-WORLD-1 restart gate, seed {T.Seed}: die, the stop, Alt+R, a fresh start. FORCED: he is moved, the clock is turned, his warmth is cut and he is killed by a call; the key is pressed through the input system ===");
            var f0 = Read36(); Say("  the first start: " + f0.Line);
            Ck36(f0.Hour >= 20f && f0.Hour < 20.5f, $"the first start is at the crash's own time (the clock reads {f0.Face})");

            // ---- FORCED: the world is made unlike a fresh one ----
            var cb = Object.FindAnyObjectByType<ColdBody>(); var far = r.SpawnAt + Flat(r.SpawnAt - r.HullBodyAt).normalized * 25f; far.y = r.GroundY(far.x, far.z);
            T.Player.Teleport(far + Vector3.up * 0.3f, T.Player.Yaw); O.Clock.Set(O.Clock.T + 240f); cb.Warmth = 35f; cb.Health = 60f;
            { float t = Time.time; while (Time.time - t < 1.5f) yield return null; }
            var fd = Read36(); Say("  FORCED, before the death: " + fd.Line);
            cb.Kill("FORCED: killed by the gate"); var fellAt = T.Player.transform.position; double k0 = UnityEditor.EditorApplication.timeSinceStartup; float kT = Time.time;
            while (!CrashWatchDeath.Stopped && UnityEditor.EditorApplication.timeSinceStartup - k0 < 20.0) yield return null;
            Ck36(CrashWatchDeath.Stopped && Time.time - kT < 2.5f, $"the world stops as he falls: stopped {Time.time - kT:0.00} game seconds after the death (the old wake-up came at 2.5 s)");
            yield return null; yield return null;
            Ck36(CrashWatchDeath.Line.Contains("Alt+R") && CrashWatchDeath.Line.StartsWith("You died"), $"one plain line names the key: \"{CrashWatchDeath.Line}\"");
            float tStop = Time.time; yield return Real36(4f); cb = Object.FindAnyObjectByType<ColdBody>();
            Ck36(Mathf.Approximately(Time.timeScale, 0f) && Mathf.Abs(Time.time - tStop) < 0.01f && cb && cb.Dying && cb.Deaths == 0 && Flat(T.Player.transform.position - fellAt).magnitude < 0.5f, $"4 real seconds later the world still stands and the old wake-up has not come (time scale {Time.timeScale:0.##}, game time moved {Time.time - tStop:0.000} s, he is {(cb && cb.Dying ? "dead" : "NOT dead")}, deaths counted {(cb ? cb.Deaths : -1)}, he lies {Flat(T.Player.transform.position - fellAt).magnitude:0.00} m from where he fell)");

            // ---- Alt+R ----
            int n0 = CrashWatchRestart.Count; yield return AltR36();
            { double t = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchRestart.Count == n0 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup - t < 180.0) yield return null; }
            Ck36(CrashWatchRestart.Count == n0 + 1, $"Alt+R after the death loads the scene again ({CrashWatchRestart.Count - n0} restart, {CrashWatchRestart.LastTookS:0.0} real seconds from the key to the scene in; why: {CrashWatchRestart.LastWhy})");
            if (CrashWatchRestart.Count == n0) { In5.End(); Say($"RESULT cw36 seed {seed}: {fails36} FAILED (no restart came)"); Done(1); yield break; }
            yield return Settle36(); r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { In5.End(); Say("the crash world did not come up after the restart"); Say($"RESULT cw36 seed {seed}: {fails36 + 1} FAILED"); Done(1); yield break; }
            var f1 = Read36(); Say("  after the restart: " + f1.Line); Same36(f0, f1, "after dying and Alt+R");

            if (noonAfter)
            {
                CrashWatchRig.DayStartHour = 12f; n0 = CrashWatchRestart.Count; yield return AltR36();
                { double t = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchRestart.Count == n0 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup - t < 180.0) yield return null; }
                Ck36(CrashWatchRestart.Count == n0 + 1, $"Alt+R while he lives loads the scene again too ({CrashWatchRestart.LastTookS:0.0} real seconds; why: {CrashWatchRestart.LastWhy}). FORCED: this start is set to noon, for cw31's checks");
                yield return Settle36();
            }
            In5.End();
            Say($"RESULT cw36 seed {seed} (the restart part): {(fails36 == 0 ? "PASS" : fails36 + " FAILED")}; {CrashWatchRestart.Count} restarts in this Play");
        }
    }
}
