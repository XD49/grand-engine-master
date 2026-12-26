using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.AnimMix;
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
    // OFFICE-RETEST-5 on 3c907c0f7 (the Lead, 12-26, GO): the second short run at the channel, seed 1.
    // The hang seen in Stop70 try 4 at (23.19, 46.98): is W read by the game, the body's state every frame, the water/ice there, and which part stops him.
    // Tries from the same start and line as Stop70 try 1/4; from each fresh hang ONE way off (Space; A; D; S 2 s; W let go 1 s and pressed again; the mouse 45 deg with W held).
    // Free = 1 m or more moved by that key, then 3 m more with W, within 15 s.
    // At the stop (23, 37.6): S held at once. Then two lines beside the channel. Frame files per try.
    public static class Stop72
    {
        static readonly Vector2 Stop = new Vector2(23.0f, 37.6f), Sleeper = new Vector2(28.2f, 230.5f), Home = new Vector2(6.97f, -130.06f);
        static readonly string[] Ways = { "Space", "A 1.5 s", "D 1.5 s", "S 2 s", "W let go 1 s, pressed again", "the mouse 45 deg right with W held" };
        static readonly CultureInfo I = CultureInfo.InvariantCulture;

        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> errors = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static string to, game;
        static double t0;
        static OneRig O;
        static ColdBody Cold;
        static LoopInventory Inv;
        static Camera cam;
        static bool dead;
        static StringBuilder csv;
        static string phase = "";
        static int nextWay, hangs, tries, sDone;
        static readonly List<string> table = new List<string>();

        public static void Run()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = 1;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            game = Environment.GetEnvironmentVariable("BANK_GAME") ?? "?";
            to = Path.GetFullPath(Application.dataPath + "/../../reports/office/retest-5/3c907c0f7/stop_walkout/");
            Directory.CreateDirectory(to);
            t0 = EditorApplication.timeSinceStartup;
            CrashWatchPatrol.ProbeRifleInHand = true;
            jobs.Push(All());
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(960, 540, "stop 960x540");
        }

        static void Log(string s) { log.AppendLine(s); Debug.Log("STOP72 " + s); }
        static void OnLog(string msg, string stack, LogType type) { if (type != LogType.Log && type != LogType.Warning) errors.Add(msg); }
        static void Tick()
        {
            int code = -1;
            try
            {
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
            Log($"errors logged {errors.Count}{(errors.Count > 0 ? ": " + errors[0] : "")}");
            Log($"RESULT the walk-out, seed 1: done; game {game}");
            File.WriteAllText(to + "walkout.txt", log.ToString());
            EditorApplication.Exit(code);
        }
        static void Keep()
        {
            if (!Cold) return;
            Cold.Warmth = Mathf.Max(Cold.Warmth, 70f);
            Cold.Health = Mathf.Max(Cold.Health, 85f);
        }
        // one frame: keep, wait, write the frame row
        static IEnumerator F() { Keep(); yield return null; Row(); }
        static IEnumerator Secs(float s) { int n = Mathf.RoundToInt(s * 60f); for (int i = 0; i < n; i++) yield return F(); }
        static void AllUp() { foreach (var k in new[] { Key.W, Key.S, Key.A, Key.D, Key.Space, Key.LeftShift }) GateInput.Hold(k, false); }
        static Walker W => O.Valley.Player;
        static Vector3 Me => W.transform.position;
        static Vector2 HomeDir(Vector2 from) => (Home - from).normalized;
        static float Top(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);
        static float Water(float x, float z) => W.Ground is IWaterGround wg ? wg.WaterDepth(x, z) : -1f;
        static float Ice(float x, float z) => O.Valley.Ground != null ? O.Valley.Ground.IceThickness(x, z) : -1f;
        static GE.Survival.Move.MoveBody MB => W.GetComponent<GE.Survival.Move.MoveBody>();
        static string P(Vector3 p) => $"({p.x:0.00}, {p.y:0.00}, {p.z:0.00})";
        static string N(float v) => v.ToString("0.###", I);

        const string Head = "frame,t,phase,x,y,z,keyW,keyA,keyD,keyS,keySpace,walkerMoveX,walkerMoveY,focus,keysDead,timeScale,held,heldShare,speedFactor,walkSpeedTop,waterHere,ice,wet,snowLoose,crust,grounded,collision,flatVelX,flatVelZ,flatVelMag,speedGot,ccVelY,mbSpeedShare,mbSnowShare,mbWadeShare,mbSlopeDeg,mbFallDeg,mbRefused,mbScramble,mbSliding,mbHands,mbKind,mbSunk,mbSinkShare,stamina,exhausted,teleports,moveNote,yaw,surfaceY,feetMinusSurface";
        static int frame;
        static void Row()
        {
            if (csv == null || !W) return;
            var w = W; var p = w.transform.position; var mb = MB; var kb = Keyboard.current; var cc = w.Controller;
            var fv = w.FlatVelocity;
            var fw = EditorWindow.focusedWindow;
            string Bo(bool b) => b ? "1" : "0";
            csv.Append(frame++).Append(',').Append(N(Time.time)).Append(',').Append(phase).Append(',')
               .Append(N(p.x)).Append(',').Append(N(p.y)).Append(',').Append(N(p.z)).Append(',')
               .Append(Bo(kb != null && kb.wKey.isPressed)).Append(',').Append(Bo(kb != null && kb.aKey.isPressed)).Append(',').Append(Bo(kb != null && kb.dKey.isPressed)).Append(',').Append(Bo(kb != null && kb.sKey.isPressed)).Append(',').Append(Bo(kb != null && kb.spaceKey.isPressed)).Append(',')
               .Append(N(w.Move.x)).Append(',').Append(N(w.Move.y)).Append(',')
               .Append(fw ? fw.GetType().Name : "none").Append(',').Append(Bo(CrashWatchRestart.KeysDead)).Append(',').Append(N(Time.timeScale)).Append(',')
               .Append(Bo(w.Held)).Append(',').Append(N(w.HeldSpeedShare)).Append(',').Append(N(w.SpeedFactor)).Append(',').Append(N(w.Settings != null ? w.Settings.walkSpeed * w.SpeedFactor : -1f)).Append(',')
               .Append(N(w.WaterHere)).Append(',').Append(N(Ice(p.x, p.z))).Append(',').Append(N(w.Wet)).Append(',').Append(N(w.SnowHere)).Append(',').Append(N(w.CrustHere)).Append(',')
               .Append(Bo(w.Grounded)).Append(',').Append(cc ? cc.collisionFlags.ToString().Replace(", ", "+") : "-").Append(',')
               .Append(N(fv.x)).Append(',').Append(N(fv.z)).Append(',').Append(N(new Vector2(fv.x, fv.z).magnitude)).Append(',').Append(N(w.Speed)).Append(',').Append(N(cc ? cc.velocity.y : 0f)).Append(',');
            if (mb) csv.Append(N(mb.SpeedShare)).Append(',').Append(N(mb.SnowShare)).Append(',').Append(N(mb.WadeShare)).Append(',').Append(N(mb.SlopeDeg)).Append(',').Append(N(mb.FallDeg)).Append(',')
                       .Append(Bo(mb.Refused)).Append(',').Append(Bo(mb.Scramble)).Append(',').Append(Bo(mb.Sliding)).Append(',').Append(Bo(mb.Hands)).Append(',').Append(mb.Kind).Append(',').Append(N(mb.Sunk)).Append(',').Append(N(mb.SinkShare)).Append(',').Append(N(mb.Stamina)).Append(',').Append(Bo(mb.Exhausted)).Append(',');
            else csv.Append(",,,,,,,,,,,,,,");
            float sy = Top(p.x, p.z);
            csv.Append(w.Teleports).Append(',').Append((w.MoveNote ?? "").Replace(',', ';')).Append(',').Append(N(O.Valley.Camera.Yaw)).Append(',').Append(N(sy)).Append(',').Append(N(p.y - sy)).AppendLine();
        }

        static int invalid;
        static readonly List<string> rows2 = new List<string>();
        static IEnumerator All()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            CrashWatchPatrol.ProbeRifleInHand = true;
            for (int i = 0; i < 5; i++) yield return null;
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
            Log($"OFFICE-RETEST-5 can he walk OUT of the hold on the lake's west bank (line -8 m), seed 1; game {game}; test Stop72");
            Log("FORCED: the rifle in his hands from the start (ProbeRifleInHand); warmth held at 70 or more and health at 85 or more every frame; the clock set to midday; placed 12 m north of the stop on the line -8 m at each try; no core; frames stepped at a fixed 1/60 s");
            Log("VALID: a try is NOT valid when the walker's Move is 0 while the test holds W (the lost key); it is then run again (at most 3 more per way)");
            Time.captureFramerate = 60;
            string only = Environment.GetEnvironmentVariable("STOP72_WAYS") ?? "012";
            if (only.Contains("0")) yield return UnderShot();
            string[] ways = { "back: S 1 s, the mouse 180 deg, W", "aside: the mouse 90 deg toward the nearest dry ground or ice, W", "Space again and again with W held, up to 15 s", "aside the other way: the mouse 90 deg east (toward the ice), W" };
            for (int w = 0; w < 4 && !dead; w++)
            {
                if (!only.Contains(w.ToString())) continue;
                int good = 0, runs = 0;
                while (good < 3 && runs < 6 && !dead) { runs++; bool ok = false; yield return Try(w, ways[w], v => ok = v); if (ok) good++; }
            }
            Log("TABLE (way | try | hold at | result | valid)");
            foreach (var t in rows2) Log("  " + t);
            Log($"COUNT: tries not valid (lost key) {invalid}");
            Time.captureFramerate = 0;
        }

        static Vector2 InDir => (Stop - Sleeper).normalized;
        static Vector2 Perp => new Vector2(-InDir.y, InDir.x);
        static bool Lost() => W.Move.y < 0.5f;

        // the player's own camera, walking under 2.8 m of water on the channel line
        static IEnumerator UnderShot()
        {
            var a = Stop - InDir * 12f;
            float y0 = Mathf.Atan2(InDir.x, InDir.y) * Mathf.Rad2Deg;
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), y0);
            O.Valley.Camera.ResetView(y0);
            for (int i = 0; i < 90; i++) { Keep(); yield return null; }
            GateInput.Hold(Key.W, true);
            for (int i = 0; i < 180; i++) { Keep(); yield return null; }
            var c = O.Valley.Camera.Cam;
            var p = Me;
            float surf = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.name == "Water (stand-in)").Select(r => r.bounds.max.y).DefaultIfEmpty(float.NaN).First();
            var rt = RenderTexture.GetTemporary(960, 540, 24); var was0 = c.targetTexture; c.targetTexture = rt; c.Render(); c.targetTexture = was0;
            var was = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(960, 540, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); t.Apply();
            RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(to + "under_water_player_view.png", t.EncodeToPNG()); Object.Destroy(t);
            Log($"still under_water_player_view.png: the player's own camera, 3 s walking in on the channel line at {P(p)}; water {Water(p.x, p.z):0.00} m deep; the camera at y {c.transform.position.y:0.00}; the drawn water's top at y {surf:0.00}; walker Move.y {W.Move.y:0.0}; health {Cold.Health:0}, warmth {Cold.Warmth:0}, wet {W.Wet:0.00}");
            GateInput.Hold(Key.W, false);
            for (int i = 0; i < 20; i++) { Keep(); yield return null; }
        }

        static IEnumerator Try(int way, string wayName, Action<bool> valid)
        {
            var fc = O.Valley.Camera;
            float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);
            AllUp();
            var a = Stop - InDir * 12f + Perp * -8f;
            float y0 = Mathf.Atan2(InDir.x, InDir.y) * Mathf.Rad2Deg;
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), y0);
            fc.ResetView(y0);
            for (int i = 0; i < 90; i++) { Keep(); yield return null; }
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), y0);
            for (int i = 0; i < 40; i++) { Keep(); yield return null; }
            tries++;
            int n = tries;
            csv = new StringBuilder(Head + "\n"); frame = 0; phase = "walk in";
            GateInput.Hold(Key.W, true);
            bool lost = false, held = false;
            var tr = new List<Vector3>();
            string res = "-";
            Vector3 h0 = Vector3.zero;
            // walk in on the line until a fresh hold: refused and under 0.3 m in 1.5 s; holds that are not refused are walked on
            for (int f = 0; f < 60 * 60; f++)
            {
                var p = Me;
                float want = Mathf.Atan2(Stop.x + Perp.x * -8f - p.x, Stop.y + Perp.y * -8f - p.z) * Mathf.Rad2Deg;
                if (p.z < Stop.y + 4f) want = Mathf.Atan2(HomeDir(new Vector2(p.x, p.z)).x, HomeDir(new Vector2(p.x, p.z)).y) * Mathf.Rad2Deg;
                float ey = Mathf.DeltaAngle(fc.Yaw, want);
                if (Mathf.Abs(ey) > 0.5f) GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -4f, 4f) / sens, 0f));
                yield return F();
                if (Cold.Dying) { dead = true; yield break; }
                if (f > 5 && Lost()) { lost = true; break; }
                p = Me; tr.Add(p);
                if (tr.Count > 90 && (p - tr[tr.Count - 91]).magnitude < 0.3f && MB && MB.Refused) { held = true; h0 = p; break; }
                if (p.z < 40f) break;
            }
            if (!held && !lost) { res = $"no refused hold on the way in (ended at {P(Me)})"; }
            if (held)
            {
                Log($"try {n} ({wayName}): a fresh HOLD at {P(h0)}, refused {MB.Refused}, slope {MB.SlopeDeg:0} deg, water {W.WaterHere:0.00} m, Move.y {W.Move.y:0.0}, focus {(EditorWindow.focusedWindow ? EditorWindow.focusedWindow.GetType().Name : "none")}");
                phase = "hold W 2 s";
                for (int i = 0; i < 120; i++) { yield return F(); if (Lost()) lost = true; }
                h0 = Me;
                int ff = 0; float far = 0f; bool outW = false; float tOut = -1f;
                if (way == 0)
                {
                    phase = "S 1 s"; GateInput.Hold(Key.W, false); GateInput.Hold(Key.S, true); yield return Secs(1f); GateInput.Hold(Key.S, false);
                    phase = "turn 180"; for (int i = 0; i < 60; i++) { GateInput.MoveDelta(new Vector2(3f / sens, 0f)); yield return F(); }
                    phase = "W out"; GateInput.Hold(Key.W, true);
                    var s0 = Me;
                    for (ff = 0; ff < 30 * 60; ff++) { yield return F(); if (ff > 5 && Lost()) lost = true; far = new Vector2(Me.x - h0.x, Me.z - h0.z).magnitude; if (far >= 10f) break; }
                    res = far >= 10f ? $"10 m away from the hold in {(ff + 180) / 60f:0.0} s (S 1 s and the turn 1 s included), at {P(Me)}" : $"NOT 10 m away in 30 s: {far:0.0} m, at {P(Me)}, refused {MB.Refused}, water {W.WaterHere:0.00}";
                }
                else if (way == 1 || way == 3)
                {
                    // the nearest dry ground or ice, searched round him in 5 deg steps out to 20 m
                    float best = 99f, bdeg = 0f;
                    for (float d = 0f; d < 360f; d += 5f) for (float m = 0.5f; m <= 20f; m += 0.5f) { var q = new Vector2(h0.x + Mathf.Sin(d * Mathf.Deg2Rad) * m, h0.z + Mathf.Cos(d * Mathf.Deg2Rad) * m); if (Water(q.x, q.y) < 0.005f) { if (m < best) { best = m; bdeg = d; } break; } }
                    float turn = way == 3 ? -90f : Mathf.DeltaAngle(fc.Yaw, bdeg) >= 0f ? 90f : -90f;
                    phase = "turn 90"; for (int i = 0; i < 30; i++) { GateInput.MoveDelta(new Vector2(turn / 30f / sens, 0f)); yield return F(); }
                    phase = "W out"; GateInput.Hold(Key.W, true);
                    for (ff = 0; ff < 30 * 60; ff++) { yield return F(); if (ff > 5 && Lost()) lost = true; if (W.WaterHere < 0.005f) { outW = true; tOut = (ff + 30) / 60f; break; } }
                    far = new Vector2(Me.x - h0.x, Me.z - h0.z).magnitude;
                    res = $"the nearest dry ground/ice {best:0.0} m away at {bdeg:0} deg (he faced {fc.Yaw:0} deg after turning {turn:+0;-0} deg): " + (outW ? $"OUT of the water in {tOut:0.0} s, {far:0.0} m from the hold, at {P(Me)}, on {(Ice(Me.x, Me.z) > 0.005f ? "ice" : "dry ground")}" : $"NOT out in 30 s: {far:0.0} m from the hold, at {P(Me)}, water {W.WaterHere:0.00} m, refused {MB.Refused}");
                }
                else
                {
                    phase = "Space taps with W"; int taps = 0; bool up = false;
                    for (ff = 0; ff < 15 * 60; ff++)
                    {
                        if (ff % 30 == 0) { GateInput.Hold(Key.Space, true); taps++; }
                        if (ff % 30 == 4) GateInput.Hold(Key.Space, false);
                        yield return F(); if (ff > 5 && Lost()) lost = true;
                        if (Vector2.Dot(new Vector2(Me.x - h0.x, Me.z - h0.z), HomeDir(new Vector2(h0.x, h0.z))) >= 3f && !MB.Refused) { up = true; break; }
                    }
                    GateInput.Hold(Key.Space, false);
                    res = up ? $"UP: 3 m on toward home in {ff / 60f:0.0} s after {taps} taps, at {P(Me)}, water {W.WaterHere:0.00}" : $"NOT up in 15 s ({taps} taps): at {P(Me)}, {Vector2.Dot(new Vector2(Me.x - h0.x, Me.z - h0.z), HomeDir(new Vector2(h0.x, h0.z))):+0.0;-0.0} m toward home, refused {MB.Refused}";
                }
            }
            if (lost) invalid++;
            bool ok = held && !lost;
            Log($"   try {n} ({wayName}): {res}{(lost ? " -- NOT VALID: Move 0 while W was held (lost key)" : "")}");
            rows2.Add($"| {wayName} | {n} | {(held ? $"({h0.x:0.0}, {h0.z:0.0})" : "no hold")} | {res} | {(lost ? "NOT valid" : held ? "valid" : "no hold")} |");
            AllUp();
            File.WriteAllText(to + $"out{n}_frames.csv", csv.ToString()); csv = null;
            for (int i = 0; i < 20; i++) { Keep(); yield return null; }
            valid(ok || (!held && !lost && false));
        }
    }
}
