using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Dig2;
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
    //   WALK-15 (Lead 12-16): the frame-time check runs at a 15 m/s top speed (the planned vehicle speed; 26 m/s peaks were far above
    //   anything the player can reach). The first 600 m out run uncapped (about 26 m/s at peaks): frames over 50 ms there are logged only.
    //   every frame: no frame over 50 ms, no jump at a shift (world position and height over the ground), every shift taken by
    //   the walk rules (MoveRig) and the snow (SnowRig). Lines start T1BWALK. Windowed, about 15 minutes:
    //   -projectPath . -executeMethod GE.Survival.Terrain.EditorTools.Terrain1bWalkGate.RunAndQuit -logFile Logs/t1b_walk.log
    public static class Terrain1bWalkGate
    {
        const float Out = 3000f, MarkEvery = 250f, Wanted = 15f;
        static IEnumerator run; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static int errors, fails; static readonly List<string> lines = new List<string>(); static bool running, hooked;
        static Keyboard kb; static Mouse mouse; static readonly HashSet<Key> keys = new HashSet<Key>(); static InputSettings oldSettings;
        static string seedNote = ""; static bool LandShort; static double t0; const double LimitS = 5400;
        static string Stills => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-14_terrain1b_walk"));

        static void Log(string s) { lines.Add(s); Debug.Log("T1BWALK " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 6) lines.Add("error: " + msg + " | " + (stack ?? "").Split('\n')[0]); } }

        // TRACK-1 (director 12-14: the trodden path drawn elsewhere on the way back, square plates at its edge): 150 m out across the
        // shifts (220 m: the window shifts past 64 m by 32 m pages) and back on the same route, F4 fast walk; the drawn path must lie under every walked point and every hidden ground point
        //   -projectPath . -executeMethod GE.Survival.Terrain.EditorTools.Terrain1bWalkGate.RunTrackAndQuit -logFile Logs/t1b_track.log
        static bool trackOnly, gapOnly;
        public static void RunTrackAndQuit() { trackOnly = true; RunAndQuit(); }
        public static void RunGapAndQuit() { gapOnly = true; RunAndQuit(); }
        static bool viewOnly; public static void RunViewAndQuit() { viewOnly = true; RunAndQuit(); }
        // PROF-1 (director: frame drops while playing, 12-15): a plain walk (no F4), 120 s each: as it starts, then falling snow off,
        // then the fog out to 500 m (its farthest step); the frame times and what they went on, by the profiler's own markers
        // RAPIDS-1: stills of the nearest rapid to the spawn (-walkSeed N is the seed itself here): one at eye height on the bank, one top-down
        static bool rapidOnly; public static void RunRapidStillsAndQuit() { rapidOnly = true; RunAndQuit(); }
        // SHORE-2/3 (the river surface is new): walk across a frozen reach and along an open bank (no fall-through, reach the far
        // side), the ice seam from eye height and top, a junction where ice meets open water; -walkSeed N is the seed
        static bool shoreOnly; public static void RunShoreWalkAndQuit() { shoreOnly = true; rapidOnly = true; RunAndQuit(); }
        static bool profileOnly; public static void RunProfileAndQuit() { profileOnly = true; RunAndQuit(); }
        public static void RunAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("T1BWALK: stop Play first"); return; }
            errors = 0; fails = 0; lines.Clear(); keys.Clear(); running = true;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(Terrain1bScene.ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); t.newSeedEachPlay = false; t.seed = 1; // in memory only
            t.shape.valley.fromNet = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-valleyNet") >= 0; // VALLEY-NET-1 stage B (in memory only)
            // the land walls the start valley in on many seeds (no way out under ~24 deg on seed 1): walk on the first seed with a
            // 3 km route the walk rules can climb (under 20 deg on the 12 m route grid)
            seedNote = "";
            // -walkSeed N: start the search at seed N (B2: walk seeds 1-4 in turn)
            var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-walkSeed"), first = 1;
            if (ai >= 0 && ai + 1 < args.Length && int.TryParse(args[ai + 1], out int fs)) first = Mathf.Max(1, fs);
            if (rapidOnly) { t.seed = first; seedNote = $"seed {first} (rapid stills)"; }
            else for (int sd = first; sd <= 40; sd++)
            {
                var path = Route(new TerrainGen(sd, t.shape) { Scale = TerrainOne.Scales[0], KeepFloorM = TerrainOne.ScaleKeepFloorM[0] }, Vector3.zero, Out, 0.36f, out var n);
                if (path.Count > 0) { t.seed = sd; seedNote += $"seed {sd}: {n}"; break; }
                if (sd <= first + 2) seedNote += $"seed {sd}: {n}; ";
                if (sd == 40) { t.seed = 1; seedNote += "none of seeds 1-40 has a way 3 km out the walk rules can climb (under 20 deg, no 3 m piece over 26 deg, no ledge point over 28 deg); seed 1"; }
            }
            jobs.Clear(); jobs.Push(shoreOnly ? ShoreWalk() : rapidOnly ? RapidStills() : profileOnly ? ProfileWalk() : viewOnly ? ViewGate() : gapOnly ? GapGate() : trackOnly ? TrackGate() : Gate()); t0 = EditorApplication.timeSinceStartup;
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
            InputSystem.QueueStateEvent(kb, ks); InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left, mouseLeft));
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
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Tap(Key key) { keys.Add(key); yield return Frames(2); keys.Remove(key); yield return Frames(3); }

        // ---- the watch: every frame of a walk ----
        static TerrainOne T; static MoveRig M; static SnowRig S; static Dig2Rig D; static bool mouseLeft;
        static Vector3 World(Vector3 local) => T.WorldPos(local);
        static Vector3 Local(Vector3 world) => world - (T.WorldPos(Vector3.zero) - Vector3.zero);
        static bool fastLeg; static int fastSlow; static float fastWorst, fastTop;
        static int slowFrames, framesWatched, shiftFrames, liftLogs; static float lastGround = float.NaN, lastSurf = float.NaN, shiftGround; static float worstFrame, worstJump, calmLift, shiftLift; static Vector3 lastWorld; static float lastOver; static int lastShifts; static bool watching;
        static float Over(Vector3 local) => local.y - T.Ground.GroundHeight(local.x, local.z); // over the bare ground (bilinear)
        static readonly List<float> frameMs = new List<float>();
        // what a slow frame spent its time on (the profiler's own markers, last frame's value)
        static readonly string[] Marks = { "FixedUpdate.PhysicsFixedUpdate", "Physics.Simulate", "Physics.SyncColliderTransform", "Physics.Processing", "Update.ScriptRunBehaviourUpdate", "PreLateUpdate.ScriptRunBehaviourLateUpdate", "PostLateUpdate.FinishFrameRendering", "GC.Collect", "Mesh.Bake Scaled Mesh PhysX CollisionData", "Physics.BakeCollisionMeshes", "EditorLoop",
            "GroundChunks.LateUpdate() [Invoke]", "GroundChunks.Update() [Invoke]", "FarLand.LateUpdate() [Invoke]", "Skirts.LateUpdate() [Invoke]", "SnowPrints.LateUpdate() [Invoke]", "SnowRig.LateUpdate() [Invoke]", "SnowRig.Update() [Invoke]", "MoveRig.LateUpdate() [Invoke]", "MoveRig.Update() [Invoke]", "TerrainOne.Update() [Invoke]", "Dig2Rig.Update() [Invoke]", "GE.Chunks.Ring", "GE.Chunks.Recheck", "GE.Chunks.Flush", "GE.Chunks.Bake", "GE.Prints.Late", "GE.Prints.Heights", "GE.Prints.Verts", "GE.Prints.Upload", "GE.FarLand.Late", "GE.Skirts.Late", "GE.SnowRig.Late", "GE.MoveRig.Late" };
        static List<Unity.Profiling.ProfilerRecorder> recs;
        static string SlowWhy()
        {
            if (recs == null) { recs = new List<Unity.Profiling.ProfilerRecorder>(); foreach (var m in Marks) recs.Add(Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, m)); }
            var sb = new System.Text.StringBuilder();
            for (int k = 0; k < recs.Count; k++) if (recs[k].Valid && recs[k].LastValue > 1000000) sb.Append($" {Marks[k]} {recs[k].LastValue / 1e6:0.0}");
            if (M && M.Prints) sb.Append($" (prints built {M.Prints.LastTiles} tiles, {M.Prints.LastNearTiles} within {M.Prints.NearAllM:0} m)");
            if (T && T.Chunks) sb.Append($" (chunks rebuilt {T.Chunks.LastTickRebuilds}, baked {T.Chunks.LastTickBakes}, waiting {T.Chunks.Waiting}, near bakes put off so far {T.Chunks.NearBakesDeferred}{(T.Chunks.LastTickShift ? ", its shift frame" : "")})");
            return sb.Length > 0 ? " | ms:" + sb : " | no marker over 2 ms";
        }
        static string FrameNote() { if (frameMs.Count == 0) return ""; var c = new List<float>(frameMs); c.Sort(); return $"; calm frames median {c[c.Count / 2]:0} ms, 99% {c[(int)(c.Count * 0.99f)]:0} ms"; }
        static float lowestOverCollider = float.PositiveInfinity; static string lowestWhere = "";
        // the walker's feet over the ground collider under it (it sinks into the snow, never through the firm ground)
        static string overHit = ""; static int hitDumps;
        static float OverCollider(Vector3 p)
        {
            float best = float.NegativeInfinity;
            // the ground only (the chunk colliders): a tree or a stone overhead is not the floor
            foreach (var h in Physics.RaycastAll(p + Vector3.up * 3f, Vector3.down, 20f))
                if (h.collider.transform.parent && h.collider.transform.parent.parent == T.Chunks.transform && h.distance > 0f && h.point.y > best) { best = h.point.y; overHit = $"{h.collider.name} hit {h.distance:0.000} m down the ray, normal {h.normal.y:0.00}"; }
            if (!float.IsNegativeInfinity(best) && p.y - best < -0.05f && hitDumps++ < 3)
            {
                var sb = new System.Text.StringBuilder($"collider over the feet at {p}: ");
                foreach (var h in Physics.RaycastAll(p + Vector3.up * 3f, Vector3.down, 20f)) sb.Append($"[{h.collider.name} y {h.point.y:0.00} d {h.distance:0.000} n {h.normal}] ");
                var c = T.Chunks.transform; for (int q = 0; q < c.childCount; q++) { var mc = c.GetChild(q).GetComponentInChildren<MeshCollider>(); if (mc && mc.bounds.Contains(p + Vector3.up * 3f)) sb.Append($"| {mc.name} bounds {mc.bounds.min.y:0.0}..{mc.bounds.max.y:0.0} pos {mc.transform.position}"); }
                Log(sb.ToString());
            }
            return float.IsNegativeInfinity(best) ? 99f : p.y - best;
        }
        static void Watch()
        {
            var p = T.Player.transform.position; var w = World(p); float dt = Time.unscaledDeltaTime, over = Over(p);
            bool shifted = T.Window.Shifts != lastShifts;
            if (watching)
            {
                framesWatched++; worstFrame = Mathf.Max(worstFrame, dt * 1000f); if (!shifted && frameMs.Count < 200000) frameMs.Add(dt * 1000f);
                if (recs == null) SlowWhy();
                if (fastLeg) { fastWorst = Mathf.Max(fastWorst, dt * 1000f); fastTop = Mathf.Max(fastTop, T.Player.Speed); } // every fast-leg frame (the log said 'worst 0' when none was slow)
                if (dt > 0.05f && fastLeg) { fastSlow++; if (fastSlow <= 10) Log(SlowWhy() + $" <- fast leg (logged only): {dt * 1000f:0} ms at speed {T.Player.Speed:0.0}"); }
                else if (dt > 0.05f) { slowFrames++; if (slowFrames <= 30) Log(SlowWhy() + $" <- slow frame {dt * 1000f:0} ms at {Flat(w).magnitude:0} m, world ({w.x:0}, {w.z:0}), speed {T.Player.Speed:0.0}{(shifted ? $" (a shift: {T.Window.LastShiftMs:0.0} ms = keep {T.Window.LastKeepMs:0.0} + move {T.Window.LastMoveMs:0.0} + fill {T.Window.LastFillMs:0.0}; world {T.LastShiftWorldMs:0.0}, sync {T.LastShiftSyncMs:0.0})" : "")}"); }
                if (shifted)
                {
                    shiftFrames++;
                    // a shift that moved the walker wrong would show as a step of about a page (32 m); its own motion is speed x frame
                    float flat = Flat(w - lastWorld).magnitude, allowed = Mathf.Max(T.Player.Speed, 1f) * Time.deltaTime * 3f + 1f;
                    if (flat > allowed) { worstJump = Mathf.Max(worstJump, flat - allowed); Log($"JUMP at a shift: {flat:0.00} m in one frame (allowed {allowed:0.00})"); }
                    // LAND-W (12-16): the shift itself must not move the ground: the same world point (last frame's) read from the new window
                    if (!float.IsNaN(lastGround)) { var lw = Local(lastWorld); float dg = Mathf.Abs(T.Ground.GroundHeight(lw.x, lw.z) - lastGround); /* the bare ground (the snow top takes the walker's own prints that frame) */ shiftGround = Mathf.Max(shiftGround, dg); if (dg > 0.01f && liftLogs++ < 6) Log($"GROUND moved at a shift: {dg * 100f:0.0} cm at world ({lastWorld.x:0}, {lastWorld.z:0})"); }
                    if (Mathf.Abs(over - lastOver) > calmLift + 0.01f && liftLogs++ < 6) Log($"LIFT at a shift: over the ground {lastOver:0.00} -> {over:0.00} m at {Flat(w).magnitude:0} m out, world ({w.x:0}, {w.z:0}), slope {T.Gen.SlopeDeg(w.x, w.z):0} deg, speed {T.Player.Speed:0.0}, grounded {T.Player.Grounded}, calm worst so far {calmLift * 100f:0.0} cm");
                    shiftLift = Mathf.Max(shiftLift, Mathf.Abs(over - lastOver));
                    if (T.Window.LastShiftMs > 25f) Log($"slow shift {T.Window.LastShiftMs:0.0} ms: keep {T.Window.LastKeepMs:0.0} (copy {T.Window.Data.ExportCoreMs:0.0}, rigs {T.Window.Data.ExportListenMs:0.0}), move {T.Window.LastMoveMs:0.0} (copy {T.Window.Data.ShiftCoreMs:0.0}, rigs {T.Window.Data.ShiftListenMs:0.0}), fill {T.Window.LastFillMs:0.0} (put back {T.Window.Data.ImportCoreMs:0.0}, rigs {T.Window.Data.ImportListenMs:0.0}); prints {M.Prints.PressedPoints} pressed / {M.Prints.HiddenPoints} hidden, pass log {M.Pack.PassLog}");
                }
                else calmLift = Mathf.Max(calmLift, Mathf.Abs(over - lastOver));
                if (T.Player.Grounded) { float oc = OverCollider(p); if (oc < lowestOverCollider) { lowestOverCollider = oc; lowestWhere = $"{Flat(w).magnitude:0} m out, slope {T.Gen.SlopeDeg(w.x, w.z):0} deg, {over:0.00} m over the bilinear ground, {overHit}{(shifted ? ", a shift frame" : "")}"; } }
            }
            lastWorld = w; lastOver = over; lastShifts = T.Window.Shifts; { var lw = Local(w); lastGround = T.Ground.GroundHeight(lw.x, lw.z); lastSurf = T.Ground.SurfaceHeight(lw.x, lw.z); }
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
        // onRoute: the route is already walkable: head straight for the point; stuck 4 s = give up (lastStuck), the caller backs up
        static bool lastStuck;
        static IEnumerator WalkTo(Vector3 goal, float near, float maxS, System.Action<Vector3> each = null, System.Func<bool> stop = null, bool onRoute = false)
        {
            lastStuck = false;
            float start = Time.time, lastGain = Time.time, best = float.PositiveInfinity, dodgeUntil = 0f, dodge = 60f, steerAt = -1f, yaw = T.Camera.Yaw;
            keys.Add(Key.W); keys.Add(Key.LeftShift);
            while (Time.time - start < maxS)
            {
                var p = T.Player.transform.position; var w = World(p); var to = Flat(goal - w); float d = to.magnitude;
                if (d < near || (stop != null && stop())) break;
                if (d < best - 2f) { best = d; lastGain = Time.time; }
                float goalYaw = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
                if (onRoute)
                {
                    if (Time.time - lastGain > 4f) { lastStuck = true; stuckCount++; if (stuckCount <= 12 || stuckCount % 20 == 0) Log($"stuck #{stuckCount} on the route at {Flat(w).magnitude:0} m from the start; {StuckWhy(p, goalYaw)}"); break; }
                    T.Camera.Yaw = goalYaw; Watch(); each?.Invoke(w); yield return null; continue;
                }
                if (Time.time >= steerAt) { yaw = d > 15f ? Steer(p, goalYaw) : goalYaw; steerAt = Time.time + 0.25f; }
                if (Time.time - lastGain > 5f && Time.time > dodgeUntil) { dodgeUntil = Time.time + 3f; dodge = -dodge; lastGain = Time.time + 3f; stuckCount++; if (stuckCount <= 12 || stuckCount % 20 == 0) Log($"stuck #{stuckCount}: sidestep at {Flat(w).magnitude:0} m from the start; {StuckWhy(p, goalYaw)}"); }
                T.Camera.Yaw = Time.time < dodgeUntil ? goalYaw + dodge : yaw;
                Watch(); each?.Invoke(w);
                yield return null;
            }
            keys.Remove(Key.W); keys.Remove(Key.LeftShift);
        }
        static int stuckCount;
        static string StuckWhy(Vector3 local, float yaw)
        {
            float r = yaw * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
            float h0 = T.Ground.GroundHeight(local.x, local.z), h3 = T.Ground.GroundHeight(local.x + dir.x * 3f, local.z + dir.z * 3f);
            string hit = Physics.Raycast(local + Vector3.up * 0.5f, dir, out var hh, 3f) && hh.collider is not CharacterController ? $"{hh.collider.name} at {hh.distance:0.0} m" : "nothing";
            var w = World(local);
            return $"at world ({w.x:0}, {w.z:0}), climb ahead {Mathf.Atan2(h3 - h0, 3f) * Mathf.Rad2Deg:0} deg, gen slope {T.Gen.SlopeDeg(w.x, w.z):0} deg, speed {T.Player.Speed:0.0}, grounded {T.Player.Grounded}, over ground {Over(local):0.00}, in front {hit}";
        }
        // a walkable route from `from` (world) to any point `dist` m away: Dijkstra on a 25 m grid of the generator's heights, steep
        // steps barred (the valley ends in walls about 1 km out; the way out is a side valley or a ramp)
        static List<Vector3> Route(Vector3 from, float dist, out string note)
        {
            string tried = "";
            foreach (float lim in new[] { 0.32f, 0.36f, 0.40f })
            {
                var p = Route(T.Gen, from, dist, lim, out note); tried += $"{Mathf.Atan(lim) * Mathf.Rad2Deg:0} deg: {note}; ";
                if (p.Count > 0) { note = tried; return p; }
            }
            // the land walls this start in: the farthest walkable point instead (the walk goes out and back there until 3 km walked)
            var fp = Route(T.Gen, from, dist, 0.36f, out note, true); LandShort = fp.Count > 0; note = tried + "farthest instead: " + note; return fp;
        }
        // B2: water over the ground with ice too thin to stand on (open by design: mouths, riffles); the route keeps 6 m clear of it
        static bool OpenWater(TerrainGen g, float x, float z)
        {
            for (int q = 0; q < 9; q++)
            {
                float px = x + (q % 3 - 1) * 6f, pz = z + (q / 3 - 1) * 6f, wl = g.WaterLevel(px, pz, out float ice, out _);
                if (wl > g.Height(px, pz) && ice < GroundData.MinWalkIce) return true;
            }
            return false;
        }
        static List<Vector3> Route(TerrainGen g, Vector3 from, float dist, float MaxSlope, out string note, bool orFarthest = false)
        {
            const float C = 12f; int R = Mathf.CeilToInt((dist + 400f) / C), N = 2 * R + 1;
            var h = new float[N * N];
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) h[j * N + i] = g.Height(from.x + (i - R) * C, from.z + (j - R) * C);
            var cost = new float[N * N]; var prev = new int[N * N]; var steepAt = new sbyte[N * N];
            for (int k = 0; k < cost.Length; k++) { cost[k] = float.PositiveInfinity; prev[k] = -1; }
            int start = R * N + R; cost[start] = 0f; var open = new SortedSet<(float, int)> { (0f, start) }; int goal = -1, farCell = start; float far = 0f;
            while (open.Count > 0)
            {
                var top = open.Min; open.Remove(top); int c = top.Item2; if (top.Item1 > cost[c]) continue;
                int ci = c % N, cj = c / N;
                float out1 = new Vector2(ci - R, cj - R).magnitude * C; if (out1 > far) { far = out1; farCell = c; }
                if (out1 >= dist) { goal = c; break; }
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue; int ni = ci + di, nj = cj + dj; if (ni < 0 || nj < 0 || ni >= N || nj >= N) continue;
                    int n = nj * N + ni; float len = C * ((di != 0 && dj != 0) ? 1.4142f : 1f), sl = Mathf.Abs(h[n] - h[c]) / len;
                    // the cliff bands sit between the 12 m points: every 3 m piece of the step must stay under 26 deg (the walk rules
                    // slide on snow from 33)
                    if (sl <= MaxSlope)
                    {
                        float hp = h[c];
                        for (int q = 1; q <= 4 && sl <= MaxSlope; q++)
                        {
                            float f = q / 4f, hq = q == 4 ? h[n] : g.Height(from.x + (ci + di * f - R) * C, from.z + (cj + dj * f - R) * C);
                            if (Mathf.Abs(hq - hp) / (len * 0.25f) > 0.5f) sl = 99f; hp = hq;
                        }
                    }
                    if (sl > MaxSlope) continue;
                    if (steepAt[n] == 0) steepAt[n] = (sbyte)(g.SlopeDeg(from.x + (ni - R) * C, from.z + (nj - R) * C, 2f) > 28f || OpenWater(g, from.x + (ni - R) * C, from.z + (nj - R) * C) ? 1 : -1);
                    if (steepAt[n] > 0) continue; // the point itself on a ledge by a face, or in open water (a lake's mouth, an open riffle)
                    float nc = cost[c] + len * (1f + 6f * sl * sl);
                    if (nc < cost[n]) { cost[n] = nc; prev[n] = c; open.Add((nc, n)); }
                }
            }
            var path = new List<Vector3>();
            if (goal < 0 && orFarthest && far > 300f) goal = farCell;
            if (goal < 0) { note = $"no route (farthest {far:0} m)"; return path; }
            for (int c = goal; c >= 0; c = prev[c]) path.Add(new Vector3(from.x + (c % N - R) * C, 0f, from.z + (c / N - R) * C));
            path.Reverse(); path[0] = from;
            float len2 = 0f; for (int k = 1; k < path.Count; k++) len2 += Flat(path[k] - path[k - 1]).magnitude;
            note = $"route {path.Count} points, {len2:0} m long to {dist:0} m out"; return path;
        }
        // walk the route's points from index a to b (either way)
        static IEnumerator Follow(List<Vector3> path, int a, int b, System.Action<Vector3> each = null)
        {
            int step = b >= a ? 1 : -1;
            for (int k = a; k != b + step; k += step) yield return RouteStep(path, k, step, k == b ? 3f : 3f, each);
        }
        // one route point; stuck: back up two points and come again (up to 4 times), then go on from where it is
        static IEnumerator RouteStep(List<Vector3> path, int k, int step, float near, System.Action<Vector3> each)
        {
            for (int tryN = 0; tryN < 5; tryN++)
            {
                yield return WalkTo(path[k], near, 60f, each, null, true);
                if (!lastStuck) yield break;
                // a pit or a stone in the way (the home dig hole): steer round it, sidesteps allowed
                yield return WalkTo(path[k], near, 20f, each);
                if (Flat(path[k] - World(T.Player.transform.position)).magnitude < near + 0.5f) yield break;
                int back = Mathf.Clamp(k - 2 * step, 0, path.Count - 1);
                yield return WalkTo(path[back], 4f, 20f, each, null, true);
            }
            retriesGivenUp++;
        }
        static int retriesGivenUp;
        // dig as he digs: the tool key, the crosshair on the ground in reach, the left mouse held. Returns the dug point (world) and
        // the land's top there (bare ground + snow) after, or null if no swing landed
        static Vector3? dugAt; static float dugTop, dugBefore;
        static float GroundAt(Vector3 world) { var l = Local(world); return T.Ground.GroundHeight(l.x, l.z); }
        static float TopAt(Vector3 world) { var l = Local(world); return T.Ground.SurfaceHeight(l.x, l.z); }
        static IEnumerator DigHere(string where)
        {
            dugAt = null; mouseLeft = false;
            if (!D || !D.Ready) { Check($"the dig tools are on the window ({where})", false); yield break; }
            float pitch0 = T.Camera.Pitch;
            // aim well inside the reach (about 3 m), not at its edge: each scoop deepens the spot and moves the aim ~0.5 m further (walk-1 fault 12-16)
            for (float p = 20f; p <= 80f && !AimNear(); p += 5f) { T.Camera.Pitch = p; yield return Frames(3); }
            if (!(D.HasAim && D.AimInReach)) { Check($"the crosshair finds ground in reach ({where})", false); T.Camera.Pitch = pitch0; yield break; }
            var aim = World(D.AimPoint); dugBefore = TopAt(aim);
            float snow0 = D.SnowMoved, soil0 = D.Soil; int sw0 = D.Swings;
            // shovel: three scoops, each held, then turned 100 deg to throw it aside (the load lands at the crosshair on release)
            yield return Tap(Key.Digit1); float yaw0 = T.Camera.Yaw;
            for (int k = 0; k < 3; k++)
            {
                T.Camera.Yaw = yaw0; yield return Seconds(0.4f);
                mouseLeft = true; yield return Seconds(1.2f); T.Camera.Yaw = yaw0 + 100f; yield return Seconds(0.3f); mouseLeft = false; yield return Seconds(1.2f);
            }
            T.Camera.Yaw = yaw0; yield return Seconds(0.5f);
            float snowMoved = D.SnowMoved - snow0; int shovelSwings = D.Swings - sw0; float afterShovel = TopAt(aim);
            // pick: held 4 s (it keeps swinging while held)
            yield return Tap(Key.Digit2);
            for (float p = 20f; p <= 80f && !AimNear(); p += 5f) { T.Camera.Pitch = p; yield return Frames(3); }
            string pickState = $"tool {D.Tool}, aim {D.HasAim}, in reach {D.AimInReach}";
            mouseLeft = true; yield return Seconds(4f); pickState += $", said '{D.Status}'"; mouseLeft = false; yield return Seconds(1f);
            float soil = D.Soil - soil0; int pickSwings = D.Swings - sw0 - shovelSwings;
            dugTop = TopAt(aim); dugAt = aim; T.Camera.Pitch = pitch0;
            Check($"dig {where}: shovel (key 1 + held mouse) {shovelSwings} swings, {snowMoved:0.000} snow moved, top {dugBefore:0.00} -> {afterShovel:0.00} m; pick (key 2) {pickSwings} swings, {soil:0.000} soil, top -> {dugTop:0.00} m ({pickState})",
                shovelSwings > 0 && snowMoved > 0f && afterShovel < dugBefore - 0.05f && pickSwings > 0 && soil > 0f && dugTop < afterShovel - 0.01f);
            yield return Tap(Key.Digit1);
        }
        static bool AimNear() => D.HasAim && D.AimInReach && Vector3.Distance(T.Player.transform.position + Vector3.up * 1.2f, D.AimPoint) <= 3.1f;
        static float SnowHere(Vector3 world) { var l = Local(world); T.Ground.Nearest(l.x, l.z, out int i, out int j); return T.Ground.SnowAt(i, j); }
        static float DeepestPrint(Vector3 world, float r = 1.2f)
        {
            var pr = M.Prints; var g = T.Ground; var l = Local(world); float f = pr.Fine, best = 0f;
            int ci = Mathf.RoundToInt((l.x - g.Origin.x) / f), cj = Mathf.RoundToInt((l.z - g.Origin.y) / f), n = Mathf.CeilToInt(r / f);
            for (int dj = -n; dj <= n; dj++) for (int di = -n; di <= n; di++) best = Mathf.Max(best, pr.PressAt(ci + di, cj + dj));
            return best;
        }

        // ---- TRACK-1 ----
        static IEnumerator TrackGate()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(M = Object.FindAnyObjectByType<MoveRig>()) || !M.Ready)) yield return null;
            if (!T || !T.Ready || !M || !M.Ready || T.Window == null) { Log("STUCK the scene did not get ready (or no window)"); fails++; yield break; }
            yield return Frames(30);
            var home = World(T.Player.transform.position); lastWorld = home; lastOver = Over(T.Player.transform.position); lastShifts = T.Window.Shifts;
            yield return Tap(Key.F4); var route = Route(home, 240f, out var note); Log("track route: " + note);
            if (route.Count < 2) { Check("a walkable route 150 m out", false); yield break; }
            int kOut = route.Count - 1; for (int k = 0; k < route.Count; k++) if (Flat(route[k] - home).magnitude >= 220f) { kOut = k; break; }
            var walked = new List<Vector3>(); var lastRec = home;
            System.Action<Vector3> rec = w => { if (Flat(w - lastRec).magnitude >= 0.5f && T.Player.Grounded) { walked.Add(w); lastRec = w; } };
            int s0 = T.Window.Shifts; watching = true;
            yield return Follow(route, 0, kOut, rec);
            int sOut = T.Window.Shifts - s0; var far = World(T.Player.transform.position);
            Log($"out: {Flat(far - home).magnitude:0} m from the start, {walked.Count} points walked, {sOut} shift(s)");
            yield return Seconds(1f); TrackStill("track_far_end");
            yield return Follow(route, kOut, 0);
            yield return Seconds(2f); M.Prints.Flush(); yield return Frames(3);
            Log($"back: {Flat(World(T.Player.transform.position) - home).magnitude:0} m from the start, {T.Window.Shifts - s0} shift(s) in all");
            Check($"the walk crossed at least two shifts out ({sOut} out, {T.Window.Shifts - s0} in all; back over the same land: the shifts back wait for the hysteresis)", sOut >= 2);
            // the drawn print vertices in world space (pressed: uv0.y over 1.3), on 1 m cells
            var pressedV = new Dictionary<Vector2Int, List<Vector3>>(); var allV = new Dictionary<Vector2Int, List<Vector3>>();
            foreach (var mf in M.Prints.GetComponentsInChildren<MeshFilter>(false))
            {
                var m = mf.sharedMesh; if (!m || m.vertexCount == 0) continue;
                var v = m.vertices; var uv = new List<Vector2>(); m.GetUVs(0, uv); var tr = mf.transform;
                for (int q = 0; q < v.Length; q++)
                {
                    var w = World(tr.TransformPoint(v[q])); var c = new Vector2Int(Mathf.FloorToInt(w.x), Mathf.FloorToInt(w.z));
                    if (!allV.TryGetValue(c, out var la)) allV[c] = la = new List<Vector3>(); la.Add(w);
                    if (uv.Count == v.Length && uv[q].y > 1.3f) { if (!pressedV.TryGetValue(c, out var lp)) pressedV[c] = lp = new List<Vector3>(); lp.Add(w); }
                }
            }
            float Near(Dictionary<Vector2Int, List<Vector3>> d, Vector3 w)
            {
                float best = 99f; int cx = Mathf.FloorToInt(w.x), cz = Mathf.FloorToInt(w.z);
                for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) if (d.TryGetValue(new Vector2Int(cx + dx, cz + dz), out var l)) foreach (var p in l) best = Mathf.Min(best, Flat(p - w).magnitude);
                return best;
            }
            int n = 0, dataOff = 0, drawnOff = 0; float worst = 0f; string firstOff = "";
            foreach (var w in walked)
            {
                if (Flat(w - home).magnitude < 3f) continue; var l = Local(w); if (!T.Ground.Contains(l.x, l.z)) continue; n++;
                if (DeepestPrint(w, 0.25f) < 0.005f) dataOff++;
                float d = Near(pressedV, w); worst = Mathf.Max(worst, Mathf.Min(d, 9f));
                if (d > 0.25f) { drawnOff++; if (firstOff == "") firstOff = $" (first at {Flat(w - home).magnitude:0} m out: the nearest drawn trodden snow {(d > 50f ? "none within 1 m" : d.ToString("0.00") + " m")} off)"; }
            }
            Check($"the track's data is under the feet on the way back ({n - dataOff} of {n} walked points within 0.25 m)", n > 100 && dataOff == 0);
            Check($"the DRAWN track is under the feet within 0.25 m ({n - drawnOff} of {n}; worst {worst:0.00} m){firstOff}", n > 100 && drawnOff == 0);
            // the holes: a ground point hidden under the fine mesh with no fine mesh drawn over it (the chunk drops it: a square plate)
            int hiddenN = 0, holes = 0; var seen = new HashSet<long>(); string firstHole = "";
            foreach (var w in walked)
            {
                var l = Local(w); if (!T.Ground.Contains(l.x, l.z)) continue;
                T.Ground.Nearest(l.x, l.z, out int ci, out int cj);
                for (int dj = -3; dj <= 3; dj++) for (int di = -3; di <= 3; di++)
                {
                    int i = ci + di, j = cj + dj; if (!T.Ground.InRange(i, j) || !seen.Add(((long)i << 32) | (uint)j) || !M.Prints.IsHidden(i, j)) continue;
                    hiddenN++; var pw = World(new Vector3(T.Ground.Origin.x + i * T.Ground.Cell, 0f, T.Ground.Origin.y + j * T.Ground.Cell));
                    if (Near(allV, pw) > 0.05f) { holes++; if (firstHole == "") firstHole = $" (first {Flat(pw - home).magnitude:0} m out)"; }
                }
            }
            Check($"no hole: every hidden ground point near the track has the fine mesh over it ({holes} of {hiddenN} bare){firstHole}", hiddenN > 0 && holes == 0);
            T.Camera.Yaw += 180f; yield return Seconds(0.5f); TrackStill("track_back_at_start");
        }
        // GAP-1 (director 12-14: "the snow patch kinda glitch ... it cant load fast enough, so I see the missing faces"): every frame
        // of a walk across shifts, the ground drawn within 30 m of the player is checked against what it should be: a chunk not
        // drawn or drawn off its place, a ground point dropped under the fine mesh with no fine mesh over it (a hole), a trodden
        // point the chunk has not dropped yet (the path under the snow). A gap that lasts more than one frame fails.
        const float GapR = 30f;
        static readonly Dictionary<long, int> gapRun = new Dictionary<long, int>(), gapNext = new Dictionary<long, int>();
        static readonly Dictionary<int, List<Vector3>> chunkV = new Dictionary<int, List<Vector3>>();
        static readonly Dictionary<Vector2Int, List<Vector3>> tileV = new Dictionary<Vector2Int, List<Vector3>>();
        const float GapNearR = 12f; // GAP-2: within this no gap may outlast a frame; beyond it gaps are counted with their length
        static int gapLongFar, worstRunFar; static readonly SortedDictionary<int, int> farRuns = new SortedDictionary<int, int>();
        static int gapFrames, gapLong, worstRun, gapChecked; static readonly Dictionary<string, int> gapKinds = new Dictionary<string, int>(); static string firstGap = "";
        static void GapFrame()
        {
            var g = T.Ground; var ch = T.Chunks; var p = T.Player.transform.position; int cpc = ch.CellsPerChunk;
            chunkV.Clear(); tileV.Clear(); gapNext.Clear(); gapChecked++;
            foreach (var mf in M.Prints.GetComponentsInChildren<MeshFilter>(false))
            {
                var m = mf.sharedMesh; if (!m || m.vertexCount == 0) continue;
                var r = mf.GetComponent<Renderer>(); if (r && Flat(r.bounds.center - p).magnitude > GapR + 4f) continue;
                var v = new List<Vector3>(); m.GetVertices(v); var tr = mf.transform;
                foreach (var q in v) { var w = tr.TransformPoint(q); var c = new Vector2Int(Mathf.FloorToInt(w.x * 2f), Mathf.FloorToInt(w.z * 2f)); if (!tileV.TryGetValue(c, out var l)) tileV[c] = l = new List<Vector3>(); l.Add(w); }
            }
            bool TileAt(Vector3 at)
            {
                int cx = Mathf.FloorToInt(at.x * 2f), cz = Mathf.FloorToInt(at.z * 2f);
                for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) if (tileV.TryGetValue(new Vector2Int(cx + dx, cz + dz), out var l)) foreach (var w in l) if (Flat(w - at).magnitude < 0.05f) return true;
                return false;
            }
            g.Nearest(p.x, p.z, out int pi, out int pj); int R = Mathf.CeilToInt(GapR / g.Cell); bool any = false;
            for (int j = pj - R; j <= pj + R; j++) for (int i = pi - R; i <= pi + R; i++)
            {
                if (!g.InRange(i, j)) continue;
                var at = new Vector3(g.Origin.x + i * g.Cell, 0f, g.Origin.y + j * g.Cell); if (Flat(at - p).magnitude > GapR) continue;
                int cx = Mathf.Min(i / cpc, ch.ChunksX - 1), cz = Mathf.Min(j / cpc, ch.ChunksZ - 1), n = cz * ch.ChunksX + cx;
                string kind = null;
                var f = ch.ChunkFilter(cx, cz);
                if (!f || !f.gameObject.activeInHierarchy || !f.sharedMesh || f.sharedMesh.vertexCount == 0) kind = "chunk not drawn";
                else
                {
                    if (!chunkV.TryGetValue(n, out var cv)) { chunkV[n] = cv = new List<Vector3>(); f.sharedMesh.GetVertices(cv); for (int q = 0; q < cv.Count; q++) cv[q] = f.transform.TransformPoint(cv[q]); }
                    int ci0 = cx * cpc, cj0 = cz * cpc, w = Mathf.Min(ci0 + cpc, g.Nx - 1) - ci0 + 1, vi = (j - cj0) * w + (i - ci0);
                    if (vi < 0 || vi >= cv.Count || Flat(cv[vi] - at).magnitude > 0.05f) kind = "chunk drawn off its place";
                    else
                    {
                        bool dropped = cv[vi].y < Mathf.Min(g.FirmAt(i, j), g.GroundAt(i, j)) - GroundChunks.HiddenDrop * 0.5f, hidden = M.Prints.IsHidden(i, j);
                        if (dropped && !TileAt(cv[vi])) kind = "hole (dropped, no fine mesh over it)";
                        else if (hidden && !dropped) kind = "trodden point not dropped yet (path under the snow)";
                    }
                }
                if (kind == null) continue;
                // keyed by the place in the land (not the window index, which moves at a shift)
                any = true; var wa = T.WorldPos(at); long key = ((long)Mathf.RoundToInt(wa.x / g.Cell) << 32) ^ (uint)Mathf.RoundToInt(wa.z / g.Cell);
                int run = (gapRun.TryGetValue(key, out var rr) ? rr : 0) + 1; gapNext[key] = run;
                if (Flat(at - p).magnitude > GapNearR) { if (run == 2) gapLongFar++; worstRunFar = Mathf.Max(worstRunFar, run); continue; }
                if (run == 2) { gapLong++; gapKinds[kind] = (gapKinds.TryGetValue(kind, out var kk) ? kk : 0) + 1; if (firstGap == "") firstGap = $" (first: {kind}, {Flat(at - p).magnitude:0.0} m from the player, frame {gapChecked}{(T.Chunks.ShiftedThisFrame ? ", a shift frame" : "")})"; }
                worstRun = Mathf.Max(worstRun, run);
            }
            if (any) gapFrames++;
            foreach (var kv in gapRun) if (!gapNext.ContainsKey(kv.Key) && kv.Value >= 2) { int len = kv.Value; farRuns[len] = (farRuns.TryGetValue(len, out var fc) ? fc : 0) + 1; }
            gapRun.Clear(); foreach (var kv in gapNext) gapRun[kv.Key] = kv.Value;
        }
        static IEnumerator GapGate()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(M = Object.FindAnyObjectByType<MoveRig>()) || !M.Ready)) yield return null;
            if (!T || !T.Ready || !M || !M.Ready || T.Window == null) { Log("STUCK the scene did not get ready (or no window)"); fails++; yield break; }
            yield return Frames(30);
            var home = World(T.Player.transform.position); lastWorld = home; lastOver = Over(T.Player.transform.position); lastShifts = T.Window.Shifts;
            var route = Route(home, 240f, out var note); Log("gap route: " + note);
            if (route.Count < 2) { Check("a walkable route 220 m out", false); yield break; }
            int kSlow = route.Count - 1, kOut = route.Count - 1;
            for (int k = route.Count - 1; k >= 0; k--) { float d = Flat(route[k] - home).magnitude; if (d >= 110f) kSlow = k; if (d >= 220f) kOut = k; }
            int s0 = T.Window.Shifts; watching = true; worstFrame = 0f;
            System.Action<Vector3> each = _ => GapFrame();
            yield return Follow(route, 0, kSlow, each);
            int sSlow = T.Window.Shifts - s0; Log($"F4 off: {Flat(World(T.Player.transform.position) - home).magnitude:0} m out, {sSlow} shift(s), frames checked {gapChecked}, gaps over 1 frame {gapLong}");
            yield return Tap(Key.F4);
            yield return Follow(route, kSlow, kOut, each);
            yield return Follow(route, kOut, 0, each);
            int sAll = T.Window.Shifts - s0;
            var kinds = new System.Text.StringBuilder(); foreach (var kv in gapKinds) kinds.Append($"; {kv.Key}: {kv.Value}");
            Log($"gap walk: {gapChecked} frames checked, {gapFrames} with any gap (1 frame allowed), {sAll} shift(s), worst gap {worstRun} frame(s), worst frame {worstFrame:0} ms, {slowFrames} over 50 ms{kinds}");
            Check($"the walk crossed shifts with F4 off and on ({sSlow} with F4 off, {sAll} in all)", sSlow >= 1 && sAll >= 3);
            var runs = new System.Text.StringBuilder(); foreach (var kv in farRuns) runs.Append($" {kv.Key} frames x{kv.Value};");
            Log($"gaps over 1 frame anywhere within {GapR:0} m, by length (point-frames; the near ones are in the check below):{(runs.Length > 0 ? runs.ToString() : " none")}; beyond {GapNearR:0} m: {gapLongFar} over 1 frame, worst {worstRunFar} frames");
            Check($"no gap in the ground within {GapNearR:0} m lasts more than one frame ({gapLong} point-gaps over 1 frame, worst {worstRun} frames){firstGap}", gapChecked > 500 && gapLong == 0);
            Check($"worst frame under 50 ms on the gap walk: {worstFrame:0} ms ({slowFrames} over 50 ms)", worstFrame < 50f);
        }
        // KEYS-1 / VIEW-1 (PC1 12-14: F8 and F9 showed no change): each step pressed as he presses it, the value the scene reads
        // logged, and a still per step
        static IEnumerator ViewGate()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(M = Object.FindAnyObjectByType<MoveRig>()) || !M.Ready)) yield return null;
            S = Object.FindAnyObjectByType<SnowRig>();
            if (!T || !T.Ready || !S) { Log("STUCK the scene did not get ready"); fails++; yield break; }
            yield return Frames(30);
            yield return Tap(Key.Digit8); yield return Seconds(3f); // snowfall, so the flakes have something to thin
            T.Camera.Pitch = 8f; yield return Seconds(0.5f);
            ParticleSystem flakes = null; foreach (var ps in S.GetComponentsInChildren<ParticleSystem>(true)) if (ps.name == "Falling snow") flakes = ps;
            string Read() => $"fog {(RenderSettings.fog ? RenderSettings.fogMode.ToString() : "OFF")} {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m (key value {ViewOptions.FogEndM:0}), flakes {(flakes ? flakes.emission.rateOverTime.constant : -1f):0}/s x{ViewOptions.FlakeMul:0.0}, {(flakes ? flakes.particleCount : -1)} in the air";
            Log("start: " + Read()); TrackStill("view_0_start");
            bool startNight1 = Mathf.Abs(RenderSettings.fogStartDistance - 4f) < 0.5f && Mathf.Abs(RenderSettings.fogEndDistance - 38f) < 0.5f;
            Check($"the start's fog is Night1's (4-38 m): {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m", startNight1);
            var mildW = S.Weather; bool mild = mildW != null && mildW.Kind == WeatherKind.Snowfall && Mathf.Abs(mildW.WindMs - SnowRig.MildWindMs) < 0.05f && Mathf.Abs(mildW.FallSet - SnowRig.MildFallCmH) < 0.001f;
            Check($"the start's weather is Night1's mild day: {(mildW != null ? $"{mildW.Kind}, {mildW.WindMs:0.0} m/s, {mildW.FallSet:0.00} cm/h" : "none")}", mild);
            bool fogMoved = true;
            foreach (var want in new[] { 120f, 250f, 500f, 0f, 38f })
            {
                yield return Tap(Key.F8); yield return Seconds(0.5f);
                Log($"F8 -> {(want > 0f ? want.ToString("0") + " m" : "the weather's")}: " + Read()); TrackStill($"view_fog_{(want > 0f ? want.ToString("0") : "weather")}");
                if (want == 0f && ViewOptions.FogEndM != 0f) fogMoved = false;
                if (want > 0f && Mathf.Abs(RenderSettings.fogEndDistance - want) > 1f) fogMoved = false;
            }
            Check("F8 sets the fog end to 120 / 250 / 500 m, the weather's, and back to Night1's 38 m", fogMoved && ViewOptions.FogEndM == 38f);
            float rate0 = flakes ? flakes.emission.rateOverTime.constant : 0f; bool snowOk = flakes && rate0 > 0f;
            foreach (var (want, name) in new[] { (0.3f, "light"), (0f, "off"), (1f, "weather") })
            {
                yield return Tap(Key.F9); yield return Seconds(4f);
                Log($"F9 -> {name}: " + Read()); TrackStill($"view_snow_{name}");
                if (flakes && Mathf.Abs(flakes.emission.rateOverTime.constant - rate0 * want) > rate0 * 0.05f + 1f) snowOk = false;
            }
            Check($"F9 sets the falling snow to light (30 %), off, and back (weather's rate {rate0:0}/s)", snowOk);
            // F6 is held 1 s (HOLD-1): a tap does nothing, a hold steps the land width
            string w0 = T.ScaleName; Log($"width at the start: {w0}");
            yield return Tap(Key.F6); yield return Seconds(0.5f);
            Check($"a tap of F6 leaves the width: {T.ScaleName}", T.ScaleName == w0);
            bool widthOk = w0 == "x0.75";
            foreach (var want in new[] { "x1", "x0.5", "x0.75" })
            {
                keys.Add(Key.F6); yield return Seconds(1.4f); keys.Remove(Key.F6);
                float giveF6 = Time.realtimeSinceStartup + 20f; while (!T.Ready && Time.realtimeSinceStartup < giveF6) yield return null;
                yield return Seconds(1f);
                var g = T.Gen; float hAt(float x, float z) => g.Height(x, z);
                Log($"hold F6 -> {T.ScaleName}: ground 0/50/100/200 m east {hAt(0, 0):0.0}/{hAt(50, 0):0.0}/{hAt(100, 0):0.0}/{hAt(200, 0):0.0} m");
                if (T.ScaleName != want) widthOk = false;
            }
            Check("F6 held steps x0.75 (default) -> x1 -> x0.5 -> x0.75", widthOk);
        }
        static IEnumerator RapidStills()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(M = Object.FindAnyObjectByType<MoveRig>()) || !M.Ready)) yield return null;
            if (!T || !T.Ready) { Log("STUCK the scene did not get ready"); fails++; yield break; }
            yield return Frames(30);
            var g = T.Gen; var v = g.Valley; if (v == null) { Log("RAPID no valley"); fails++; yield break; }
            int best = -1; float bd = 1e9f;
            // SHORE-2: -junction aims at the junction nearest the spawn instead (its end point); -shoreBefore draws it as before
            bool junc = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-junction") >= 0;
            string tag = (junc ? "junction" : "rapid") + (ValleyMap.ShoreBefore ? "_before" : "");
            if (junc) { foreach (var j in v.Junctions()) { float d = j.At.magnitude; if (d < bd) { bd = d; best = j.EndK; } } }
            else for (int k = 0; k < v.RiverPoints; k++) if (v.RiverRapidAt(k)) { float d = v.RiverWorld(k).magnitude; if (d < bd) { bd = d; best = k; } }
            if (best < 0) { Log("RAPID none on this seed"); yield break; }
            // the steepest point of that stretch (its middle, not the end nearest the spawn)
            if (!junc) { int a0 = best, b0 = best; while (a0 > 0 && v.RiverRapidAt(a0 - 1) && !v.RiverBreak(a0 - 1)) a0--; while (b0 + 1 < v.RiverPoints && v.RiverRapidAt(b0 + 1) && !v.RiverBreak(b0)) b0++;
              for (int q = a0; q <= b0; q++) if (v.RiverSlopeAt(q) > v.RiverSlopeAt(best)) best = q; }
            int k1 = Mathf.Min(best + 1, v.RiverPoints - 1), k0 = k1 - 1;
            // the valley land is not scaled by the width step (Height and Info read the valley's own metres)
            Vector2 a = v.RiverWorld(k0), b = v.RiverWorld(k1), c = v.RiverWorld(best), tg = (b - a).normalized, nrm = new Vector2(-tg.y, tg.x);
            float side = v.RiverHalfWidthAt(best) + 3f; Vector2 st = c + nrm * side;
            for (int q = 0; q < 40 && g.Info(st.x, st.y).WaterDist < 2.5f; q++) { side += 1f; st = c + nrm * side; } // on dry land, 2.5 m from the edge

            var pi = g.Info(c.x, c.y);
            Log($"RAPID seed {T.Gen.Seed}: nearest rapid {bd:0} m from spawn (source), at land ({c.x:0.0}, {c.y:0.0}); slope {v.RiverSlopeAt(best):0.00}; point call there: water {pi.Water}, dist {pi.WaterDist:0.0} m, rapids {pi.Rapids}, surface {pi.WaterSurface:0.0}");
            float yaw = Mathf.Atan2(-nrm.x, -nrm.y) * Mathf.Rad2Deg;
            T.Player.Teleport(Local(new Vector3(st.x, g.Height(st.x, st.y) + 1.2f, st.y)), yaw);
            float giveR = Time.realtimeSinceStartup + 60f; yield return Frames(5); while (!T.Ready && Time.realtimeSinceStartup < giveR) yield return null;
            yield return Seconds(4f);
            T.Camera.Yaw = yaw; T.Camera.Pitch = 12f; yield return Seconds(1.5f);
            TrackStill($"{tag}_seed{T.Gen.Seed}_eye");
            var cam = T.Camera.Cam; var tr = cam.transform; var p0 = tr.position; var r0 = tr.rotation; bool fog0 = RenderSettings.fog;
            var cl = Local(new Vector3(c.x, g.Height(c.x, c.y), c.y)); tr.SetPositionAndRotation(cl + Vector3.up * 60f, Quaternion.Euler(90f, yaw, 0f)); RenderSettings.fog = false;
            TrackStill($"{tag}_seed{T.Gen.Seed}_top");
            RenderSettings.fog = fog0; tr.SetPositionAndRotation(p0, r0);
            Log($"RAPID stills written: {Stills}");
        }
        static IEnumerator ShoreWalk()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(M = Object.FindAnyObjectByType<MoveRig>()) || !M.Ready)) yield return null;
            if (!T || !T.Ready) { Log("STUCK the scene did not get ready"); fails++; yield break; }
            yield return Frames(30);
            var g = T.Gen; var v = g.Valley; int sd = T.Gen.Seed;
            Check($"SHORE seed {sd}: river surface has no hole beside the bank (wet nodes not drawn {WaterSurfaces.LastRiverHoles})", WaterSurfaces.LastRiverHoles == 0);
            Check($"SHORE seed {sd}: no sheet edge over dry ground (vertices {WaterSurfaces.LastRiverFloating})", WaterSurfaces.LastRiverFloating == 0);
            Check($"SHORE seed {sd}: no open pool under 4 m inside the ice (pools {WaterSurfaces.LastRiverSmallPools}; shore slivers {WaterSurfaces.LastRiverShoreSlivers}, deepest {WaterSurfaces.LastRiverShoreSliverDeep:0.00} m)", WaterSurfaces.LastRiverSmallPools == 0);
            // the nearest straight-ish wet point (not a rapid, not by a junction) that is frozen to walk on / open
            int Find(bool frozen)
            {
                int best = -1; float bd = 1e9f; var js = v.Junctions();
                for (int k = 3; k < v.RiverPoints - 3; k++)
                {
                    if (!v.RiverWetAt(k) || v.RiverRapidAt(k) || v.RiverBreak(k) || v.RiverBreak(k - 1) || v.RiverOpenAt(k) == frozen) continue;
                    bool even = true; for (int q = k - 3; q <= k + 3; q++) if (v.RiverOpenAt(q) == frozen || v.RiverBreak(q)) even = false; if (!even) continue;
                    var w = v.RiverWorld(k); bool nearJ = false; foreach (var j in js) if ((j.At - w).magnitude < 50f) nearJ = true; if (nearJ) continue;
                    v.WaterLevel(w.x, w.y, out float ice, out _); if (frozen != (ice >= GE.Survival.Core.GroundData.MinWalkIce)) continue;
                    float d = w.magnitude; if (d < bd && d > 30f) { bd = d; best = k; }
                }
                return best;
            }
            foreach (bool frozen in new[] { true, false })
            {
                int k = Find(frozen); string what = frozen ? "across a frozen reach" : "along an open bank";
                if (k < 0) { Log($"SHORE seed {sd}: no {(frozen ? "frozen" : "open")} reach found to walk"); continue; }
                Vector2 c = v.RiverWorld(k), tg = (v.RiverWorld(k + 1) - v.RiverWorld(k - 1)).normalized, nrm = new Vector2(-tg.y, tg.x); float reach = v.RiverWetReachAt(k);
                Vector2 a, b;
                if (frozen) { a = c + nrm * (reach + 5f); b = c - nrm * (reach + 5f); }
                else { float off = reach + 2.5f; a = c + nrm * off - tg * 20f; b = c + nrm * off + tg * 20f; for (int q = 0; q < 12 && (g.Info(a.x, a.y).WaterDist < 1f || g.Info(b.x, b.y).WaterDist < 1f); q++) { off += 1f; a = c + nrm * off - tg * 20f; b = c + nrm * off + tg * 20f; } }
                float yaw = Mathf.Atan2(b.x - a.x, b.y - a.y) * Mathf.Rad2Deg;
                T.Player.Teleport(Local(new Vector3(a.x, g.Height(a.x, a.y) + 1.2f, a.y)), yaw);
                float giveR = Time.realtimeSinceStartup + 60f; yield return Frames(5); while (!T.Ready && Time.realtimeSinceStartup < giveR) yield return null;
                yield return Seconds(3f);
                float worstUnder = 0f; int falls = 0;
                System.Action<Vector3> each = w3 => { var lp = T.Player.transform.position; float under = T.Ground.GroundHeight(lp.x, lp.z) - lp.y; if (under > worstUnder) worstUnder = under; if (under > 0.5f) falls++; };
                var goal = new Vector3(b.x, g.Height(b.x, b.y), b.y);
                yield return WalkTo(goal, 2f, 40f, each);
                float left = Flat(goal - World(T.Player.transform.position)).magnitude;
                Check($"SHORE seed {sd}: walk {what} at ({c.x:0},{c.y:0}): reached ({left:0.0} m left), feet under the drawn ground at most {worstUnder:0.00} m, frames over 0.5 m under {falls}", left < 3f && falls == 0);
                if (!frozen)
                {
                    T.Camera.Yaw = yaw + 90f * Mathf.Sign(Vector2.Dot(c - b, new Vector2(Mathf.Cos(yaw * Mathf.Deg2Rad), -Mathf.Sin(yaw * Mathf.Deg2Rad))) + 1e-3f); T.Camera.Pitch = 25f; yield return Seconds(1.5f);
                    TrackStill($"bank_seed{sd}_eye");
                }
            }
            // the ice seam: a line point where open meets frozen, nearest the spawn; and a junction whose arms differ
            {
                int s = -1; float bd = 1e9f;
                for (int k = 1; k < v.RiverPoints - 1; k++) if (v.RiverWetAt(k) && v.RiverWetAt(k + 1) && !v.RiverBreak(k) && v.RiverOpenAt(k) != v.RiverOpenAt(k + 1)) { float d = v.RiverWorld(k).magnitude; if (d < bd && d > 30f) { bd = d; s = k; } }
                if (s >= 0) yield return Shot(s, $"iceseam_seed{sd}", bd);
                int jk = -1; bd = 1e9f;
                foreach (var j in v.Junctions()) if (v.RiverOpenAt(j.EndK) != v.RiverOpenAt(j.IntoK)) { float d = j.At.magnitude; if (d < bd) { bd = d; jk = j.EndK; } }
                if (jk >= 0) yield return Shot(jk, $"junction_ice_seed{sd}", bd); else Log($"SHORE seed {sd}: no junction where ice meets open water");
            }
            Log($"SHORE stills written: {Stills}");
            IEnumerator Shot(int k, string name, float bd)
            {
                int k1 = Mathf.Min(k + 1, v.RiverPoints - 1), k0 = k1 - 1;
                Vector2 c = v.RiverWorld(k), tg = (v.RiverWorld(k1) - v.RiverWorld(k0)).normalized, nrm = new Vector2(-tg.y, tg.x);
                float side = v.RiverHalfWidthAt(k) + 3f; Vector2 st = c + nrm * side;
                for (int q = 0; q < 40 && g.Info(st.x, st.y).WaterDist < 2.5f; q++) { side += 1f; st = c + nrm * side; }
                float yaw = Mathf.Atan2(-nrm.x, -nrm.y) * Mathf.Rad2Deg;
                T.Player.Teleport(Local(new Vector3(st.x, g.Height(st.x, st.y) + 1.2f, st.y)), yaw);
                float giveS = Time.realtimeSinceStartup + 60f; yield return Frames(5); while (!T.Ready && Time.realtimeSinceStartup < giveS) yield return null;
                yield return Seconds(4f); T.Camera.Yaw = yaw; T.Camera.Pitch = 15f; yield return Seconds(1.5f);
                TrackStill(name + "_eye");
                var cam = T.Camera.Cam; var tr = cam.transform; var p0 = tr.position; var r0 = tr.rotation; bool fog0 = RenderSettings.fog;
                tr.SetPositionAndRotation(Local(new Vector3(c.x, g.Height(c.x, c.y), c.y)) + Vector3.up * 60f, Quaternion.Euler(90f, yaw, 0f)); RenderSettings.fog = false;
                TrackStill(name + "_top"); RenderSettings.fog = fog0; tr.SetPositionAndRotation(p0, r0);
                Log($"SHORE {name} at ({c.x:0},{c.y:0}), {bd:0} m from the spawn");
            }
        }
        static void TrackStill(string name)
        {
            var cam = T.Camera.Cam; var rt = new RenderTexture(1280, 720, 24); var was = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); cam.targetTexture = was;
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = prev;
            Directory.CreateDirectory(Stills); File.WriteAllBytes(Path.Combine(Stills, name + ".png"), tex.EncodeToPNG());
            Object.DestroyImmediate(tex); rt.Release(); Object.DestroyImmediate(rt);
        }

        static readonly string[] ProfMarks = { "CPU Main Thread Frame Time", "CPU Render Thread Frame Time", "GPU Frame Time", "PlayerLoop", "EditorLoop",
            "FixedUpdate.PhysicsFixedUpdate", "Update.ScriptRunBehaviourUpdate", "PreLateUpdate.ScriptRunBehaviourLateUpdate", "PostLateUpdate.FinishFrameRendering",
            "Gfx.WaitForPresentOnGfxThread", "Gfx.WaitForRenderThread", "ParticleSystem.Update", "ParticleSystem.WaitForUpdateThreads", "GC.Collect", "Physics.BakeCollisionMeshes",
            "GroundChunks.LateUpdate() [Invoke]", "GroundChunks.Update() [Invoke]", "FarLand.LateUpdate() [Invoke]", "Skirts.LateUpdate() [Invoke]", "SnowPrints.LateUpdate() [Invoke]",
            "SnowRig.LateUpdate() [Invoke]", "SnowRig.Update() [Invoke]", "MoveRig.LateUpdate() [Invoke]", "MoveRig.Update() [Invoke]", "TerrainOne.Update() [Invoke]",
            "TerrainTrees.Update() [Invoke]", "Dig2Rig.Update() [Invoke]", "GE.Chunks.Ring", "GE.Chunks.Recheck", "GE.Chunks.Flush", "GE.Chunks.Bake", "GE.Prints.Late",
            "GE.FarLand.Late", "GE.Skirts.Late", "GE.SnowRig.Late", "GE.MoveRig.Late", "GE.Prints.Heights", "GE.Prints.Verts", "GE.Prints.Upload" };
        static IEnumerator ProfileWalk()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(M = Object.FindAnyObjectByType<MoveRig>()) || !M.Ready)) yield return null;
            if (!T || !T.Ready || !M || !M.Ready) { Log("STUCK the scene did not get ready"); fails++; yield break; }
            yield return Seconds(5f);
            Log("land: " + seedNote + $"; screen {Screen.width}x{Screen.height}, vSync {QualitySettings.vSyncCount}, target fps {Application.targetFrameRate}, fog end {ViewOptions.FogEndM:0} m (0 = the weather's), flakes x{ViewOptions.FlakeMul:0.0}");
            var recs = new List<Unity.Profiling.ProfilerRecorder>(); foreach (var m in ProfMarks) recs.Add(Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, m));
            var home = World(T.Player.transform.position); var route = Route(home, Out, out var note); Log(note);
            if (route.Count < 2) { Log("STUCK no route"); fails++; yield break; }
            // -profFast: the walk gate's speed (F4, x5), to compare with the plain walk
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-profFast") >= 0) { T.SetFast(true); Log("PROF fast walk on (F4, x5 as the walk gate)"); }
            int at = 0;
            for (int pass = 0; pass < 3; pass++)
            {
                if (pass == 1) T.SetFlakeStep(2);
                if (pass == 2) { T.SetFlakeStep(0); T.SetFogStep(3); }
                yield return Seconds(3f);
                string what = pass == 0 ? "as it starts" : pass == 1 ? "falling snow off" : "fog out to 500 m";
                int rb0 = M.Prints ? M.Prints.Rebuilds : 0, rs0 = M.Prints ? M.Prints.RebuiltSoon : 0;
                var ms = new List<float>(); var sum = new double[recs.Count]; var valid = new bool[recs.Count]; float t1 = Time.realtimeSinceStartup + 120f;
                System.Action<Vector3> each = _ =>
                {
                    ms.Add(Time.unscaledDeltaTime * 1000f);
                    for (int k = 0; k < recs.Count; k++) if (recs[k].Valid && recs[k].Count > 0) { valid[k] = true; sum[k] += recs[k].LastValue / 1e6; }
                };
                // out along the route, then back the same way (the same land each pass, passes alternate the way they face)
                int dir = pass % 2 == 0 ? 1 : -1;
                while (Time.realtimeSinceStartup < t1)
                {
                    int nx = at + dir; if (nx < 0 || nx >= route.Count) { dir = -dir; nx = at + dir; }
                    yield return WalkTo(route[nx], 2f, 30f, each, () => Time.realtimeSinceStartup >= t1); at = nx;
                }
                if (ms.Count == 0) { Log($"PROF {what}: no frames"); continue; }
                var s = new List<float>(ms); s.Sort(); int n = s.Count; double avg = 0; foreach (var f in s) avg += f; avg /= n;
                double worst1 = 0; int w1 = Mathf.Max(1, n / 100); for (int k = n - w1; k < n; k++) worst1 += s[k]; worst1 /= w1;
                Log($"PROF {what}: {n} frames in 120 s, average {avg:0.0} ms ({1000.0 / avg:0} fps), median {s[n / 2]:0.0} ms, 99th {s[(int)(n * 0.99f)]:0.0} ms, worst 1% average {worst1:0.0} ms, worst {s[n - 1]:0.0} ms, over 33 ms {s.FindAll(f => f > 33.4f).Count}, over 50 ms {s.FindAll(f => f > 50f).Count}; at {Flat(World(T.Player.transform.position) - home).magnitude:0} m from home");
                { int o50 = 0; foreach (var f in s) if (f > 50f) o50++; Log($"PROF {what}: frames over 50 ms {o50}"); }
                if (M.Prints) { int rb = M.Prints.Rebuilds - rb0, rs = M.Prints.RebuiltSoon - rs0; Log($"PROF {what}: print tiles built {rb} ({(float)rb / n:0.00} a frame), {rs} of them again within {SnowPrints.RebuiltSoonFrames} frames of their last build"); }
                var order = new List<int>(); for (int k = 0; k < recs.Count; k++) if (valid[k]) order.Add(k); order.Sort((a, b) => sum[b].CompareTo(sum[a]));
                var sb = new System.Text.StringBuilder(); foreach (int k in order) sb.Append($" {ProfMarks[k]} {sum[k] / n:0.00};");
                Log($"PROF {what}: ms a frame by marker (nested ones overlap):{sb}");
                var none = new System.Text.StringBuilder(); for (int k = 0; k < recs.Count; k++) if (!valid[k]) none.Append($" {ProfMarks[k]};"); if (none.Length > 0) Log($"PROF {what}: markers that read nothing:{none}");
            }
            foreach (var r in recs) r.Dispose();
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!(T = Object.FindAnyObjectByType<TerrainOne>()) || !T.Ready || !(M = Object.FindAnyObjectByType<MoveRig>()) || !M.Ready)) yield return null;
            S = Object.FindAnyObjectByType<SnowRig>(); D = Object.FindAnyObjectByType<Dig2Rig>();
            if (!T || !T.Ready || !M || !M.Ready) { Log("STUCK the scene did not get ready"); fails++; yield break; }
            if (T.Window == null) { Log("STUCK no window (the scene must force it)"); fails++; yield break; }
            Check($"the walk rules run on the terrain host (MoveRig host {M.Host?.GetType().Name}, prints bound {(M.Prints && M.Prints.Data == T.Ground)})", M.Host == (IGroundHost)T && M.Prints && M.Prints.Data == T.Ground);
            Check($"born snow on the land ({T.Ground.SnowAt(T.Ground.Nx / 2, T.Ground.Nz / 2):0.00} m at the centre)", T.Ground.SnowAt(T.Ground.Nx / 2, T.Ground.Nz / 2) > 0.1f);
            yield return Frames(30);
            Log("land: " + seedNote);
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
            // the dig at home (its hole must still be there after 3 km out and back: kept with its page)
            watching = false; yield return DigHere("at home"); var homeHole = dugAt; var homeRef = dugAt.HasValue ? dugAt.Value + T.Camera.transform.right * 3f : Vector3.zero; float homeDepth = dugAt.HasValue ? TopAt(homeRef) - dugTop : 0f; float homeRef0 = dugAt.HasValue ? TopAt(homeRef) : 0f, homeHole0 = dugAt.HasValue ? TopAt(dugAt.Value) : 0f, homeGround0 = dugAt.HasValue ? GroundAt(dugAt.Value) : 0f; lastWorld = World(T.Player.transform.position); lastShifts = T.Window.Shifts;

            // 2. 3 km out and back at ~15 m/s
            var sp0 = World(T.Player.transform.position); float tS = Time.time; fastSlow = 0; fastWorst = 0f; fastTop = 0f;
            yield return WalkTo(home + axis * 300f, 3f, 60f);
            float measured = Flat(World(T.Player.transform.position) - sp0).magnitude / Mathf.Max(0.1f, Time.time - tS);
            Log($"F4 speed in 0.3 m of loose snow: {measured:0.0} m/s");
            T.Player.TestSpeedX = Mathf.Clamp(5f * Wanted / Mathf.Max(1f, measured), 5f, 12f);
            Log($"test multiplier x{T.Player.TestSpeedX:0.0} for ~{Wanted:0} m/s");
            watching = false; var route = Route(home, Out, out var routeNote); Log(routeNote); yield return Frames(3); lastWorld = World(T.Player.transform.position); watching = true;
            if (route.Count < 2) { Check("a walkable route 3 km out", false); yield break; }
            float nextLog = 500f; var marks = new List<(Vector3 W, float Depth)>(); var markAt = new List<int>(); int routeK = 0; float nextMark = MarkEvery; int pendingAt = -1; int frameN = 0; int shifts0 = T.Window.Shifts, moveShifts0 = M.ShiftsTaken, snowShifts0 = S ? S.WorldShifts : 0;
            float tOut = Time.time;
            float fastest = 0f, pathOut = 0f; Vector3 prevW = World(T.Player.transform.position);
            yield return WalkTo(route[0], 6f, 60f);
            System.Action<Vector3> onWay = w =>
            {
                fastLeg = pathOut < 600f; T.Player.TestTopSpeed = fastLeg ? 0f : Wanted;
                pathOut += Flat(w - prevW).magnitude; prevW = w; fastest = Mathf.Max(fastest, T.Player.Speed);
                float along = Flat(w - home).magnitude;
                frameN++;
                if (pathOut >= nextLog) { nextLog += 500f; Log($"progress: {pathOut:0} m walked, {along:0} m from home, point {routeK}/{route.Count - 1}, {Time.time - tOut:0} s, sidesteps {stuckCount}"); }
                // a mark only where the land holds snow (bare rock takes no print)
                if (along >= nextMark && pendingAt < 0 && SnowHere(w) > 0.15f && T.Player.Grounded) { nextMark += MarkEvery; marks.Add((w, -1f)); markAt.Add(routeK); pendingAt = frameN; }
                if (pendingAt > 0 && frameN - pendingAt >= 10) { var mk = marks[marks.Count - 1]; marks[marks.Count - 1] = (mk.W, DeepestPrint(mk.W)); pendingAt = -1; }
            };
            for (routeK = 1; routeK < route.Count; routeK++) yield return RouteStep(route, routeK, 1, 3f, onWay);
            // a mark made in the last frames of the way out (the route's end) is read here, standing (it was left unread: -1, '-100 cm')
            if (pendingAt > 0) { yield return Frames(10); var mk = marks[marks.Count - 1]; marks[marks.Count - 1] = (mk.W, DeepestPrint(mk.W)); pendingAt = -1; }
            fastLeg = false; T.Player.TestTopSpeed = Wanted;
            float outS = Time.time - tOut, reached = Flat(World(T.Player.transform.position) - home).magnitude;
            Log($"out: {reached:0} m from home ({pathOut:0} m walked) in {outS:0} s = {pathOut / Mathf.Max(1f, outS):0.0} m/s mean, {fastest:0.0} m/s top; shifts {T.Window.Shifts - shifts0}");
            // the footprints as they are now (the window may have moved past the first ones: they are kept with their pages)
            yield return Frames(5);
            if (LandShort) Log($"LAND: the farthest walkable point is {reached:0} m from home (not {Out:0} m): the start valley is walled in for the walk rules");
            else Check($"reached {Out:0} m out from home (on foot)", reached >= Out - 30f);
            watching = false; yield return DigHere($"{reached:0} m out (after {T.Window.Shifts - shifts0} shifts)"); lastWorld = World(T.Player.transform.position); lastShifts = T.Window.Shifts; watching = true;
            // back along the route; each mark is read as it is passed (the ones over 300 m from the far end left the window and came back)
            var far = World(T.Player.transform.position); int kept = 0, checkedN = 0, cur = route.Count - 1; var miss = new List<string>();
            for (int m = marks.Count - 1; m >= 0; m--)
            {
                var mk = marks[m]; int to = Mathf.Min(cur, markAt[m]);
                yield return Follow(route, cur, to); cur = to;
                yield return WalkTo(mk.W, 3f, 30f);
                if (Flat(mk.W - far).magnitude < 300f) continue; // its page never left
                checkedN++; float dpt = DeepestPrint(mk.W, 1.5f);
                if (dpt > 0.5f * mk.Depth && dpt > 0.02f) kept++; else miss.Add($"{Flat(mk.W - home).magnitude:0} m ({mk.Depth * 100f:0.0} -> {dpt * 100f:0.0} cm)");
            }
            yield return Follow(route, cur, 0);
            if (homeHole.HasValue) { float now = TopAt(homeRef) - TopAt(homeHole.Value); Log($"home hole parts: beside {homeRef0:0.000} -> {TopAt(homeRef):0.000} m (the walk may tread there), hole {homeHole0:0.000} -> {TopAt(homeHole.Value):0.000} m; bare ground in the hole {homeGround0:0.000} -> {GroundAt(homeHole.Value):0.000} m (a rise in the snow top alone = snow fell or drifted in)"); Check($"the home hole is still there after the walk: {homeDepth * 100f:0} cm below the snow beside it when dug, {now * 100f:0} cm now", homeDepth > 0.05f && TopAt(homeHole.Value) < homeHole0 + 0.04f); } // LAND-W: the hole's own floor not filled (the spot beside it may be trodden down)
            // the land is short of 3 km: more legs out and back on the route until 3 km have been walked in all
            float walkedAll = pathOut * 2f; System.Action<Vector3> counted = w => { walkedAll += Flat(w - prevW).magnitude; prevW = w; };
            for (int leg = 0; leg < 4 && walkedAll < Out * 1.05f; leg++) { prevW = World(T.Player.transform.position); yield return Follow(route, 0, route.Count - 1, counted); yield return Follow(route, route.Count - 1, 0, counted); }
            Check($"walked {walkedAll:0} m on foot in all (at least {Out:0})", walkedAll >= Out);
            int pressedAtMark = 0; foreach (var mk in marks) if (mk.Depth > 0.03f) pressedAtMark++;
            if (pressedAtMark < marks.Count) foreach (var mk in marks) if (mk.Depth <= 0.03f) Log($"no print at the mark at world ({mk.W.x:0}, {mk.W.z:0}): deepest {mk.Depth * 100f:0.0} cm, snow {SnowHere(mk.W):0.00} m");
            Check($"a footprint at each 250 m mark when made: {pressedAtMark}/{marks.Count} (deepest {(marks.Count > 0 ? marks[0].Depth * 100f : 0f):0.0} cm at the first)", marks.Count >= (LandShort ? 3 : 10) && pressedAtMark == marks.Count);
            Check($"footprints kept: {kept}/{checkedN} marks still pressed when passed on the way back (their pages left the window){(miss.Count > 0 ? " | missing " + string.Join(", ", miss) : "")}", kept == checkedN && checkedN > 0);

            watching = false;
            int ws = T.Window.Shifts;
            Check($"no frame over 50 ms while walking ({slowFrames} of {framesWatched}; worst {worstFrame:0} ms; worst shift {T.Window.WorstShiftMs:0.0} ms{FrameNote()}; pages made late {T.Window.PagesMadeLate})", slowFrames == 0);
            Log($"fast leg (first 600 m out, uncapped, logged only): {fastSlow} frames over 50 ms, worst {fastWorst:0} ms, top speed {fastTop:0.0} m/s; the rest capped at {Wanted:0} m/s");
            Check($"no jump at a shift ({shiftFrames} shift frames; worst extra step {worstJump:0.00} m; height over the ground changed by {shiftLift * 100f:0.0} cm at a shift vs {calmLift * 100f:0.0} cm in calm frames)", worstJump <= 0f && shiftGround <= 0.01f); // LAND-W: the walker's own lift is told (it steps off a pile on a shift frame too); the ground under it must not move
            Log($"the ground at the same world point across a shift moved at most {shiftGround * 100f:0.00} cm (limit 1 cm)");
            Check($"never through the ground collider (lowest {lowestOverCollider:0.00} m over it, {lowestWhere}; {stuckCount} stuck, {retriesGivenUp} route points given up)", lowestOverCollider > -0.05f);
            Check($"every shift taken: window {ws}, walk rules {M.ShiftsTaken}, prints {M.Prints.ShiftsTaken}, snow {(S ? S.WorldShifts.ToString() : "-")}", M.ShiftsTaken == ws && M.Prints.ShiftsTaken == ws && (!S || S.WorldShifts == ws));
            Log($"kept pages {T.Window.KeptPages}, offset {T.Window.Offset}");
            T.Player.TestSpeedX = 1f; T.Player.TestTopSpeed = 0f;
        }
    }
}
