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
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.OfficeRetest5
{
    // OFFICE-RETEST-5 (the Lead, 12-26, GO): the two slope hangs on seed 2 that S does not free (Coder 6), the "before" for HANG-PORT-1.
    // Place A (-4.5, -138.4) heading 11 deg, place B (-6.0, -132.4) heading 176 deg; bare hands; up to 10 walks each.
    // A hang = Move.y 1 (W read) and under 0.05 m moved in 3 s. One way off per fresh hang, in the order S, left Ctrl, Space with W, W let go 2 s; then S and left Ctrl again.
    public static class Hang78
    {
        static readonly CultureInfo I = CultureInfo.InvariantCulture;
        static readonly (string name, Vector2 at, float yaw)[] Places = { ("A", new Vector2(-4.5f, -138.4f), 11f), ("B", new Vector2(-6.0f, -132.4f), 176f) };
        static readonly string[] Ways = { "S held 5 s, then W 3 s", "left Ctrl once (W held), then W 3 s", "Space once with W held, then W 3 s", "W let go 2 s and pressed again, W 3 s", "S held 5 s, then W 3 s", "left Ctrl once (W held), then W 3 s", "S held 5 s, then W 3 s", "left Ctrl once (W held), then W 3 s" };

        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> errors = new List<string>();
        static readonly List<string> said = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static string to, game, lastSay = "";
        static double t0;
        static OneRig O;
        static ColdBody Cold;
        static StringBuilder csv;
        static string phase = "";
        static Vector2 place;
        static int frame, shots;
        static readonly List<string> table = new List<string>();

        public static void Run()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = 2;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            game = Environment.GetEnvironmentVariable("BANK_GAME") ?? "?";
            to = Path.GetFullPath(Application.dataPath + $"/../../reports/office/retest-5/{game}/slope_hang_seed2/");
            Directory.CreateDirectory(to);
            t0 = EditorApplication.timeSinceStartup;
            CrashWatchPatrol.ProbeRifleInHand = false;
            jobs.Push(All());
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(960, 540, "hang 960x540");
        }

        static void Log(string s) { log.AppendLine(s); Debug.Log("HANG78 " + s); }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Log && type != LogType.Warning) errors.Add(msg);
            else if (!msg.StartsWith("HANG78") && !msg.StartsWith("SWARM-SPIKE") && csv != null) { lastSay = msg.Length > 120 ? msg.Substring(0, 120) : msg; said.Add($"{Time.time:0.000} {lastSay}"); }
        }
        static void Tick()
        {
            int code = -1;
            try
            {
                GateInput.Tick();
                if (EditorApplication.timeSinceStartup - t0 > 3000) throw new Exception("timeout 3000 s");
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
            Log($"RESULT the slope hangs, seed 2: done; {shots} stills; game {game}");
            File.WriteAllText(to + "hang.txt", log.ToString());
            EditorApplication.Exit(code);
        }
        static void Keep() { if (!Cold) return; Cold.Warmth = 100f; Cold.Health = 100f; }
        static IEnumerator F() { Keep(); yield return null; Row(); }
        static IEnumerator Secs(float s) { float until = Time.time + s; while (Time.time < until) yield return F(); }
        static void AllUp() { foreach (var k in new[] { Key.W, Key.S, Key.A, Key.D, Key.Space, Key.LeftShift, Key.LeftCtrl }) GateInput.Hold(k, false); }
        static Walker W => O ? O.Valley.Player : null;
        static Vector3 Me => W.transform.position;
        static float Top(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);
        static MoveBody MB => W ? W.GetComponent<MoveBody>() : null;
        static FreeClimber FC => Object.FindAnyObjectByType<FreeClimber>();
        static float Dist => new Vector2(Me.x - place.x, Me.z - place.y).magnitude;
        static string P(Vector3 p) => $"({p.x:0.00}, {p.y:0.00}, {p.z:0.00})";
        static string N(float v) => v.ToString("0.###", I);
        static string Cl(string s) => (s ?? "").Replace(',', ';').Replace('\n', ' ');

        const string Head = "frame,t,phase,x,y,z,distFromPlace,keyW,keyS,keySpace,keyCtrl,moveX,moveY,focus,keysDead,grounded,flatSpeed,ccVelY,slopeDeg,fallDeg,refused,scramble,sliding,hands,kind,act,actBusy,climbMode,climbFaceDeg,climbNote,climbLastExit,moveNote,ledgeNote,lastGameLine,yaw,surfaceY,health";
        static void Row()
        {
            if (csv == null || !W) return;
            var w = W; var p = w.transform.position; var mb = MB; var kb = Keyboard.current; var fw = EditorWindow.focusedWindow; var fc = FC; var act = MoveAct.I;
            string Bo(bool b) => b ? "1" : "0";
            csv.Append(frame++).Append(',').Append(N(Time.time)).Append(',').Append(phase).Append(',')
               .Append(N(p.x)).Append(',').Append(N(p.y)).Append(',').Append(N(p.z)).Append(',').Append(N(Dist)).Append(',')
               .Append(Bo(kb != null && kb.wKey.isPressed)).Append(',').Append(Bo(kb != null && kb.sKey.isPressed)).Append(',').Append(Bo(kb != null && kb.spaceKey.isPressed)).Append(',').Append(Bo(kb != null && kb.leftCtrlKey.isPressed)).Append(',')
               .Append(N(w.Move.x)).Append(',').Append(N(w.Move.y)).Append(',').Append(fw ? fw.GetType().Name : "none").Append(',').Append(Bo(CrashWatchRestart.KeysDead)).Append(',')
               .Append(Bo(w.Grounded)).Append(',').Append(N(new Vector2(w.FlatVelocity.x, w.FlatVelocity.z).magnitude)).Append(',').Append(N(w.Controller ? w.Controller.velocity.y : 0f)).Append(',');
            if (mb) csv.Append(N(mb.SlopeDeg)).Append(',').Append(N(mb.FallDeg)).Append(',').Append(Bo(mb.Refused)).Append(',').Append(Bo(mb.Scramble)).Append(',').Append(Bo(mb.Sliding)).Append(',').Append(Bo(mb.Hands)).Append(',').Append(mb.Kind).Append(',');
            else csv.Append(",,,,,,,");
            csv.Append(act ? act.Now.ToString() : "-").Append(',').Append(Bo(MoveAct.Busy)).Append(',')
               .Append(fc ? fc.Now.ToString() : "-").Append(',').Append(N(fc ? fc.FaceDeg : -1f)).Append(',').Append(Cl(fc ? fc.Note : "")).Append(',').Append(Cl(fc ? fc.LastExit : "")).Append(',')
               .Append(Cl(w.MoveNote)).Append(',').Append(Cl(act ? act.LedgeNote : "")).Append(',').Append(Cl(lastSay)).Append(',')
               .Append(N(O.Valley.Camera.Yaw)).Append(',').Append(N(Top(p.x, p.z))).Append(',').Append(N(Cold ? Cold.Health : -1f)).AppendLine();
        }
        static string State()
        {
            var w = W; var mb = MB; var fc = FC; var act = MoveAct.I; var fw = EditorWindow.focusedWindow;
            return $"Move ({w.Move.x:0.00}, {w.Move.y:0.00}), focus {(fw ? fw.GetType().Name : "none")}, grounded {w.Grounded}, slope {(mb ? mb.SlopeDeg : 0):0.0} deg, fall {(mb ? mb.FallDeg : 0):0.0} deg, refused {mb && mb.Refused}, scramble {mb && mb.Scramble}, sliding {mb && mb.Sliding}, hands {mb && mb.Hands}, kind {(mb ? mb.Kind.ToString() : "?")}; MoveAct {(act ? act.Now.ToString() : "-")}; the climber {(fc ? $"{fc.Now}, face {fc.FaceDeg:0.0} deg, note '{fc.Note}', last exit '{fc.LastExit}'" : "none")}; moveNote '{w.MoveNote}'; the last game line '{lastSay}'";
        }
        static bool OnFeet => W.Grounded && (!MoveAct.I || MoveAct.I.Now == MoveAct.Act.None) && !(FC && FC.OnWall) && !(MB && MB.Hands);

        static IEnumerator All()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            CrashWatchPatrol.ProbeRifleInHand = false;
            for (int i = 0; i < 5; i++) yield return null;
            while (true)
            {
                O = Object.FindAnyObjectByType<OneRig>(); Cold = Object.FindAnyObjectByType<ColdBody>();
                if (O && O.Ready && Cold && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid) break;
                yield return null;
            }
            TerrainOne.DebugHud = false;
            GateInput.Begin();
            double go = EditorApplication.timeSinceStartup + 8;
            while (EditorApplication.timeSinceStartup < go) yield return null;
            yield return GateInput.Click();
            { double b0 = EditorApplication.timeSinceStartup; while ((CrashWatchRestart.KeysDead || CrashWatchRestart.BlackUp) && EditorApplication.timeSinceStartup - b0 < 400) yield return null;
              Log($"the first start's black: keys dead {CrashWatchRestart.KeysDead}, black up {CrashWatchRestart.BlackUp} after {EditorApplication.timeSinceStartup - b0:0} real s of waiting; held {CrashWatchRestart.FirstHeldS:0.0} s, ok {CrashWatchRestart.FirstHeldOk}");
              if (CrashWatchRestart.KeysDead) { Log("THE KEYS STAY DEAD after 400 s: no walk can be made; stopped"); yield break; }
              yield return GateInput.Click(); }
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            Log($"OFFICE-RETEST-5 the slope hangs that S does not free (Coder 6), seed {AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed}; game {game}; test Hang78; the BEFORE for HANG-PORT-1");
            Log("FORCED: health and warmth held at 100 every frame; the clock set to midday; each walk placed 4 m back along its heading (Coder 6's walk starts are not pushed), with the start moved 0.3 m sideways in turn on later walks; bare hands (no rifle given)");
            Log("input: the GateInput keyboard (held keys resent every update) and mouse delta, the view held on the heading while walking; seconds are game seconds");
            foreach (var pl in Places) yield return Place(pl.name, pl.at, pl.yaw);
            Log("TABLE (place | walk | hang | way off | moved by the way | after W 3 s: from the place | on his feet | result)");
            foreach (var t in table) Log("  " + t);
            Log("THE GAME'S LINES while the walks ran (first 200):");
            foreach (var s in said.Take(200)) Log("  " + s);
        }

        static IEnumerator Place(string name, Vector2 at, float yaw)
        {
            place = at; int nextWay = 0, hangs = 0;
            var dir = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad)); var side = new Vector2(dir.y, -dir.x);
            Log($"PLACE {name} ({at.x:0.0}, {at.y:0.0}), W toward {yaw:0} deg: the ground there y {Top(at.x, at.y):0.00}; 4 m back y {Top(at.x - dir.x * 4f, at.y - dir.y * 4f):0.00}");
            for (int n = 1; n <= 10; n++)
            {
                float off = n == 1 ? 0f : ((n % 2 == 0 ? 1 : -1) * 0.3f * ((n) / 2));
                float back = 4f + (n % 3 == 0 ? -1f : n % 3 == 1 ? 0f : 1f) * (n == 1 ? 0f : 1f);
                var a = at - dir * back + side * off;
                AllUp(); var fcam = O.Valley.Camera; float sens = Mathf.Max(1e-4f, fcam.Settings.mouseSens);
                O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), yaw); fcam.ResetView(yaw);
                for (int i = 0; i < 60; i++) { Keep(); yield return null; }
                O.Move.Place(new Vector3(a.x, Top(a.x, a.y), a.y), yaw); fcam.ResetView(yaw);
                for (int i = 0; i < 30; i++) { Keep(); yield return null; }
                csv = new StringBuilder(Head + "\n"); frame = 0; phase = "walk"; said.Clear();
                string wn = $"{name} walk {n}";
                Log($"{wn}: FORCED placed at ({a.x:0.00}, {a.y:0.00}), {back:0.0} m back and {off:+0.0;-0.0} m to the side, view on {yaw:0} deg; {State()}");
                GateInput.Hold(Key.W, true);
                var hist = new List<(float t, Vector3 p)>(); float tw = Time.time; string hang = "no", way = "-", moved = "-", after = "-", feet = "-", result = "-";
                while (Time.time - tw < 20f)
                {
                    float ey = Mathf.DeltaAngle(fcam.Yaw, yaw); if (Mathf.Abs(ey) > 0.5f) GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -4f, 4f) / sens, 0f));
                    yield return F(); hist.Add((Time.time, Me));
                    float past = Vector2.Dot(new Vector2(Me.x, Me.z) - at, dir);
                    if (past > 3f) { result = $"walked through, 3 m past the place in {Time.time - tw:0.0} s"; break; }
                    var old = hist.FirstOrDefault(h => h.t >= Time.time - 3f);
                    if (Time.time - tw > 3.5f && W.Move.y > 0.9f && (Me - old.p).magnitude < 0.05f && hist.Where(h => h.t >= Time.time - 3f).All(h => (h.p - Me).magnitude < 0.05f))
                    {
                        hangs++; var h0 = Me;
                        hang = $"at {P(h0)}, {Dist:0.00} m from the place, {Time.time - tw:0.0} s after W";
                        Log($"   HANG ({hangs} at {name}) {hang}: {State()}");
                        Shot($"{name}_walk{n}_hang");
                        if (nextWay >= Ways.Length) { result = "hang (all ways already tried)"; break; }
                        int wi = nextWay++; way = Ways[wi]; var k0 = Me; phase = "way: " + way;
                        if (way.StartsWith("S")) { GateInput.Hold(Key.W, false); GateInput.Hold(Key.S, true); yield return Secs(5f); GateInput.Hold(Key.S, false); }
                        else if (way.StartsWith("left Ctrl")) { yield return GateInput.Tap(Key.LeftCtrl); yield return Secs(2f); }
                        else if (way.StartsWith("Space")) { yield return GateInput.Tap(Key.Space); yield return Secs(2f); }
                        else { GateInput.Hold(Key.W, false); yield return Secs(2f); }
                        moved = $"{new Vector2(Me.x - k0.x, Me.z - k0.z).magnitude:0.00} m flat (y {Me.y - k0.y:+0.00;-0.00})";
                        Log($"      the way: {way}: by the key {moved}; {State()}");
                        phase = "after: W 3 s"; GateInput.Hold(Key.W, true); yield return Secs(3f);
                        float on = Vector2.Dot(new Vector2(Me.x - h0.x, Me.z - h0.z), dir);
                        after = $"{Dist:0.00} m from the place, {new Vector2(Me.x - h0.x, Me.z - h0.z).magnitude:0.00} m from the hang ({on:+0.00;-0.00} m along the heading), at {P(Me)}"; feet = OnFeet ? "yes" : "NO";
                        result = on >= 1f && OnFeet ? "FREE (1 m or more on past the hang, on his feet)" : on >= 1f ? "on past the hang, but NOT on his feet" : on <= -1f ? "backed off, NOT on past the hang" : "NOT FREE (within 1 m of the hang)";
                        Log($"      after W 3 s: {after}; on his feet {feet}; {result}; {State()}");
                        break;
                    }
                }
                if (CrashWatchRestart.KeysDead) Log($"   {wn}: NOT VALID: the keys were dead during the walk");
                if (result == "-") result = $"no hang and not through in 20 s, at {P(Me)}, {Dist:0.00} m from the place";
                AllUp();
                Log($"   {wn}: {result}");
                table.Add($"| {name} | {n} | {hang} | {way} | {moved} | {after} | {feet} | {result} |");
                File.WriteAllText(to + $"{name}_walk{n}_frames.csv", csv.ToString()); csv = null;
                for (int i = 0; i < 30; i++) { Keep(); yield return null; }
            }
            Log($"PLACE {name}: {hangs} hangs in 10 walks; ways tried {nextWay}");
        }

        // a still from his own camera
        static void Shot(string file)
        {
            var c = Camera.main; if (!c) return;
            var rt = RenderTexture.GetTemporary(960, 540, 24); var was0 = c.targetTexture; c.targetTexture = rt; c.Render(); c.targetTexture = was0;
            var was = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(960, 540, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); t.Apply();
            RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(to + file + ".png", t.EncodeToPNG()); Object.Destroy(t); shots++;
            Log($"      still {file}.png from his own camera");
        }
    }
}
