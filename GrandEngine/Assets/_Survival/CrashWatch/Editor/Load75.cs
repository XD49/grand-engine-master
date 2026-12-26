using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.Core;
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
    // OFFICE-RETEST-5 (the Lead, 12-26): his health after an Alt+F9 load. Coder 3 saw 66/67 three seconds after a load where it was 100 before.
    // Seed 1, in the window, keys through GateInput (Alt+F5 saves, Alt+F9 loads: OneRig's own debug keys). Health and warmth NOT held.
    //   1 flat ground, standing: health 100 (FORCED at the try's start), Alt+F5, 2 s, Alt+F9 on the same spot. Three times.
    //   2 the same, but he walks about 20 m away with W before Alt+F9. Three times.
    //   3 on deep loose snow (placed there, FORCED): 1 and 2 once each.
    // Every frame from 1 s before the load to 5 s after (and the whole try in the CSV): health, warmth, y, the ground under him,
    // Grounded, Teleports, MoveBody.Falls, LastDropM, LastFallHurt and more. A frame where health changes is written out with what else changed in it.
    // Seconds are game seconds (Time.time), never frame counts. The batch runner puts the old saves back after the run.
    public static class Load75
    {
        static readonly CultureInfo I = CultureInfo.InvariantCulture;
        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> errors = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static readonly Key[] Keys = { Key.W, Key.S, Key.A, Key.D, Key.Space, Key.LeftShift, Key.LeftAlt, Key.F5, Key.F9 };
        static string to, game, part; static int seed;
        static double t0;
        static OneRig O; static ColdBody Cold; static TerrainGen G;
        static StringBuilder csv; static string phase = ""; static int frame;
        static readonly List<string> health = new List<string>();
        static float[] prev;

        public static void Run()
        {
            seed = int.TryParse(Environment.GetEnvironmentVariable("LOAD_SEED"), out var s) ? s : 1;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = seed;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            game = Environment.GetEnvironmentVariable("BANK_GAME") ?? "?";
            part = Environment.GetEnvironmentVariable("LOAD_PART") ?? "";
            to = Path.GetFullPath(Application.dataPath + $"/../../reports/office/retest-5/{game}/load_health/{(part == "restart" ? "after_restart/" : "")}");
            Directory.CreateDirectory(to);
            t0 = EditorApplication.timeSinceStartup;
            jobs.Push(All());
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(960, 540, "load 960x540");
        }
        static void Log(string s) { log.AppendLine(s); Debug.Log("LOAD75 " + s); }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Log && type != LogType.Warning) errors.Add(msg);
            if (csv != null && msg != null && !msg.StartsWith("LOAD75")) health.Add($"      [game log, {phase}, game {Time.time:0.000}] {msg.Split('\n')[0]}");
        }
        static void Tick()
        {
            int code = -1;
            try
            {
                Resend();
                GateInput.Tick();
                if (EditorApplication.timeSinceStartup - t0 > 2400) throw new Exception("timeout 2400 s");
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
            if (csv != null) Save("frames_last.csv");
            Log($"errors logged {errors.Count}{(errors.Count > 0 ? ": " + errors[0] : "")}");
            Log($"RESULT health after a load, seed {seed}: done; game {game}");
            File.WriteAllText(to + "load.txt", log.ToString());
            EditorApplication.Exit(code);
        }
        static void Resend() { if (!GateInput.On) return; foreach (var k in new[] { Key.W }) if (GateInput.Down(k)) { GateInput.Hold(k, false); GateInput.Hold(k, true); } }
        static IEnumerator F() { yield return null; Row(); }
        static IEnumerator GameSecs(float s) { float e = Time.time + s; while (Time.time < e) yield return F(); }
        static Walker W => O && O.Valley != null ? O.Valley.Player : null; // null while a restart swaps the scene
        static Vector3 Me => W.transform.position;
        static float Top(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);
        static GE.Survival.Move.MoveBody MB => W ? W.GetComponent<GE.Survival.Move.MoveBody>() : null;
        static GE.Survival.FireScene.NightHealth NH => Cold ? Cold.GetComponent<GE.Survival.FireScene.NightHealth>() : null;
        static float Loose(float x, float z) { var mb = MB; return mb ? mb.LooseUnder(x, z) : -1f; }
        static string P(Vector3 p) => $"({p.x:0.00}, {p.y:0.00}, {p.z:0.00})";
        static string N(float v) => v.ToString("0.####", I);
        static float Slope(float x, float z) { float dx = Top(x + 1f, z) - Top(x - 1f, z), dz = Top(x, z + 1f) - Top(x, z - 1f); return Mathf.Atan(new Vector2(dx, dz).magnitude / 2f) * Mathf.Rad2Deg; }
        static float Water(float x, float z) => W.Ground is IWaterGround wg ? wg.WaterDepth(x, z) : -1f;

        static IEnumerator AltKey(Key k)
        {
            GateInput.Hold(Key.LeftAlt, true); yield return F(); yield return F();
            GateInput.Hold(k, true); for (int i = 0; i < 4; i++) yield return F();
            GateInput.Hold(k, false); yield return F(); GateInput.Hold(Key.LeftAlt, false); yield return F();
        }

        const string Head = "frame,real,t,phase,health,warmth,wet,dying,x,y,z,groundTop,groundBorn,yOverGround,loose,grounded,teleports,falls,lastDropM,lastFallHurt,ccVelY,moveY,keyAlt,keyF5,keyF9,keyW,focus,timeScale,inFire,underKw,burnPerS,onEmbers";
        static void Begin(string name) { csv = new StringBuilder(Head + "\n"); frame = 0; phase = name; prev = null; }
        static void Save(string name) { File.WriteAllText(to + name, csv.ToString()); csv = null; }
        static void Row()
        {
            if (csv == null || !W || !Cold) return;
            var w = W; var p = w.transform.position; var mb = MB; var kb = Keyboard.current; var cc = w.Controller; var fw = EditorWindow.focusedWindow;
            float top = Top(p.x, p.z), born = G != null ? G.Height(p.x, p.z) : -1f;
            var v = new[] { Cold.Health, Cold.Warmth, w.Wet, p.y, top, w.Grounded ? 1f : 0f, w.Teleports, mb ? mb.Falls : -1f, mb ? mb.LastDropM : -1f, mb ? mb.LastFallHurt : -1f };
            string Bo(bool b) => b ? "1" : "0";
            csv.Append(frame).Append(',').Append(N(Time.realtimeSinceStartup)).Append(',').Append(N(Time.time)).Append(',').Append(phase).Append(',')
               .Append(N(Cold.Health)).Append(',').Append(N(Cold.Warmth)).Append(',').Append(N(w.Wet)).Append(',').Append(Bo(Cold.Dying)).Append(',')
               .Append(N(p.x)).Append(',').Append(N(p.y)).Append(',').Append(N(p.z)).Append(',').Append(N(top)).Append(',').Append(N(born)).Append(',').Append(N(p.y - top)).Append(',').Append(N(Loose(p.x, p.z))).Append(',')
               .Append(Bo(w.Grounded)).Append(',').Append(w.Teleports).Append(',').Append(mb ? mb.Falls : -1).Append(',').Append(N(mb ? mb.LastDropM : -1f)).Append(',').Append(N(mb ? mb.LastFallHurt : -1f)).Append(',')
               .Append(N(cc ? cc.velocity.y : 0f)).Append(',').Append(N(w.Move.y)).Append(',')
               .Append(Bo(kb != null && kb.leftAltKey.isPressed)).Append(',').Append(Bo(kb != null && kb.f5Key.isPressed)).Append(',').Append(Bo(kb != null && kb.f9Key.isPressed)).Append(',').Append(Bo(kb != null && kb.wKey.isPressed)).Append(',')
               .Append(fw ? fw.GetType().Name : "none").Append(',').Append(N(Time.timeScale)).Append(',')
               .Append(Bo(NH && NH.InFire)).Append(',').Append(N(NH ? NH.UnderKw : -1f)).Append(',').Append(N(NH ? NH.BurnPerS : -1f)).Append(',').Append(Bo(NH && NH.OnEmbers)).Append('\n');
            if (prev != null && Mathf.Abs(v[0] - prev[0]) > 1e-4f)
            {
                string[] nm = { "health", "warmth", "wet", "y", "groundTop", "grounded", "teleports", "falls", "lastDropM", "lastFallHurt" };
                var ch = new List<string>(); for (int i = 0; i < v.Length; i++) if (Mathf.Abs(v[i] - prev[i]) > 1e-4f) ch.Add($"{nm[i]} {prev[i]:0.###} -> {v[i]:0.###}");
                health.Add($"      HEALTH CHANGED, {phase}, frame {frame}, game {Time.time:0.000}: {string.Join("; ", ch)}; at {P(p)}, dying {Cold.Dying}; NightHealth: in fire {(NH && NH.InFire)}, kW near the feet {(NH ? NH.UnderKw : -1f):0.00}, burn {(NH ? NH.BurnPerS : -1f):0.00}/s, on embers {(NH && NH.OnEmbers)}");
            }
            prev = v; frame++;
        }

        static IEnumerator PlaceAt(Vector2 a, float yaw)
        {
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), yaw); O.Valley.Camera.ResetView(yaw);
            for (int i = 0; i < 60; i++) yield return null;
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), yaw);
            for (int i = 0; i < 30; i++) yield return null;
        }

        // one try: health 100, Alt+F5, 2 s (or a walk of ~20 m), Alt+F9; the frames from the try's start to 5 s after the load
        static IEnumerator Try(string name, bool walk)
        {
            Begin(name); health.Clear();
            Cold.Health = 100f; Cold.Warmth = 100f;
            var a = Me;
            Log($"{name}: FORCED at the start: health 100 and warmth 100; then NOT held. At {P(a)}, the ground {Top(a.x, a.z):0.00}, slope {Slope(a.x, a.z):0.0} deg, loose snow {Loose(a.x, a.z):0.00} m, water {Water(a.x, a.z):0.00} m");
            yield return GameSecs(1f);
            float hSave = Cold.Health; int saves0 = 0;
            yield return AltKey(Key.F5); Log($"{name}: Alt+F5 at game {Time.time:0.000}: health {Cold.Health:0.00}, warmth {Cold.Warmth:0.0}, at {P(Me)}; the save file {(File.Exists(OneSave.Path) ? new FileInfo(OneSave.Path).LastWriteTime.ToString("HH:mm:ss") : "NONE")}");
            if (walk)
            {
                var s0 = Me; float tw = Time.time; GateInput.Hold(Key.W, true);
                while (new Vector2(Me.x - s0.x, Me.z - s0.z).magnitude < 20f && Time.time - tw < 40f) yield return F();
                GateInput.Hold(Key.W, false); yield return GameSecs(1f);
                Log($"{name}: walked {new Vector2(Me.x - s0.x, Me.z - s0.z).magnitude:0.0} m with W in {Time.time - tw:0.0} game s, to {P(Me)}; health {Cold.Health:0.00}, warmth {Cold.Warmth:0.0}, falls {(MB ? MB.Falls : -1)}");
            }
            else yield return GameSecs(1f);
            // the window: 1 s before the load
            int fBefore = frame; yield return GameSecs(1f);
            float hBefore = Cold.Health, wBefore = Cold.Warmth; var pBefore = Me; int tp0 = W.Teleports, falls0 = MB ? MB.Falls : -1;
            float tl = Time.time; yield return AltKey(Key.F9);
            Log($"{name}: Alt+F9 at game {tl:0.000}: health just before {hBefore:0.00}, warmth {wBefore:0.0}, at {P(pBefore)}");
            float tEnd = Time.time + 5f; float hMin = 999f; while (Time.time < tEnd) { yield return F(); hMin = Mathf.Min(hMin, Cold.Health); }
            var p = Me;
            Log($"{name}: 5 s AFTER THE LOAD (game {Time.time - tl:0.00} s): health {Cold.Health:0.00} (lowest {hMin:0.00}), before {hBefore:0.00}; warmth {Cold.Warmth:0.0}; at {P(p)}, {Vector3.Distance(p, pBefore):0.0} m from before the load, y over the ground {p.y - Top(p.x, p.z):+0.00;-0.00}; teleports {tp0} -> {W.Teleports}; MoveBody.Falls {falls0} -> {(MB ? MB.Falls : -1)}, LastDropM {(MB ? MB.LastDropM : -1):0.00}, LastFallHurt {(MB ? MB.LastFallHurt : -1):0.00}");
            Log($"{name}: health changes over the whole try ({health.Count(h => h.Contains("HEALTH CHANGED"))}), with the game's log lines while it ran:");
            foreach (var h in health.Take(80)) Log(h);
            Save($"{name}_frames.csv");
            yield return GameSecs(1f);
        }

        // ===== part "restart" (the Lead, 12-26, second GO): placed just before the save, or in the air at the load =====
        static bool Find()
        {
            O = Object.FindAnyObjectByType<OneRig>(); Cold = Object.FindAnyObjectByType<ColdBody>();
            var t1 = Object.FindAnyObjectByType<TerrainOne>(); G = t1 ? t1.Gen : null;
            return O && O.Ready && Cold && G != null && WorldPlayer.I && O.Valley != null && O.Valley.Player && CrashWatchRig.I && CrashWatchRig.I.CrashLaid;
        }
        static string Now() { var mb = MB; var p = Me; return $"grounded {W.Grounded}, y {p.y:0.000}, the ground's top under him {Top(p.x, p.z):0.000} (born {(G != null ? G.Height(p.x, p.z) : -1f):0.000}), y over the top {p.y - Top(p.x, p.z):+0.000;-0.000}, ccVelY {(W.Controller ? W.Controller.velocity.y : 0f):0.00}, falls {(mb ? mb.Falls : -1)}, LastDropM {(mb ? mb.LastDropM : -1f):0.00}, health {Cold.Health:0.00}"; }
        // the first frames after a placing: grounded, y and the ground under him, one line each
        static IEnumerator FirstFrames(string name, string what, int n)
        {
            Log($"{name}: THE FIRST {n} FRAMES AFTER {what}:");
            for (int i = 0; i < n; i++) { yield return F(); if (W) Log($"      +{i + 1} (game {Time.time:0.000}): at {P(Me)}; {Now()}"); }
        }
        static IEnumerator Restart(string name)
        {
            int c0 = CrashWatchRestart.Count; float tk = Time.time;
            yield return AltKey(Key.R);
            float t = Time.realtimeSinceStartup; while (CrashWatchRestart.Count == c0 && Time.realtimeSinceStartup - t < 20f) yield return null;
            t = Time.realtimeSinceStartup; while ((CrashWatchRestart.KeysDead || CrashWatchRestart.BlackUp || !Find()) && Time.realtimeSinceStartup - t < 90f) yield return null;
            Log($"{name}: Alt+R: restarts {c0} -> {CrashWatchRestart.Count}; he can be moved {Time.realtimeSinceStartup - t:0.00} real s after the new scene (black up {CrashWatchRestart.BlackUp}, keys dead {CrashWatchRestart.KeysDead}); at {P(Me)}; {Now()}");
        }
        static IEnumerator Try2(string name, int kind)
        {
            Begin(name); health.Clear();
            if (kind != 3) { yield return Restart(name); Begin(name); health.Clear(); }
            else { Cold.Health = 100f; Cold.Warmth = 100f; Log($"{name}: FORCED at the start: health 100 and warmth 100; then NOT held"); yield return GameSecs(1f); }
            Log($"{name}: health {Cold.Health:0.00} and warmth {Cold.Warmth:0.0} at the start, NOT held; {Now()}");
            if (kind == 1) yield return FirstFrames(name, "HE CAN BE MOVED (Alt+R)", 10);
            if (kind == 2) { float tg = Time.time; while (!W.Grounded && Time.time - tg < 5f) yield return F(); Log($"{name}: he stands {Time.time - tg:0.00} game s after he can be moved; {Now()}"); }
            var pSave = Me; yield return AltKey(Key.F5);
            Log($"{name}: Alt+F5 at game {Time.time:0.000}: at {P(pSave)}; {Now()}; the save file {(File.Exists(OneSave.Path) ? new FileInfo(OneSave.Path).LastWriteTime.ToString("HH:mm:ss") : "NONE")}");
            if (kind == 2)
            {
                var s0 = Me; float tw = Time.time; GateInput.Hold(Key.W, true);
                while (new Vector2(Me.x - s0.x, Me.z - s0.z).magnitude < 3f && Time.time - tw < 10f) yield return F();
                GateInput.Hold(Key.W, false); yield return GameSecs(0.5f);
                Log($"{name}: walked {new Vector2(Me.x - s0.x, Me.z - s0.z).magnitude:0.00} m with W in {Time.time - tw:0.00} game s; at {P(Me)}; {Now()}");
            }
            if (kind == 3)
            {
                yield return GameSecs(1f);
                float tj = Time.time; GateInput.Hold(Key.Space, true); yield return F(); yield return F(); GateInput.Hold(Key.Space, false);
                while (W.Grounded && Time.time - tj < 1f) yield return F();
                Log($"{name}: Space: off the ground {Time.time - tj:0.000} game s after the press; {Now()}");
            }
            float hBefore = Cold.Health; var pBefore = Me; int tp0 = W.Teleports, falls0 = MB ? MB.Falls : -1;
            float tl = Time.time;
            GateInput.Hold(Key.LeftAlt, true); yield return F(); GateInput.Hold(Key.F9, true);
            Log($"{name}: Alt+F9 down at game {tl:0.000}: health just before {hBefore:0.00}; at {P(pBefore)}; {Now()}");
            for (int i = 0; i < 3; i++) yield return F(); GateInput.Hold(Key.F9, false); yield return F(); GateInput.Hold(Key.LeftAlt, false);
            yield return FirstFrames(name, "THE LOAD (from the F9 release)", 15);
            float tEnd = tl + 5f; float hMin = Cold.Health; while (Time.time < tEnd) { yield return F(); hMin = Mathf.Min(hMin, Cold.Health); }
            var p = Me;
            Log($"{name}: 5 s AFTER THE LOAD: health {Cold.Health:0.00} (lowest {hMin:0.00}), before {hBefore:0.00}; at {P(p)}, {Vector3.Distance(p, pBefore):0.00} m from before the load, {Vector3.Distance(p, pSave):0.00} m from the save spot; teleports {tp0} -> {W.Teleports}; falls {falls0} -> {(MB ? MB.Falls : -1)}, LastDropM {(MB ? MB.LastDropM : -1):0.00}, LastFallHurt {(MB ? MB.LastFallHurt : -1):0.00}");
            Log($"{name}: health changes over the whole try ({health.Count(h => h.Contains("HEALTH CHANGED"))}), with the game's log lines while it ran:");
            foreach (var h in health.Take(80)) Log(h);
            Save($"{name}_frames.csv");
            yield return GameSecs(1f);
        }

        static IEnumerator All()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            for (int i = 0; i < 5; i++) yield return null;
            while (true)
            {
                O = Object.FindAnyObjectByType<OneRig>(); Cold = Object.FindAnyObjectByType<ColdBody>();
                var t1 = Object.FindAnyObjectByType<TerrainOne>(); G = t1 ? t1.Gen : null;
                if (O && O.Ready && Cold && G != null && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid) break;
                yield return null;
            }
            TerrainOne.DebugHud = false;
            Log($"OFFICE-RETEST-5 health after an Alt+F9 load, seed {seed}; game {game}; test Load75; keys through GateInput; health and warmth NOT held (set to 100 at each try's start, FORCED)");
            Log($"the first start: at {P(Me)}; health {Cold.Health:0}, warmth {Cold.Warmth:0}; ViewOptions.DebugKeysNeedAlt {ViewOptions.DebugKeysNeedAlt}; the save {OneSave.Path.Replace(Environment.UserName, "<user>")}");
            GateInput.Begin();
            double go = EditorApplication.timeSinceStartup + 8; while (EditorApplication.timeSinceStartup < go) yield return null;
            yield return GateInput.Click();
            for (int i = 0; i < 60; i++) yield return null;

            if (part == "restart")
            {
                Log("PART restart (the Lead's second GO): 1 = Alt+R, Alt+F5 as soon as he can be moved, Alt+F9 at once; 2 = Alt+R, Alt+F5 when he stands, walk ~3 m, Alt+F9; 3 = Alt+F5 standing, Space, Alt+F9 in the air. Three each. Health NOT held (set to 100 only at the start of each try 3, FORCED; a restart sets its own)");
                var only = Environment.GetEnvironmentVariable("LOAD_ONLY") ?? "";
                if (only == "R2") { for (int i = 1; i <= 3; i++) yield return Try2($"R2_restart_walk3m_{i}", 2); GateInput.End(); yield break; }
                for (int i = 1; i <= 3; i++) yield return Try2($"R1_restart_save_load_{i}", 1);
                for (int i = 1; i <= 3; i++) yield return Try2($"R2_restart_walk3m_{i}", 2);
                for (int i = 1; i <= 3; i++) yield return Try2($"R3_jump_load_in_air_{i}", 3);
                GateInput.End(); yield break;
            }
            // flat ground: the nearest cell within 40 m with slope under 3 deg, loose snow under 0.15 m, no water, and 25 m on along his yaw also dry
            var c = Me; Vector2 flat = new Vector2(c.x, c.z); float bd = 1e9f;
            for (int x = -40; x <= 40; x += 2) for (int z = -40; z <= 40; z += 2)
            {
                float px = c.x + x, pz = c.z + z;
                if (Slope(px, pz) < 3f && Loose(px, pz) < 0.15f && Water(px, pz) <= 0.001f && Water(px, pz + 25f) <= 0.001f) { float d = new Vector2(x, z).magnitude; if (d < bd) { bd = d; flat = new Vector2(px, pz); } }
            }
            Log($"flat ground: ({flat.x:0.0}, {flat.y:0.0}), {bd:0.0} m from the start, slope {Slope(flat.x, flat.y):0.0} deg, loose {Loose(flat.x, flat.y):0.00} m; placed there (FORCED), facing north (0 deg)");
            for (int i = 1; i <= 3; i++) { yield return PlaceAt(flat, 0f); yield return Try($"1_still_{i}", false); }
            for (int i = 1; i <= 3; i++) { yield return PlaceAt(flat, 0f); yield return Try($"2_walk_{i}", true); }

            // deep loose snow: the deepest loose snow within 80 m that is flat (under 5 deg) and dry
            Vector2 deep = flat; float best = 0f;
            for (int x = -80; x <= 80; x += 2) for (int z = -80; z <= 80; z += 2)
            {
                float px = c.x + x, pz = c.z + z; float l = Loose(px, pz);
                if (l > best && Slope(px, pz) < 5f && Water(px, pz) <= 0.001f && Water(px, pz + 25f) <= 0.001f) { best = l; deep = new Vector2(px, pz); }
            }
            Log($"deep loose snow: ({deep.x:0.0}, {deep.y:0.0}), loose {best:0.00} m, slope {Slope(deep.x, deep.y):0.0} deg; placed there (FORCED), facing north");
            yield return PlaceAt(deep, 0f); yield return Try("3_deep_still", false);
            yield return PlaceAt(deep, 0f); yield return Try("3_deep_walk", true);
            GateInput.End();
        }
    }
}
