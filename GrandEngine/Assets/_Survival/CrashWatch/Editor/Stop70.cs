using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.AnimMix;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.OfficeRetest5
{
    // OFFICE-RETEST-5 on 3c907c0f7 (the Lead, 12-26, GO from Dopamine Factory): the cw30 stop near (23, 37.6), seed 1, on the run home.
    // He is placed (FORCED) 12 m before the stop on the way from sleeper 1 and walks in with W and the mouse, aiming home (the crash).
    // At the stop: W alone 10 s (the mouse still); then, W held, one Space; if not free, a side step (A 1.5 s, in the next try D 1.5 s), then W 4 s.
    // Free = 3 m or more past the stop toward home. Three tries with the core in the pack, three without; once S for 2 s.
    // The gate's own freeing (Space and a 60 degree turn) is NOT used.
    public static class Stop70
    {
        static readonly Vector2 Stop = new Vector2(23.0f, 37.6f), Sleeper = new Vector2(27f, 230f), Home = new Vector2(6.97f, -130.06f);
        static readonly float[] Side = { 0f, 0.5f, -0.5f };

        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> errors = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static string to, game;
        static double t0;
        static OneRig O;
        static ColdBody Cold;
        static LoopInventory Inv;
        static Camera cam;
        static bool dead, shots;
        static int stops;
        static readonly List<string> table = new List<string>();

        public static void Run()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = 1;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            game = Environment.GetEnvironmentVariable("BANK_GAME") ?? "?";
            to = Path.GetFullPath(Application.dataPath + "/../../reports/office/retest-5/3c907c0f7/stop_23_37/");
            Directory.CreateDirectory(to);
            t0 = EditorApplication.timeSinceStartup;
            CrashWatchPatrol.ProbeRifleInHand = true;
            jobs.Push(All());
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(960, 540, "stop 960x540");
        }

        static void Log(string s) { log.AppendLine(s); Debug.Log("STOP70 " + s); }
        static void OnLog(string msg, string stack, LogType type) { if (type != LogType.Log && type != LogType.Warning) errors.Add(msg); }
        static void Tick()
        {
            int code = -1;
            try
            {
                GateInput.Tick();
                if (EditorApplication.timeSinceStartup - t0 > 1700) throw new Exception("timeout 1700 s");
                while (jobs.Count > 0)
                {
                    var top = jobs.Peek();
                    if (!top.MoveNext()) jobs.Pop();
                    else if (top.Current is IEnumerator inner) jobs.Push(inner);
                    else break;
                }
                if (jobs.Count == 0) code = 0;
            }
            catch (Exception e) { Log("EXCEPTION " + e); code = 1; }
            if (code < 0) return;
            EditorApplication.update -= Tick;
            Application.logMessageReceived -= OnLog;
            Log($"errors logged {errors.Count}{(errors.Count > 0 ? ": " + errors[0] : "")}");
            Log($"RESULT stop (23, 37.6) seed 1: done; game {game}");
            File.WriteAllText(to + "stop.txt", log.ToString());
            EditorApplication.Exit(code);
        }
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Secs(float s) { int n = Mathf.RoundToInt(s * 60f); for (int i = 0; i < n; i++) { Keep(); yield return null; } }
        static void Keep()
        {
            if (!Cold) return;
            Cold.Warmth = Mathf.Max(Cold.Warmth, 70f);
            Cold.Health = Mathf.Max(Cold.Health, 85f);
        }
        static void AllUp() { foreach (var k in new[] { Key.W, Key.S, Key.A, Key.D, Key.Space, Key.LeftShift, Key.LeftCtrl }) GateInput.Hold(k, false); }
        static Vector3 Me => O.Valley.Player.transform.position;
        static Vector2 HomeDir(Vector2 from) => (Home - from).normalized;
        static float Past(Vector3 p) { var hd = HomeDir(Stop); return Vector2.Dot(new Vector2(p.x, p.z) - Stop, hd); }
        static float Top(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);
        static float Slope(float x, float z)
        {
            const float d = 0.3f;
            return Mathf.Atan(new Vector2(Top(x + d, z) - Top(x - d, z), Top(x, z + d) - Top(x, z - d)).magnitude / (2f * d)) * Mathf.Rad2Deg;
        }
        static string P(Vector3 p) => $"({p.x:0.00}, {p.y:0.00}, {p.z:0.00})";

        static IEnumerator All()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            CrashWatchPatrol.ProbeRifleInHand = true;
            yield return Frames(5);
            while (true)
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                Inv = Object.FindAnyObjectByType<LoopInventory>();
                if (O && O.Ready && Cold && Inv && Inv.Inv != null && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid && CrashWatchSleepers.Made.Count > 0) break;
                yield return null;
            }
            TerrainOne.DebugHud = false;
            GateInput.Begin();
            double go = EditorApplication.timeSinceStartup + 8;
            while (EditorApplication.timeSinceStartup < go) yield return null;
            yield return GateInput.Click();
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            var sl = CrashWatchSleepers.Made[0];
            Log($"OFFICE-RETEST-5 the cw30 stop near (23.0, 37.6), seed 1, on the run home; game {game}; test Stop70");
            Log($"sleeper 1 stands at ({sl.transform.position.x:0.0}, {sl.transform.position.z:0.0}); home (the crash) at ({Home.x:0.0}, {Home.y:0.0}); the way home from the stop heads {Mathf.Atan2(HomeDir(Stop).x, HomeDir(Stop).y) * Mathf.Rad2Deg:0} deg");
            Log("FORCED: the rifle in his hands from the start (ProbeRifleInHand, as cw30 has it); warmth held at 70 or more and health at 85 or more every frame; the clock set to midday; placed 12 m before the stop at each try; with the core: the core put in his pack by the sleeper's own GiveCore (the raid is NOT started, so no machines run); the machines are NOT removed");
            Log("input: W (and A, D, S, Space as each step says) by the GateInput keyboard; the view by the GateInput mouse's delta, aimed home while he walks in and held still from the stop on; no Shift");
            Time.captureFramerate = 60;
            for (int k = 0; k < 6 && !dead; k++) yield return Try(k + 1, k < 3, Side[k % 3], k % 2 == 0 ? Key.A : Key.D, false, false);
            if (stops == 0 && !dead)
            {
                Log("NO STOP in 6 tries walking: two more tries RUNNING (Left Shift held, as cw30 ran home), with the core");
                for (int k = 0; k < 2 && !dead; k++) yield return Try(7 + k, true, Side[k + 1], k == 0 ? Key.A : Key.D, true, false);
            }
            if (!dead) yield return Try(9, true, 0f, Key.A, false, true);
            Log("TABLE");
            foreach (var t in table) Log("  " + t);
            Time.captureFramerate = 0;
        }

        static void Core(bool on)
        {
            var sl = CrashWatchSleepers.Made[0];
            if (on && Inv.Inv.CountOf("core") == 0) { bool g = sl.GiveCore != null && sl.GiveCore(); if (!g) Inv.Inv.Add("core", "core"); }
            if (!on) while (Inv.Inv.CountOf("core") > 0 && Inv.TakeOne("core") != null) { }
        }

        static string Ground(Vector3 p, Vector3 fwd)
        {
            var him = O.Valley.Player;
            var mb = him.GetComponent<GE.Survival.Move.MoveBody>();
            var cc = him.GetComponent<CharacterController>();
            var sb = new StringBuilder();
            sb.Append($"the snow under him {Slope(p.x, p.z):0} deg; ahead at 0.5/1/2 m: slope {Slope(p.x + fwd.x * 0.5f, p.z + fwd.z * 0.5f):0}/{Slope(p.x + fwd.x, p.z + fwd.z):0}/{Slope(p.x + fwd.x * 2f, p.z + fwd.z * 2f):0} deg, rise {Top(p.x + fwd.x * 0.5f, p.z + fwd.z * 0.5f) - p.y:0.00}/{Top(p.x + fwd.x, p.z + fwd.z) - p.y:0.00}/{Top(p.x + fwd.x * 2f, p.z + fwd.z * 2f) - p.y:0.00} m");
            if (mb) sb.Append($"; the game: refused {mb.Refused}, slope {mb.SlopeDeg:0.0} deg, ground kind {mb.Kind}, scramble {mb.Scramble}, sliding {mb.Sliding}, hands {mb.Hands}");
            if (cc) sb.Append($"; the controller: grounded {cc.isGrounded}, collision {cc.collisionFlags}, radius {cc.radius:0.00}, step {cc.stepOffset:0.00}, slope limit {cc.slopeLimit:0}");
            string Drawn(Collider c) { if (!c) return "nothing"; var r = c.GetComponent<Renderer>() ?? c.GetComponentInParent<Renderer>(); return $"'{(c.transform.parent ? c.transform.parent.name + "/" : "")}{c.name}' ({c.GetType().Name}, {(r ? "drawn: " + (r.sharedMaterial ? r.sharedMaterial.name : "?") : "NOT drawn")})"; }
            sb.Append($"; under his feet: {(Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out var dn, 4f, ~0, QueryTriggerInteraction.Ignore) && !dn.collider.transform.IsChildOf(him.transform) ? Drawn(dn.collider) : "nothing")}");
            foreach (var h in new[] { 0.3f, 1.0f, 1.6f })
                sb.Append($"; ahead at {h:0.0} m high: {(Physics.Raycast(p + Vector3.up * h, fwd, out var a, 1.5f, ~0, QueryTriggerInteraction.Ignore) && !a.collider.transform.IsChildOf(him.transform) ? $"{Drawn(a.collider)} at {a.distance:0.00} m, its face {Vector3.Angle(a.normal, Vector3.up):0} deg from flat" : "nothing within 1.5 m")}");
            if (cc)
            {
                var c = him.transform.TransformPoint(cc.center);
                float half = Mathf.Max(0f, cc.height * 0.5f - cc.radius);
                var touch = Physics.OverlapCapsule(c + Vector3.up * half, c - Vector3.up * half, cc.radius + 0.05f, ~0, QueryTriggerInteraction.Ignore).Where(x => !x.transform.IsChildOf(him.transform)).Select(Drawn).ToArray();
                sb.Append($"; TRULY touching (his own capsule + 0.05 m): [{string.Join(" | ", touch)}]");
            }
            return sb.ToString();
        }

        static IEnumerator Try(int n, bool core, float side, Key step, bool run, bool sTest)
        {
            var him = O.Valley.Player;
            var fc = O.Valley.Camera;
            float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);
            AllUp();
            Core(core);
            var inDir = (Stop - Sleeper).normalized;
            var perp = new Vector2(-inDir.y, inDir.x);
            var a = Stop - inDir * 12f + perp * side;
            float y0 = Mathf.Atan2(inDir.x, inDir.y) * Mathf.Rad2Deg;
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), y0);
            fc.ResetView(y0);
            yield return Secs(1.5f);
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), y0);
            yield return Secs(0.7f);
            string name = $"try {n} ({(core ? "WITH the core" : "without the core")}, {(run ? "RUNNING, Shift held" : "walking")}, line moved {side:+0.0;-0.0;0.0} m{(sTest ? ", the S test" : "")})";
            Log($"{name}: FORCED placed at ({a.x:0.0}, {a.y:0.0}), 12 m before the stop, coming from the north (from the sleeper's side), heading {y0:0} deg; core rows in the pack {Inv.Inv.CountOf("core")}; the rifle in his hands {CrashWatchPatrol.I && CrashWatchPatrol.I.Gun && CrashWatchPatrol.I.Gun.enabled}");
            GateInput.Hold(Key.W, true);
            if (run) GateInput.Hold(Key.LeftShift, true);
            var trail = new List<Vector3>();
            Vector3 stallAt = Vector3.zero;
            bool stalled = false, passed = false;
            int f = 0;
            while (f < 60 * 30)
            {
                var p = Me;
                var hd = HomeDir(new Vector2(p.x, p.z));
                float want = Mathf.Atan2(hd.x, hd.y) * Mathf.Rad2Deg;
                if (new Vector2(p.x, p.z).y > Stop.y + 4f) want = Mathf.Atan2(Stop.x + perp.x * side - p.x, Stop.y + perp.y * side - p.z) * Mathf.Rad2Deg;
                float ey = Mathf.DeltaAngle(fc.Yaw, want);
                if (Mathf.Abs(ey) > 0.5f) GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -4f, 4f) / sens, 0f));
                Keep();
                yield return null;
                if (!him || Cold.Dying) { dead = true; Log($"{name}: HE DIED"); yield break; }
                f++;
                p = Me;
                trail.Add(p);
                if (Past(p) >= 3f) { passed = true; break; }
                if (trail.Count > 90 && (p - trail[trail.Count - 91]).magnitude < 0.3f) { stalled = true; stallAt = p; break; }
            }
            if (!stalled)
            {
                AllUp();
                string why = passed ? $"NO STOP: he walked through, 3 m past the stop toward home in {f / 60f:0.0} s, at {P(Me)}" : $"NO STOP and not through in 30 s, at {P(Me)}";
                Log($"   {why}");
                table.Add($"| {n} | {(core ? "core" : "none")} | {(run ? "run" : "walk")} | {side:+0.0;-0.0;0.0} | no stop | - | - | - | {(passed ? "through" : "not through")} |");
                yield return Secs(0.3f);
                yield break;
            }
            stops++;
            var fwd3 = him.transform.forward; fwd3.y = 0f; fwd3.Normalize();
            Log($"   STOP: {f / 60f:0.0} s after W, at {P(stallAt)}, {new Vector2(stallAt.x - Stop.x, stallAt.z - Stop.y).magnitude:0.0} m from (23.0, 37.6), {Past(stallAt):+0.0;-0.0} m along the way home from it; facing {Mathf.Atan2(fwd3.x, fwd3.z) * Mathf.Rad2Deg:0} deg");
            Log($"      the ground: {Ground(stallAt, fwd3)}");
            if (!shots && !sTest)
            {
                shots = true;
                Shot(stallAt - fwd3 * 3.2f + Vector3.up * 2.0f, stallAt + Vector3.up * 0.9f, $"try{n}_behind.png");
                Shot(stallAt + Vector3.Cross(Vector3.up, fwd3) * 3.5f + Vector3.up * 1.4f, stallAt + Vector3.up * 0.8f, $"try{n}_side.png");
                Log($"      stills try{n}_behind.png (from behind him) and try{n}_side.png (from his side), midday");
            }
            // 1. W alone 10 s, the mouse still
            if (run) GateInput.Hold(Key.LeftShift, false);
            var w0 = Me;
            float maxPast = Past(w0);
            for (int i = 0; i < 600; i++) { Keep(); yield return null; maxPast = Mathf.Max(maxPast, Past(Me)); }
            var w1 = Me;
            string r1 = $"W alone 10 s: moved {(w1 - w0).magnitude:0.00} m ({new Vector2(w1.x - w0.x, w1.z - w0.z).magnitude:0.00} m flat), to {P(w1)}, {Past(w1) - Past(w0):+0.00;-0.00} m toward home";
            Log($"   1. {r1}");
            string free = "", how = "";
            if (Past(w1) >= 3f) { free = "FREE by W alone"; how = "W alone"; }
            if (free == "" && sTest)
            {
                GateInput.Hold(Key.W, false);
                GateInput.Hold(Key.S, true);
                var s0 = Me;
                yield return Secs(2f);
                GateInput.Hold(Key.S, false);
                Log($"   S 2 s: backed {new Vector2(Me.x - s0.x, Me.z - s0.z).magnitude:0.00} m, to {P(Me)}, {Past(Me) - Past(s0):+0.00;-0.00} m toward home (minus = back)");
                table.Add($"| {n} | {(core ? "core" : "none")} | walk | {side:+0.0;-0.0;0.0} | yes | {(w1 - w0).magnitude:0.00} m | S 2 s: backed {new Vector2(Me.x - s0.x, Me.z - s0.z).magnitude:0.00} m | - | S test |");
                AllUp();
                yield break;
            }
            string r2 = "-", r3 = "-";
            // 2. W held, one Space
            if (free == "")
            {
                var s0 = Me;
                yield return GateInput.Tap(Key.Space);
                yield return Secs(3f);
                r2 = $"Space (W held): moved {new Vector2(Me.x - s0.x, Me.z - s0.z).magnitude:0.00} m flat, to {P(Me)}, {Past(Me) - Past(s0):+0.00;-0.00} m toward home";
                Log($"   2. {r2}");
                if (Past(Me) >= 3f) { free = "FREE by the Space"; how = "Space"; }
            }
            // 3. the side step, then W 4 s
            if (free == "")
            {
                var s0 = Me;
                GateInput.Hold(Key.W, false);
                GateInput.Hold(step, true);
                yield return Secs(1.5f);
                GateInput.Hold(step, false);
                var s1 = Me;
                GateInput.Hold(Key.W, true);
                float best = Past(Me);
                for (int i = 0; i < 240; i++) { Keep(); yield return null; best = Mathf.Max(best, Past(Me)); }
                r3 = $"{step} 1.5 s: {new Vector2(s1.x - s0.x, s1.z - s0.z).magnitude:0.00} m sideways to {P(s1)}; then W 4 s: to {P(Me)}, {Past(Me) - Past(s1):+0.00;-0.00} m toward home";
                Log($"   3. {r3}");
                if (Past(Me) >= 3f) { free = $"FREE by the side step {step}"; how = $"{step} then W"; }
                else
                {
                    var hd = HomeDir(Stop);
                    var d = new Vector2(Me.x - stallAt.x, Me.z - stallAt.z);
                    free = $"NOT FREE: {(Vector2.Dot(d, hd) < -0.5f ? "moved BACK" : d.magnitude > 0.8f ? "moved SIDEWAYS" : "stayed")} and stopped again at {P(Me)} ({Vector2.Dot(d, hd):+0.0;-0.0} m toward home, {d.magnitude:0.0} m from the stop place)";
                    Log($"      the ground there: {Ground(Me, him.transform.forward)}");
                }
            }
            Log($"   {name}: {free}");
            AllUp();
            table.Add($"| {n} | {(core ? "core" : "none")} | {(run ? "run" : "walk")} | {side:+0.0;-0.0;0.0} | yes, at ({stallAt.x:0.0}, {stallAt.z:0.0}) | {(w1 - w0).magnitude:0.00} m | {(how == "W alone" ? "-" : r2)} | {r3} | {free} |");
            yield return Secs(0.3f);
        }

        static void Shot(Vector3 from, Vector3 at, string file)
        {
            if (!cam)
            {
                cam = new GameObject("stop cam").AddComponent<Camera>();
                cam.enabled = false;
                cam.fieldOfView = 55f;
                cam.nearClipPlane = 0.05f;
            }
            cam.transform.position = from;
            cam.transform.LookAt(at);
            var rt = RenderTexture.GetTemporary(960, 540, 24);
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = null;
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(960, 540, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
            t.Apply();
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(to + file, t.EncodeToPNG());
            Object.Destroy(t);
        }
    }
}
