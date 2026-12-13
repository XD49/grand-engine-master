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
    // FIRE-WOOD-1 gate: Survival_Fire2 played with real keys only (W walk, mouse look, F X Q C I), stills from the player camera
    // to reports/playtest/2026-12-12_firewood/. Times are the game's own seconds (what a player waits): Time.captureDeltaTime
    // fixes each frame to 1/30 s while acting, 1/5 s while only waiting.
    //   1 light the lay with one match; feed a twig, a branch, a log while it catches; stills 0, 3, 10, 30, 120 s after each
    //   3 two snow-wet logs put down 0.6 m and 1.0 m from the fire to dry; 5 min
    //   4 start over: 15 pieces carried, the lay lit, all thrown on within 2 min (20 in); burn-down stills at 5, 10, 20 min
    //   5 meanwhile a burning stick taken out as a torch (held 3 min)   6 the big fire 40 s in 8 m/s wind
    //   7 the embers: 30 s of 8 m/s wind, then a blizzard till out     8 / 9 start over at 8 / 12 m/s: the small lay lit, nothing fed
    // Every other still hides the readout; the view stands a little to the side of the fire.
    public static partial class WoodFireGate
    {
        const string Dir = "../reports/playtest/2026-12-12_firewood/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, hooked; static int errors, notReached; static double t0; static double limitS => emberOnly ? 900 : snowOnly ? 6000 : 3000;
        static readonly List<string> results = new List<string>(); static InputSettings oldSettings, editSettings;
        static Keyboard kb; static Mouse mouse; static readonly HashSet<Key> keys = new HashSet<Key>(); static Vector2 look;
        static bool lmb; // the left mouse button held (the shovel: press = scoop, release = throw)
        static string still; static WoodGateGrabber grab; static string sayWas = "";
        static double msSum, msWorst; static int msN, maxPieces;

        static bool trunkOnly;
        public static void RunTrunk() { trunkOnly = true; Run(); } // leg 10 alone (the trunk), for quick checks
        // FIRE2-HOLD (Coder 4): leg 10 alone with the hold's mover A or B, the editor quits when done
        static bool moverB;
        public static void RunTrunkAndQuit() { moverB = false; trunkOnly = true; Run(); EditorApplication.update += QuitWhenDone; }
        public static void RunTrunkBAndQuit() { moverB = true; trunkOnly = true; Run(); EditorApplication.update += QuitWhenDone; }
        static bool snowOnly;
        static bool stillsOnly;
        public static void RunSnowStills() { snowOnly = true; stillsOnly = true; Run(); } // leg 12 alone: four clean side stills for the director (about 6 min)
        public static void RunForest() { snowOnly = true; forestOnly = true; Run(); } // leg 13 alone: the forest threshold on pole stands (FOREST step 6)
        public static void RunSnow() { snowOnly = true; Run(); } // leg 11 alone (snow buries an untended fire: 12 cases, about 30 min)
        // CUT-1 gate fix: the whole gate from the command line (windowed: -executeMethod ...RunAndQuit); exits 0 on PASS, 1 on FAIL
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(errors == 0 && notReached == 0 ? 0 : 1); }
        [MenuItem("Survival/FIRE-WOOD-1 gate (real keys)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("WOODGATE: stop Play first"); return; }
            running = true; errors = 0; notReached = 0; results.Clear(); msSum = msWorst = 0; msN = 0; maxPieces = 0;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, dryOnly ? "17*.png" : fixOnly ? "16*.png" : packOnly ? "15*.png" : smotherOnly ? "18_*.png" : shovelOnly ? "14_*.png" : forestOnly ? "13_*.png" : stillsOnly ? "12_*.png" : snowOnly ? "11*.png" : "*.png")) System.IO.File.Delete(f);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(fixOnly && fixOne ? OnePath : WoodFireSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            GE.Survival.Snow.GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        // CUT-1 gate fix (Lead 12-13): a leg that does not get there counts; the gate fails when any did (it used to say errors 0)
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("not struck") || s.StartsWith("aim: missed")) notReached++; results.Add(s); Debug.Log("WOODGATE " + s); }
        static void Done(string why)
        {
            running = false; lmb = false; dryOnly = false; fixOnly = false; fixOne = false; probe = false; packOnly = false; shovelOnly = false; bankOnly = false; smotherOnly = false; trunkOnly = false; snowOnly = false; stillsOnly = false; forestOnly = false; director = null; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            if (oldSettings) InputSystem.settings = oldSettings; CursorGate.Driven = false; if (hooked) Hook(false);
            Time.captureDeltaTime = 0f; GE.Survival.Snow.GateRun.End();
            Debug.Log($"WOODGATE done ({why}), errors {errors}, not reached {notReached}: {(errors == 0 && notReached == 0 && !(emberOnly && emberFail) ? "PASS" : "FAIL")}\n" + string.Join("\n", results));
            if (emberOnly) EmberDone(why);
            EditorApplication.playModeStateChanged += HealInput;
            EditorApplication.isPlaying = false;
        }
        static void HealInput(PlayModeStateChange c)
        {
            if (c != PlayModeStateChange.EnteredEditMode) return; EditorApplication.playModeStateChanged -= HealInput;
            var cur = InputSystem.settings; if (cur && EditorUtility.IsPersistent(cur)) return;
            var fresh = ScriptableObject.CreateInstance<InputSettings>(); fresh.hideFlags = HideFlags.HideAndDontSave; InputSystem.settings = fresh;
        }
        struct WgEarly { }
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(WgEarly));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(WgEarly), updateDelegate = Early });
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
            var r = R; if (r && r.Ready) { msSum += r.StepMs; msN++; if (r.StepMs > msWorst && r.SceneS > 2f) msWorst = r.StepMs; maxPieces = Mathf.Max(maxPieces, r.W.Pieces.Count); }
            if (kb == null || mouse == null) return;
            if (!kb.enabled) InputSystem.EnableDevice(kb); if (!mouse.enabled) InputSystem.EnableDevice(mouse);
            var ks = new KeyboardState(); foreach (var key in keys) ks.Set(key, true);
            InputSystem.QueueStateEvent(kb, ks); var ms = new MouseState { delta = look }; if (lmb) ms = ms.WithButton(MouseButton.Left, true); InputSystem.QueueStateEvent(mouse, ms); look = Vector2.zero;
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
        static void Said() { var r = R; if (r && r.LastSay != sayWas) { sayWas = r.LastSay; Log($"[{r.SceneS:0.0} s] screen: \"{sayWas}\""); } }
        static IEnumerator Ticks(int n) { for (int k = 0; k < n; k++) { Said(); TakeDue(); yield return null; } }
        static IEnumerator Tap(Key key) { keys.Add(key); yield return Ticks(2); keys.Remove(key); yield return Ticks(4); }
        // GATE-REWORK (Lead 12-13): the view turns on the crosshair's own ray (FollowCamera.AimRay: the ray F / X / C name things
        // along), not on the camera's angle; looking down drops the boom, so the camera's angle to p moved while it turned and the old
        // loop "flipped the pitch sign". Mouse up looks up (FollowCamera.Look): no flips. pitch false = turn only left/right.
        static bool AimStep(Vector3 p, float maxDeg = 5f, bool pitch = true)
        {
            var cam = O.Valley.Camera; var s = cam.Settings; if (s == null) return true;
            var ar = cam.AimRay; Vector3 o = ar.origin, f = ar.direction; if (f.sqrMagnitude < 0.5f) { o = cam.Cam.transform.position; f = cam.Cam.transform.forward; }
            var d = p - o;
            float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
            float pitchErr = pitch ? Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) * Mathf.Rad2Deg - Mathf.Asin(Mathf.Clamp(d.normalized.y, -1f, 1f)) * Mathf.Rad2Deg : 0f; // + = look lower
            look += new Vector2(Mathf.Clamp(yawErr * 0.6f, -maxDeg, maxDeg) / s.mouseSens, -Mathf.Clamp(pitchErr * 0.6f, -maxDeg, maxDeg) / s.mouseSens);
            return Mathf.Abs(yawErr) < 0.5f && Mathf.Abs(pitchErr) < 0.5f;
        }
        // the crosshair on a point (a spot to put down or throw at): true once the ray is on it
        static bool aimOk;
        /* kept for the dry and shovel gates; AimStep steers on the aim ray and no longer needs it */
        static float pitchSign = 1f;
        static IEnumerator AimAt(Vector3 p, float secs = 1.2f)
        {
            int n = Mathf.CeilToInt(secs * 30f); aimOk = false;
            for (int k = 0; k < n; k++) { if (AimStep(p)) { aimOk = true; break; } yield return Ticks(1); }
            yield return Ticks(2);
        }
        // the crosshair on a piece, by id: the rig must NAME this piece (WoodFireRig.Aimed), as a player checks the label before F / C.
        // Points along it are tried, the top of the wood first; then a step to the side and again. aimOk = named.
        static IEnumerator AimPiece(WoodPiece p, float secs = 2.5f)
        {
            var r = R; aimOk = false; float[] along = { 0.5f, 0.3f, 0.7f, 0.15f, 0.85f };
            for (int tries = 0; tries < 2 && !aimOk; tries++)
            {
                foreach (var t in along)
                {
                    var at = Vector3.Lerp(p.A, p.B, t) + Vector3.up * p.R * 0.7f;
                    int n = Mathf.CeilToInt(secs / along.Length * 30f);
                    for (int k = 0; k < n && r.Aimed != p; k++) { AimStep(at); yield return Ticks(1); }
                    yield return Ticks(2); if (r.Aimed == p) { aimOk = true; yield break; }
                }
                if (tries == 0) { var side = Xz(Body.position) - Xz(p.Mid); var sd = new Vector2(-side.y, side.x).normalized * 0.7f; yield return Walk(Body.position + new Vector3(sd.x, 0f, sd.y), 0.2f, 4f, false); }
            }
        }
        // stand this far from a piece, on the side the body is on now (inside F's reach, not on top of it: looking down is capped)
        static Vector3 Near(WoodPiece p, float m = 1.7f) { var away = Xz(Body.position) - Xz(p.Mid); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector2.down; return new Vector3(p.Mid.x + away.x * m, Body.position.y, p.Mid.z + away.y * m); }
        // walk to `to`: far off, turn the view and go; near, step with W/A/S/D the way the camera faces (no circling round the spot).
        // Not there in time: STUCK with the distance left
        static IEnumerator Walk(Vector3 to, float within, float maxS = 20f, bool counts = true)
        {
            int n = Mathf.CeilToInt(maxS * 30f); var mv = new[] { Key.W, Key.A, Key.S, Key.D };
            for (int k = 0; k < n; k++)
            {
                var to2 = Xz(to) - Xz(Body.position); float d = to2.magnitude; if (d <= within) break;
                foreach (var key in mv) keys.Remove(key);
                if (d > 1.5f) { AimStep(new Vector3(to.x, 0f, to.z), 6f, false); keys.Add(Key.W); }
                else
                {
                    var c = O.Valley.Camera.Cam.transform; var fw = Xz(c.forward).normalized; var rt = Xz(c.right).normalized; float a = Vector2.Dot(to2, fw), b = Vector2.Dot(to2, rt);
                    if (a > 0.35f * d) keys.Add(Key.W); else if (a < -0.35f * d) keys.Add(Key.S);
                    if (b > 0.35f * d) keys.Add(Key.D); else if (b < -0.35f * d) keys.Add(Key.A);
                }
                yield return Ticks(1);
            }
            foreach (var key in mv) keys.Remove(key); yield return Ticks(8);
            float left = Vector2.Distance(Xz(Body.position), Xz(to));
            if (counts && left > within + 0.15f) Log($"STUCK walking: {left:0.00} m left (wanted within {within:0.00})");
        }
        // every leg says whether it got there: the not-reached lines logged inside it
        static string legName = ""; static int legFrom;
        static void LegStart(string name) { legName = name; legFrom = notReached; }
        static void LegEnd() { int n = notReached - legFrom; Log(n == 0 ? $"leg {legName}: reached" : $"leg {legName}: NOT reached ({n} lines)"); }
        // the game's own seconds pass, the view on p (aim held), stills at the marks (s after `from`)
        static IEnumerator WaitTill(float from, float s, Vector3 p, bool fast = false)
        {
            var r = R; Time.captureDeltaTime = fast ? 0.2f : 1f / 30f;
            while (r.SceneS - from < s) { AimStep(p, 2f); yield return Ticks(1); }
            Time.captureDeltaTime = 1f / 30f;
        }
        static IEnumerator Still(string name, string note)
        {
            var r = R; r.Note = note; yield return Ticks(2); still = name; yield return Ticks(2);
            Log($"still {name}: {note} | {Fires(r)}");
        }
        static IEnumerator Stills(string tag, float from, Vector3 p, string what, params float[] marks)
        {
            foreach (var m in marks)
            {
                yield return WaitTill(from, m, p, m >= 30f);
                yield return Still($"{tag}_{m:000}s", $"{what}: +{R.SceneS - from:0} s");
            }
        }
        static string Fires(WoodFireRig r)
        {
            var sb = new System.Text.StringBuilder(); foreach (var g in r.W.Groups) sb.Append($"fire {g.Kw:0.0} kW flame {g.FlameM:0.00} m {g.Pieces} pieces {g.Burning}/{g.Segs} burning r {g.Radius:0.00}; ");
            return sb.Length == 0 ? "no fire" : sb.ToString();
        }
        static Vector3 FireMid(WoodFireRig r) { WoodGroup best = null; foreach (var g in r.W.Groups) if (best == null || g.Kw > best.Kw) best = g; return best != null ? best.At : r.CampAt + Vector3.up * 0.05f; }
        static int faultN;
        static WoodPiece TopOf(WoodFireRig r, string kind, Vector3 near, HashSet<WoodPiece> skip = null)
        {
            WoodPiece best = null; float bs = -1e9f;
            foreach (var p in r.W.Pieces) { if (skip != null && skip.Contains(p)) continue; if (p.Held || p.Kind != kind || p.AnyHot || p.AllAsh) continue; float d = Vector2.Distance(Xz(p.Mid), Xz(near)); if (d > 1.2f) continue; float sc = p.Mid.y * 3f - d; if (sc > bs) { bs = sc; best = p; } }
            return best;
        }
        // walk to a piece of this kind in the store, crosshair on it, F
        static IEnumerator Fetch(string kind, System.Action<WoodPiece> got)
        {
            // (FIRE2-HOLD, the Lead's pick a2: with a piece in the hand Z adds to the armful; F would set the hand's piece down)
            // GATE-REWORK: stand 1.7 m off the piece, the crosshair on it until the rig names THAT piece, then F; named wrong after the
            // tries: a still of the crosshair at that moment (a play fault to judge), then the next piece of the kind (up to 3)
            var r = R; var tried = new HashSet<WoodPiece>();
            for (int c = 0; c < 3; c++)
            {
                var p = TopOf(r, kind, StoreHeap(r, kind), tried); if (p == null) { if (c == 0) Log($"STUCK no {kind} left in the store"); break; }
                tried.Add(p); yield return Walk(Near(p), 0.3f); yield return AimPiece(p);
                if (!aimOk)
                {
                    string nm = r.Aimed != null ? $"a {r.Aimed.Kind} #{r.Aimed.Id}" : "nothing"; string still = $"fault_store_{kind}_{++faultN:00}";
                    yield return Shot(still, $"store: wanted the {kind} #{p.Id}, the crosshair names {nm}"); Log($"KNOW store: wanted the {kind} #{p.Id}, the crosshair names {nm} (still {still})");
                    continue;
                }
                int h = r.Hands.Count; yield return Tap(Key.F); if (r.Hands.Count > h) { got(r.Hands[r.Hands.Count - 1]); yield break; }
                Log($"KNOW store: the {kind} #{p.Id} named, F took nothing: \"{r.LastSay}\"");
            }
            got(null);
        }
        static Vector3 StoreHeap(WoodFireRig r, string kind)
        {
            Vector3 sum = Vector3.zero; int n = 0; foreach (var p in r.W.Pieces) if (!p.Held && p.Kind == kind && Vector3.Distance(p.Mid, r.StoreAt) < 2.2f) { sum += p.Mid; n++; }
            return n > 0 ? sum / n : r.StoreAt;
        }
        // stand ~2.3 m off the fire (the camera over the shoulder sees the fire past the body), crosshair on its middle, X
        static IEnumerator ThrowIn(WoodFireRig r)
        {
            var mid = FireMid(r); var me = Body.position; var away = Xz(me) - Xz(mid); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector2.down;
            var stand = new Vector3(mid.x + away.x * 2.3f, me.y, mid.z + away.y * 2.3f);
            if (Vector2.Distance(Xz(me), Xz(stand)) > 0.4f) yield return Walk(stand, 0.35f);
            yield return AimAt(mid + Vector3.up * 0.05f, 1.2f);
            int h = r.Hands.Count; yield return Tap(Key.G); if (r.Hands.Count == h) Log("STUCK G threw nothing");
        }
        static float Overlap(WoodFireRig r)
        {
            float worst = 0f; var ps = r.W.Pieces;
            for (int a = 0; a < ps.Count; a++) for (int b = a + 1; b < ps.Count; b++)
            {
                if (ps[a].Held || ps[b].Held) continue; WoodFire.Closest(ps[a].A, ps[a].B, ps[b].A, ps[b].B, out var c1, out var c2);
                float pen = WoodFireRig.VisR(ps[a]) + WoodFireRig.VisR(ps[b]) - Vector3.Distance(c1, c2); worst = Mathf.Max(worst, pen);
            }
            return worst;
        }
        static void Wind(float ms) { var s = O.Snow; s.Weather.WindAdd = 0f; float baseMs = s.Weather.WindMs; s.Weather.WindAdd = ms - baseMs; }

        // stills on a timeline: (game s, name, what, since); taken by Ticks when they fall due. Every other still hides the readout
        // (what the director will see); the view stands a little to the side of the fire so the body does not cover it
        static readonly List<(float t, string name, string what, float since)> due = new List<(float, string, string, float)>();
        static string armed; static int armedWait, shotN;
        static void Plan(string tag, string what, float since, params float[] marks) { foreach (var m in marks) due.Add((since + m, $"{tag}_{m:000}s", what, since)); due.Sort((a, b) => a.t.CompareTo(b.t)); }
        static void TakeDue()
        {
            var r = R; if (!r) return;
            if (armed != null) { if (--armedWait <= 0 && still == null) { still = armed; armed = null; } return; }
            if (due.Count == 0 || still != null || r.SceneS < due[0].t) return;
            var d = due[0]; due.RemoveAt(0); Arm(r, d.name, $"{d.what}: +{r.SceneS - d.since:0} s");
        }
        static void Arm(WoodFireRig r, string name, string note)
        {
            r.Note = note; r.DebugShown = shotN++ % 2 == 0; armed = name; armedWait = 2;
            Log($"still {name}{(r.DebugShown ? "" : " (no readout)")}: {note} | {Fires(r)} | {Pile(r)}");
        }
        // GATE-DET: game time stands still while a still is written (how many frames that takes depends on the machine)
        static IEnumerator Shot(string name, string note) { var r = R; yield return Ticks(1); float ts = Time.timeScale; Time.timeScale = 0f; while (armed != null || still != null) yield return Ticks(1); Time.timeScale = ts; Arm(r, name, note); ts = Time.timeScale; Time.timeScale = 0f; while (armed != null || still != null) yield return Ticks(1); Time.timeScale = ts; }
        static Vector3 Side(Vector3 p) { var c = O.Valley.Camera.Cam.transform.right; c.y = 0f; return p + Vector3.up * 0.4f - c.normalized * 1.3f; }
        static IEnumerator Hold(Vector3 p, float till, bool fast = false, bool side = true)
        {
            var r = R; Time.captureDeltaTime = fast ? 0.2f : 1f / 30f;
            do { AimStep(side ? Side(p) : p, 2f); yield return Ticks(1); } while (r.SceneS < till || armed != null || still != null);
            Time.captureDeltaTime = 1f / 30f;
        }
        // stand ~2.3 m off the fire on the store's far side, facing it
        static Vector3 StandOff(WoodFireRig r, Vector3 mid, float m = 2.3f) { var away = Xz(mid) - Xz(r.StoreAt); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector2.down; var a3 = new Vector3(away.y, 0f, -away.x); return new Vector3(mid.x, Body.position.y, mid.z) + a3 * m; }
        static IEnumerator ThrowHere(WoodFireRig r, string kind, Vector3 at)
        {
            // (FIRE2-HOLD: G lobs onto the crosshair: the aim settles on the spot first, as a person closes it by eye)
            yield return AimAt(at, 2.5f); var tp = Top(r);
            int h = r.Hands.Count; yield return Tap(Key.G); if (r.Hands.Count == h) Log($"STUCK G threw no {kind}");
            else if (tp != null) { float give = r.SceneS + 2.5f; while (r.SceneS < give) yield return Ticks(1); Log($"threw the {kind}: it lies {Vector2.Distance(Xz(tp.Mid), Xz(at)):0.00} m from the aim"); }
        }
        static IEnumerator FetchAll(params string[] kinds) { foreach (var k in kinds) { WoodPiece p = null; yield return Fetch(k, x => p = x); if (p == null) Log($"STUCK fetching a {k} (hands {R.Hands.Count}, live {(R.Live != null ? R.Live.Kind : "none")}, screen \"{R.LastSay}\")"); } }
        static WoodPiece Top(WoodFireRig r) => r.Hands.Count > 0 ? r.Hands[r.Hands.Count - 1] : null;
        static float StagedKg(List<WoodPiece> l) { float k = 0f; foreach (var p in l) k += p.Kg; return k; }
        // the pile at the camp: pieces resting within 0.8 m of its middle, their wood, the top
        static string Pile(WoodFireRig r)
        {
            int n = 0; float kg = 0f, top = 0f; foreach (var p in r.W.Pieces) { if (p.Held || p.AllAsh || Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) > 0.8f) continue; n++; kg += p.Kg; top = Mathf.Max(top, p.Mid.y - r.CampAt.y + p.R); }
            return $"pile {n} pieces {kg:0.0} kg top {top:0.00} m";
        }
        static WoodGroup Biggest(WoodFireRig r) { WoodGroup b = null; foreach (var g in r.W.Groups) if (!g.Held && (b == null || g.Kw > b.Kw)) b = g; return b; }
        static bool Flaming(WoodFireRig r) { foreach (var g in r.W.Groups) if (!g.Held && g.Burning > 0) return true; return false; }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || (!fixOne && (!R || !R.Ready))) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (!O || !O.Ready || (!fixOne && (!r || !r.Ready))) { Log("scene not ready"); yield break; }
            SetupKeys(); Time.captureDeltaTime = 1f / 30f; due.Clear(); armed = null; shotN = 0;
            if (!grab) { grab = (r ? r.gameObject : O.gameObject).AddComponent<WoodGateGrabber>(); grab.OnEnd = EndOfFrame; }
            yield return Ticks(10); var startSky = O.Snow.Weather.Kind; Wind(0f); yield return Ticks(5);
            while (!r.Hold || !r.Hold.Ready) yield return Ticks(1);
            if (moverB) { yield return Tap(Key.Tab); moverB = false; }
            Log($"hands: {r.Hold.Mover.Name}");
            if (trunkOnly) goto trunk;
            if (dryOnly) { yield return DryLeg(r); yield break; }
            if (fixOnly) { yield return FixLeg(r); yield break; }
            if (packOnly) { yield return PackLeg(r); yield break; }
            if (shovelOnly) { yield return ShovelLeg(r); yield break; }
            if (smotherOnly) { yield return SmotherLeg(r); yield break; }
            if (emberOnly) { yield return EmberLeg(r); yield break; }
            if (snowOnly) { yield return forestOnly ? ForestLeg(r) : stillsOnly ? DirectorStills(r) : SnowLeg(r); yield break; }
            Log($"start: {startSky}, wind {r.WindMs:0.0} m/s, matches {r.Matches}, pieces {r.W.Pieces.Count}, camp {r.CampAt}, store {r.StoreAt}");

            LegStart("1+2 light and feed");
            // 1 + 2: light the lay; feed a twig, a branch, a log while it catches; stills on the clock
            yield return Feed(r, "", new[] { 0f, 3f, 10f, 30f, 120f });
            LegEnd(); LegStart("3 drying");
            // 3: two snow-wet logs (35% water) put down beside the fire to dry, 0.6 m and 1.0 m from its middle, 5 minutes
            {
                // (HANDS-1 armful rule, Lead 12-13: a log goes alone in empty arms, so one log per trip; Q sets it down where aimed)
                WoodPiece near = null, far = null; var mid = FireMid(r);
                foreach (var m in new[] { 0.6f, 1.0f })
                {
                    WoodPiece lg = null; yield return Fetch("log", x => lg = x); if (lg == null) break;
                    for (int i = 0; i < lg.S.Length; i++) { var sg = lg.S[i]; sg.Water = 0.35f * sg.Kg; lg.S[i] = sg; }
                    var stand = StandOff(r, mid, 1.9f); yield return Walk(stand, 0.3f);
                    var toMe = (Xz(stand) - Xz(mid)).normalized; var side = new Vector2(toMe.y, -toMe.x); var dir = m < 0.8f ? toMe : (toMe * 0.5f + side).normalized;
                    var spot = new Vector3(mid.x + dir.x * m, r.CampAt.y, mid.z + dir.y * m);
                    for (int k = 0; k < 3 && r.Hands.Contains(lg); k++) { yield return AimAt(spot, 1.2f); yield return Tap(Key.Q); }
                    if (r.Hands.Contains(lg)) { Log($"STUCK drying: Q did not set the log down: \"{r.LastSay}\""); break; }
                    if (m < 0.8f) near = lg; else far = lg;
                }
                if (near == null || far == null) Log("STUCK drying: not two logs set down beside the fire");
                else
                {
                    float dn = Vector2.Distance(Xz(near.Mid), Xz(FireMid(r))), df = Vector2.Distance(Xz(far.Mid), Xz(FireMid(r)));
                    Log($"drying: wet logs at {dn:0.00} m and {df:0.00} m from the fire's middle; water {near.Wet * 100f:0}% / {far.Wet * 100f:0}%");
                    yield return Walk(StandOff(r, mid, 2.4f), 0.3f); float at = r.SceneS;
                    foreach (var m in new[] { 0f, 60f, 150f, 300f })
                    {
                        yield return Hold(mid, at + m, true); yield return Shot($"3_dry_{m / 60f:0.0}min", $"drying beside: +{(r.SceneS - at) / 60f:0.0} min");
                        Log($"dry +{m / 60f:0.0} min: log at {dn:0.0} m water {near.Wet * 100f:0}% ({WoodFireRig.State(near)}), log at {df:0.0} m water {far.Wet * 100f:0}% ({WoodFireRig.State(far)}) | {Fires(r)}");
                    }
                    Log($"drying verdict: 0.6 m log 35% -> {near.Wet * 100f:0}%{(near.AnyHot ? " CAUGHT" : "")}, 1.0 m log 35% -> {far.Wet * 100f:0}%{(far.AnyHot ? " CAUGHT" : "")}");
                }
            }
            LegEnd(); LegStart("4-7 big pile, torch, wind, burn down");
            // 4: start over; 15 pieces carried at once, the lay lit, all thrown on within 2 minutes (20 in), then left to burn down;
            //    meanwhile a burning stick taken out as a torch (3 min), and 40 s of 8 m/s wind on the big fire
            {
                r.Setup(); yield return Ticks(10); Wind(0f);
                // (HANDS-1 armful rule, Lead 12-13: no 15 pieces in the arms; they are staged beside the fire first, one per trip,
                // then taken one at a time and thrown on with G; a log goes alone in empty arms)
                var mid = r.CampAt + Vector3.up * 0.05f; var staged = new List<WoodPiece>();
                var standP = StandOff(r, mid); var sideV = Vector3.Cross(Vector3.up, standP - new Vector3(mid.x, standP.y, mid.z)).normalized;
                var stageAt = standP + sideV * 1.3f; stageAt.y = r.CampAt.y; var srng = new System.Random(7);
                foreach (var kind in new[] { "stick", "stick", "log", "log", "log", "log", "log", "log", "branch", "branch", "branch", "branch", "branch", "stick", "stick" })
                {
                    WoodPiece sp = null; yield return Fetch(kind, x => sp = x); if (sp == null) { Log($"STUCK fetching a {kind} for the pile (screen \"{r.LastSay}\")"); continue; }
                    yield return Walk(standP, 0.35f); var sj = new Vector3(((float)srng.NextDouble() - 0.5f) * 0.5f, 0f, ((float)srng.NextDouble() - 0.5f) * 0.5f);
                    for (int t = 0; t < 3 && r.Hands.Contains(sp); t++) { yield return AimAt(stageAt + sj, 1.2f); yield return Tap(Key.Q); }
                    if (r.Hands.Contains(sp)) Log($"STUCK staging the {kind}: \"{r.LastSay}\""); else staged.Add(sp);
                }
                Log($"staged beside the fire: {staged.Count} pieces, {StagedKg(staged):0.0} kg, {Vector2.Distance(Xz(stageAt), Xz(mid)):0.0} m from its middle");
                yield return Walk(standP, 0.3f);
                WoodPiece twig = LayTwig(r); if (twig == null) { Log("STUCK no twig in the lay"); yield break; }
                yield return AimPiece(twig); yield return Tap(Key.C); float lit = r.SceneS; Log($"pile: lay lit, {Pile(r)}");
                yield return Shot("4_pile_lit", "lit, 15 pieces in the hands");
                int k = 0; var rng = new System.Random(5);
                while (staged.Count > 0 && k < 20)
                {
                    yield return Hold(mid, lit + 8f + k * 5.5f, false, false);
                    var p = staged[0]; staged.RemoveAt(0); if (p.Held || p.AnyHot || !r.W.Pieces.Contains(p)) continue;
                    yield return AimPiece(p, 1.2f); int hb = r.Hands.Count; yield return Tap(Key.F);
                    if (r.Hands.Count == hb) { Log($"KNOW pile: F took nothing from the staged {p.Kind} (aimed {(r.Aimed != null ? r.Aimed.Kind : "nothing")}): \"{r.LastSay}\""); continue; }
                    var j = new Vector3(((float)rng.NextDouble() - 0.5f) * 0.25f, 0f, ((float)rng.NextDouble() - 0.5f) * 0.25f);
                    yield return ThrowHere(r, p.Kind, mid + j); k++;
                    if (k == 5 || k == 10) yield return Shot($"4_pile_{k + 5:00}in", $"{k + 5} pieces in: +{r.SceneS - lit:0} s");
                }
                float allIn = r.SceneS; yield return Hold(mid, allIn + 4f); yield return Shot("4_pile_20in", $"20 pieces in: +{allIn - lit:0} s");
                Log($"pile: all in after {allIn - lit:0} s; {Pile(r)}; worst overlap {Overlap(r) * 100f:0.0} cm | {Fires(r)}");
                Plan("4_burn", "left to burn", allIn, 300f, 600f, 1200f);
                // the torch: a burning stick out of the fire, 2.5 m away, held 3 min
                {
                    WoodPiece brand = null; foreach (var p in r.W.Pieces) if (!p.Held && p.AnyBurning && p.Cm <= r.brandMaxCm && (brand == null || p.Kg > brand.Kg)) brand = p;
                    if (brand == null) Log("STUCK no burning stick to take");
                    else
                    {
                        // aim at the burning sticks, fullest first, until the crosshair holds one F can take
                        var sticks = new List<WoodPiece>(); foreach (var p in r.W.Pieces) if (!p.Held && p.AnyBurning && p.Cm <= r.brandMaxCm) sticks.Add(p); sticks.Sort((x, y) => y.Kg.CompareTo(x.Kg));
                        foreach (var c in sticks) { yield return AimPiece(c, 1.2f); if (r.Aimed != null && r.Aimed.AnyBurning && r.Aimed.Cm <= r.brandMaxCm) break; }
                        if (r.Aimed == null || !r.Aimed.AnyBurning || r.Aimed.Cm > r.brandMaxCm) { string st = $"fault_torch_{++faultN:00}"; yield return Shot(st, $"torch: the crosshair names {(r.Aimed != null ? r.Aimed.Kind : "nothing")}"); Log($"KNOW torch: no burning stick named after {sticks.Count} tried (still {st})"); }
                        int h = r.Hands.Count; yield return Tap(Key.F); var torch = r.Hands.Count > h ? Top(r) : null;
                        // GATE-DET: on the fixed clock the crosshair can slip onto the log between the aim and the F; aim again at each stick in turn
                        for (int tryN = 0; torch == null && tryN < sticks.Count; tryN++) { Log($"KNOW torch: F took nothing (aimed {(r.Aimed != null ? r.Aimed.Kind : "nothing")}), aiming again"); yield return AimPiece(sticks[tryN], 1.2f); if (r.Aimed == null || !r.Aimed.AnyBurning || r.Aimed.Cm > r.brandMaxCm) continue; h = r.Hands.Count; yield return Tap(Key.F); torch = r.Hands.Count > h ? Top(r) : null; }
                        if (torch == null) Log($"STUCK F took no burning stick (aimed {(r.Aimed != null ? r.Aimed.Kind : "nothing")})");
                        else
                        {
                            var away = StandOff(r, mid, 4.8f); yield return Walk(away, 0.4f); float t0 = r.SceneS, outAt = -1f; int m = 0;
                            Log($"torch: a {torch.Kind} out of the fire, {WoodFireRig.State(torch)}, {torch.Kg:0.00} kg left");
                            while (r.SceneS - t0 < 200f && outAt < 0f)
                            {
                                if (r.SceneS - t0 >= m * 60f) { yield return Shot($"5_torch_{m}min", $"a torch: +{r.SceneS - t0:0} s"); m++; }
                                var ahead = Body.position + Body.forward * 2f + Vector3.up * 1.2f; AimStep(ahead, 2f); Time.captureDeltaTime = 0.1f; yield return Ticks(1);
                                if (!torch.AnyBurning) outAt = r.SceneS - t0;
                            }
                            Time.captureDeltaTime = 1f / 30f; Log($"torch: flame out after {(outAt < 0f ? ">200" : outAt.ToString("0"))} s, then {WoodFireRig.State(torch)}");
                            yield return Shot("5_torch_out", "the torch out"); yield return Walk(StandOff(r, mid), 0.3f); yield return ThrowHere(r, "torch", mid);
                        }
                    }
                }
                // wind on the big fire: 40 s at 8 m/s, then calm again
                {
                    yield return Hold(mid, r.SceneS + 2f); var g0 = Biggest(r); float kc = g0 != null ? g0.Kw : 0f, hc = g0 != null ? g0.FlameM : 0f;
                    yield return Shot("6_bigfire_calm", "the big fire, calm"); Wind(8f); yield return Hold(mid, r.SceneS + 40f);
                    var g1 = Biggest(r); yield return Shot("6_bigfire_8ms", "the big fire, 8 m/s for 40 s");
                    Log($"wind on the big fire: calm {kc:0} kW flame {hc:0.00} m -> 8 m/s {(g1 != null ? g1.Kw : 0f):0} kW flame {(g1 != null ? g1.FlameM : 0f):0.00} m"); Wind(0f);
                }
                // burn down; when the flames are gone (and after the 20-min still): 30 s of wind on the embers, then a blizzard till out
                float flamesOut = -1f;
                while ((Flaming(r) || due.Count > 0) && r.SceneS - allIn < 3600f)
                {
                    if (flamesOut < 0f && !Flaming(r)) { flamesOut = r.SceneS - allIn; yield return Shot("7_embers", $"no flame after {flamesOut / 60f:0.0} min"); Log($"flames out after {flamesOut / 60f:0.0} real min | {Pile(r)}"); }
                    yield return Hold(mid, Mathf.Min(r.SceneS + 5f, due.Count > 0 ? due[0].t + 0.01f : r.SceneS + 5f), true, true);
                }
                if (flamesOut < 0f) flamesOut = r.SceneS - allIn;
                Log($"left alone: flames out after {flamesOut / 60f:0.0} real min ({Fires(r)})");
                if (r.W.Groups.Count > 0)
                {
                    var e0 = Biggest(r); float ek = e0 != null ? e0.Kw : 0f; yield return Shot("7_embers_calm", "embers, calm");
                    Wind(8f); yield return Hold(mid, r.SceneS + 30f); var e1 = Biggest(r); yield return Shot("7_embers_8ms", "embers, 8 m/s for 30 s");
                    Log($"embers: calm {ek:0.0} kW -> 8 m/s {(e1 != null ? e1.Kw : 0f):0.0} kW");
                    O.Snow.SetWeatherNow(WeatherKind.Blizzard); float b0 = r.SceneS; int bm = 0; Log($"blizzard: wind {r.WindMs:0} m/s, snow {r.FallCmH:0} cm/h");
                    while (r.W.Groups.Count > 0 && r.SceneS - b0 < 1800f)
                    {
                        if (r.SceneS - b0 >= bm * 60f) { yield return Shot($"7_blizzard_{bm}min", $"embers in a blizzard: +{(r.SceneS - b0) / 60f:0} min"); bm++; }
                        yield return Hold(mid, r.SceneS + 2f, true);
                    }
                    Log($"embers in a blizzard: out after {(r.SceneS - b0) / 60f:0.0} real min"); yield return Shot("7_out", "out");
                }
            }
            LegEnd(); LegStart("8 lay at 8 m/s");
            // 8: start over at 8 m/s: the small lay lit, nothing fed: does it take?
            {
                O.Snow.SetWeatherNow(startSky); r.Setup(); yield return Ticks(10); Wind(8f); yield return Ticks(5); Log($"start over: {O.Snow.Weather.Kind}, wind {r.WindMs:0.0} m/s");
                var mid = r.CampAt + Vector3.up * 0.05f; yield return Walk(StandOff(r, mid), 0.3f);
                var twig = LayTwig(r); int m0 = r.Matches;
                for (int a = 0; a < 4 && r.Matches == m0; a++) { if (a > 0) yield return Walk(StandOff(r, mid, 2.3f - 0.3f * a), 0.3f); yield return AimPiece(twig); yield return Tap(Key.C); if (r.Matches == m0) Log($"match try {a + 1} at 8 m/s: not struck (aimed {(r.Aimed != null ? r.Aimed.Kind : "nothing")}; said \"{r.LastSay}\")"); }
                float lit = r.SceneS; Log($"match at 8 m/s: {(r.Matches < m0 ? "struck" : "not struck")}, twig {WoodFireRig.State(twig)}");
                Plan("8_lay_8ms", "the lay lit at 8 m/s", lit, 0f, 10f, 30f, 60f); while (due.Count > 0) yield return Hold(mid, due[0].t + 0.01f);
                int sticks = 0; foreach (var p in r.W.Pieces) if (p.Kind == "stick" && Vector3.Distance(p.Mid, r.CampAt) < 0.4f && p.S[0].Charred) sticks++;
                Log($"8 m/s lay after 60 s: sticks caught {sticks}/2 | {Fires(r)}");
                Wind(0f);
            }
            LegEnd(); LegStart("9 lay at 12 m/s");
            // 9: start over at 12 m/s: the small lay is stripped
            {
                r.Setup(); yield return Ticks(10); Wind(12f); yield return Ticks(5); Log($"start over: wind {r.WindMs:0.0} m/s");
                var mid = r.CampAt + Vector3.up * 0.05f; yield return Walk(StandOff(r, mid), 0.3f);
                var twig = LayTwig(r); int m0 = r.Matches;
                for (int a = 0; a < 4 && r.Matches == m0; a++) { if (a > 0) yield return Walk(StandOff(r, mid, 2.3f - 0.3f * a), 0.3f); yield return AimPiece(twig); yield return Tap(Key.C); }
                float lit = r.SceneS; Log($"match at 12 m/s: {(r.Matches < m0 ? "struck" : "not struck")}");
                Plan("9_lay_12ms", "the lay lit at 12 m/s", lit, 0f, 30f, 60f); while (due.Count > 0) yield return Hold(mid, due[0].t + 0.01f);
                int sticks = 0; foreach (var p in r.W.Pieces) if (p.Kind == "stick" && Vector3.Distance(p.Mid, r.CampAt) < 0.4f && p.S[0].Charred) sticks++;
                Log($"12 m/s lay after 60 s: sticks caught {sticks}/2 | {Fires(r)}");
                Wind(0f);
            }
            // 10: start over; a fire fed; the trunk taken by its far end and walked into the fire (pushed); left 10 min: where it burns,
            //     how far along, is the far end still cold; then taken by the cold end again and pushed 0.6 m further in: the fire grows
            LegEnd();
            trunk:
            LegStart("10 trunk");
            {
                r.Setup(); yield return Ticks(10); Wind(0f);
                yield return Feed(r, "10_", new float[0]);
                for (int k = 0; k < 4; k++) { yield return FetchAll("log"); if (r.Hands.Count == 0) continue; yield return Walk(StandOff(r, r.CampAt), 0.3f); yield return Hold(FireMid(r), r.SceneS + 6f, false, false); yield return ThrowIn(r); }
                var mid = FireMid(r); yield return Hold(mid, r.SceneS + 60f, true);
                WoodPiece tr = null; foreach (var p in r.W.Pieces) if (p.Kind == "trunk") tr = p;
                if (tr == null) Log("STUCK no trunk in the camp");
                else
                {
                    string Segs(WoodPiece p) { var sb = new System.Text.StringBuilder(); foreach (var g in p.S) sb.Append(g.S.ToString()[0]).Append(g.S == SegState.Cold ? $"{g.Heat * 100f:0}" : "").Append(' '); return sb.ToString().TrimEnd(); }
                    float NearM(WoodPiece p) => Mathf.Min(Vector2.Distance(Xz(p.A), Xz(mid)), Vector2.Distance(Xz(p.B), Xz(mid)));
                    // take it by the end away from the fire and push it in: stand behind that end, walk toward the fire
                    IEnumerator PushIn(float endAtM, bool further, string what)
                    {
                        bool aFar = Vector2.Distance(Xz(tr.A), Xz(mid)) > Vector2.Distance(Xz(tr.B), Xz(mid)); var end = aFar ? tr.A : tr.B; var u3 = end - mid; u3.y = 0f; var u = u3.normalized;
                        float Along() => Mathf.Min(Vector2.Dot(Xz(tr.A) - Xz(mid), Xz(u)), Vector2.Dot(Xz(tr.B) - Xz(mid), Xz(u)));
                        if (further) endAtM = Along() - endAtM; Log($"{what}: its inner end {Along():0.00} m out from the fire's middle, to {endAtM:0.00} m");
                        yield return Walk(end + u * 0.75f, 0.25f); yield return AimAt(end - u * 0.12f, 1.2f);
                        if (r.Aimed != tr) { yield return AimPiece(tr); }
                        if (r.Aimed != tr) { string st = $"fault_trunk_{++faultN:00}"; yield return Shot(st, $"{what}: the crosshair names {(r.Aimed != null ? r.Aimed.Kind : "nothing")}, not the trunk"); Log($"KNOW {what}: the crosshair names {(r.Aimed != null ? r.Aimed.Kind : "nothing")}, not the trunk (still {st})"); }
                        Log($"{what}: aimed {(r.Aimed != null ? r.Aimed.Kind : "nothing")}, can take {r.CanTake(r.Aimed, out var why)} {why}");
                        yield return Tap(Key.F); if (r.Dragged != tr) { Log($"STUCK F did not take the trunk: \"{r.LastSay}\""); yield break; }
                        Log($"{what}: took it, ends {Vector2.Distance(Xz(tr.A), Xz(mid)):0.00} / {Vector2.Distance(Xz(tr.B), Xz(mid)):0.00} m from the fire, by the {(r.Dragged == tr && Vector2.Distance(Xz(tr.A), Xz(Body.position)) < Vector2.Distance(Xz(tr.B), Xz(Body.position)) ? "A" : "B")} end");
                        float hold = tr.Len + 0.55f; var to = mid + u * (hold + endAtM); keys.Add(Key.W);
                        for (int k = 0; k < 750 && Vector2.Distance(Xz(Body.position), Xz(to)) > 0.3f && Along() > endAtM + 0.05f; k++)
                        {
                            AimStep(new Vector3(to.x, Body.position.y + 0.2f, to.z), 6f); yield return Ticks(1);
                            if (k % 20 == 0) Log($"  push walk {k}: body {Vector2.Distance(Xz(Body.position), Xz(mid)):0.00} m, facing in {Vector2.Dot(Xz(Body.forward).normalized, -Xz(u)):0.00}, ends A {Vector2.Distance(Xz(tr.A), Xz(mid)):0.00} B {Vector2.Distance(Xz(tr.B), Xz(mid)):0.00}");
                        }
                        keys.Remove(Key.W); yield return Ticks(8);
                        yield return Tap(Key.F); if (r.Dragged != null) Log("STUCK F did not let the trunk go");
                        Log($"{what}: its inner end {Along():0.00} m out from the fire's middle (wanted {endAtM:0.00}), near end {NearM(tr):0.00} m from the fire's middle, {(tr.AnyHot ? "burning" : "cold")} [{Segs(tr)}] | {Fires(r)}");
                    }
                    Log($"trunk: {tr.Kg:0.0} kg, {tr.Len:0.0} m, near end {NearM(tr):0.00} m from the fire | {Fires(r)}");
                    yield return PushIn(0f, false, "trunk pushed in"); float t0 = r.SceneS; var k0 = Biggest(r);
                    yield return Walk(StandOff(r, mid, 2.4f), 0.3f);
                    foreach (var m in new[] { 0f, 60f, 300f, 600f })
                    {
                        yield return Hold(mid, t0 + m, true); yield return Shot($"10_trunk_{m / 60f:0}min", $"a trunk in the fire: +{(r.SceneS - t0) / 60f:0} min");
                        Log($"trunk +{m / 60f:0} min: [{Segs(tr)}] can take {r.CanTake(tr, out _)} (cold end {r.ColdEnd(tr)}) | {Fires(r)}");
                    }
                    var b0 = Biggest(r); float kw0 = b0 != null ? b0.Kw : 0f;
                    yield return PushIn(0.6f, true, "trunk pushed 0.6 m further in"); float t1 = r.SceneS; yield return Walk(StandOff(r, mid, 2.4f), 0.3f);
                    foreach (var m in new[] { 60f, 180f }) { yield return Hold(mid, t1 + m, true); yield return Shot($"10_pushed_{m / 60f:0}min", $"pushed further in: +{(r.SceneS - t1) / 60f:0} min"); }
                    var b1 = Biggest(r); Log($"trunk verdict: far end cold after 10 min {r.ColdEnd(tr) >= 0}; fire {kw0:0.0} kW before the push -> {(b1 != null ? b1.Kw : 0f):0.0} kW 3 min after; [{Segs(tr)}]");
                }
            }
            LegEnd();
            Log($"worst step parts: {r.CostWorstParts}; steps over 1 ms: {r.CostSlow} of {r.CostSteps}, {r.CostSlowGc} of them with a GC in them (GC in any step: {r.CostGc})");
            Log($"cost: {r.CostMs / Mathf.Max(1, r.CostSteps):0.000} ms a step (every {WoodFireRig.StepS:0.0} s), {r.CostMs / Mathf.Max(1, r.CostFrames):0.000} ms a frame on average, worst step {r.CostWorstMs:0.000} ms, at most {maxPieces} pieces, the whole gate");
        }
        // 11 (FIRE step 4): falling snow buries an untended fire. The snow clock is the scene's own (x1); the snow landing on the wood
        //    counts on the burn clock (C). Fires are built in code on sites across the wind (each site's snow reset first) and left
        //    alone; stills: the player is put beside each site.
        //    a: four weathers x campfire, big pile, embers (lee: a 1.2 m wall 1.3 m upwind of each)
        //    b: one 10 min blizzard: campfires behind a 0.7 m and a 1.5 m wall (lee 0.5, 1, 2, 4 m; windward 1 m), in a 0.5 m pit, in the open
        //    c: wind without drift (all the snow packed, no snowfall, 12 m/s): campfire and embers 1 m behind the 1.5 m wall and in the open
        sealed class Site { public string Name; public Vector3 At; public List<WoodPiece> Mine; public float W0, OutS = -1f; }
        static IEnumerator SnowLeg(WoodFireRig r)
        {
            var snow = O.Snow; var to = snow.WindToward; var cross = new Vector3(to.y, 0f, -to.x); var t3 = new Vector3(to.x, 0f, to.y); var camp = r.CampAt;
            Vector3 At(float c, float d) { var q = camp + cross * c + t3 * d; q.y = snow.Field.Data.SurfaceHeight(q.x, q.z); return q; }
            // the valley's own rises shelter some sites more than any wall: each site (each wall) stands on ground levelled 26 m upwind
            // to 6 m downwind, 4 m either side, so the shelter it gets is the wall's (the drift's shelter looks 20 m upwind)
            foreach (var c in new[] { 6f, 15f, 24f, -10f, -24f, -36f, -44f }) Level(snow.Field.Data, At(c, 0f), cross, t3);
            Log($"snow leg: wind toward {snow.WindDeg:0} deg, snow clock x{snow.TimeScale:0}, burn clock x{r.Fire.burnSpeed:0}");
            // a
            var kinds = new[] { "campfire", "pile", "embers" }; var skies = new (string tag, WeatherKind sky, float wind, bool wall)[] { ("light", WeatherKind.Snowfall, 1f, false), ("heavy", WeatherKind.Blizzard, 3f, false), ("blizzard", WeatherKind.Blizzard, -1f, false), ("lee", WeatherKind.Blizzard, -1f, true) };
            foreach (var c in skies)
            {
                var sites = new List<Site>(); for (int k = 0; k < 3; k++) sites.Add(new Site { Name = $"11a_{c.tag}_{kinds[k]}", At = At(6f + 9f * k, 0f) });
                if (c.wall) foreach (var s in sites) Wall(snow, s.At - t3 * 1.5f, 1.2f, 3f);
                yield return Sites(r, sites, kinds, c.sky, c.wind, 1200f, null);
            }
            // b
            {
                var sites = new List<Site>(); float[] lee = { 0.5f, 1f, 2f, 4f }, along = { -2.25f, -0.75f, 0.75f, 2.25f };
                foreach (var (h, c0) in new[] { (0.7f, -10f), (1.5f, -24f) })
                {
                    var wc = At(c0, 0f); Wall(snow, wc, h, 6f);
                    for (int k = 0; k < 4; k++) sites.Add(new Site { Name = $"11b_wall{h * 10f:00}_lee{lee[k] * 10f:00}", At = At(c0 + along[k], 0.2f + lee[k]) });
                    sites.Add(new Site { Name = $"11b_wall{h * 10f:00}_windward10", At = At(c0, -1.2f) });
                }
                sites.Add(new Site { Name = "11b_pit", At = At(-36f, 0f) }); sites.Add(new Site { Name = "11b_open", At = At(-44f, 0f) });
                var fires = new string[sites.Count]; for (int k = 0; k < fires.Length; k++) fires[k] = "campfire";
                yield return Sites(r, sites, fires, WeatherKind.Blizzard, -1f, 600f, sites[sites.Count - 2]);
            }
            // c
            {
                var d = snow.Field.Data; for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) { float l = d.LooseAt(i, j); if (l > 0f) d.SetSnow(i, j, 0f, d.PackedAt(i, j) + l); }
                d.MarkSnowChanged(0, 0, d.Nx - 1, d.Nz - 1);
                var sites = new List<Site> { new Site { Name = "11c_wall15_lee10_campfire", At = At(-24.75f, 1.2f) }, new Site { Name = "11c_wall15_lee10_embers", At = At(-23.25f, 1.2f) },
                    new Site { Name = "11c_open_campfire", At = At(-44f, 3f) }, new Site { Name = "11c_open_embers", At = At(-41f, 3f) } };
                yield return Sites(r, sites, new[] { "campfire", "embers", "campfire", "embers" }, WeatherKind.Calm, 12f, 600f, null, false);
            }
            snow.SetWeatherNow(WeatherKind.Calm); Wind(0f);
        }
        // one run: the weather set, each site's snow reset (15 cm loose; the pit: 60 cm with a 0.5 m deep pit), its fire built, left
        // till all are out or capS; stills at 0, 5 min and the end beside each site
        // 12: four stills the director can read: a 1.5 m wall (4 m long) in a blizzard, a campfire 0.5 m behind it and one 2 m behind
        //     another, one in a 0.5 m pit, one in the open, at 8 min. A free camera 3 m off, three-quarter from the lee side, 1.2 m over the snow, no readout, no flakes in the air, the body hidden; the weather, the fog and the snow on the ground as they are
        static IEnumerator DirectorStills(WoodFireRig r)
        {
            var snow = O.Snow; var to = snow.WindToward; var cross = new Vector3(to.y, 0f, -to.x); var t3 = new Vector3(to.x, 0f, to.y); var camp = r.CampAt;
            Vector3 At(float c, float d) { var q = camp + cross * c + t3 * d; q.y = snow.Field.Data.SurfaceHeight(q.x, q.z); return q; }
            foreach (var c in new[] { -10f, -24f, -36f, -44f }) Level(snow.Field.Data, At(c, 0f), cross, t3);
            Wall(snow, At(-10f, 0f), 1.5f, 4f); Wall(snow, At(-24f, 0f), 1.5f, 4f);
            var sites = new List<Site> { new Site { Name = "12_wall15_lee05", At = At(-10f, 0.7f) }, new Site { Name = "12_wall15_lee20", At = At(-24f, 2.2f) },
                new Site { Name = "12_pit", At = At(-36f, 0f) }, new Site { Name = "12_open", At = At(-44f, 0f) } };
            var looks = new[] { At(-10f, 0.35f), At(-24f, 1.1f), At(-36f, 0f), At(-44f, 0f) };
            director = (rr, ss) => DirectorShots(rr, ss, looks, cross, t3);
            yield return Sites(r, sites, new[] { "campfire", "campfire", "campfire", "campfire" }, WeatherKind.Blizzard, -1f, DirectorAtS + 5f, sites[2]);
            director = null; snow.SetWeatherNow(WeatherKind.Calm); Wind(0f);
        }
        static System.Func<WoodFireRig, List<Site>, IEnumerator> director; const float DirectorAtS = 480f; // at 5 min the 0.5 m fire is still dying and the open one still at 1 kW: 8 min shows how each ends
        static IEnumerator DirectorShots(WoodFireRig r, List<Site> sites, Vector3[] looks, Vector3 cross, Vector3 t3, string suffix = "_8min")
        {
            var fc = O.Valley.Camera; var cam = fc.Cam.transform; fc.enabled = false; bool dbg = r.DebugShown; r.DebugShown = false; string note = r.Note; r.Note = "";
            var off = new List<Behaviour>(); foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.enabled) { c.enabled = false; off.Add(c); }
            var hid = new List<Renderer>(); foreach (var x in Body.GetComponentsInChildren<Renderer>()) if (x.enabled) { x.enabled = false; hid.Add(x); }
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) if (ps.gameObject.name == "Falling snow") { var pr = ps.GetComponent<ParticleSystemRenderer>(); if (pr && pr.enabled) { pr.enabled = false; hid.Add(pr); } }
            // a thin dark stake 1.2 m tall stands on the ground the fire was built on (shots only): what shows of it is how deep the snow lies over the wood
            var stakeMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.12f, 0.12f, 0.13f) }; var stakes = new List<GameObject>();
            foreach (var s in sites) { var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder); g.name = "gate stake"; Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial = stakeMat; g.transform.localScale = new Vector3(0.03f, 0.6f, 0.03f); g.transform.position = s.At + Vector3.up * 0.55f + Vector3.Cross(Vector3.up, t3) * 0.35f; stakes.Add(g); }
            for (int k = 0; k < sites.Count; k++)
            {
                // three-quarter from the lee side (the wall end-on to the left, the drift and the fire in front), 3 m off, 1.2 m over the highest snow between
                var s = sites[k]; var dg = O.Snow.Field.Data; var look = looks[k]; look.y = dg.SurfaceHeight(look.x, look.z); var from = look + (cross * 0.8f + t3 * 0.6f) * 3f;
                float top = 0f; for (float u = 0f; u <= 1.001f; u += 0.1f) { var q = Vector3.Lerp(from, look, u); top = Mathf.Max(top, dg.SurfaceHeight(q.x, q.z)); } from.y = top + 1.2f;
                cam.position = from; cam.LookAt(look + Vector3.up * 0.3f); yield return Ticks(3);
                Log($"still {s.Name}{suffix} (director): {SnowOn(r, s.Mine, s.At)} | fire {(HotOf(s.Mine, r) ? "alight" : "out")}");
                still = $"{s.Name}{suffix}"; while (still != null) yield return Ticks(1);
            }
            foreach (var g in stakes) Object.DestroyImmediate(g); Object.DestroyImmediate(stakeMat);
            foreach (var x in hid) x.enabled = true; foreach (var c in off) c.enabled = true; fc.enabled = true; r.DebugShown = dbg; r.Note = note; yield return Ticks(2);
        }
        static IEnumerator Sites(WoodFireRig r, List<Site> sites, string[] kinds, WeatherKind sky, float wind, float capS, Site pit, bool reset = true)
        {
            var snow = O.Snow; r.Setup(); yield return Ticks(10);
            snow.SetWeatherNow(sky); if (wind >= 0f) Wind(wind); else snow.Weather.WindAdd = 0f; yield return Ticks(3);
            r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f);
            for (int k = 0; k < sites.Count; k++)
            {
                var s = sites[k];
                if (reset) ResetSnow(snow.Field, s.At, s == pit ? 3f : 1.6f, s == pit ? 0.6f : 0.15f);
                if (s == pit) Pit(snow.Field, s.At, 0.6f, 1.2f, 0.5f);
                s.At.y = snow.Field.Data.SurfaceHeight(s.At.x, s.At.z); s.Mine = BuildFire(r, s.At, kinds[k]); s.W0 = WaterShare(s.Mine);
            }
            float t0s = r.SceneS; Log($"run {sites[0].Name}..: {snow.Weather.Kind}, wind {r.WindMs:0} m/s, snow {r.FallCmH:0} cm/h, {sites.Count} fires");
            if (director == null) yield return SiteShots(r, sites, "0min"); bool shot5 = false;
            while (r.SceneS - t0s < capS)
            {
                yield return Hold(Body.position + Body.forward * 3f, r.SceneS + 5f, true, false);
                bool any = false; foreach (var s in sites) { if (s.OutS < 0f && !HotOf(s.Mine, r)) s.OutS = r.SceneS - t0s; any |= s.OutS < 0f; }
                if (!shot5 && r.SceneS - t0s >= (director != null ? DirectorAtS : 300f)) { shot5 = true; yield return director != null ? director(r, sites) : SiteShots(r, sites, "5min"); }
                if (!any) break;
            }
            if (director == null) yield return SiteShots(r, sites, "end");
            foreach (var s in sites)
            {
                float kw = 0f; foreach (var p in s.Mine) if (r.W.Pieces.Contains(p)) foreach (var g in p.S) kw += g.Kw;
                float sh = new GridWoodSnow(snow.Field).ShelterAt(Xz(s.At));
                Log($"{s.Name}: {(s.OutS < 0f ? $"ALIGHT at {(r.SceneS - t0s) / 60f:0} min, {kw:0.0} kW" : $"out after {s.OutS / 60f:0.0} min")} | {SnowOn(r, s.Mine, s.At)} | wood water {s.W0:P0} -> {WaterShare(s.Mine):P0} | drift shelter {sh:0.00} (wind on it {r.WindMs * (1f - sh):0.0} m/s)");
            }
        }
        static IEnumerator SiteShots(WoodFireRig r, List<Site> sites, string when)
        {
            var me = Body.position; float yaw = Body.eulerAngles.y;
            foreach (var s in sites)
            {
                var side = O.Snow.WindToward; var from = s.At + new Vector3(-side.y, 0f, side.x) * 2.4f - new Vector3(side.x, 0f, side.y) * 0.6f;
                from.y = O.Snow.Field.Data.SurfaceHeight(from.x, from.z); var f = s.At - from; O.Move.Place(from, Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg);
                yield return Ticks(3); yield return AimAt(s.At + Vector3.up * 0.15f, 0.8f);
                yield return Shot($"{s.Name}_{when}", $"{s.Name}: {when}, {SnowOn(r, s.Mine, s.At)}");
            }
            O.Move.Place(me, yaw); yield return Ticks(3);
        }
        static bool HotOf(List<WoodPiece> ps, WoodFireRig r) { foreach (var p in ps) { if (!r.W.Pieces.Contains(p)) continue; foreach (var s in p.S) if (s.S == SegState.Burning || (s.S == SegState.Ember && s.Heat >= 0.3f)) return true; } return false; }
        // ramp: the levelled strip meets the ground round it over 4 m (no step at its edge the walker cannot climb)
        static void Level(GroundData d, Vector3 at, Vector3 cross, Vector3 t3, bool ramp = false)
        {
            float h = d.GroundAt(0, 0); d.Nearest(at.x, at.z, out int ci, out int cj); h = d.GroundAt(ci, cj); int n = 0;
            float r = ramp ? 31f : 27f; d.Nearest(at.x - r, at.z - r, out int i0, out int j0); d.Nearest(at.x + r, at.z + r, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                var q = d.PointAt(i, j) - at; float a = Vector3.Dot(q, t3), c = Vector3.Dot(q, cross);
                float w = 1f;
                if (ramp) { float ac = Mathf.Abs(c); w = Mathf.Clamp01((8f - ac) / 4f) * (a < -26f ? Mathf.Clamp01((a + 30f) / 4f) : a > 6f ? Mathf.Clamp01((10f - a) / 4f) : 1f); if (w <= 0f) continue; }
                else if (a < -26f || a > 6f || Mathf.Abs(c) > 4f) continue;
                float dh = (h - d.GroundAt(i, j)) * w; if (Mathf.Abs(dh) > 1e-4f) { d.ChangeGround(i, j, dh); n++; }
            }
            Log($"levelled {n} ground points round {at} to {h:0.00} m");
        }
        // a pit dug in the snow: `deep` less snow inside rIn, sloping back up to the snow round it at rOut
        static void Pit(SnowField f, Vector3 at, float rIn, float rOut, float deep)
        {
            var d = f.Data; d.Nearest(at.x - rOut, at.z - rOut, out int i0, out int j0); d.Nearest(at.x + rOut, at.z + rOut, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float m = Vector2.Distance(Xz(d.PointAt(i, j)), Xz(at)); if (m >= rOut) continue;
                float cut = deep * Mathf.Clamp01((rOut - m) / (rOut - rIn)); d.SetSnow(i, j, Mathf.Max(0f, d.LooseAt(i, j) - cut), d.PackedAt(i, j));
            }
            d.MarkSnowChanged(i0, j0, i1, j1);
        }
        // a wall across the wind, centred at c: h high, len long, 0.4 m thick; the drift's own wall (its cells blocked, its top shelters)
        static void Wall(SnowRig snow, Vector3 c, float h, float len)
        {
            float g = snow.Field.Data.SurfaceHeight(c.x, c.z) - snow.Field.DepthAt(c.x, c.z);
            snow.Field.SetWall(c, snow.WindDeg, len, 0.4f, g + h);
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube); box.name = "Gate wall"; Object.Destroy(box.GetComponent<Collider>());
            box.transform.SetPositionAndRotation(new Vector3(c.x, g + (h - 0.2f) * 0.5f, c.z), Quaternion.Euler(0f, snow.WindDeg, 0f)); box.transform.localScale = new Vector3(len, h + 0.2f, 0.4f);
            Log($"wall: {h:0.0} m high, {len:0} m long at {c}, across the wind");
        }
        static void ResetSnow(SnowField f, Vector3 at, float rad, float depth)
        {
            var d = f.Data; d.Nearest(at.x - rad, at.z - rad, out int i0, out int j0); d.Nearest(at.x + rad, at.z + rad, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { var p = d.PointAt(i, j); if (Vector2.Distance(Xz(p), Xz(at)) <= rad && !f.WallAt(d.Index(i, j))) d.SetSnow(i, j, depth, 0f); }
            d.MarkSnowChanged(i0, j0, i1, j1);
        }
        static List<WoodPiece> BuildFire(WoodFireRig r, Vector3 at, string kind)
        {
            var list = new List<WoodPiece>(); at.y = r.RestY(at, at, 0f, null);
            WoodPiece Put(string k, float yaw, Vector3 off) { float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == k) len = x.len; var p = r.W.Make(k, 0.1f, at, at + Vector3.forward * len); r.W.Pieces.Add(p); r.PlaceAt(p, at + off, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward); list.Add(p); return p; }
            if (kind == "pile") { for (int k = 0; k < 8; k++) Put("log", k % 2 == 0 ? 0f : 90f, new Vector3((k % 3 - 1) * 0.12f, 0f, (k / 3 - 1) * 0.12f)); for (int k = 0; k < 6; k++) Put("branch", 30f * k, Vector3.zero); for (int k = 0; k < 6; k++) Put("stick", 60f * k + 15f, Vector3.zero); }
            else { Put("log", 0f, new Vector3(-0.09f, 0f, 0f)); Put("log", 0f, new Vector3(0.09f, 0f, 0f)); Put("branch", 90f, Vector3.zero); Put("stick", 45f, Vector3.zero); Put("stick", 135f, Vector3.zero); }
            foreach (var p in list) for (int i = 0; i < p.S.Length; i++)
            {
                var s = p.S[i]; s.Heat = 1f; s.Charred = true;
                if (kind == "embers") { s.S = SegState.Ember; s.Kg = Mathf.Min(s.Kg, 0.12f * s.Kg0); s.Water = Mathf.Min(s.Water, 0.1f * s.Kg); } else s.S = SegState.Burning;
                p.S[i] = s;
            }
            return list;
        }
        static bool HotNear(WoodFireRig r, Vector3 at) { foreach (var p in r.W.Pieces) { if (p.Held || Vector2.Distance(Xz(p.Mid), Xz(at)) > 1.5f) continue; foreach (var s in p.S) if (s.S == SegState.Burning || (s.S == SegState.Ember && s.Heat >= 0.3f)) return true; } return false; }
        static float WaterShare(List<WoodPiece> ps) { float w = 0f, k = 0f; foreach (var p in ps) foreach (var s in p.S) { if (s.S == SegState.Ash) continue; w += s.Water; k += s.Kg; } return k > 0f ? w / k : 0f; }
        // the snow on the fire: over the wood's top (mean of what is left), in the middle, and how much of it is buried
        static string SnowOn(WoodFireRig r, List<WoodPiece> ps, Vector3 at)
        {
            var d = O.Snow.Field.Data; float over = 0f, cover = 0f; int n = 0, b = 0;
            foreach (var p in ps) { if (!r.W.Pieces.Contains(p)) continue; for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; if (s.S == SegState.Ash) continue; n++; over += Mathf.Max(0f, d.SurfaceHeight(s.At.x, s.At.z) - (s.At.y + WoodFire.SegR(p, i))); cover += s.Cover; if (s.Buried) b++; } }
            if (n == 0) return $"all ash, snow in the middle {O.Snow.Field.DepthAt(at.x, at.z) * 100f:0} cm";
            return $"snow over the wood {over / n * 100f:0.0} cm, in the middle {O.Snow.Field.DepthAt(at.x, at.z) * 100f:0} cm, covered {cover / n:P0}, buried {(float)b / n:P0}";
        }
        static float HandsKg(WoodFireRig r) { float k = 0f; foreach (var h in r.Hands) k += h.Kg; return k; }
        static WoodPiece LayTwig(WoodFireRig r) { WoodPiece twig = null; foreach (var p in r.W.Pieces) if (p.Kind == "twig" && !p.Held && Vector3.Distance(p.Mid, r.CampAt) < 0.3f && (twig == null || p.Mid.y < twig.Mid.y)) twig = p; return twig; }
        // carry the wood, light the lay, feed it on a clock (twig at +12 s, two sticks, the branch at +30 s, the log at +50 s, a second log at +60 s)
        static IEnumerator Feed(WoodFireRig r, string pre, float[] marks)
        {
            // (FIRE2-HOLD: the armful takes light pieces only; a log is always the one held piece: the logs are fetched one a trip)
            yield return FetchAll("branch", "stick", "stick", "twig");
            yield return Walk(StandOff(r, r.CampAt), 0.3f);
            var twig = LayTwig(r); if (twig == null) { Log("STUCK no twig in the lay"); yield break; }
            yield return AimPiece(twig);
            int m0 = r.Matches; yield return Tap(Key.C); float lit = r.SceneS; Log($"match: {(r.Matches < m0 ? "struck" : "not struck")} (aimed {(r.Aimed != null ? r.Aimed.Kind : "nothing")})");
            Plan(pre + "1_lay", "the lay lit", lit, marks);
            var mid = r.CampAt + Vector3.up * 0.05f; var at = new Dictionary<int, (string kind, float t)>();
            foreach (var (kind, t, withStills) in new[] { ("twig", 12f, true), ("stick", 18f, false), ("stick", 22f, false), ("branch", 30f, true), ("log", 50f, true), ("log", 60f, false) })
            {
                yield return Hold(mid, lit + t);
                if (kind == "log" && r.Hands.Count == 0) { yield return FetchAll("log"); yield return Walk(StandOff(r, r.CampAt), 0.3f); }
                var p = Top(r); if (p == null || p.Kind != kind) { Log($"STUCK hands top is {(p != null ? p.Kind : "none")}, wanted {kind}"); continue; }
                yield return ThrowHere(r, kind, FireMid(r) + Vector3.up * 0.05f); float tIn = r.SceneS; if (withStills) { Plan($"{pre}2_{kind}", $"a {kind} in", tIn, marks); at[p.Id] = (kind, tIn); }
            }
            while (due.Count > 0) yield return Hold(mid, due[0].t + 0.01f, due[0].t - r.SceneS > 20f);
            foreach (var p in r.W.Pieces) if (at.TryGetValue(p.Id, out var a)) Log($"{pre}{a.kind}: caught after {(r.CaughtAfter.TryGetValue(p.Id, out var c) ? c.ToString("0.0") + " s" : "never")} ({WoodFireRig.State(p)})");
            Log($"{pre}fed: {Fires(r)}");
        }
        static void EndOfFrame()
        {
            if (!running || still == null || !Application.isPlaying) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null;
        }
    }
    public sealed class WoodGateGrabber : MonoBehaviour
    {
        public System.Action OnEnd;
        void OnEnable() => StartCoroutine(Loop());
        IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; OnEnd?.Invoke(); } }
    }
}
