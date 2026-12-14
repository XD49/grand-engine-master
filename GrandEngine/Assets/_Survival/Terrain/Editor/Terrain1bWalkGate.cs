using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Terrain.EditorTools
{
    // TERRAIN-1b walk gate (Lead 12-14: "the real walker driving the window, not Place"). Survival_Terrain1b, seed 1, keys pressed
    // through the Input System as he would (F4 fast walk, Shift + W; the camera yaw steers):
    //   1. turn-back at a shift line: walk until the window shifts, then back and forth across that line; no thrash (hysteresis)
    //   2. 3 km out along the valley and back, at ~15 m/s (F4 x5, then the test multiplier raised to reach 15 m/s), round any
    //      slope it cannot climb; a footprint is noted every 250 m and must still be there on the way back
    //   every frame: no frame over 50 ms, no jump at a shift (world position and height over the ground), every shift taken by
    //   the walk rules (MoveRig) and the snow (SnowRig). Lines start T1BWALK. Windowed, about 15 minutes:
    //   -projectPath . -executeMethod GE.Survival.Terrain.EditorTools.Terrain1bWalkGate.RunAndQuit -logFile Logs/t1b_walk.log
    public static class Terrain1bWalkGate
    {
        const float Out = 3000f, MarkEvery = 250f, Wanted = 15f;
        static IEnumerator run; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static int errors, fails; static readonly List<string> lines = new List<string>(); static bool running, hooked;
        static Keyboard kb; static Mouse mouse; static readonly HashSet<Key> keys = new HashSet<Key>(); static InputSettings oldSettings;
        static double t0; const double LimitS = 1800;
        static string Stills => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-14_terrain1b_walk"));

        static void Log(string s) { lines.Add(s); Debug.Log("T1BWALK " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 6) lines.Add("error: " + msg + " | " + (stack ?? "").Split('\n')[0]); } }

        public static void RunAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("T1BWALK: stop Play first"); return; }
            errors = 0; fails = 0; lines.Clear(); keys.Clear(); running = true;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(Terrain1bScene.ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); t.newSeedEachPlay = false; t.seed = 1; // in memory only
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (!running) { if (!EditorApplication.isPlaying) { EditorApplication.update -= Step; EditorApplication.Exit(fails == 0 && errors == 0 ? 0 : 1); } return; }
            if (EditorApplication.timeSinceStartup - t0 > LimitS) { Done("timeout"); return; }
            if (EditorApplication.isPlaying && !hooked) { SetupKeys(); Hook(true); }
        }
        static void Done(string why)
        {
            running = false; Application.logMessageReceived -= OnLog;
            if (oldSettings) InputSystem.settings = oldSettings; CursorGate.Driven = false; if (hooked) Hook(false);
            if (why != "done") fails++;
            Log($"VERDICT {(fails == 0 && errors == 0 ? "PASS" : "FAIL")}: fails {fails}, errors {errors} ({why})");
            Directory.CreateDirectory(Stills); File.WriteAllText(Path.Combine(Stills, "walk_log.txt"), string.Join("\n", lines));
            Debug.Log("T1BWALK done\n" + string.Join("\n", lines));
            EditorApplication.isPlaying = false;
        }

        // ---- keys through the Input System, pumped at the start of each Update (as Fire2PlayGate) ----
        struct T1bEarly { }
        static void Early()
        {
            if (!running || !Application.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) { Done("done"); return; } }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); return; }
            if (kb == null || mouse == null) return;
            if (!kb.enabled) InputSystem.EnableDevice(kb); if (!mouse.enabled) InputSystem.EnableDevice(mouse);
            var ks = new KeyboardState(); foreach (var key in keys) ks.Set(key, true);
            InputSystem.QueueStateEvent(kb, ks); InputSystem.QueueStateEvent(mouse, new MouseState());
            InputSystem.Update();
        }
        static void SetupKeys()
        {
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(mouse); kb.MakeCurrent(); mouse.MakeCurrent();
            oldSettings = InputSystem.settings; var mine = Object.Instantiate(oldSettings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually; InputSystem.settings = mine; CursorGate.Driven = true;
        }
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(T1bEarly));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(T1bEarly), updateDelegate = Early });
                sys.subSystemList = list.ToArray(); loop.subSystemList[k] = sys;
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop); hooked = on;
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Tap(Key key) { keys.Add(key); yield return Frames(2); keys.Remove(key); yield return Frames(3); }

        // ---- the watch: every frame of a walk ----
        static TerrainOne T; static MoveRig M; static SnowRig S;
        static Vector3 World(Vector3 local) => T.WorldPos(local);
        static Vector3 Local(Vector3 world) => world - (T.WorldPos(Vector3.zero) - Vector3.zero);
        static int slowFrames, framesWatched, shiftFrames; static float worstFrame, worstJump, calmLift, shiftLift; static Vector3 lastWorld; static float lastOver; static int lastShifts; static bool watching;
        static float Over(Vector3 local) => local.y - T.Ground.GroundHeight(local.x, local.z); // over the bare ground (bilinear)
        static float lowestOverCollider = float.PositiveInfinity; static string lowestWhere = "";
        // the walker's feet over the ground collider under it (it sinks into the snow, never through the firm ground)
        static float OverCollider(Vector3 p)
        {
            float best = float.NegativeInfinity;
            foreach (var h in Physics.RaycastAll(p + Vector3.up * 3f, Vector3.down, 20f)) if (h.collider is not CharacterController && h.point.y > best) best = h.point.y;
            return float.IsNegativeInfinity(best) ? 99f : p.y - best;
        }
        static void Watch()
        {
            var p = T.Player.transform.position; var w = World(p); float dt = Time.unscaledDeltaTime, over = Over(p);
            bool shifted = T.Window.Shifts != lastShifts;
            if (watching)
            {
                framesWatched++; worstFrame = Mathf.Max(worstFrame, dt * 1000f);
                if (dt > 0.05f) { slowFrames++; if (slowFrames <= 8) Log($"slow frame {dt * 1000f:0} ms at {Flat(w).magnitude:0} m{(shifted ? $" (a shift: {T.Window.LastShiftMs:0.0} ms = keep {T.Window.LastKeepMs:0.0} + move {T.Window.LastMoveMs:0.0} + fill {T.Window.LastFillMs:0.0}; world {T.LastShiftWorldMs:0.0}, sync {T.LastShiftSyncMs:0.0})" : "")}"); }
                if (shifted)
                {
                    shiftFrames++;
                    // a shift that moved the walker wrong would show as a step of about a page (32 m); its own motion is speed x frame
                    float flat = Flat(w - lastWorld).magnitude, allowed = Mathf.Max(T.Player.Speed, 1f) * Time.deltaTime * 3f + 1f;
                    if (flat > allowed) { worstJump = Mathf.Max(worstJump, flat - allowed); Log($"JUMP at a shift: {flat:0.00} m in one frame (allowed {allowed:0.00})"); }
                    shiftLift = Mathf.Max(shiftLift, Mathf.Abs(over - lastOver));
                    if (T.Window.LastShiftMs > 30f) Log($"slow shift {T.Window.LastShiftMs:0.0} ms: keep {T.Window.LastKeepMs:0.0}, move {T.Window.LastMoveMs:0.0}, fill {T.Window.LastFillMs:0.0}; prints {M.Prints.PressedPoints} pressed / {M.Prints.HiddenPoints} hidden, pass log {M.Pack.PassLog}");
                }
                else calmLift = Mathf.Max(calmLift, Mathf.Abs(over - lastOver));
                if (T.Player.Grounded) { float oc = OverCollider(p); if (oc < lowestOverCollider) { lowestOverCollider = oc; lowestWhere = $"{Flat(w).magnitude:0} m out, slope {T.Gen.SlopeDeg(w.x, w.z):0} deg, {over:0.00} m over the bilinear ground"; } }
            }
            lastWorld = w; lastOver = over; lastShifts = T.Window.Shifts;
        }
        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);

        // the gentlest way toward the goal: headings within 90 deg of it, each judged by its steepest climb over the next 12 m
        static float Steer(Vector3 local, float goalYaw)
        {
            float bestYaw = goalYaw, bestCost = float.PositiveInfinity;
            for (int k = -6; k <= 6; k++)
            {
                float yaw = goalYaw + k * 15f, r = yaw * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
                float h0 = T.Ground.GroundHeight(local.x, local.z), worst = 0f;
                for (int q = 1; q <= 4; q++) { var at = local + dir * (3f * q); float h = T.Ground.GroundHeight(at.x, at.z); worst = Mathf.Max(worst, Mathf.Abs(h - h0) / (3f * q)); }
                float cost = (worst > 0.55f ? 10f + worst : worst) + Mathf.Abs(k) * 0.04f;
                if (cost < bestCost) { bestCost = cost; bestYaw = yaw; }
            }
            return bestYaw;
        }

        // walk with Shift + W toward `goal` (world) until within `near` m or `maxS` s; the camera yaw steers (the gentlest heading
        // toward the goal); when it stops gaining it sidesteps 60 deg, left then right
        static IEnumerator WalkTo(Vector3 goal, float near, float maxS, System.Action<Vector3> each = null, System.Func<bool> stop = null)
        {
            float start = Time.time, lastGain = Time.time, best = float.PositiveInfinity, dodgeUntil = 0f, dodge = 60f, steerAt = -1f, yaw = T.Camera.Yaw;
            keys.Add(Key.W); keys.Add(Key.LeftShift);
            while (Time.time - start < maxS)
            {
                var p = T.Player.transform.position; var w = World(p); var to = Flat(goal - w); float d = to.magnitude;
                if (d < near || (stop != null && stop())) break;
                if (d < best - 2f) { best = d; lastGain = Time.time; }
                float goalYaw = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
                if (Time.time >= steerAt) { yaw = d > 15f ? Steer(p, goalYaw) : goalYaw; steerAt = Time.time + 0.25f; }
                if (Time.time - lastGain > 5f && Time.time > dodgeUntil) { dodgeUntil = Time.time + 3f; dodge = -dodge; lastGain = Time.time + 3f; stuckCount++; if (stuckCount <= 5) Log($"stuck: sidestep at {Flat(w).magnitude:0} m from the start"); }
                T.Camera.Yaw = Time.time < dodgeUntil ? goalYaw + dodge : yaw;
                Watch(); each?.Invoke(w);
                yield return null;
            }
            keys.Remove(Key.W); keys.Remove(Key.LeftShift);
        }
        static int stuckCount;
        static float DeepestPrint(Vector3 world, float r = 1.2f)
        {
            var pr = M.Prints; var g = T.Ground; var l = Local(world); float f = pr.Fine, best = 0f;
            int ci = Mathf.RoundToInt((l.x - g.Origin.x) / f), cj = Mathf.RoundToInt((l.z - g.Origin.y) / f), n = Mathf.CeilToInt(r / f);
            for (int dj = -n; dj <= n; dj++) for (int di = -n; di <= n; di++) best = Mathf.Max(best, pr.PressAt(ci + di, cj + dj));
            return best;
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(M = Object.FindAnyObjectByType<MoveRig>()) || !M.Ready)) yield return null;
            S = Object.FindAnyObjectByType<SnowRig>();
            if (!T || !T.Ready || !M || !M.Ready) { Log("STUCK the scene did not get ready"); fails++; yield break; }
            if (T.Window == null) { Log("STUCK no window (the scene must force it)"); fails++; yield break; }
            Check($"the walk rules run on the terrain host (MoveRig host {M.Host?.GetType().Name}, prints bound {(M.Prints && M.Prints.Data == T.Ground)})", M.Host == (IGroundHost)T && M.Prints && M.Prints.Data == T.Ground);
            Check($"born snow on the land ({T.Ground.SnowAt(T.Ground.Nx / 2, T.Ground.Nz / 2):0.00} m at the centre)", T.Ground.SnowAt(T.Ground.Nx / 2, T.Ground.Nz / 2) > 0.1f);
            yield return Frames(30);
            var axis = new Vector3(T.Gen.Axis.x, 0f, T.Gen.Axis.y).normalized; var home = World(T.Player.transform.position);
            lastWorld = home; lastOver = Over(T.Player.transform.position); lastShifts = T.Window.Shifts;

            // 1. turn-back at a shift line (plain walking speed with F4: the speed he will use)
            yield return Tap(Key.F4);
            Check("F4 turns the fast walk on (x5 in the walk rules too)", T.Fast && Mathf.Approximately(T.Player.TestSpeedX, 5f));
            watching = true; int s0 = T.Window.Shifts;
            yield return WalkTo(home + axis * 400f, 2f, 120f, null, () => T.Window.Shifts > s0);
            int sAt = T.Window.Shifts; Log($"walked out to the first shift: {sAt - s0} shift(s), {Flat(World(T.Player.transform.position) - home).magnitude:0} m");
            var line = World(T.Player.transform.position); int before = T.Window.Shifts;
            for (int k = 0; k < 4; k++)
            {
                yield return WalkTo(line - axis * 40f, 1.5f, 30f);
                yield return WalkTo(line + axis * 40f, 1.5f, 30f);
            }
            int thrash = T.Window.Shifts - before;
            Check($"turn-back at a shift line: 4 x back and forth 40 m either side gives {thrash} shift(s) (hysteresis: none)", thrash == 0);
            yield return WalkTo(home, 3f, 120f);

            // 2. 3 km out and back at ~15 m/s
            var sp0 = World(T.Player.transform.position); float tS = Time.time;
            yield return WalkTo(home + axis * 300f, 3f, 60f);
            float measured = Flat(World(T.Player.transform.position) - sp0).magnitude / Mathf.Max(0.1f, Time.time - tS);
            Log($"F4 speed in 0.3 m of loose snow: {measured:0.0} m/s");
            T.Player.TestSpeedX = Mathf.Clamp(5f * Wanted / Mathf.Max(1f, measured), 5f, 12f);
            Log($"test multiplier x{T.Player.TestSpeedX:0.0} for ~{Wanted:0} m/s");
            var marks = new List<(Vector3 W, float Depth)>(); float nextMark = MarkEvery; int pendingAt = -1; int frameN = 0; int shifts0 = T.Window.Shifts, moveShifts0 = M.ShiftsTaken, snowShifts0 = S ? S.WorldShifts : 0;
            float tOut = Time.time; float dist0 = Vector3.Dot(World(T.Player.transform.position) - home, axis);
            float fastest = 0f, pathOut = 0f; Vector3 prevW = World(T.Player.transform.position);
            yield return WalkTo(home + axis * Out, 4f, 600f, w =>
            {
                pathOut += Flat(w - prevW).magnitude; prevW = w; fastest = Mathf.Max(fastest, T.Player.Speed);
                float along = Vector3.Dot(w - home, axis);
                frameN++;
                if (along >= nextMark) { nextMark += MarkEvery; marks.Add((w, -1f)); pendingAt = frameN; }
                if (pendingAt > 0 && frameN - pendingAt >= 10) { var mk = marks[marks.Count - 1]; marks[marks.Count - 1] = (mk.W, DeepestPrint(mk.W)); pendingAt = -1; }
            });
            float outS = Time.time - tOut, reached = Vector3.Dot(World(T.Player.transform.position) - home, axis);
            Log($"out: {reached:0} m along the valley ({pathOut:0} m walked) in {outS:0} s = {pathOut / Mathf.Max(1f, outS):0.0} m/s mean, {fastest:0.0} m/s top; shifts {T.Window.Shifts - shifts0}");
            // the footprints as they are now (the window may have moved past the first ones: they are kept with their pages)
            yield return Frames(5);
            Check($"reached {Out:0} m out along the valley (on foot)", reached >= Out - 10f);
            yield return WalkTo(home + axis * 40f, 4f, 600f);
            int pressedAtMark = 0; foreach (var mk in marks) if (mk.Depth > 0.03f) pressedAtMark++;
            Check($"a footprint at each 250 m mark when made: {pressedAtMark}/{marks.Count} (deepest {(marks.Count > 0 ? marks[0].Depth * 100f : 0f):0.0} cm at the first)", marks.Count >= 10 && pressedAtMark == marks.Count);
            // back home, then out again to the first five marks (their pages left the window at 3 km and came back) and read each print
            int kept = 0, checkedN = 0; var miss = new List<string>();
            foreach (var mk in marks)
            {
                if (checkedN == 5) break;
                yield return WalkTo(mk.W, 25f, 120f); checkedN++;
                float dpt = DeepestPrint(mk.W, 1.5f);
                if (dpt > 0.5f * mk.Depth && dpt > 0.02f) kept++; else miss.Add($"{Vector3.Dot(mk.W - home, axis):0} m ({mk.Depth * 100f:0.0} -> {dpt * 100f:0.0} cm)");
            }
            Check($"footprints kept: {kept}/{checkedN} marks still pressed when revisited{(miss.Count > 0 ? " | missing " + string.Join(", ", miss) : "")}", kept == checkedN && checkedN > 0);

            watching = false;
            int ws = T.Window.Shifts;
            Check($"no frame over 50 ms while walking ({slowFrames} of {framesWatched}; worst {worstFrame:0} ms; worst shift {T.Window.WorstShiftMs:0.0} ms; pages made late {T.Window.PagesMadeLate})", slowFrames == 0);
            Check($"no jump at a shift ({shiftFrames} shift frames; worst extra step {worstJump:0.00} m; height over the ground changed by {shiftLift * 100f:0.0} cm at a shift vs {calmLift * 100f:0.0} cm in calm frames)", worstJump <= 0f && shiftLift <= calmLift + 0.01f);
            Check($"never through the ground collider (lowest {lowestOverCollider:0.00} m over it, {lowestWhere}; {stuckCount} sidesteps)", lowestOverCollider > -0.05f);
            Check($"every shift taken: window {ws}, walk rules {M.ShiftsTaken}, prints {M.Prints.ShiftsTaken}, snow {(S ? S.WorldShifts.ToString() : "-")}", M.ShiftsTaken == ws && M.Prints.ShiftsTaken == ws && (!S || S.WorldShifts == ws));
            Log($"kept pages {T.Window.KeptPages}, offset {T.Window.Offset}");
            T.Player.TestSpeedX = 1f;
        }
    }
}
