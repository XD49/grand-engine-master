using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.FireScene.EditorTools
{
    // FIRE2-GATE (Coder 4, Lead 12-12): Survival_Fire2 played as the director will play it, real keys only (W walk, mouse look,
    // F take, X throw, Q put down, C match), every still from the player's own third-person camera with the HUD as he sees it
    // (the readout I off; a few stills again with it on, to judge what it adds). The input plumbing is Coder 3's WoodFireGate's.
    //   1 lay three twigs and two sticks with Q (the sticks put from a quarter turn round, so they cross), one match, watch it grow
    //   2 feed two branches, then two logs     3 carry a pile (six pieces) in one trip and throw it all on
    //   4 take a burning stick out (F) and walk 20 m with it as a torch until its flame dies     7 dusk and night at the campfire
    //   5 leave it to burn down to embers, then revive it with twigs     6 start over: the same lay at 8 m/s cross wind
    // Stills to reports/playtest/2026-12-12_fire2gate/, the clip frames of legs 1-2 to Logs/fire2gate_frames/ (every 3rd, 10 fps).
    public static partial class Fire2PlayGate
    {
        static bool moverB; // FIRE2-HOLD: run B takes the hold's other mover (Tab at the start), into its own folder
        static string Dir = "../reports/playtest/2026-12-12_fire2gate/"; const string Frames = "Logs/fire2gate_frames/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, hooked; static int errors; static double t0; const double limitS = 4200;
        static readonly List<string> results = new List<string>(); static InputSettings oldSettings, editSettings;
        static Keyboard kb; static Mouse mouse; static readonly HashSet<Key> keys = new HashSet<Key>(); static Vector2 look; static float pitchSign = 1f;
        static int reached, missed; static readonly List<string> misses = new List<string>();
        static int setAims, setFirst, stackAims, stackFirst; static int aimFights, fetches, firstMiss, labelLies, wrongTakes; static string still; static bool recording; static int frameN, clipN; static WoodGateGrabber grab; static string sayWas = "";

        [MenuItem("Survival/FIRE2-GATE play-through (real keys)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            running = true; errors = 0; reached = missed = 0; misses.Clear(); setAims = 0; setFirst = 0; stackAims = 0; stackFirst = 0; aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = clipN = 0; sayWas = "";
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            System.IO.Directory.CreateDirectory(Frames); foreach (var f in System.IO.Directory.GetFiles(Frames)) System.IO.File.Delete(f);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(WoodFireSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Fire2Gate 1280x720");
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { moverB = false; Run(); EditorApplication.update += QuitWhenDone; }
        public static void RunAndQuitB() { moverB = true; Dir = "../reports/playtest/2026-12-12_fire2gate_B/"; Run(); EditorApplication.update += QuitWhenDone; }
        // CAM-CALM: the whole gate with the calm boom into its own folder (the camera table and whip first)
        public static void CalmAndQuit() { Dir = "../reports/playtest/2026-12-12_fire2calm/"; RunAndQuit(); }
        static bool pitchSweep; // FIRE2-HOLD: measure only: where the crosshair meets the ground, pitch 0..cap, boom on and off
        public static void RunPitchSweepAndQuit() { moverB = false; pitchSweep = true; Run(); EditorApplication.update += QuitWhenDone; }
        static bool layOnly; // FIRE2-HOLD: leg 1 alone (lay + light), for quick checks
        public static void RunLayAndQuit() { moverB = false; layOnly = true; Run(); EditorApplication.update += QuitWhenDone; }
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(errors > 0 || missed > 0 ? 1 : 0); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 6) results.Add("error: " + msg + " | " + (stack ?? "").Split('\n')[0]); } }
        static void Log(string s) { results.Add(s); Debug.Log("FIRE2GATE " + s); if (s.StartsWith("STUCK")) { missed++; misses.Add(s); } }
        // the verdict: each fire check is reached or NOT reached; any NOT (or a STUCK line, an error, a timeout) fails the run with exit 1
        static void Check(string what, bool ok) { if (ok) reached++; else { missed++; misses.Add(what); } Log($"CHECK {what}: {(ok ? "reached" : "NOT reached")}"); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            if (oldSettings) InputSystem.settings = oldSettings; CursorGate.Driven = false; if (hooked) Hook(false);
            Time.captureDeltaTime = 0f;
            if (why != "done") { missed++; misses.Add("the run ended by " + why); }
            Log($"VERDICT {(missed == 0 && errors == 0 ? "PASS" : "FAIL")}: reached {reached}, NOT reached {missed}, errors {errors}{(misses.Count > 0 ? " | " + string.Join("; ", misses) : "")}");
            Debug.Log($"FIRE2GATE done ({why}), errors {errors}\n" + string.Join("\n", results));
            System.IO.File.WriteAllText(Dir + "log.txt", $"done ({why}), errors {errors}\n" + string.Join("\n", results));
            EditorApplication.playModeStateChanged += HealInput;
            EditorApplication.isPlaying = false;
        }
        static void HealInput(PlayModeStateChange c)
        {
            if (c != PlayModeStateChange.EnteredEditMode) return; EditorApplication.playModeStateChanged -= HealInput;
            var cur = InputSystem.settings; if (cur && EditorUtility.IsPersistent(cur)) return;
            var fresh = ScriptableObject.CreateInstance<InputSettings>(); fresh.hideFlags = HideFlags.HideAndDontSave; InputSystem.settings = fresh;
        }
        struct F2Early { }
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(F2Early));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(F2Early), updateDelegate = Early });
                sys.subSystemList = list.ToArray(); loop.subSystemList[k] = sys;
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop); hooked = on;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > limitS) { Done("timeout"); return; }
            if (EditorApplication.isPlaying && !hooked) Hook(true);
        }
        static void Early()
        {
            if (!running || !Application.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) { Done("done"); return; } }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); return; }
            if (kb == null || mouse == null) return;
            if (!kb.enabled) InputSystem.EnableDevice(kb); if (!mouse.enabled) InputSystem.EnableDevice(mouse);
            var ks = new KeyboardState(); foreach (var key in keys) ks.Set(key, true);
            InputSystem.QueueStateEvent(kb, ks); InputSystem.QueueStateEvent(mouse, new MouseState { delta = look }); look = Vector2.zero;
            InputSystem.Update();
        }
        static void SetupKeys()
        {
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(mouse); kb.MakeCurrent(); mouse.MakeCurrent();
            oldSettings = editSettings ? editSettings : InputSystem.settings; var mine = Object.Instantiate(oldSettings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually; InputSystem.settings = mine; CursorGate.Driven = true;
        }

        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();
        static Transform Body => O.Valley.Player.transform;
        static Vector2 Xz(Vector3 v) => new Vector2(v.x, v.z);
        static Vector3 X0z(Vector2 v, float y) => new Vector3(v.x, y, v.y);
        static void Said() { var r = R; if (r && r.LastSay != sayWas) { sayWas = r.LastSay; Log($"[{r.SceneS:0.0} s] screen: \"{sayWas}\""); } }
        static IEnumerator Ticks(int n) { for (int k = 0; k < n; k++) { Said(); yield return null; } }
        static IEnumerator Tap(Key key) { keys.Add(key); yield return Ticks(2); keys.Remove(key); yield return Ticks(4); }
        static bool AimStep(Vector3 p, float maxDeg = 5f)
        {
            var cam = O.Valley.Camera; var tr = cam.Cam.transform; var s = cam.Settings; if (s == null) return true;
            var d = p - tr.position; var f = tr.forward;
            float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
            float pitchErr = Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) * Mathf.Rad2Deg - Mathf.Asin(Mathf.Clamp(d.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            look += new Vector2(Mathf.Clamp(yawErr * 0.5f, -maxDeg, maxDeg) / s.mouseSens, -pitchSign * Mathf.Clamp(pitchErr * 0.5f, -maxDeg, maxDeg) / s.mouseSens);
            return Mathf.Abs(yawErr) < 0.6f && Mathf.Abs(pitchErr) < 0.6f;
        }
        static IEnumerator AimAt(Vector3 p, float secs = 1.2f)
        {
            int n = Mathf.CeilToInt(secs * 30f); float lastErr = 999f;
            for (int k = 0; k < n; k++)
            {
                if (AimStep(p)) { yield return Ticks(2); yield break; }
                yield return Ticks(1);
                var tr = O.Valley.Camera.Cam.transform; float err = Vector3.Angle(tr.forward, p - tr.position);
                // (no sign flip: mouse up = look up is fixed; with the low boom the error can rise for a frame while the camera drops)
                if (k == 3 && err > lastErr + 0.5f) Log($"aim: the error rose {lastErr:0.0} -> {err:0.0} deg (the boom moving)");
                if (k == 2) lastErr = err;
            }
        }
        static IEnumerator Walk(Vector3 to, float within, float maxS = 30f)
        {
            int n = Mathf.CeilToInt(maxS * 30f); keys.Add(Key.W);
            // a player walks looking ahead along the way, level: the camera's yaw onto the line from the body to the goal, far out
            for (int k = 0; k < n && Vector2.Distance(Xz(Body.position), Xz(to)) > within; k++)
            {
                var d = Xz(to) - Xz(Body.position); var far = Body.position + X0z(d.normalized, 0f) * 25f + Vector3.up * 1.6f;
                AimStep(far, 6f); if (d.magnitude < 0.8f) keys.Remove(Key.W); yield return Ticks(1); if (d.magnitude >= 0.8f) keys.Add(Key.W); else { keys.Add(Key.W); yield return Ticks(1); keys.Remove(Key.W); }
            }
            keys.Remove(Key.W); yield return Ticks(8);
            if (Vector2.Distance(Xz(Body.position), Xz(to)) > within + 0.3f) Log($"STUCK walking: {Vector2.Distance(Xz(Body.position), Xz(to)):0.0} m off");
        }
        // the game's seconds pass with the crosshair held on p (fast = 0.2 s frames, no clip frames)
        static IEnumerator Hold(Vector3 p, float till, bool fast = false)
        {
            var r = R; Time.captureDeltaTime = fast ? 0.2f : 1f / 30f;
            while (r.SceneS < till) { AimStep(p, 2f); yield return Ticks(1); }
            Time.captureDeltaTime = 1f / 30f;
        }
        static IEnumerator Shot(string name, string note, bool readoutToo = false)
        {
            var r = R; r.Note = ""; r.DebugShown = false; yield return Ticks(2); still = name; while (still != null) yield return Ticks(1);
            Log($"still {name}: {note} | {Fires(r)}");
            if (readoutToo) { r.DebugShown = true; yield return Ticks(2); still = name + "_readout"; while (still != null) yield return Ticks(1); r.DebugShown = false; }
        }
        static string Fires(WoodFireRig r)
        {
            var sb = new System.Text.StringBuilder(); foreach (var g in r.W.Groups) sb.Append(g.Held ? "torch " : "fire ").Append($"{g.Kw:0.0} kW flame {g.FlameM:0.00} m {g.Pieces} pieces {g.Burning}/{g.Segs} burning; ");
            return sb.Length == 0 ? "no fire" : sb.ToString();
        }
        static WoodGroup Biggest(WoodFireRig r) { WoodGroup b = null; foreach (var g in r.W.Groups) if (!g.Held && (b == null || g.Kw > b.Kw)) b = g; return b; }
        static bool Flaming(WoodFireRig r) { foreach (var g in r.W.Groups) if (!g.Held && g.Burning > 0) return true; return false; }
        static Vector3 FireMid(WoodFireRig r, Vector3 fallback) { var g = Biggest(r); return g != null ? g.At : fallback; }
        static WoodPiece TopOf(WoodFireRig r, string kind)
        {
            WoodPiece best = null; float bs = -1e9f;
            foreach (var p in r.W.Pieces) { if (p.Held || p.Kind != kind || p.AnyHot || p.AllAsh || Vector3.Distance(p.Mid, r.StoreAt) > 2.6f) continue; float sc = p.Mid.y * 3f - Vector3.Distance(p.Mid, Body.position) * 0.2f; if (sc > bs) { bs = sc; best = p; } }
            return best;
        }
        // walk to the store, the crosshair on a piece of this kind, F
        static IEnumerator Fetch(string kind)
        {
            var r = R; var p = TopOf(r, kind); if (p == null) { Log($"STUCK no {kind} left in the store"); yield break; }
            if (Vector2.Distance(Xz(Body.position), Xz(p.Mid)) > 1.6f) yield return Walk(p.Mid, 1.1f);
            if (Vector2.Distance(Xz(Body.position), Xz(p.Mid)) < 0.8f)
            {   // standing on the store: a player steps back to see what they take
                var back = Xz(Body.position) - Xz(p.Mid); back = back.sqrMagnitude > 1e-4f ? back.normalized : Vector2.down;
                yield return Walk(p.Mid + X0z(back, 0f) * 1.2f, 0.25f);
            }
            yield return AimAt(p.Mid, 3f); int tries = 0; fetches++; if (r.Live != null) { stackAims++; if (r.Aimed == p && r.StackAimed) stackFirst++; } if (r.Aimed != p) { firstMiss++; Log($"KNOW first aim at the {kind}'s middle names {(r.Aimed != null ? r.Aimed.Kind : "nothing")}{(r.Aimed != null ? $" ({r.Aimed.Cm:0} cm, {Vector3.Distance(O.Valley.Camera.Cam.transform.position, r.Aimed.Mid):0.00} m from the camera vs {Vector3.Distance(O.Valley.Camera.Cam.transform.position, p.Mid):0.00} m)" : "")}"); }
            foreach (var along in new[] { 0.3f, 0.7f, 0.15f, 0.85f }) { if (r.Aimed == p && (r.Live == null || r.StackAimed)) break; tries++; yield return AimAt(Vector3.Lerp(p.A, p.B, along) + Vector3.up * p.R, 0.6f); }
            if (tries > 0) { aimFights++; Log($"KNOW fetching a {kind}: {(r.Aimed == p ? $"the crosshair named it only after {tries} more aims" : $"the crosshair never named it, names {(r.Aimed != null ? r.Aimed.Kind : "nothing")} (crosshair {Vector3.Angle(O.Valley.Camera.Cam.transform.forward, p.Mid - O.Valley.Camera.Cam.transform.position):0.0} deg off it, pitch {-O.Valley.Camera.Pitch:0} deg, cap {O.Valley.Camera.LookDownMin:0}, body {Vector2.Distance(Xz(Body.position), Xz(p.Mid)):0.00} m, camera {O.Valley.Camera.Cam.transform.position.y - Body.position.y:0.00} m over the feet)")}"); }
            if (r.Live != null && !r.StackAimed) { Log($"STUCK the label never said Z add to armful on the {kind}: \"{(r.Aimed != null ? r.Aimed.Kind : "nothing")}\""); yield break; }
            if (r.Aimed != p && r.Aimed != null && r.Aimed.Kind != kind) yield break;
            if (r.Aimed != p && r.Aimed != null) p = r.Aimed; // a player takes the other one of the same kind the crosshair names
            int h = r.Hands.Count; string why = ""; bool can = r.Live != null ? r.StackAimed : r.CanTake(r.Aimed, out why); yield return Tap(Key.F); if (r.Hands.Count == h) Log($"STUCK F took no {kind}: the screen said \"{r.LastSay}\" (hands {r.Hands.Count}, {HandsKg(r):0.0} kg)");
            if (r.Hands.Count > h && Top(r) != p) { wrongTakes++; Log($"WRONG TAKE wanted the {kind}, F took a {Top(r).Kind}"); }
            if (can != (r.Hands.Count > h || r.Dragged != null)) { labelLies++; Log($"LABEL says {(can ? "take" : "no take")} but the key {(r.Hands.Count > h ? "took" : "refused")} ({why})"); }
        }
        static IEnumerator FetchAll(params string[] kinds) { foreach (var k in kinds) yield return Fetch(k); }
        // the share of the frame's width the walker's body covers: screen columns whose rays (any row) meet the body's collider, 0..1
        static float BodyShare(Camera cam)
        {
            var cc = O.Valley.Player.Controller; if (!cc) return 0f; int hit = 0; const int nx = 80, ny = 45;
            for (int ix = 0; ix < nx; ix++)
                for (int iy = 0; iy < ny; iy++)
                    if (cc.Raycast(cam.ViewportPointToRay(new Vector3((ix + 0.5f) / nx, (iy + 0.5f) / ny, 0f)), out _, 20f)) { hit++; break; }
            return hit / (float)nx;
        }
        static Vector3 Flat0(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static IEnumerator LogTap(WoodFireRig r, string what)
        {
            int h = r.Hands.Count; var p = Top(r); yield return Tap(Key.F);
            if (p != null) { float give = r.SceneS + 3f; while (p.Held && r.Hands.Count < h && r.SceneS < give) yield return Ticks(1); }
            Log($"{what}: F -> hands {h} -> {r.Hands.Count}{(r.Hands.Count > h ? " (TOOK ONE INTO THE ARMFUL)" : "")}; the {(p != null ? p.Kind : "?")} {(p != null && !p.Held ? $"lies {Vector2.Distance(Xz(p.Mid), Xz(r.AimPoint)):0.00} m from the crosshair point" : "not down yet")}; \"{r.LastSay}\"");
        }
        static WoodPiece Top(WoodFireRig r) => r.Hands.Count > 0 ? r.Hands[r.Hands.Count - 1] : null;
        // FIRE2-HOLD: feed by hand: the hand over the fire, F sets the top piece down onto it (G throws, which carries metres)
        static IEnumerator FeedOn(WoodFireRig r, Vector3 at)
        {
            var p = Top(r); int h = r.Hands.Count; yield return HandOver(r, at); yield return Tap(Key.Q);
            if (r.Hands.Count != h) { float give = r.SceneS + 3f; while (p.Held && r.SceneS < give) yield return Ticks(1); }
            if (r.Hands.Count == h) Log("STUCK Q set nothing down on the fire"); else Log($"[{r.SceneS:0.0} s] set the {p.Kind} on the fire: {(p.Held ? "not down after 3 s" : "it rests")} {Vector2.Distance(Xz(p.Mid), Xz(at)):0.00} m from its middle, {p.Mid.y - at.y:+0.00;-0.00} m up; screen \"{r.LastSay}\"");
        }
        static IEnumerator ThrowOn(WoodFireRig r, Vector3 at)
        {
            yield return AimAt(at, 0.8f); var p = Top(r); int h = r.Hands.Count; yield return Tap(Key.G);
            if (r.Hands.Count != h) { float give = r.SceneS + 4f; while (p.Held && r.SceneS < give) yield return Ticks(1); }
            if (r.Hands.Count == h) Log($"STUCK G threw nothing"); else Log($"[{r.SceneS:0.0} s] threw the {p.Kind} on: {(p.Held ? "still in the air after 4 s" : "it rests")} {Vector2.Distance(Xz(p.Mid), Xz(at)):0.00} m from the aim, {p.Mid.y - at.y:0.00} m up");
        }
        static WoodPiece LowestTwig(WoodFireRig r, Vector3 at) { WoodPiece t = null; foreach (var p in r.W.Pieces) if (p.Kind == "twig" && !p.Held && Vector3.Distance(p.Mid, at) < 0.35f && (t == null || p.Mid.y < t.Mid.y)) t = p; return t; }
        // stand m off the spot, on the side away from the store, plus a turn of deg round it
        static Vector3 StandAt(WoodFireRig r, Vector3 spot, float m, float deg = 0f)
        {
            var away = Xz(spot) - Xz(r.StoreAt); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector2.down;
            var a3 = Quaternion.Euler(0f, deg, 0f) * new Vector3(away.y, 0f, -away.x); return new Vector3(spot.x, Body.position.y, spot.z) + a3 * m;
        }
        static string Lay(WoodFireRig r, Vector3 at)
        {
            var sb = new System.Text.StringBuilder(); int n = 0; float top = 0f;
            foreach (var p in r.W.Pieces) { if (p.Held || Vector2.Distance(Xz(p.Mid), Xz(at)) > 0.4f) continue; n++; sb.Append(p.Kind).Append(' '); top = Mathf.Max(top, p.Mid.y + p.R - at.y); }
            // touching: each piece's axis within the two radii + 1 cm of another piece of the lay
            var lay = new List<WoodPiece>(); foreach (var p in r.W.Pieces) if (!p.Held && Vector2.Distance(Xz(p.Mid), Xz(at)) <= 0.4f) lay.Add(p);
            int touching = 0; foreach (var p in lay) foreach (var q in lay) { if (p == q) continue; WoodFire.Closest(p.A, p.B, q.A, q.B, out var c1, out var c2); if (Vector3.Distance(c1, c2) <= p.R + q.R + 0.01f) { touching++; break; } }
            return $"{n} pieces within 0.4 m ({sb.ToString().Trim()}), {touching} touching another, top {top:0.00} m";
        }
        static void Wind(float ms) { var s = O.Snow; s.Weather.WindAdd = 0f; float baseMs = s.Weather.WindMs; s.Weather.WindAdd = ms - baseMs; }
        static void Clock(float share) { var o = O; o.Clock.Set(DayClock.DayS(o.DaySettings.clock) * share); }

        // leg 1 (and 6): three twigs put down with Q at the spot, then two sticks from a quarter turn round (so they lie across)
        // FIRE2-HOLD: what one plain aim at the spot gives from 0.7 / 1.0 / 1.5 / 2.0 m (no set-down: the ghost, the label)
        static IEnumerator PitchSweep(WoodFireRig r)
        {
            var fc = O.Valley.Camera; var boom = fc.Boom; var g = O.Valley.Ground; float yaw = fc.Yaw;
            float cap = Mathf.Min(fc.Settings.maxPitchDeg, Mathf.Max(fc.PitchCap, fc.LookDownMin));
            Log($"PITCH SWEEP at {Body.position}, yaw {yaw:0}, cap {cap:0} deg (maxPitch {fc.Settings.maxPitchDeg:0}, LookDownMin {fc.LookDownMin:0}, PitchCap {fc.PitchCap:0}); boom fromDeg {boom?.fromDeg} fullDeg {boom?.fullDeg} up {boom?.up} back {boom?.back} right {boom?.right}");
            foreach (var on in new[] { true, false })
            {
                fc.Boom = on ? boom : null; float prevAhead = float.NaN;
                Log($"PITCH boom {(on ? "ON" : "OFF")}: pitch deg | ahead m | side m (+ right) | step cm/deg | ground y at the point - body y | camera: height over the body, behind it, sideways");
                for (int pd = 0; pd <= (int)cap; pd++)
                {
                    keys.Clear(); look = Vector2.zero; fc.Yaw = yaw; fc.Pitch = pd; yield return Ticks(2); fc.Yaw = yaw; fc.Pitch = pd; yield return Ticks(1);
                    var cam = fc.Cam.transform; Vector3 o = cam.position, f = cam.forward; float hitT = -1f;
                    for (float t = 0.05f; t < 60f; t += 0.01f) { var q = o + f * t; if (g.SurfaceHeight(q.x, q.z) >= q.y) { hitT = t; break; } }
                    var yq = Quaternion.Euler(0f, yaw, 0f); var me = Body.position;
                    var camRel = Quaternion.Inverse(yq) * (o - me);
                    if (hitT < 0f) { Log($"PITCH {pd,3} | sky"); continue; }
                    var hp = o + f * hitT; var rel = Quaternion.Inverse(yq) * (hp - me);
                    float step = float.IsNaN(prevAhead) ? 0f : (rel.z - prevAhead) * 100f; prevAhead = rel.z;
                    Log($"PITCH {pd,3} | {rel.z,6:0.00} | {rel.x,+6:0.00;-0.00} | {step,7:0.0} | {hp.y - me.y,+5:0.00;-0.00} | cam {camRel.y:0.00} up, {-camRel.z:0.00} behind, {camRel.x:+0.00;-0.00} side");
                }
            }
            fc.Boom = boom;
        }
        static IEnumerator Measure(WoodFireRig r, Vector3 spot, string what)
        {
            foreach (var d in new[] { 0.7f, 1.0f, 1.5f, 2.0f })
            {
                yield return Walk(StandAt(r, spot, d, 45f), 0.08f, 10f); yield return AimAt(spot, 1.2f); yield return Ticks(3);
                var cm = O.Valley.Camera.Cam.transform;
                Log($"MEASURE {what} from {Vector2.Distance(Xz(Body.position), Xz(spot)):0.00} m: aim error {Vector3.Angle(cm.forward, spot - cm.position):0.0} deg at pitch {O.Valley.Camera.Pitch:0}; crosshair point {Vector3.Distance(r.AimPoint, spot):0.00} m off the spot; ghost {(r.Hold.HasGhost ? $"{Flat0(r.Hold.GhostPos - spot).magnitude:0.00} m off, {r.Hold.GhostPos.y - spot.y:+0.00;-0.00} m up" : "none")}; label \"{r.AimLabel}\"");
            }
        }
        static IEnumerator HandOver(WoodFireRig r, Vector3 spot)
        {
            // FIRE2-HOLD (the Lead's pick 1): a set-down goes to the crosshair: within reach, one plain aim at the spot (no shuffling)
            // (a player stands where the spot can be aimed at: about 1.5 m off; with the low boom nothing nearer than about 1.1 m can be)
            { float dd = Vector2.Distance(Xz(Body.position), Xz(spot)); if (dd > 1.8f || dd < 1.3f) yield return Walk(spot - Flat0(spot - Body.position).normalized * 1.5f, 0.15f); }
            // (the aim iterates to convergence, as a person closes it by eye: the low boom moves the camera as the pitch changes)
            yield return AimAt(spot, 3f); yield return Ticks(3); setAims++;
            { var cm = O.Valley.Camera.Cam.transform; Log($"  aim dbg: angle to the spot {Vector3.Angle(cm.forward, spot - cm.position):0.0} deg, camera {Vector3.Distance(cm.position, spot):0.00} m from it, pitch {O.Valley.Camera.Pitch:0}, AimPoint {Vector3.Distance(r.AimPoint, spot):0.00} m off (y {r.AimPoint.y - spot.y:+0.00}), crosshair point {(r.Hold.HasCross ? $"{Vector3.Distance(r.Hold.CrossPt, spot):0.00} m off, {r.Hold.CrossFromHandsM:0.00} m from the hands{(r.Hold.Tossing ? " (beyond reach: a toss)" : "")}" : "none")}, named {(r.Aimed != null ? r.Aimed.Kind + (r.AimedDirect ? " direct" : " cone") : "nothing")}, body {Vector2.Distance(Xz(Body.position), Xz(spot)):0.00} m"); }
            float off = r.Hold.HasGhost ? Flat0(spot - r.Hold.GhostPos).magnitude : 9f; if (off < 0.15f) setFirst++;
            Log($"  one aim at the spot: the ghost {(r.Hold.HasGhost ? $"{off:0.00} m off it" : "not shown")}; label \"{r.AimLabel}\"");
        }
        static IEnumerator BuildLay(WoodFireRig r, Vector3 spot, string tag)
        {
            float t0 = r.SceneS; yield return FetchAll("stick", "stick", "twig", "twig", "twig");
            Log($"{tag}: in the hands {r.Hands.Count} pieces ({string.Join(", ", r.Hands.ConvertAll(h => $"{h.Kind} r {h.R * 100f:0.0} cm L {h.Len:0.00} m"))})");
            if (layOnly && tag == "leg 1") yield return Measure(r, spot, "empty spot");
            // (FIRE2-HOLD: stand about 1.5 m off; the twigs 12 cm apart and each stick aimed at a gap between them, as a player does:
            // with a piece held, a crosshair directly on a piece (its radius + 3 cm) takes it, a gap sets down; the rule pose then
            // lays the stick across the twigs beside it)
            yield return Walk(StandAt(r, spot, 1.5f), 0.2f);
            for (int k = 0; k < 3 && Top(r) != null && Top(r).Kind == "twig"; k++) { yield return HandOver(r, spot + Vector3.Cross(Vector3.up, Flat0(spot - Body.position).normalized) * (k - 1) * 0.12f); yield return LogTap(r, "lay twig"); }
            yield return Walk(StandAt(r, spot, 1.5f, 90f), 0.2f);
            for (int k = 0; k < 2 && Top(r) != null && Top(r).Kind == "stick"; k++) { yield return HandOver(r, spot + Vector3.Cross(Vector3.up, Flat0(spot - Body.position).normalized) * (k == 0 ? 0.06f : -0.06f)); yield return LogTap(r, "lay stick"); }
            Log($"{tag}: the lay: {Lay(r, spot)}; still in the hands {r.Hands.Count}; fetching + laying took {r.SceneS - t0:0} s");
            if (layOnly && tag == "leg 1" && r.Hands.Count > 0) yield return Measure(r, spot, "on the lay");
            yield return Walk(StandAt(r, spot, 2.1f, 30f), 0.3f);
        }
        // MATCH-AIM (the Lead 12-13): aim across the lay at twig height like a hand (11 x 3 points); at each, what the label names and
        // what C would light (MatchPick) must agree, and at least 17 of 33 points must light the tinder (the count before the cut-1 merge)
        static IEnumerator Sweep(WoodFireRig r, Vector3 spot, WoodPiece twig, string tag)
        {
            var me = Body.position; var fwd = X0z((Xz(spot) - Xz(me)).normalized, 0f); var side = Vector3.Cross(Vector3.up, fwd);
            Log($"{tag} sweep: body {Vector2.Distance(Xz(me), Xz(spot)):0.00} m from the spot, lay: {Lay(r, spot)}");
            int n = 0, tinder = 0, lies = 0;
            for (float u = -0.25f; u <= 0.251f; u += 0.05f) for (float v = -0.1f; v <= 0.101f; v += 0.1f)
            {
                yield return AimAt(twig.Mid + side * u + fwd * v, 0.8f); yield return Ticks(2);
                var m = r.MatchPick; string label = r.AimLabel; n++; if (m != null && m.Kind == "twig") tinder++;
                bool says = label.Contains("C match"), agree = m == null ? !says : says && label.StartsWith(m.Kind + ",");
                if (!agree) lies++;
                Log($"{tag} sweep u {u:+0.00;-0.00} v {v:+0.00;-0.00}: label \"{label.Replace("     ", " | ")}\", C lights {(m != null ? m.Kind : "nothing")}{(agree ? "" : "  <- DISAGREE")}");
            }
            Log($"{tag} sweep: {tinder} of {n} points light the tinder, label and C disagree at {lies}");
            Check($"{tag} sweep: label and C agree at all {n} points", lies == 0);
            Check($"{tag} sweep: at least 17 of 33 points light the tinder", n == 33 && tinder >= 17);
        }
        // MATCH-AIM: a stick lying fully over a twig; aiming at the hidden twig's middle names the twig and C lights it
        static IEnumerator StickOver(WoodFireRig r)
        {
            r.Setup(); yield return Ticks(10); Wind(0f);
            var a7 = Xz(r.CampAt) - Xz(r.StoreAt); a7 = a7.normalized; var spot = r.CampAt + X0z(a7, 0f) * 1.6f; spot.y = r.CampAt.y;
            var dir = X0z(new Vector2(a7.y, -a7.x), 0f);
            var twig = r.W.Make("twig", 0.05f, spot - dir * 0.25f, spot + dir * 0.25f); r.W.Pieces.Add(twig); r.PlaceAt(twig, spot, dir);
            var stick = r.W.Make("stick", 0.05f, spot - dir * 0.35f, spot + dir * 0.35f); r.W.Pieces.Add(stick); r.PlaceAt(stick, spot + Vector3.up * 0.03f, dir);
            yield return Ticks(10);
            Log($"stick over: twig mid {twig.Mid}, stick mid {stick.Mid} ({stick.Mid.y - twig.Mid.y:0.00} m higher, {Vector2.Distance(Xz(stick.Mid), Xz(twig.Mid)):0.00} m apart flat)");
            yield return Walk(StandAt(r, spot, 2.1f, 30f), 0.3f);
            int m0 = r.Matches; yield return AimAt(twig.Mid, 1.5f); yield return Ticks(3);
            var m = r.MatchPick; string label = r.AimLabel;
            Log($"stick over: crosshair names {(r.Aimed != null ? r.Aimed.Kind : "nothing")}, label \"{label.Replace("     ", " | ")}\", C lights {(m != null ? m.Kind : "nothing")}");
            Check("stick over the twigs: the label names the twig with C match", m == twig && label.StartsWith("twig,") && label.Contains("C match"));
            yield return Tap(Key.C); yield return Ticks(5);
            Log($"stick over: match {(r.Matches < m0 ? "struck" : "NOT struck")}, twig {WoodFireRig.State(twig)}, stick {WoodFireRig.State(stick)}");
            Check("stick over the twigs: C lit the twig", r.Matches < m0 && twig.AnyHot);
        }
        static IEnumerator Light(WoodFireRig r, Vector3 spot, string tag)
        {
            var twig = LowestTwig(r, spot); if (twig == null) { Log($"STUCK {tag}: no twig in the lay"); yield break; }
            if (tag == "leg 1") yield return Sweep(r, spot, twig, tag);
            int m0 = r.Matches;
            for (int a = 0; a < 3 && r.Matches == m0; a++) { yield return AimAt(twig.Mid, 1.5f); yield return Tap(Key.C); }
            Log($"{tag}: match {(r.Matches < m0 ? "struck" : "NOT struck")}, twig {WoodFireRig.State(twig)}, crosshair named {(r.Aimed != null ? r.Aimed.Kind : "nothing")}");
            Check($"{tag} the match lit the twig", r.Matches < m0);
            if (System.Environment.GetEnvironmentVariable("FIRE2_TRACE") == "1")
            {
                for (int k = 0; k < 8; k++)
                {
                    foreach (var q in r.W.Pieces) if (!q.Held && Vector3.Distance(q.Mid, spot) < 0.5f) for (int i = 0; i < q.S.Length; i++) { var g = q.S[i]; Log($"TRACE {r.SceneS:0.0} {q.Kind}#{q.Id} seg {i} at {g.At} {g.S} heat {g.Heat:0.00} kg {g.Kg:0.000}/{g.Kg0:0.000} wet {g.Wet:0.00} kw {g.Kw:0.00} q {g.Q:0.00} qo {g.QOther:0.00} cover {g.Cover:0.00} buried {g.Buried} snow {g.SnowKg:0.000} roofed {g.Roofed}"); }
                    yield return Ticks(k < 4 ? 3 : 30);
                }
                if (System.Environment.GetEnvironmentVariable("FIRE2_TRACE_ONLY") == "1") { Done("trace only"); yield break; }
            }
        }

        // CAM-CALM: where the camera sits at each pitch (old 18-32 deg boom, the half calm one, the calm one), the steepest change
        // per degree, and how far it moves in one frame on three fast (0.3 s) and three slow (1.5 s) looks from 10 down to 60 and back
        static IEnumerator CamLeg()
        {
            var cam = O.Valley.Camera; var st = cam.Settings; float sens = st.mouseSens; var keep = cam.Boom; float p0 = cam.Pitch;
            var cols = new HashSet<Collider>(Body.GetComponentsInChildren<Collider>());
            var booms = new[] { ("before", new LowBoom()), ("half", CalmBoom.For(st, 0.5f)), ("after", CalmBoom.For(st)) };
            foreach (var (name, b) in booms)
            {
                cam.Boom = b; var rows = new List<Vector3>();
                Log($"camera {name}: boom from {b.fromDeg} to {b.fullDeg} deg, up {st.up:0.00} -> {b.up:0.00} m, back {st.back:0.00} -> {b.back:0.00} m, right {st.right:0.00} -> {b.right:0.00} m, damped {b.smoothS:0.00} s");
                Log("   pitch | camera: ahead  side  height | crosshair on the ground: ahead  side");
                for (int pd = 0; pd <= 70; pd += 5)
                {
                    cam.Pitch = pd; yield return Ticks(36);
                    var body = Body.position; var inv = Quaternion.Inverse(Quaternion.Euler(0f, cam.Yaw, 0f));
                    var ct = cam.transform; var rel = inv * (ct.position - body); string g = "  (none within 60 m)"; float best = 60f; Vector3 hp = default; bool hit = false;
                    foreach (var h in Physics.RaycastAll(ct.position, ct.forward, 60f, ~0, QueryTriggerInteraction.Ignore)) { if (cols.Contains(h.collider) || h.distance >= best) continue; best = h.distance; hp = h.point; hit = true; }
                    if (hit) { var rp = inv * (hp - body); g = $"{rp.z,6:0.00} {rp.x,5:+0.00;-0.00}"; }
                    rows.Add(rel); Log($"   {pd,5} | {rel.z,13:+0.00;-0.00} {rel.x,5:+0.00;-0.00} {rel.y,7:0.00} | {g}");
                    if (pd == 10 || pd == 35 || pd == 60) yield return Shot($"cam_{name}_{pd:00}deg", $"camera {name}, pitch {pd} deg");
                }
                float my = 0f, mz = 0f, mx = 0f; int ay = 0, az = 0, ax = 0;
                for (int k = 1; k < rows.Count; k++)
                {
                    float dy = Mathf.Abs(rows[k].y - rows[k - 1].y) / 5f, dz = Mathf.Abs(rows[k].z - rows[k - 1].z) / 5f, dx = Mathf.Abs(rows[k].x - rows[k - 1].x) / 5f;
                    if (dy > my) { my = dy; ay = k * 5; } if (dz > mz) { mz = dz; az = k * 5; } if (dx > mx) { mx = dx; ax = k * 5; }
                }
                Log($"   {name}: steepest change of height {my * 100f:0.0} cm/deg (by {ay} deg), of distance {mz * 100f:0.0} cm/deg (by {az} deg), of side {mx * 100f:0.0} cm/deg (by {ax} deg)");
            }
            foreach (var (name, b) in booms)
            {
                cam.Boom = b; cam.Pitch = 10f; yield return Ticks(30);
                foreach (var (speed, secs) in new[] { ("fast", 0.3f), ("slow", 1.5f) })
                {
                    float maxStep = 0f; var last = cam.transform.position - Body.position;
                    for (int rep = 0; rep < 3; rep++)
                        for (int dir = 1; dir >= -1; dir -= 2)
                        {
                            int n = Mathf.CeilToInt(secs * 30f); float per = 50f / n * dir;
                            for (int k = 0; k < n; k++) { look += new Vector2(0f, -pitchSign * per / sens); yield return Ticks(1); var now = cam.transform.position - Body.position; maxStep = Mathf.Max(maxStep, (now - last).magnitude); last = now; }
                        }
                    for (int k = 0; k < 20; k++) { yield return Ticks(1); var now = cam.transform.position - Body.position; maxStep = Mathf.Max(maxStep, (now - last).magnitude); last = now; }
                    Log($"camera {name}, three {speed} looks down and up: the camera moved at most {maxStep * 100f:0.0} cm in one frame ({maxStep * 30f:0.00} m/s)");
                }
            }
            cam.Boom = keep; cam.Pitch = p0; yield return Ticks(30);
        }
        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (!r || !r.Ready) { Log("Survival_Fire2 not ready"); yield break; }
            SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            if (!grab) { grab = r.gameObject.AddComponent<WoodGateGrabber>(); grab.OnEnd = EndOfFrame; }
            yield return Ticks(10); var sky = O.Snow.Weather.Kind; Wind(0f); yield return Ticks(5);
            while (!r.Hold || !r.Hold.Ready) yield return Ticks(1);
            if (moverB) yield return Tap(Key.Tab);
            Log($"hands: {r.Hold.Mover.Name}");
            if (pitchSweep) { pitchSweep = false; yield return PitchSweep(r); yield break; }
            Log($"start: {sky}, wind {r.WindMs:0.0} m/s, matches {r.Matches}, pieces {r.W.Pieces.Count}, the scene's own lay at {r.CampAt}, store {r.StoreAt}");
            yield return Shot("0_start", "the scene as it opens", true);
            yield return CamLeg();

            // 1: our own lay, 1.6 m from the scene's (on the side away from the store), lit with one match; watch it grow
            var away = Xz(r.CampAt) - Xz(r.StoreAt); away = away.normalized; var spot = r.CampAt + X0z(away, 0f) * 1.6f; spot.y = r.CampAt.y;
            recording = true;
            yield return BuildLay(r, spot, "leg 1");
            yield return Shot("1_lay_built", "the lay put down with F");
            // the feed gathered before the match, as a player would: logs at the bottom of the hands, branches on top (X throws the top one)
            yield return FetchAll("branch", "branch"); Log($"leg 2 wood in the hands before lighting: {r.Hands.Count} pieces, {HandsKg(r):0.0} kg");
            var stand = StandAt(r, spot, 2.1f, 30f); yield return Walk(stand, 0.3f);
            yield return Light(r, spot, "leg 1"); float lit = r.SceneS;
            foreach (var m in new[] { 3f, 10f }) { yield return Hold(spot, lit + m); yield return Shot($"1_lit_{m:00}s", $"lit +{m:0} s", m == 10f); }
            Log($"leg 1 grown after 10 s: {Fires(r)}"); Check("leg 1 a fire 10 s after the match", Flaming(r));
            if (layOnly) { layOnly = false; yield break; }

            // 2: two branches, then two logs; each should step the flame up
            foreach (var (kind, wait) in new[] { ("branch", 15f), ("branch", 25f), ("log", 40f), ("log", 60f) })
            {
                // (FIRE2-HOLD: a log goes alone in the hands: fetched when its turn comes)
                if (Top(r) == null || Top(r).Kind != kind) { yield return Fetch(kind); yield return Walk(stand, 0.3f); }
                if (Top(r) == null || Top(r).Kind != kind) Log($"STUCK leg 2: the hands' top is {(Top(r) != null ? Top(r).Kind : "nothing")}, wanted {kind}");
                var g0 = Biggest(r); float h0 = g0 != null ? g0.FlameM : 0f, k0 = g0 != null ? g0.Kw : 0f;
                yield return FeedOn(r, FireMid(r, spot)); float tIn = r.SceneS;
                yield return Hold(spot, tIn + wait); var g1 = Biggest(r);
                Log($"leg 2: a {kind} in: flame {h0:0.00} -> {(g1 != null ? g1.FlameM : 0f):0.00} m, {k0:0.0} -> {(g1 != null ? g1.Kw : 0f):0.0} kW after {wait:0} s");
                yield return Shot($"2_{kind}_{(int)(r.SceneS - lit):000}s", $"a {kind} in +{wait:0} s");
            }
            recording = false; Log($"clip: {clipN} frames");

            // look-down (Lead 12-12): where a player must aim to feed (the fire's middle), from 1.5, 2 and 3 m: camera pitch and the fire the body hides
            var boom = O.Valley.Camera.Boom;
            foreach (var on in new[] { false, true })
            foreach (var d in new[] { 1.5f, 2f, 3f })
            {
                O.Valley.Camera.Boom = on ? boom : null; string ba = on ? "after" : "before";
                yield return Walk(StandAt(r, spot, d, 30f), 0.2f); var mid = FireMid(r, spot); yield return AimAt(mid + Vector3.up * 0.04f, 1.5f); yield return Ticks(3);
                var cam = O.Valley.Camera.Cam; float aimErr = Vector3.Angle(cam.transform.forward, mid - cam.transform.position), dBody = Vector2.Distance(Xz(Body.position), Xz(mid)); float pitch = Mathf.Asin(Mathf.Clamp(cam.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
                var g = Biggest(r); float top = g != null ? Mathf.Max(0.1f, g.FlameM) : 0.3f; int seen = 0, hid = 0;
                var cols = Body.GetComponentsInChildren<Collider>(); var rends = Body.GetComponentsInChildren<Renderer>();
                for (int iy = 0; iy <= 5; iy++) for (int ia = 0; ia < 9; ia++)
                {
                    float rad = ia == 8 ? 0f : 0.22f; float ang = ia * 45f * Mathf.Deg2Rad;
                    var q = mid + new Vector3(Mathf.Cos(ang) * rad, top * iy / 5f, Mathf.Sin(ang) * rad); var vp = cam.WorldToViewportPoint(q);
                    if (vp.z <= 0f || vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f) continue; seen++;
                    var ray = new Ray(cam.transform.position, q - cam.transform.position); float far = Vector3.Distance(cam.transform.position, q); bool blocked = false;
                    if (cols.Length > 0) { foreach (var c in cols) if (c.Raycast(ray, out var hit, far)) { blocked = true; break; } }
                    else foreach (var rr in rends) if (rr.bounds.IntersectRay(ray, out var bd) && bd < far) { blocked = true; break; }
                    if (blocked) hid++;
                }
                Log($"look-down {ba} at {d:0.0} m (body {dBody:0.00} m from the fire, crosshair {aimErr:0.0} deg off it): body {BodyShare(cam) * 100f:0}% of the frame width, camera pitch {pitch:0} deg (crosshair on the fire's middle), body hides {(seen > 0 ? 100f * hid / seen : 0f):0}% of the fire ({hid}/{seen} points; by {(cols.Length > 0 ? cols.Length + " colliders" : rends.Length + " renderer boxes")}), camera {Vector3.Distance(cam.transform.position, mid):0.0} m from the fire");
                yield return Shot($"2b_lookdown_{ba}_{d:0.0}m", $"{ba}: aiming to feed from {d:0.0} m, pitch {pitch:0} deg");
            }

            // 3: an armful carried in one trip (FIRE2-HOLD: light pieces only: two sticks, three branches, three twigs) and thrown on
            // one after another; then three sticks more, dropped all at once by the fire (hold F)
            yield return FetchAll("stick", "stick", "branch", "branch", "branch", "twig", "twig", "twig");
            Log($"leg 3: carrying {r.Hands.Count} pieces, {HandsKg(r):0.0} kg");
            yield return Walk(stand, 0.3f); yield return Shot("3_carrying", "carrying the pile in", true);
            Log($"tool while carrying: {(O.Dig && O.Dig.OnBack ? "on the back" : "NOT stowed")}");
            var g3 = Biggest(r); Log($"leg 3 before: {Fires(r)}");
            if (r.Hands.Count > 0) yield return ThrowOn(r, FireMid(r, spot) + Vector3.up * 0.05f); // one thrown with G, the rest set on by hand
            while (r.Hands.Count > 0) yield return FeedOn(r, FireMid(r, spot));
            yield return FetchAll("stick", "stick", "stick"); int armN = r.Hands.Count; yield return Walk(StandAt(r, spot, 0.9f), 0.2f);
            yield return AimAt(FireMid(r, spot), 0.8f); keys.Add(Key.Q); yield return Ticks(25); keys.Remove(Key.Q); yield return Ticks(4);
            Log($"leg 3: hold Q with {armN} in the arms: {r.Hands.Count} left in the hands, {r.InAir} in the air; screen \"{r.LastSay}\"");
            { float give3 = r.SceneS + 6f; while (r.InAir > 0 && r.SceneS < give3) yield return Ticks(1); } Log($"leg 3: dropped: {r.InAir} still in the air, rested so far {r.Rested}, forced {r.ForcedRests}; {Lay(r, FireMid(r, spot))}");
            yield return Walk(stand, 0.3f);
            float allIn = r.SceneS; yield return Hold(spot, allIn + 3f); yield return Shot("3_pile_in", "all thrown on");
            yield return Hold(spot, allIn + 60f); yield return Shot("3_pile_60s", "the pile +60 s", true);

            // 4: a burning stick out of the fire, walked 20 m as a torch until its flame dies
            {
                var sticks = new List<WoodPiece>(); foreach (var p in r.W.Pieces) if (!p.Held && p.AnyBurning && p.Cm <= r.brandMaxCm) sticks.Add(p);
                sticks.Sort((x, y) => y.Kg.CompareTo(x.Kg)); Log($"leg 4: {sticks.Count} burning pieces thin enough to take");
                foreach (var c in sticks) { yield return AimAt(c.Mid, 0.6f); if (r.Aimed != null && r.Aimed.AnyBurning && r.Aimed.Cm <= r.brandMaxCm) break; }
                int h = r.Hands.Count; yield return Tap(Key.F); var torch = r.Hands.Count > h ? Top(r) : null;
                if (torch == null) Log($"STUCK leg 4: F took no burning stick (crosshair: {(r.Aimed != null ? r.Aimed.Kind + ", " + WoodFireRig.State(r.Aimed) : "nothing")})");
                else
                {
                    yield return Shot("4_torch_taken", $"a burning {torch.Kind} in the hand");
                    var from = Body.position; var dir = Body.position - FireMid(r, spot); dir.y = 0f; dir = dir.normalized; float t0 = r.SceneS, outAt = -1f;
                    var to = from + dir * 20f; keys.Add(Key.W); bool shot10 = false;
                    while (Vector2.Distance(Xz(Body.position), Xz(from)) < 20f && r.SceneS - t0 < 40f)
                    {
                        AimStep(new Vector3(to.x, Body.position.y + 0.3f, to.z), 6f); yield return Ticks(1);
                        if (!shot10 && Vector2.Distance(Xz(Body.position), Xz(from)) >= 10f) { shot10 = true; keys.Remove(Key.W); yield return Shot("4_torch_10m", "walking with it, 10 m"); keys.Add(Key.W); }
                        if (outAt < 0f && !torch.AnyBurning) outAt = r.SceneS - t0;
                    }
                    keys.Remove(Key.W); yield return Ticks(8);
                    Log($"leg 4: walked {Vector2.Distance(Xz(Body.position), Xz(from)):0.0} m in {r.SceneS - t0:0} s, torch {WoodFireRig.State(torch)}, {Fires(r)}");
                    yield return AimAt(Body.position + Body.forward * 3f + Vector3.up * 0.8f, 0.8f); yield return Shot("4_torch_20m", "20 m out with it", true);
                    while (torch.AnyBurning && r.SceneS - t0 < 400f) { AimStep(Body.position + Body.forward * 3f + Vector3.up * 0.8f, 2f); Time.captureDeltaTime = 0.1f; yield return Ticks(1); }
                    Time.captureDeltaTime = 1f / 30f; outAt = r.SceneS - t0;
                    Log($"leg 4: torch flame out after {outAt:0} s, then {WoodFireRig.State(torch)}"); yield return Shot("4_torch_out", "the torch's flame gone");
                    yield return Tap(Key.Q); Log($"leg 4: Q put the dead torch down: hands {r.Hands.Count}");
                    yield return Walk(stand, 0.3f);
                }
            }

            // 7: dusk and night at the campfire (from where the player stands), then the day back
            {
                yield return Hold(spot, r.SceneS + 1f); Clock(0.985f); yield return Hold(spot, r.SceneS + 2f); yield return Shot("7_dusk", "dusk", true);
                Clock(1.25f); yield return Hold(spot, r.SceneS + 2f); yield return Shot("7_night", "night");
                yield return Walk(StandAt(r, spot, 4.5f, 30f), 0.3f); yield return AimAt(FireMid(r, spot) + Vector3.up * 0.4f, 1f); yield return Shot("7_night_4m", "night, 4.5 m off");
                yield return Walk(stand, 0.3f); Clock(0.3f); yield return Ticks(5);
            }

            // 5: left alone to burn down to embers, then revived with twigs
            {
                float left = r.SceneS; int mins = 0;
                while (Flaming(r) && r.SceneS - left < 3600f) { yield return Hold(spot, r.SceneS + 30f, true); if (r.SceneS - left >= (mins + 5) * 60f) { mins += 5; Log($"leg 5: +{mins} min {Fires(r)}"); } }
                Log($"leg 5: flames out after {(r.SceneS - left) / 60f:0.0} min | {Fires(r)}");
                yield return Shot("5_embers", "burned down to embers", true);
                yield return FetchAll("twig", "twig", "twig", "twig"); yield return Walk(stand, 0.3f);
                var e0 = Biggest(r); Log($"leg 5: embers before reviving: {Fires(r)}");
                while (r.Hands.Count > 0) yield return FeedOn(r, FireMid(r, spot));
                float tIn = r.SceneS; bool back = false;
                string seen = ""; // the PC1 note 12-13: "revived: yes" with 0/15 burning; revived = a burning segment still there at +20 s, each sample logged
                foreach (var m in new[] { 5f, 20f, 60f }) { yield return Hold(spot, tIn + m); int bn = 0; foreach (var g in r.W.Groups) if (!g.Held) bn += g.Burning; seen += $" +{m:0} s {bn} burning;"; if (m >= 20f) back |= bn > 0; yield return Shot($"5_revive_{m:00}s", $"twigs on the embers +{m:0} s"); }
                Log($"leg 5: after the twigs:{seen}");
                Log($"leg 5: revived: {(back ? "yes" : "NO")} | {Fires(r)}"); Check("leg 5 the embers revived", back);
            }

            // 6: start over; the same lay at 8 m/s, the wind across the player's view
            {
                r.Setup(); yield return Ticks(10); Wind(0f);
                var a6 = Xz(r.CampAt) - Xz(r.StoreAt); a6 = a6.normalized; var spot6 = r.CampAt + X0z(a6, 0f) * 1.6f; spot6.y = r.CampAt.y;
                yield return BuildLay(r, spot6, "leg 6");
                var view = Xz(spot6) - Xz(Body.position); view = view.normalized; var right = new Vector2(view.y, -view.x);
                O.Snow.WindDeg = Mathf.Atan2(right.x, right.y) * Mathf.Rad2Deg; Wind(8f); yield return Ticks(10);
                Log($"leg 6: wind {r.WindMs:0.0} m/s toward {O.Snow.WindToward} (across the view, to its right {right})");
                yield return Light(r, spot6, "leg 6"); float lit6 = r.SceneS;
                foreach (var m in new[] { 3f, 15f, 40f, 90f }) { yield return Hold(spot6, lit6 + m); yield return Shot($"6_wind8_{m:00}s", $"8 m/s cross wind, lit +{m:0} s"); }
                int caught = 0; foreach (var p in r.W.Pieces) if (p.Kind == "stick" && Vector3.Distance(p.Mid, spot6) < 0.4f && p.S[0].Charred) caught++;
                Log($"leg 6: after 90 s at 8 m/s: sticks charred {caught}/2 | {Fires(r)}"); Check("leg 6 both sticks charred in the 8 m/s wind", caught >= 2);
                Wind(0f);
            }
            yield return StickOver(r);
            yield return Ticks(5); Log($"matches left {r.Matches}; fetches where the crosshair fought the aim: {aimFights}; wrong piece under the crosshair at the first aim: {firstMiss} of {fetches} fetches; label and F disagreed {labelLies} times; WRONG TAKES {wrongTakes} of {fetches}; with a piece held, the first aim offered Z add to armful {stackFirst} of {stackAims}; set-downs with the ghost within 0.15 m of the spot at the first aim {setFirst} of {setAims}");
        }
        static float HandsKg(WoodFireRig r) { float k = 0f; foreach (var h in r.Hands) k += h.Kg; return k; }
        static void EndOfFrame()
        {
            if (!running || !Application.isPlaying) return;
            if (still != null)
            {
                var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
                System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null; return;
            }
            if (recording && Time.captureDeltaTime < 0.05f && frameN++ % 3 == 0)
            {
                var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
                System.IO.File.WriteAllBytes($"{Frames}f{clipN++:00000}.png", shot.EncodeToPNG()); Object.DestroyImmediate(shot);
            }
        }
    }
}
