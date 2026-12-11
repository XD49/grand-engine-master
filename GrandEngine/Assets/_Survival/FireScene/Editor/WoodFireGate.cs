using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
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
    //   1 light the lay with one match; stills 0, 3, 10, 30, 120 s
    //   2 feed a twig, a branch, a log one by one; stills 0, 3, 10, 30, 120 s after each
    //   3 lay a log and a branch beside the fire to dry; 5 min; stills 0, 1, 3, 5 min
    //   4 feed until 20 pieces are in; stills at 5, 10, 15, 20; the pile checked for overlap
    //   5 leave it: the real minutes to embers and to out
    //   6 start over at 8 m/s: light the lay, feed a twig, a branch, a log; stills
    public static class WoodFireGate
    {
        const string Dir = "../reports/playtest/2026-12-12_firewood/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, hooked; static int errors; static double t0; const double limitS = 3000;
        static readonly List<string> results = new List<string>(); static InputSettings oldSettings, editSettings;
        static Keyboard kb; static Mouse mouse; static readonly HashSet<Key> keys = new HashSet<Key>(); static Vector2 look; static float pitchSign = 1f;
        static string still; static WoodGateGrabber grab; static string sayWas = "";
        static double msSum, msWorst; static int msN, maxPieces;

        [MenuItem("Survival/FIRE-WOOD-1 gate (real keys)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("WOODGATE: stop Play first"); return; }
            running = true; errors = 0; results.Clear(); msSum = msWorst = 0; msN = 0; maxPieces = 0;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(WoodFireSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("WOODGATE " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            if (oldSettings) InputSystem.settings = oldSettings; CursorGate.Driven = false; if (hooked) Hook(false);
            Time.captureDeltaTime = 0f;
            Debug.Log($"WOODGATE done ({why}), errors {errors}\n" + string.Join("\n", results));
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
        static void Said() { var r = R; if (r && r.LastSay != sayWas) { sayWas = r.LastSay; Log($"[{r.SceneS:0.0} s] screen: \"{sayWas}\""); } }
        static IEnumerator Ticks(int n) { for (int k = 0; k < n; k++) { Said(); TakeDue(); yield return null; } }
        static IEnumerator Tap(Key key) { keys.Add(key); yield return Ticks(2); keys.Remove(key); yield return Ticks(4); }
        // turn the view (mouse) so the crosshair is on p: yaw and pitch, a few degrees a frame
        static bool AimStep(Vector3 p, float maxDeg = 5f)
        {
            var cam = O.Valley.Camera; var tr = cam.Cam.transform; var s = cam.Settings; if (s == null) return true;
            var d = p - tr.position; var f = tr.forward;
            float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
            float pitchErr = Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) * Mathf.Rad2Deg - Mathf.Asin(Mathf.Clamp(d.normalized.y, -1f, 1f)) * Mathf.Rad2Deg; // + = look lower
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
                if (k == 3 && err > lastErr + 0.5f) { pitchSign = -pitchSign; Log("aim: pitch sign flipped"); }
                if (k == 2) lastErr = err;
            }
        }
        static IEnumerator Walk(Vector3 to, float within, float maxS = 20f)
        {
            int n = Mathf.CeilToInt(maxS * 30f); keys.Add(Key.W);
            for (int k = 0; k < n && Vector2.Distance(Xz(Body.position), Xz(to)) > within; k++) { AimStep(new Vector3(to.x, Body.position.y + 0.2f, to.z), 6f); yield return Ticks(1); }
            keys.Remove(Key.W); yield return Ticks(8);
            if (Vector2.Distance(Xz(Body.position), Xz(to)) > within + 0.3f) Log($"STUCK walking: {Vector2.Distance(Xz(Body.position), Xz(to)):0.0} m off");
        }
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
        static WoodPiece TopOf(WoodFireRig r, string kind, Vector3 near)
        {
            WoodPiece best = null; float bs = -1e9f;
            foreach (var p in r.W.Pieces) { if (p.Held || p.Kind != kind || p.AnyHot || p.AllAsh) continue; float d = Vector2.Distance(Xz(p.Mid), Xz(near)); if (d > 1.2f) continue; float sc = p.Mid.y * 3f - d; if (sc > bs) { bs = sc; best = p; } }
            return best;
        }
        // walk to a piece of this kind in the store, crosshair on it, F
        static IEnumerator Fetch(string kind, System.Action<WoodPiece> got)
        {
            var r = R; var p = TopOf(r, kind, StoreHeap(r, kind)); if (p == null) { Log($"STUCK no {kind} left in the store"); got(null); yield break; }
            yield return Walk(p.Mid, 1.1f); yield return AimAt(p.Mid, 1.5f);
            for (int k = 0; k < 4 && r.Aimed != p; k++) { yield return AimAt(p.Mid + Vector3.up * 0.01f, 0.5f); }
            if (r.Aimed != p) Log($"KNOW the crosshair named {(r.Aimed != null ? r.Aimed.Kind : "nothing")}, not the {kind}");
            int h = r.Hands.Count; yield return Tap(Key.F); got(r.Hands.Count > h ? r.Hands[r.Hands.Count - 1] : null);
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
            int h = r.Hands.Count; yield return Tap(Key.X); if (r.Hands.Count == h) Log("STUCK X threw nothing");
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

        // stills on a timeline: (game s, name, what, since); taken by Ticks the frame they fall due (the view held on the fire)
        static readonly List<(float t, string name, string what, float since)> due = new List<(float, string, string, float)>();
        static void Plan(string tag, string what, float since, params float[] marks) { foreach (var m in marks) due.Add((since + m, $"{tag}_{m:000}s", what, since)); due.Sort((a, b) => a.t.CompareTo(b.t)); }
        static void TakeDue()
        {
            var r = R; if (!r || due.Count == 0 || still != null || r.SceneS < due[0].t) return;
            var d = due[0]; due.RemoveAt(0); r.Note = $"{d.what}: +{r.SceneS - d.since:0} s"; still = d.name;
            Log($"still {d.name}: {r.Note} | {Fires(r)}");
        }
        static IEnumerator Hold(Vector3 p, float till, bool fast = false)
        {
            var r = R; Time.captureDeltaTime = fast ? 0.2f : 1f / 30f;
            while (r.SceneS < till) { AimStep(p, 2f); yield return Ticks(1); }
            Time.captureDeltaTime = 1f / 30f;
        }
        // stand ~2.3 m off the fire on the store's far side, facing it
        static Vector3 StandOff(WoodFireRig r, Vector3 mid, float m = 2.3f) { var away = Xz(mid) - Xz(r.StoreAt); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector2.down; var a3 = new Vector3(away.y, 0f, -away.x); return new Vector3(mid.x, Body.position.y, mid.z) + a3 * m; }
        static IEnumerator ThrowHere(WoodFireRig r, string kind)
        {
            yield return AimAt(FireMid(r) + Vector3.up * 0.05f, 0.6f);
            int h = r.Hands.Count; yield return Tap(Key.X); if (r.Hands.Count == h) Log($"STUCK X threw no {kind}");
        }
        static IEnumerator FetchAll(params string[] kinds) { foreach (var k in kinds) { WoodPiece p = null; yield return Fetch(k, x => p = x); if (p == null) Log($"STUCK fetching a {k}"); } }
        static WoodPiece Top(WoodFireRig r) => r.Hands.Count > 0 ? r.Hands[r.Hands.Count - 1] : null;

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (!r || !r.Ready) { Log("Survival_Fire2 not ready"); yield break; }
            SetupKeys(); Time.captureDeltaTime = 1f / 30f; due.Clear();
            if (!grab) { grab = r.gameObject.AddComponent<WoodGateGrabber>(); grab.OnEnd = EndOfFrame; }
            yield return Ticks(10); Wind(0f); yield return Ticks(5);
            yield return Tap(Key.I); // the readout on the stills
            Log($"start: wind {r.WindMs:0.0} m/s, matches {r.Matches}, pieces {r.W.Pieces.Count}, camp {r.CampAt}, store {r.StoreAt}");

            // 1 + 2: carry a log, a log, a branch, two sticks, a twig; light the lay; feed while it catches, the stills on the clock
            yield return Feed(r, "", 0f, new[] { 0f, 3f, 10f, 30f, 120f });
            // 3: a log and a branch put down 0.7 m from the fire's middle to dry, 5 minutes
            {
                yield return FetchAll("log", "branch"); var lg = r.Hands.Count > 1 ? r.Hands[r.Hands.Count - 2] : null; var br = Top(r);
                var mid = FireMid(r); var stand = StandOff(r, mid, 2.1f); yield return Walk(stand, 0.3f);
                var toMe = (Xz(stand) - Xz(mid)).normalized; var spot = new Vector3(mid.x + toMe.x * 0.7f, mid.y, mid.z + toMe.y * 0.7f); spot.y = r.CampAt.y;
                yield return AimAt(spot, 1f); yield return Tap(Key.Q); yield return AimAt(spot, 0.3f); yield return Tap(Key.Q);
                if (lg == null || br == null) { Log("STUCK drying: not both in the hands"); }
                else
                {
                    Log($"drying: log {Vector2.Distance(Xz(lg.Mid), Xz(FireMid(r))):0.00} m, branch {Vector2.Distance(Xz(br.Mid), Xz(FireMid(r))):0.00} m from the fire's middle; water log {lg.Wet * 100f:0}%, branch {br.Wet * 100f:0}% | {Fires(r)}");
                    yield return Walk(StandOff(r, mid, 2.4f), 0.3f); float at = r.SceneS;
                    foreach (var m in new[] { 0f, 60f, 180f, 300f })
                    {
                        yield return Hold(mid, at + m, true); r.Note = $"drying beside: +{(r.SceneS - at) / 60f:0.0} min"; still = $"3_dry_{m / 60f:0}min"; yield return Ticks(3);
                        float h = 0f; foreach (var s in lg.S) h = Mathf.Max(h, s.Heat); float hb = 0f; foreach (var s in br.S) hb = Mathf.Max(hb, s.Heat);
                        Log($"dry +{m / 60f:0} min: log {WoodFireRig.State(lg)} heat {h * 100f:0}% water {lg.Wet * 100f:0}%, branch {WoodFireRig.State(br)} heat {hb * 100f:0}% water {br.Wet * 100f:0}% | {Fires(r)}");
                    }
                    Log($"drying verdict: log {(lg.AnyHot ? "CAUGHT" : "never caught")}, branch {(br.AnyHot ? "CAUGHT" : "never caught")}");
                }
            }
            // 4: to 20 pieces in (the lay's 5 + 6 fed = 11), carried 3 at a time, thrown from beside the fire
            {
                int inFire = 11; var batches = new[] { new[] { "log", "branch", "stick" }, new[] { "log", "branch", "stick" }, new[] { "log", "branch", "stick" } };
                foreach (var b in batches)
                {
                    yield return FetchAll(b); yield return Walk(StandOff(r, FireMid(r)), 0.35f);
                    while (r.Hands.Count > 0) { var k = Top(r).Kind; yield return ThrowHere(r, k); inFire++; yield return Ticks(30); }
                    yield return Ticks(30); r.Note = $"{inFire} pieces in"; still = $"4_pile_{inFire:00}"; yield return Ticks(3);
                    Log($"pile {inFire}: {Fires(r)} worst overlap {Overlap(r) * 100f:0.0} cm");
                }
            }
            // 5: left alone
            {
                float at = r.SceneS, flamesOut = -1f; var mid = FireMid(r); int shot = 0;
                while (r.W.Groups.Count > 0 && r.SceneS - at < 3600f)
                {
                    bool burning = false; foreach (var g in r.W.Groups) if (g.Burning > 0) burning = true;
                    if (!burning && flamesOut < 0f) { flamesOut = r.SceneS - at; r.Note = $"left alone: no flame after {flamesOut / 60f:0.0} min"; still = "5_embers"; Log($"flames out: {Fires(r)}"); }
                    if (r.SceneS - at >= shot * 300f && still == null) { r.Note = $"left alone: +{(r.SceneS - at) / 60f:0.0} min"; still = $"5_alone_{shot * 5:00}min"; Log($"alone +{shot * 5} min: {Fires(r)}"); shot++; }
                    Time.captureDeltaTime = still != null ? 1f / 30f : 0.5f; AimStep(mid, 2f); yield return Ticks(1);
                }
                Time.captureDeltaTime = 1f / 30f;
                Log($"left alone: flames out after {flamesOut / 60f:0.0} real min, embers out after {(r.SceneS - at) / 60f:0.0} real min");
                r.Note = "left alone: out"; still = "5_out"; yield return Ticks(3);
            }
            // 6: start over at 8 m/s, the same feeding
            {
                r.Setup(); yield return Ticks(10); Wind(8f); yield return Ticks(5); Log($"start over: wind {r.WindMs:0.0} m/s");
                yield return Feed(r, "6_wind8_", 0f, new[] { 0f, 10f, 30f, 120f });
            }
            Log($"cost: step avg {msSum / Mathf.Max(1, msN):0.000} ms, worst {msWorst:0.000} ms, at most {maxPieces} pieces");
        }
        // carry the wood, light the lay, feed it on a clock (twig at +12 s, two sticks, the branch at +30 s, the log at +50 s, a second log at +60 s)
        static IEnumerator Feed(WoodFireRig r, string pre, float unused, float[] marks)
        {
            yield return FetchAll("log", "log", "branch", "stick", "stick", "twig");
            Log($"in the hands: {r.Hands.Count} pieces");
            yield return Walk(StandOff(r, r.CampAt), 0.3f);
            WoodPiece twig = null; foreach (var p in r.W.Pieces) if (p.Kind == "twig" && !p.Held && Vector3.Distance(p.Mid, r.CampAt) < 0.3f && (twig == null || p.Mid.y < twig.Mid.y)) twig = p;
            if (twig == null) { Log("STUCK no twig in the lay"); yield break; }
            yield return AimAt(twig.Mid, 1.5f);
            int m0 = r.Matches; yield return Tap(Key.C); float lit = r.SceneS; Log($"match: {(r.Matches < m0 ? "struck" : "not struck")} (aimed {(r.Aimed != null ? r.Aimed.Kind : "nothing")})");
            Plan(pre + "1_lay", "the lay lit", lit, marks);
            var mid = r.CampAt + Vector3.up * 0.05f; var at = new Dictionary<int, (string kind, float t)>();
            foreach (var (kind, t, withStills) in new[] { ("twig", 12f, true), ("stick", 18f, false), ("stick", 22f, false), ("branch", 30f, true), ("log", 50f, true), ("log", 60f, false) })
            {
                yield return Hold(mid, lit + t); var p = Top(r); if (p == null || p.Kind != kind) { Log($"STUCK hands top is {(p != null ? p.Kind : "none")}, wanted {kind}"); continue; }
                yield return ThrowHere(r, kind); float tIn = r.SceneS; if (withStills) { Plan($"{pre}2_{kind}", $"a {kind} in", tIn, marks); at[p.Id] = (kind, tIn); }
            }
            float end = 0f; foreach (var d in due) end = Mathf.Max(end, d.t);
            while (due.Count > 0) { yield return Hold(mid, Mathf.Min(due[0].t, end) + 0.05f, due[0].t - r.SceneS > 20f); yield return Ticks(3); }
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
