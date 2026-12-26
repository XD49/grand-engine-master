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
    public static class Stop71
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
            to = Path.GetFullPath(Application.dataPath + "/../../reports/office/retest-5/3c907c0f7/stop_channel/");
            Directory.CreateDirectory(to);
            t0 = EditorApplication.timeSinceStartup;
            CrashWatchPatrol.ProbeRifleInHand = true;
            jobs.Push(All());
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(960, 540, "stop 960x540");
        }

        static void Log(string s) { log.AppendLine(s); Debug.Log("STOP71 " + s); }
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
            Log($"RESULT the channel, seed 1: done; game {game}");
            File.WriteAllText(to + "channel.txt", log.ToString());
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
            Log($"OFFICE-RETEST-5 the channel north of the cw30 stop (23.0, 37.6), seed 1; game {game}; test Stop71");
            Log("FORCED: the rifle in his hands from the start (ProbeRifleInHand); warmth held at 70 or more and health at 85 or more every frame; the clock set to midday; placed 12 m north of the stop at each try; no core (the hang came without it); frames stepped at a fixed 1/60 s (captureFramerate 60)");
            Log("input: the GateInput keyboard and mouse delta, aimed home while walking in; held still at a hang except in the mouse way off; no Shift");
            Log($"the stop's way home heads {Mathf.Atan2(HomeDir(Stop).x, HomeDir(Stop).y) * Mathf.Rad2Deg:0} deg; the walker's settings: walk {W.Settings.walkSpeed:0.00} m/s, wade free to {W.Settings.wadeFreeDepth:0.00} m, slow to x{W.Settings.wadeFactor:0.00} at {W.Settings.wadeDeepDepth:0.00} m");
            Time.captureFramerate = 60;
            Map();
            // channel tries from the Stop70 try 1/4 start and line, until each way off has had a fresh hang, at least 6 and at most 16
            for (int k = 0; !dead && k < 16 && (k < 6 || nextWay < Ways.Length); k++) yield return Try(k + 1, 0f, true);
            // two lines beside the channel
            var (west, east) = Beside();
            Log($"BESIDE THE CHANNEL: lines at x offset {west:+0.0;-0.0} m (west) and {east:+0.0;-0.0} m (east) from the channel line, chosen dry (water 0) from z 50 to 36");
            for (int k = 0; k < 2 && !dead; k++) yield return Try(20 + k, west, false);
            for (int k = 0; k < 2 && !dead; k++) yield return Try(22 + k, east, false);
            Log("TABLE (try | line | hang in the channel | stop at (23, 37.6) | what was done | result)");
            foreach (var t in table) Log("  " + t);
            Log($"COUNT: {hangs} channel hangs in {tries} tries on the channel line; ways tried {nextWay} of {Ways.Length}; S at the stop done {sDone}");
            Time.captureFramerate = 0;
        }

        static Vector2 InDir => (Stop - Sleeper).normalized;
        static Vector2 Perp => new Vector2(-InDir.y, InDir.x);

        static void Map()
        {
            var sb = new StringBuilder();
            sb.AppendLine("the ground round the channel: x from 17 to 30 every 0.5 m; at each z: water depth (m) / ice (m) where either is over 0.005; '.' = dry");
            for (float z = 52f; z >= 34f; z -= 2f)
            {
                sb.Append($"  z {z:0}: ");
                for (float x = 17f; x <= 30.01f; x += 0.5f)
                {
                    float wd = Water(x, z), ic = Ice(x, z);
                    sb.Append(wd > 0.005f || ic > 0.005f ? $"[{x:0.0}: {wd:0.00}/{ic:0.00}] " : ".");
                }
                sb.AppendLine();
            }
            var rs = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.bounds.Intersects(new Bounds(new Vector3(23f, Top(23f, 44f), 44f), new Vector3(16f, 20f, 20f))) && !r.transform.IsChildOf(W.transform)).Select(r => $"'{(r.transform.parent ? r.transform.parent.name + "/" : "")}{r.name}' ({(r.sharedMaterial ? r.sharedMaterial.name : "?")}, top y {r.bounds.max.y:0.00})").Distinct().Take(30);
            sb.Append("  drawn things in a 16 x 20 m box round (23, 44): ").AppendLine(string.Join("; ", rs));
            Log(sb.ToString());
        }

        static (float, float) Beside()
        {
            float Off(float sign)
            {
                for (float o = 0.5f; o <= 8f; o += 0.5f)
                {
                    bool dry = true;
                    for (float z = 50f; z >= 36f && dry; z -= 0.5f) { var c = new Vector2(Stop.x + Perp.x * o * sign + (z - Stop.y) * InDir.x / Mathf.Max(0.01f, InDir.y), z); if (Water(c.x, c.y) > 0.005f || Water(c.x + 0.4f, c.y) > 0.005f || Water(c.x - 0.4f, c.y) > 0.005f) dry = false; }
                    if (dry) return o * sign;
                }
                return 8f * sign;
            }
            return (Off(-1f), Off(1f));
        }

        static string Under(Vector3 p)
        {
            var him = W;
            var cc = him.Controller;
            var c = him.transform.TransformPoint(cc.center);
            float half = Mathf.Max(0f, cc.height * 0.5f - cc.radius);
            var touch = Physics.OverlapCapsule(c + Vector3.up * half, c - Vector3.up * half, cc.radius + 0.05f, ~0, QueryTriggerInteraction.Collide).Where(x => !x.transform.IsChildOf(him.transform)).Select(x => $"'{x.name}'{(x.isTrigger ? " (trigger)" : "")}").ToArray();
            var rs = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => !r.transform.IsChildOf(him.transform) && r.bounds.min.x <= p.x && r.bounds.max.x >= p.x && r.bounds.min.z <= p.z && r.bounds.max.z >= p.z && r.bounds.max.y > p.y - 0.5f && r.bounds.min.y < p.y + 2f).Select(r => $"'{r.name}' top {r.bounds.max.y - p.y:+0.00;-0.00} m over his feet").Take(8);
            return $"water here {Water(p.x, p.z):0.000} m (the walker reads {W.WaterHere:0.000}), ice {Ice(p.x, p.z):0.000} m, wet {W.Wet:0.00}; his feet {p.y - Top(p.x, p.z):+0.00;-0.00} m from the ground's top; touching his capsule +0.05 (triggers too): [{string.Join(" | ", touch)}]; drawn things over his spot: [{string.Join(" | ", rs)}]";
        }

        static string State()
        {
            var w = W; var mb = MB; var kb = Keyboard.current; var fw = EditorWindow.focusedWindow;
            return $"W down on the keyboard {kb != null && kb.wKey.isPressed}, the walker's Move ({w.Move.x:0.00}, {w.Move.y:0.00}), focus {(fw ? fw.GetType().Name : "none")}, KeysDead {CrashWatchRestart.KeysDead}, timeScale {Time.timeScale:0.00}, held {w.Held}, speed share held {w.HeldSpeedShare:0.00}; " +
                   $"speed factor {w.SpeedFactor:0.00} (top {w.Settings.walkSpeed * w.SpeedFactor:0.00} m/s), the body: share {(mb ? mb.SpeedShare : -1):0.00}, snow {(mb ? mb.SnowShare : -1):0.00}, wade {(mb ? mb.WadeShare : -1):0.00}, slope {(mb ? mb.SlopeDeg : 0):0.0}, fall {(mb ? mb.FallDeg : 0):0.0} deg, refused {mb && mb.Refused}, scramble {mb && mb.Scramble}, sliding {mb && mb.Sliding}, hands {mb && mb.Hands}, kind {(mb ? mb.Kind.ToString() : "?")}, stamina {(mb ? mb.Stamina : 0):0}; " +
                   $"wanted (walked velocity) {new Vector2(w.FlatVelocity.x, w.FlatVelocity.z).magnitude:0.00} m/s, got {w.Speed:0.00} m/s; grounded {w.Grounded}, collision {w.Controller.collisionFlags}; moveNote '{w.MoveNote}'";
        }

        // which part stops him, read from the last second of frames: W read? the wanted velocity? the speed got?
        static string Who(List<(Vector3 p, float want, float got, float my, bool wDown, float share, float factor, bool refused, bool sliding)> fr)
        {
            var s = fr.Skip(Math.Max(0, fr.Count - 60)).ToList();
            if (s.Count == 0) return "?";
            float my = s.Average(x => x.my), want = s.Average(x => x.want), got = s.Average(x => x.got);
            int wd = s.Count(x => x.wDown);
            if (wd < s.Count) return $"INPUT: W was down in only {wd} of {s.Count} frames";
            if (my < 0.5f) return $"INPUT: W down on the keyboard but the walker's Move.y averaged {my:0.00} (the key is not reaching the walker)";
            if (want < 0.1f) return $"THE WALK RULES: W reached the walker (Move.y {my:0.00}) but the walked velocity it asked for averaged {want:0.00} m/s (speed factor {s.Average(x => x.factor):0.00}, body share {s.Average(x => x.share):0.00}, refused {s.Count(x => x.refused)}/{s.Count}, sliding {s.Count(x => x.sliding)}/{s.Count}): Walker.cs Update, 'want' from Rules.Step (MoveBody.Step) or the speed factor";
            if (got < want * 0.3f) return $"THE CONTROLLER: the walker asked {want:0.00} m/s but the CharacterController moved {got:0.00} m/s (CharacterController.Move in Walker.cs Update): something in the collider stops the step";
            return $"none clear: asked {want:0.00}, got {got:0.00} m/s";
        }

        static IEnumerator Try(int n, float side, bool channel)
        {
            var him = W;
            var fc = O.Valley.Camera;
            float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);
            AllUp();
            if (Inv.Inv.CountOf("core") > 0) Log("   (a core was in the pack)");
            var a = Stop - InDir * 12f + Perp * side;
            float y0 = Mathf.Atan2(InDir.x, InDir.y) * Mathf.Rad2Deg;
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), y0);
            fc.ResetView(y0);
            for (int i = 0; i < 90; i++) { Keep(); yield return null; }
            O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), y0);
            for (int i = 0; i < 40; i++) { Keep(); yield return null; }
            if (channel) tries++;
            csv = new StringBuilder(Head + "\n"); frame = 0; phase = "walk in";
            string name = $"try {n} ({(channel ? "the channel line, as Stop70 try 1/4" : $"beside the channel, line {side:+0.0;-0.0} m")})";
            Log($"{name}: FORCED placed at ({a.x:0.00}, {a.y:0.00}), heading {y0:0} deg; at the start: {Under(Me)}");
            GateInput.Hold(Key.W, true);
            var fr = new List<(Vector3 p, float want, float got, float my, bool wDown, float share, float factor, bool refused, bool sliding)>();
            string hangNote = "no", stopNote = "no", did = "-", result = "-";
            int f = 0, sinceHang = 0;
            while (f < 60 * 60)
            {
                var p = Me;
                var hd = HomeDir(new Vector2(p.x, p.z));
                float want = Mathf.Atan2(hd.x, hd.y) * Mathf.Rad2Deg;
                if (p.z > Stop.y + 4f) want = Mathf.Atan2(Stop.x + Perp.x * side - p.x, Stop.y + Perp.y * side - p.z) * Mathf.Rad2Deg;
                float ey = Mathf.DeltaAngle(fc.Yaw, want);
                if (Mathf.Abs(ey) > 0.5f) GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -4f, 4f) / sens, 0f));
                yield return F();
                if (!him || Cold.Dying) { dead = true; Log($"{name}: HE DIED"); yield break; }
                f++; sinceHang++;
                p = Me;
                var mb = MB;
                fr.Add((p, new Vector2(him.FlatVelocity.x, him.FlatVelocity.z).magnitude, him.Speed, him.Move.y, Keyboard.current.wKey.isPressed, mb ? mb.SpeedShare : -1f, him.SpeedFactor, mb && mb.Refused, mb && mb.Sliding));
                float past = Vector2.Dot(new Vector2(p.x, p.z) - Stop, HomeDir(Stop));
                if (past >= 4f) { result = "through to 4 m past the stop"; break; }
                if (fr.Count > 90 && sinceHang > 90 && (p - fr[fr.Count - 91].p).magnitude < 0.3f)
                {
                    bool atStop = new Vector2(p.x - Stop.x, p.z - Stop.y).magnitude < 2.5f;
                    if (!atStop)
                    {
                        // a hang before the stop: confirm with W 5 s more, then one way off
                        if (channel) hangs++;
                        var h0 = p;
                        Log($"   HANG {f / 60f:0.0} s after W at {P(h0)}, {new Vector2(h0.x - Stop.x, h0.z - Stop.y).magnitude:0.0} m from the stop: {Under(h0)}");
                        Log($"      the state: {State()}");
                        Log($"      who stops him (last 1 s): {Who(fr)}");
                        phase = "hang W 5 s";
                        for (int i = 0; i < 300; i++) { yield return F(); var m2 = MB; fr.Add((Me, new Vector2(him.FlatVelocity.x, him.FlatVelocity.z).magnitude, him.Speed, him.Move.y, Keyboard.current.wKey.isPressed, m2 ? m2.SpeedShare : -1f, him.SpeedFactor, m2 && m2.Refused, m2 && m2.Sliding)); }
                        Log($"      W 5 s more: moved {new Vector2(Me.x - h0.x, Me.z - h0.z).magnitude:0.00} m flat; who stops him (last 1 s): {Who(fr)}");
                        if (new Vector2(Me.x - h0.x, Me.z - h0.z).magnitude >= 1f) { hangNote = $"at ({h0.x:0.0}, {h0.z:0.0}), went on by W alone within 5 s"; Log("      he went on by W alone"); sinceHang = 0; fr.Clear(); phase = "walk in"; continue; }
                        if (Ways.Length <= nextWay && channel && hangNote != "no") { }
                        int way = nextWay < Ways.Length ? nextWay++ : 0;
                        string wn = Ways[way];
                        hangNote = $"at ({h0.x:0.0}, {h0.z:0.0}), W 10 s total no way on";
                        phase = "way " + wn;
                        var k0 = Me;
                        if (way == 0) { yield return GateInput.Tap(Key.Space); yield return Secs(1.5f); }
                        else if (way == 1 || way == 2) { var k = way == 1 ? Key.A : Key.D; GateInput.Hold(Key.W, false); GateInput.Hold(k, true); yield return Secs(1.5f); GateInput.Hold(k, false); }
                        else if (way == 3) { GateInput.Hold(Key.W, false); GateInput.Hold(Key.S, true); yield return Secs(2f); GateInput.Hold(Key.S, false); }
                        else if (way == 4) { GateInput.Hold(Key.W, false); yield return Secs(1f); }
                        else { for (int i = 0; i < 30; i++) { GateInput.MoveDelta(new Vector2(1.5f / sens, 0f)); yield return F(); } }
                        var k1 = Me;
                        float byKey = new Vector2(k1.x - k0.x, k1.z - k0.z).magnitude;
                        phase = "after the way: W"; GateInput.Hold(Key.W, true);
                        float best = 0f; int ff = 0;
                        while (ff < 15 * 60) { yield return F(); ff++; best = Mathf.Max(best, new Vector2(Me.x - k1.x, Me.z - k1.z).magnitude); if (best >= 3f) break; }
                        bool free = byKey >= 1f && best >= 3f;
                        float towards = Vector2.Dot(new Vector2(Me.x - h0.x, Me.z - h0.z), HomeDir(Stop));
                        did = $"{wn}: {byKey:0.00} m by the key, then {best:0.00} m with W in {ff / 60f:0.0} s";
                        result = free ? "FREE" : best >= 3f ? "went on, but the key moved him under 1 m" : $"NOT FREE ({towards:+0.0;-0.0} m toward home from the hang)";
                        Log($"      way off: {did} -> {result}");
                        if (!free && best < 3f) Log($"      NOT FREED: the state: {State()}; {Under(Me)}");
                        sinceHang = 0; fr.Clear(); phase = "walk in";
                        continue;
                    }
                    // the stop at (23, 37.6)
                    stopNote = $"at ({p.x:0.0}, {p.z:0.0}) after {f / 60f:0.0} s";
                    Log($"   STOP at {P(p)}: {Under(p)}");
                    Log($"      the state: {State()}; who stops him (last 1 s): {Who(fr)}");
                    if (sDone < 2)
                    {
                        sDone++;
                        phase = "S at the stop";
                        GateInput.Hold(Key.W, false); GateInput.Hold(Key.S, true);
                        var s0 = Me; yield return Secs(2f); GateInput.Hold(Key.S, false);
                        float back = new Vector2(Me.x - s0.x, Me.z - s0.z).magnitude, tow = Vector2.Dot(new Vector2(Me.x - s0.x, Me.z - s0.z), HomeDir(Stop));
                        did = $"S held at once 2 s: {back:0.00} m ({tow:+0.00;-0.00} m toward home, minus = back)";
                        result = back >= 1f ? "S backs him out" : "S did NOT back him out";
                        Log($"      {did} -> {result}");
                        phase = "after S: W"; GateInput.Hold(Key.W, true);
                        var s1 = Me; float best = 0f; int ff = 0;
                        while (ff < 15 * 60) { yield return F(); ff++; best = Mathf.Max(best, Vector2.Dot(new Vector2(Me.x - s1.x, Me.z - s1.z), HomeDir(Stop))); if (best >= 4f) break; }
                        Log($"      then W: {best:0.00} m toward home in {ff / 60f:0.0} s");
                        result += $"; then W {best:0.0} m on";
                    }
                    else
                    {
                        phase = "stop W 10 s";
                        var s0 = Me; yield return Secs(10f);
                        float tow = Vector2.Dot(new Vector2(Me.x - s0.x, Me.z - s0.z), HomeDir(Stop));
                        did = $"W alone 10 s: {tow:+0.00;-0.00} m toward home"; result = tow >= 3f ? "FREE by W alone" : "W alone did not get him on";
                        Log($"      {did} -> {result}");
                    }
                    break;
                }
            }
            if (f >= 60 * 60) { result = $"not through in 60 s, at {P(Me)}"; Log($"   {result}: {State()}"); }
            AllUp();
            Log($"   {name}: {result}");
            table.Add($"| {n} | {(channel ? "channel" : $"beside {side:+0.0;-0.0}")} | {hangNote} | {stopNote} | {did} | {result} |");
            File.WriteAllText(to + $"try{n}_frames.csv", csv.ToString());
            csv = null;
            if (n == 1 || (!channel && side < 0f && n == 20)) Shot(n);
            for (int i = 0; i < 20; i++) { Keep(); yield return null; }
        }

        static void Shot(int n)
        {
            var p = Me; var fwd = W.transform.forward; fwd.y = 0f; fwd.Normalize();
            if (!cam) { cam = new GameObject("stop cam").AddComponent<Camera>(); cam.enabled = false; cam.fieldOfView = 55f; cam.nearClipPlane = 0.05f; }
            void One(Vector3 from, Vector3 at, string file)
            {
                cam.transform.position = from; cam.transform.LookAt(at);
                var rt = RenderTexture.GetTemporary(960, 540, 24); cam.targetTexture = rt; cam.Render(); cam.targetTexture = null;
                var was = RenderTexture.active; RenderTexture.active = rt;
                var t = new Texture2D(960, 540, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); t.Apply();
                RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt);
                File.WriteAllBytes(to + file, t.EncodeToPNG()); Object.Destroy(t);
            }
            One(p + Vector3.Cross(Vector3.up, fwd) * 3.5f + Vector3.up * 1.2f, p + Vector3.up * 0.6f, $"try{n}_end_side.png");
            One(new Vector3(23f, Top(23f, 44f) + 14f, 54f), new Vector3(23f, Top(23f, 42f), 42f), $"try{n}_channel_from_above.png");
            Log($"   stills try{n}_end_side.png (his end place, from the side) and try{n}_channel_from_above.png (the channel from above the north, midday)");
        }
    }
}
