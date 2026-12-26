using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw63 : OFFICE-RETEST-5, an office test, not a gate (the Lead, 12-26), on survival/sleeper-1 @ fbb1c412a (part 1) and 3427b01ba (part 2, Game64). Bugs only.
    // Scripted input events through the input system (GateInput), NOT a hand play. Every Play is started by the director's menu
    // 'GE/CrashWatch/Play the Watcher walk (this Play only)'; the first in this fresh editor. No -cwNoBlackStart.
    // CW63_MODE "wm":   the first start only, W held and the mouse moved from the probe's first step in Play (point B, first start).
    // CW63_MODE "full": A (the first Play), D (the beam at the wake spot, 5 stills over one pulse), C (the rifle every 3 m, at the pulse's weakest and brightest),
    //                   E (after he falls, before the restart: F at wood, Q, 1 2 3, left mouse, W, Space), B after the death and after Alt+R (W held, the mouse moved
    //                   in the black), then Play is stopped (is the world's scene open as before?) and a second Play by the menu (A).
    // The pictures of the window come from outside Unity (office-runs/grab63.ps1); this file only writes the arm and stop files for it.
    // CW63_HOLD=1 (any gate, F): warmth and health held at 100 every frame from the office side, beside the gate; the gate's checks are not touched.
    public static partial class CwProbe
    {
        static bool Cw63 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw63") >= 0;
        static readonly string grab63 = "D:/Game Dev/Grand Engine Master/office-runs/grab63/";
        static string mode63 => System.Environment.GetEnvironmentVariable("CW63_MODE") ?? "full";
        static string tag63 => System.Environment.GetEnvironmentVariable("CW63_TAG") ?? $"s{seed}";
        static bool hold63, replay63; const string Menu63 = "GE/CrashWatch/Play the Watcher walk (this Play only)";
        static readonly List<string> logs63 = new List<string>(); static bool keepLogs63;
        static void Hold63() { if (!hold63 || !EditorApplication.isPlaying) return; var cb = cb30 ? cb30 : Object.FindAnyObjectByType<ColdBody>(); if (cb && !cb.Dying) { cb.Warmth = 100f; cb.Health = 100f; } }
        static void Grab63(string what) { try { Directory.CreateDirectory(grab63); File.WriteAllText(grab63 + $"{tag63}_{what}", $"{System.DateTime.Now:HH:mm:ss.fff}"); } catch { } }
        static void Log63(string m, string st, LogType t) { if (!keepLogs63 || m.StartsWith("CWPROBE")) return; logs63.Add($"[{t}] {(m.Length > 200 ? m.Substring(0, 200) : m)}"); }
        static IEnumerator Real63(float s) { float t = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < t) yield return null; }
        static string Pos63() { var p = T && T.Player ? T.Player.transform.position : Vector3.zero; return T && T.Player ? $"({p.x:0.00}, {p.z:0.00})" : "(no body)"; }
        // the first Play of this editor: by the director's menu (called from RunAndQuit instead of isPlaying = true)
        static void Play63()
        {
            if (mode63 == "nohull") Debug.Log($"CWPROBE nohull: ProbeNoHullSpot set before Play: {SetNoHull76(true)}");
            Grab63("play1.arm"); Debug.Log($"CWPROBE [{tag63}] the first Play: by the director's menu '{Menu63}' in this fresh editor; the open scene '{EditorSceneManager.GetActiveScene().path}'");
            if (!EditorApplication.ExecuteMenuItem(Menu63)) { Debug.Log("CWPROBE the menu item was NOT found; Play by isPlaying"); EditorApplication.isPlaying = true; }
        }

        // ===== B: while the black is up, W held and the mouse moved (or not), each frame: how far he walks and how far the view turns =====
        // A body or camera that is new (the restart makes new ones) starts a new count; a jump of 1 m or more in one frame is "set down" (the game placing him), not walked.
        class Black63 { public float walked, setDown, turned, pitch, net; public int frames, sets, bodies, cams; public Vector3 first, last; public bool any; public float yaw0, yaw1; }
        static IEnumerator InBlack63(string what, bool input, Black63 b, float waitUpS)
        {
            float t0 = Time.realtimeSinceStartup; while (!CrashWatchRestart.BlackUp && Time.realtimeSinceStartup - t0 < waitUpS) { if (input) GateInput.MoveDelta(new Vector2(3f, 0f)); yield return null; }
            if (!CrashWatchRestart.BlackUp) { Say($"  B {what}: the black never came up in {waitUpS:0} s"); yield break; }
            if (input) { GateInput.Hold(Key.W, true); }
            Object bodyRef = null, camRef = null; Vector3 last = Vector3.zero; float lastYaw = 0f, lastPitch = 0f; float tb = Time.realtimeSinceStartup;
            while (CrashWatchRestart.BlackUp && Time.realtimeSinceStartup - tb < 150f)
            {
                if (input) GateInput.MoveDelta(new Vector2(3f, 0f));
                var tt = T; var body = tt ? tt.Player : null; var cam = tt ? tt.Camera : null;
                if (body)
                {
                    var p = body.transform.position;
                    if (body != bodyRef) { bodyRef = body; b.bodies++; last = p; if (!b.any) { b.first = p; b.any = true; } }
                    else { float d = Flat(p - last).magnitude; if (d >= 1f) { b.setDown += d; b.sets++; } else b.walked += d; last = p; }
                    b.last = p;
                }
                if (cam)
                {
                    if (cam != camRef) { camRef = cam; b.cams++; lastYaw = cam.Yaw; lastPitch = cam.Pitch; if (b.cams == 1) b.yaw0 = cam.Yaw; }
                    else { float dy = Mathf.DeltaAngle(lastYaw, cam.Yaw); b.turned += Mathf.Abs(dy); b.net += dy; b.pitch += Mathf.Abs(Mathf.DeltaAngle(lastPitch, cam.Pitch)); lastYaw = cam.Yaw; lastPitch = cam.Pitch; }
                    b.yaw1 = cam.Yaw;
                }
                b.frames++; yield return null;
            }
            float up = Time.realtimeSinceStartup - tb;
            // 1 s after the lift, with the input still on: he walks again (the control)
            var tt2 = T; Vector3 at0 = tt2 && tt2.Player ? tt2.Player.transform.position : Vector3.zero; float yawA = tt2 && tt2.Camera ? tt2.Camera.Yaw : 0f; float tl = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - tl < 1f) { if (input) GateInput.MoveDelta(new Vector2(3f, 0f)); yield return null; }
            var tt3 = T; float after = tt3 && tt3.Player ? Flat(tt3.Player.transform.position - at0).magnitude : -1f; float turnA = tt3 && tt3.Camera ? Mathf.Abs(Mathf.DeltaAngle(yawA, tt3.Camera.Yaw)) : -1f;
            if (input) GateInput.Hold(Key.W, false);
            Say($"  B {what}: the black was up {up:0.0} real s ({b.frames} frames); input {(input ? "W held and the mouse moved 3 px right every frame" : "none")}; " +
                $"WALKED IN THE BLACK {b.walked:0.00} m (frames of under 1 m added up); set down by the game {b.sets} times ({b.setDown:0.0} m); bodies seen {b.bodies}, cameras {b.cams}; " +
                $"THE VIEW TURNED {b.turned:0.0} deg in the black (net {b.net:0.0}), pitch moved {b.pitch:0.0} deg; first seen {(b.any ? $"({b.first.x:0.00}, {b.first.z:0.00})" : "never")}, at the lift ({b.last.x:0.00}, {b.last.z:0.00}); " +
                $"the control, 1 s after the lift with the same input: walked {after:0.00} m, turned {turnA:0.0} deg");
        }

        // ===== A + B: the first start of a Play: every frame from the probe's first step until 3 s after the black lifts =====
        static IEnumerator First63(string tag, bool input)
        {
            var rows = new System.Text.StringBuilder(); rows.AppendLine("frame,real_s,wall_ms,black_up,cameras,body,x,z,yaw,w_held,screen");
            float t0 = Time.realtimeSinceStartup; int f0 = Time.frameCount; long w0 = System.DateTimeOffset.Now.ToUnixTimeMilliseconds(); int noCamFrames = 0;
            Say($"  A {tag}: the probe's first step in Play: frame {f0}, wall {w0}, the scene now '{UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}', black up {CrashWatchRestart.BlackUp}, cameras {Camera.allCamerasCount}, his body {Pos63()}; input {(input ? "W held and the mouse moved from this frame" : "none")}; window {Screen.width}x{Screen.height}");
            var b = new Black63(); bool started = false; IEnumerator inner = null;
            if (input) { GateInput.Begin(); }
            // the per-frame rows, and B's count run side by side
            inner = InBlack63($"{tag} (first start)", input, b, 60f); float liftT = -1f;
            while (Time.realtimeSinceStartup - t0 < 120f)
            {
                var tt = T; bool body = tt && tt.Player; var p = body ? tt.Player.transform.position : Vector3.zero; if (Camera.allCamerasCount == 0) noCamFrames++;
                rows.AppendLine($"{Time.frameCount},{Time.realtimeSinceStartup - t0:0.000},{System.DateTimeOffset.Now.ToUnixTimeMilliseconds()},{CrashWatchRestart.BlackUp},{Camera.allCamerasCount},{body},{p.x:0.00},{p.z:0.00},{(tt && tt.Camera ? tt.Camera.Yaw : 0f):0.0},{GateInput.Down(Key.W)},{Screen.width}x{Screen.height}");
                if (!started) started = true;
                bool more = inner != null && inner.MoveNext(); if (inner != null && !more) inner = null;
                if (liftT < 0f && CrashWatchRestart.FirstHeldS >= 0f) liftT = Time.realtimeSinceStartup;
                if (liftT > 0f && Time.realtimeSinceStartup - liftT >= 3f && inner == null) break;
                yield return null;
            }
            if (input) GateInput.Hold(Key.W, false);
            Grab63($"{tag}.stop");
            Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + $"frames_{tag}.csv", rows.ToString());
            if (liftT < 0f) Say($"  A {tag}: the black did NOT lift in 120 s");
            else Say($"  A {tag}: the black lifted {liftT - t0:0.00} real s after the probe's first step (the game: held {CrashWatchRestart.FirstHeldS:0.00} s, ready {CrashWatchRestart.FirstHeldOk}); black-start frames drawn before the world's scene {CrashWatchRestart.BlackStartFrames}; frames with no camera at all {noCamFrames}; frames in all {Time.frameCount - f0}");
            foreach (var l in CrashWatchRestart.Lifts) Say($"  A {tag}: the game's lift fact: {l.Text}");
        }

        // ===== C / D: the beam's pulse (CrashWatchMags: 0.72 + 0.28 sin(2 pi t / 2.6), on Time.time) =====
        static float Pulse63() => 0.72f + 0.28f * Mathf.Sin(Time.time * 2f * Mathf.PI / CrashWatchPatrol.BeamPulseS);
        static IEnumerator AtPhase63(float frac) { float t0 = Time.realtimeSinceStartup; float P = CrashWatchPatrol.BeamPulseS; float prev = Mathf.Repeat(Time.time, P) / P; while (Time.realtimeSinceStartup - t0 < 8f) { yield return null; float now = Mathf.Repeat(Time.time, P) / P; bool crossed = prev <= now ? (prev < frac && now >= frac) : (prev < frac || now >= frac); prev = now; if (crossed) yield break; } }
        static string Beam63(Camera c)
        {
            var g = GameObject.Find("drop beam (stand-in)"); var lr = g ? g.GetComponent<LineRenderer>() : null; if (!lr || !c) return "the beam NOT FOUND";
            var a = c.WorldToScreenPoint(lr.GetPosition(0)); var z = c.WorldToScreenPoint(lr.GetPosition(1));
            return $"the beam: shown {g.activeInHierarchy && lr.enabled}, colour at its foot {lr.startColor} (alpha {lr.startColor.a:0.00}), top alpha {lr.endColor.a:0.00}, width {lr.startWidth:0.00}->{lr.endWidth:0.00} m; on the screen (px, y from the bottom) foot ({a.x:0}, {a.y:0}, depth {a.z:0.0}) top ({z.x:0}, {z.y:0}, depth {z.z:0.0}); BEAMPX {a.x:0} {a.y:0} {z.x:0} {z.y:0} {c.pixelWidth} {c.pixelHeight}";
        }
        static IEnumerator Snap63(string name, string note)
        {
            var c = T && T.Camera ? T.Camera.Cam : null; float pu = Pulse63();
            yield return Snap55(name, $"{note}; the pulse now {pu:0.00} (0.44 weakest, 1.00 brightest); the clock {O.Clock.Face}; the view {Screen.width}x{Screen.height}; {Beam63(c)}; {Name61(c)}");
        }

        static IEnumerator Run63()
        {
            string baseDir = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-5/seed{seed}/{tag63}/")); dir55 = baseDir; Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0; notDone55.Clear(); fails22 = 0; stuck30 = 0; walked30 = 0f;
            Application.logMessageReceived -= Log63; Application.logMessageReceived += Log63;
            EditorApplication.update -= Hold63; EditorApplication.update += Hold63; hold63 = false;
            Say($"=== OFFICE-RETEST-5 seed {seed}, {tag63}, game {Game64}: scripted input events, NOT a hand play; every Play by the director's menu; mode {mode63} ===");
            if (mode63 == "v2") { yield return Run64(); yield break; }
            if (mode63 == "mouse") { yield return Run66(); yield break; }
            if (mode63 == "mouseblack") { yield return Run74(); yield break; }
            if (mode63 == "axe" || mode63 == "axe2" || mode63 == "axe2p" || mode63 == "axe2d") { only2_76 = mode63 != "axe"; picked76 = mode63 == "axe2p" || mode63 == "axe2d"; dive76 = mode63 == "axe2d"; yield return Run76(); yield break; }
            if (mode63 == "nohull") { yield return Run77(); yield break; }
            if (mode63 == "short") { yield return Run67(); yield break; }
            yield return First63("first_play", mode63 == "wm");
            if (mode63 == "wm") { Say($"RESULT cw63 seed {seed} {tag63}: first start done"); Done(0); yield break; }

            yield return Settle55(120f); yield return Up6();
            { float t = Time.time; while ((CrashWatchPatrol.I == null || (!CrashWatchPatrol.I.RifleLies && !CrashWatchPatrol.I.HasRifle)) && Time.time - t < 30f) yield return null; }
            var r = CrashWatchRig.I; var pl = T.Player.transform; var cam = T.Camera; var pat = CrashWatchPatrol.I; GateInput.Begin(); yield return GateInput.Click(); yield return Seconds(0.3f);
            Say($"  start: {State55()}; {Pos63()}, {Flat(pl.position - r.SpawnAt).magnitude:0.0} m from the wake spot; the clock {O.Clock.Face}");
            hold63 = true; Say("  FORCED from here to the death part: his warmth and health held at 100 every frame (nothing else)");

            if (pat && pat.RifleLies)
            {
                var ra = pat.RifleAt; var look = ra + Vector3.up * 0.5f;
                // ===== D: at the wake spot, turned to the rifle, 5 stills over one pulse (his normal camera) =====
                int hr = Mathf.FloorToInt(O.Clock.HourNow); bool night = hr >= 19 || hr < 6;
                if (!night) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 21f)); yield return Seconds(1f); Say("  D FORCED: the clock set to 21:00 (it was day at the wake spot)"); }
                yield return GateInput.LookAt(cam, look, 1.0f, 200); yield return Seconds(0.4f);
                Say($"  D: at the wake spot {Pos63()}, {Flat(ra - pl.position).magnitude:0.0} m from the rifle at ({ra.x:0.0}, {ra.z:0.0}); the clock {O.Clock.Face}; the hull fire {Flat(r.HullFireAt - pl.position).magnitude:0.0} m from him and {Flat(r.HullFireAt - ra).magnitude:0.0} m from the rifle; {Beam63(cam.Cam)}");
                foreach (var f in new[] { 0f, 0.2f, 0.4f, 0.6f, 0.8f }) { yield return AtPhase63(f); yield return Snap63($"D_wake_phase{f:0.0}", $"D: from the wake spot, turned to the rifle, at the pulse's phase {f:0.0}"); }

                // ===== C: from the wake spot, then about every 3 m closer: a still at the pulse's weakest and at its brightest =====
                yield return AtPhase63(0.75f); yield return Snap63("C_wake_weakest", $"C: from the wake spot, {Flat(ra - pl.position).magnitude:0.0} m, at the pulse's WEAKEST");
                yield return AtPhase63(0.25f); yield return Snap63("C_wake_brightest", $"C: from the wake spot, {Flat(ra - pl.position).magnitude:0.0} m, at the pulse's BRIGHTEST");
                var way = r.WayOnFoot(pl.position, ra); if (way == null || way.Count < 2) way = new List<Vector3> { pl.position, ra };
                var marks = new List<Vector3>(); float acc = 0f, next = 3f; for (int k = 1; k < way.Count; k++) { float d = Flat(way[k] - way[k - 1]).magnitude; while (acc + d >= next) { marks.Add(Vector3.Lerp(way[k - 1], way[k], (next - acc) / Mathf.Max(0.01f, d))); next += 3f; } acc += d; }
                Say($"  C: the way to the rifle: {acc:0.0} m, a pair of stills every 3 m ({marks.Count} places)");
                foreach (var m in marks)
                {
                    if (Flat(m - ra).magnitude < 1.2f) break;
                    yield return GoF55(m, 0.6f, 30f); Release55(); yield return Seconds(0.3f); yield return GateInput.LookAt(cam, look, 1.0f, 200); yield return Seconds(0.3f);
                    float dist = Flat(ra - pl.position).magnitude;
                    yield return AtPhase63(0.75f); yield return Snap63($"C_{dist:00.0}m_weakest", $"C: {dist:0.0} m from the rifle, at the pulse's WEAKEST; the line on screen '{W.SayNow}'");
                    yield return AtPhase63(0.25f); yield return Snap63($"C_{dist:00.0}m_brightest", $"C: {dist:0.0} m from the rifle, at the pulse's BRIGHTEST; the line on screen '{W.SayNow}'");
                }
                // close: is the F clear? (the prompt when he can take it)
                yield return GoF55(ra, 1.3f, 20f); Release55(); yield return GateInput.LookAt(cam, ra, 1.0f, 200); yield return Seconds(0.5f);
                yield return Snap63($"C_close_{Flat(ra - pl.position).magnitude:0.0}m", $"C: close to the rifle, looking down at it: is the F clear? the line on screen '{W.SayNow}'");
                if (pat.HasRifle) Say("  C: he has the rifle already");
            }
            else Say($"  C/D: the rifle does not lie: has it {(pat ? pat.HasRifle : false)}");

            // ===== E: a piece of wood out where he will fall =====
            var W0 = W; var inv = Object.FindAnyObjectByType<LoopInventory>();
            var piece = W0.W.Pieces.Where(q => q != null && !q.Held && q.Kind != "log" && Flat(q.Mid - r.PileAt).magnitude < 4f).OrderBy(q => q.Kg).FirstOrDefault();
            if (piece != null)
            {
                yield return Way55(piece.Mid, 1.2f, 90f); Release55(); yield return GateInput.LookAt(cam, piece.Mid, 1.5f, 200); yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                Say($"  E: F at a piece of the pile ('{piece.Name}', {piece.Kind}, {piece.Kg:0.0} kg): in his hands {(W0.Hands.Count > 0 ? string.Join(", ", W0.Hands.Select(h => h.Name)) : "nothing")}; the line '{W0.LastSay}'");
            }
            else Say("  E: no light piece within 4 m of the pile");
            var away = r.SpawnAt + (r.SpawnAt - r.HullFireAt).normalized * 40f; yield return GoF55(away, 2f, 60f); Release55();
            if (W0.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.8f); Say($"  E: Q out here: in his hands {(W0.Hands.Count > 0 ? string.Join(", ", W0.Hands.Select(h => h.Name)) : "nothing")}; the line '{W0.LastSay}'"); }
            var near = W0.W.Pieces.Where(q => q != null && !q.Held).OrderBy(q => Flat(q.Mid - pl.position).sqrMagnitude).FirstOrDefault();
            Say($"  E: the nearest loose wood: {(near != null ? $"'{near.Name}' {near.Kind} {Flat(near.Mid - pl.position).magnitude:0.0} m" : "none")}; his bar [{(inv && inv.Inv != null ? string.Join(", ", Enumerable.Range(0, inv.Inv.BarSlots).Select(i => inv.Inv.Slots[i].Id)) : "-")}], selected {(inv && inv.Inv != null ? inv.Inv.Selected : -9)}");
            if (near != null && Flat(near.Mid - pl.position).magnitude > 1.2f) { yield return GoF55(near.Mid + Flat(pl.position - near.Mid).normalized * 1.0f, 0.4f, 20f); Release55(); }
            if (near != null) { yield return GateInput.LookAt(cam, near.Mid, 1.5f, 200); }

            // ===== the death =====
            hold63 = false; var cb = cb30 ? cb30 : Object.FindAnyObjectByType<ColdBody>();
            if (cb) { cb.Warmth = 0f; cb.Health = 3f; }
            Say($"  FORCED: the hold let go, and his warmth set to 0 and his health to 3 so that he falls here soon (what kills him is not a finding): {State55()}");
            Grab63("death.arm"); float tw = Time.realtimeSinceStartup;
            while (!CrashWatchDeath.Down && Time.realtimeSinceStartup - tw < 300f) { if (near != null) Aim30(cam, near.Mid, 1.5f); yield return null; }
            if (!CrashWatchDeath.Down) { notDone55.Add("E: he did not fall in 300 s"); }
            else
            {
                // ===== E: after he falls and before the restart =====
                logs63.Clear(); keepLogs63 = true; float tDown = Time.realtimeSinceStartup; float gDown = Time.time;
                string St() { var p = T && T.Player ? T.Player.transform.position : Vector3.zero; return $"hands [{(W0 != null && W0.Hands.Count > 0 ? string.Join(", ", W0.Hands.Select(h => h.Name)) : "")}], dragged {(W0 != null && W0.Dragged != null ? W0.Dragged.Name : "none")}, selected {(inv && inv.Inv != null ? inv.Inv.Selected : -9)}, wood line '{(W0 != null ? W0.LastSay : "")}', pack line '{(inv ? inv.LastSay : "")}', at ({p.x:0.00}, {p.y:0.00}, {p.z:0.00}), yaw {(T && T.Camera ? T.Camera.Yaw : 0f):0.0}; down {CrashWatchDeath.Down}, stopped {CrashWatchDeath.Stopped}, black {CrashWatchRestart.BlackUp}, timeScale {Time.timeScale:0.0}"; }
                Say($"  E: HE FELL at {(Time.realtimeSinceStartup - tw):0.0} real s; {St()}");
                var keys = new (string, IEnumerator)[] { ("F at the wood", GateInput.Tap(Key.F)), ("Q", GateInput.Tap(Key.Q)), ("1", GateInput.Tap(Key.Digit1)), ("2", GateInput.Tap(Key.Digit2)), ("3", GateInput.Tap(Key.Digit3)), ("left mouse", GateInput.Click()), ("W held 0.5 s", null), ("Space", GateInput.Tap(Key.Space)) };
                foreach (var (name, act) in keys)
                {
                    if (CrashWatchRestart.BlackUp) { Say($"  E: {name}: NOT pressed: the restart's black came up first"); continue; }
                    string before = St(); int lg = logs63.Count; float rs = Time.realtimeSinceStartup - tDown;
                    if (act != null) yield return act; else { GateInput.Hold(Key.W, true); yield return Real63(0.5f); GateInput.Hold(Key.W, false); }
                    yield return Real63(0.15f);
                    Say($"  E: {name} pressed {rs:0.00} real s after the fall ({(CrashWatchDeath.Stopped ? "the death line up" : "falling")}): before: {before} || after: {St()}{(logs63.Count > lg ? " || the game's log lines: " + string.Join(" / ", logs63.Skip(lg).Take(6)) : "")}");
                }
                keepLogs63 = false;
                // ===== B after the death: W held and the mouse moved in the restart's black =====
                var bD = new Black63(); yield return InBlack63("after the death", true, bD, 30f);
                Say($"  2: the restart after the death: took {CrashWatchRestart.LastTookS:0.0} s to load, the black held {CrashWatchRestart.LastHeldS:0.0} s more (ready {CrashWatchRestart.LastHeldOk}); {Time.realtimeSinceStartup - tDown:0.0} real s from the fall; why '{CrashWatchRestart.LastWhy}'");
                yield return Seconds(3f);
            }

            // ===== B after Alt+R, alive =====
            yield return Settle55(60f); pl = T.Player.transform; cam = T.Camera; GateInput.Begin(); yield return Seconds(2f);
            { Grab63("altr.arm"); yield return Seconds(1.0f); int n1 = CrashWatchRestart.Count;
              GateInput.Hold(Key.LeftAlt, true); yield return null; yield return GateInput.Tap(Key.R); GateInput.Hold(Key.LeftAlt, false);
              var bA = new Black63(); yield return InBlack63("after Alt+R", true, bA, 30f);
              Say($"  2: Alt+R: {(CrashWatchRestart.Count > n1 ? "a restart" : "NO restart")}; took {CrashWatchRestart.LastTookS:0.0} s to load, the black held {CrashWatchRestart.LastHeldS:0.0} s more (ready {CrashWatchRestart.LastHeldOk}); why '{CrashWatchRestart.LastWhy}'"); yield return Seconds(3f); }

            // ===== A: Play stopped; the world's scene open again? then a second Play by the menu =====
            Release55(); GateInput.End(); Say($"  A: Play is stopped; then the second Play by the menu '{Menu63}'");
            replay63 = true; EditorApplication.isPlaying = false;
            while (replay63 || !EditorApplication.isPlaying) yield return null;
            yield return First63("second_play", false);
            yield return Settle55(60f);
            { var tt = T; Say($"  A second_play: 10 s after: his body {Pos63()}, {(tt && tt.Player && CrashWatchRig.I ? Flat(tt.Player.transform.position - CrashWatchRig.I.SpawnAt).magnitude.ToString("0.0") + " m from the wake spot" : "-")}; {State55()}"); }
            yield return Snap55("A_second_play", "A: the second Play by the menu, after the world came up");
            foreach (var n in notDone55.Distinct()) Say($"  NOT DONE: {n}");
            Say($"RESULT cw63 seed {seed} {tag63}: done; {shots55} stills; {notDone55.Distinct().Count()} parts not done");
            Done(0);
        }
        // called by Step: in edit mode between the two Plays, the scene as it stands, then the menu
        static bool Replay63()
        {
            if (!replay63 || EditorApplication.isPlaying) return false;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return true;
            var sc = EditorSceneManager.GetActiveScene(); int n = EditorSceneManager.sceneCount;
            Debug.Log($"CWPROBE   A: Play stopped: the open scene '{sc.path}' (the one before Play: '{ScenePath}': {(sc.path == ScenePath ? "THE SAME" : "NOT THE SAME")}), loaded {sc.isLoaded}, changed (dirty) {sc.isDirty}, scenes open {n}; the Play start scene now {(EditorSceneManager.playModeStartScene ? AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) : "none")}; the crash switch for Play {CrashWatchRig.PlayOn}");
            replay63 = false; Grab63("second.arm"); if (!EditorApplication.ExecuteMenuItem(Menu63)) Debug.Log("CWPROBE   A: the menu item was NOT found"); return true;
        }

        // ===== H + I: the hull round and the mouth, inside -cw60home with CW63_HULL=1 (after the scan) =====
        static bool Hull63on => System.Environment.GetEnvironmentVariable("CW63_HULL") == "1";
        static int holds63, stops63, free63;
        // the grid search from Out60, with its arrays and heap kept from leg to leg (a new set each leg ran the editor out of memory on seed 2)
        static float[] d63; static int[] p63; static Heap60 q63; static bool over63;
        static void Out63(int s)
        {
            int n = N60 * N60; if (d63 == null || d63.Length != n) { d63 = new float[n]; p63 = new int[n]; }
            for (int c = 0; c < n; c++) { d63[c] = float.PositiveInfinity; p63[c] = -1; }
            if (q63 == null) q63 = new Heap60(); q63.Clear(); d63[s] = 0f; q63.Push(0f, s);
            var sw = System.Diagnostics.Stopwatch.StartNew(); long pushes = 1, pops = 0; int most = 1; over63 = false;
            while (q63.Count > 0)
            {
                var (k, a) = q63.Pop(); pops++; if (k > d63[a]) continue;
                for (int d = 0; d < 8; d++) if (Step60(a, d, out int b, out float len) && k + len < d63[b]) { d63[b] = k + len; p63[b] = a; q63.Push(d63[b], b); pushes++; }
                if (q63.Count > most) most = q63.Count;
                if (pushes > 12_000_000 || (pops & 0xFFFF) == 0 && sw.Elapsed.TotalSeconds > 20) { over63 = true; break; }
            }
            Say($"    grid search from ({W60(s).x:0.0}, {W60(s).z:0.0}): {pushes} pushes, {pops} pops, the heap at most {most}, {sw.Elapsed.TotalSeconds:0.0} s{(over63 ? "; RAN OVER the test's limit, stopped" : "")}; managed memory {System.GC.GetTotalMemory(false) / 1048576} MB, the editor {System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1048576} MB");
            q63.Clear();
        }
        static IEnumerator Leg63(string name, Vector3 to, List<Vector3> pts)
        {
            var pl = T.Player.transform;
            for (int tr = 0; tr < 2; tr++)
            {
                if (pts == null || pts.Count == 0)
                {
                    int a = Near60(pl.position, null, 2f); pts = null;
                    Say($"    H {name}: from ({pl.position.x:0.0}, {pl.position.z:0.0}), the start cell {a}; the editor {System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1048576} MB"); if (a >= 0) { Out63(a); int b = Near60(to, d63, 4f); if (b >= 0) { var path = new List<int>(); for (int c = b; c >= 0 && path.Count <= N60 * 4; c = p63[c]) path.Add(c); path.Reverse(); if (path.Count > N60 * 4) Say($"    H {name}: THE WAY BACK FROM THE END CELL DID NOT END (a loop in the search), cut"); Say($"    H {name}: the grid way has {path.Count} cells"); pts = Points60(path); } }
                    if (pts == null || pts.Count == 0) { Say($"  H {name}: the grid has no way from ({pl.position.x:0.0}, {pl.position.z:0.0}) to ({to.x:0.0}, {to.z:0.0}): not walked"); yield break; }
                }
                var from = pl.position; yield return Walk60(pts, 120f);
                if (go30Ok) { Say($"  H {name}{(tr > 0 ? " (again, by the grid)" : "")}: THROUGH, {walkM60:0.0} m in {walkS60:0} s; the test's managed memory {System.GC.GetTotalMemory(false) / 1048576} MB"); yield break; }
                stops63++; var st = pl.position;
                Say($"  H {name}{(tr > 0 ? " (again, by the grid)" : "")}: STOPPED at ({st.x:0.0}, {st.z:0.0}): {held60}; what his body touches: {Drawn7(pl)}");
                yield return Snap55($"H_stop{stops63}", $"H {name}: where he stopped at ({st.x:0.0}, {st.z:0.0}); FORCED: machines removed, warmth and health held");
                yield return Free62($"H {name}", from); if (free62) free63++; else holds63++;
                yield return Snap55($"H_stop{stops63}_after", $"H {name}: after S 2 s and W back the way he came: {(free62 ? "dead end, came free" : "HELD, did not come free")}");
                pts = null;
            }
        }
        static IEnumerator Hull63(CrashWatchRig r, Vector3 hb)
        {
            var pl = T.Player.transform; int seed = T.Seed; holds63 = stops63 = free63 = 0;
            SetHold62(true);
            // which hull part his place is in, and what is under it
            { var hits = Physics.RaycastAll(hb + Vector3.up * 1.5f, Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance).Select(h => $"{(h.collider.transform.parent ? h.collider.transform.parent.name + "/" : "")}{h.collider.name} at y {h.point.y:0.00}").ToList();
              Say($"  H seed {seed}: his hull place ({hb.x:0.0}, {hb.y:0.00}, {hb.z:0.0}) is in the game's hull part '{r.HullPart}'; under it, from 1.5 m above down: {(hits.Count > 0 ? string.Join(" | ", hits) : "nothing")}; the rig's stand height there {r.StandY(hb.x, hb.z):0.00}"); }
            // the hull's box from the drawn hull pieces, turned along the hull
            var rs = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(x => x && (x.name == "HULL_Mid" || x.name == "HULL_Nose" || x.name == "HULL_Tail")).ToList();
            var nose = rs.FirstOrDefault(x => x.name == "HULL_Nose"); var tail = rs.FirstOrDefault(x => x.name == "HULL_Tail");
            var ax = nose && tail ? Flat(nose.bounds.center - tail.bounds.center).normalized : Quaternion.Euler(0f, r.CrashYaw, 0f) * Vector3.forward; var sd = new Vector3(ax.z, 0f, -ax.x);
            Vector3 ctr = Vector3.zero; foreach (var x in rs) ctr += Flat(x.bounds.center); ctr /= Mathf.Max(1, rs.Count);
            float u0 = 1e9f, u1 = -1e9f, v0 = 1e9f, v1 = -1e9f;
            foreach (var x in rs) { var b = x.bounds; for (int i = 0; i < 8; i++) { var c = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, 0f, (i & 2) == 0 ? b.min.z : b.max.z); var d = c - ctr; u0 = Mathf.Min(u0, Vector3.Dot(d, ax)); u1 = Mathf.Max(u1, Vector3.Dot(d, ax)); v0 = Mathf.Min(v0, Vector3.Dot(d, sd)); v1 = Mathf.Max(v1, Vector3.Dot(d, sd)); } }
            const float M = 2.5f; var ring = new List<Vector3>();
            foreach (var (u, v) in new[] { (u1 + M, 0f), (u1 + M, v1 + M), (0f, v1 + M), (u0 - M, v1 + M), (u0 - M, 0f), (u0 - M, v0 - M), (0f, v0 - M), (u1 + M, v0 - M) }) { var p = ctr + ax * u + sd * v; p.y = r.StandY(p.x, p.z); ring.Add(p); }
            Say($"  H seed {seed}: the hull pieces {string.Join(", ", rs.Select(x => x.name))}; along the hull {u1 - u0:0.0} m, across {v1 - v0:0.0} m; the ring 2.5 m outside: {string.Join(" ", ring.Select(p => $"({p.x:0.0}, {p.z:0.0})"))}; the wood pile ({r.PileAt.x:0.0}, {r.PileAt.z:0.0})");

            // I (seed 7, at night): the way in from the pile, near (43.4 to 46.1, -133.2)
            if (seed == 7)
            {
                int hr = Mathf.FloorToInt(O.Clock.HourNow); if (!(hr >= 19 || hr < 6)) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 21f)); yield return Seconds(1f); Say("  I FORCED: the clock set to 21:00"); }
                var wIn = r.WayOnFootR(r.PileAt, hb, 1.8f, CrashWatchRig.BodyR); var spot = new Vector3(44.75f, 0f, -133.2f);
                float best = 1e9f; if (wIn != null) foreach (var p in wIn) best = Mathf.Min(best, Flat(p - spot).magnitude);
                Say($"  I seed 7: the clock {O.Clock.Face}; the game's way in from the pile: {(wIn == null ? "NONE" : wIn.Count + " points")}, it comes within {best:0.0} m of (44.8, -133.2)");
                var start = r.PileAt + Flat(r.PileAt - hb).normalized * 1.5f; yield return Place62(start, "I: 1.5 m beyond the wood pile, to walk the way in"); pl = T.Player.transform;
                if (wIn != null) yield return Walk60(wIn.Skip(1).ToList(), 60f);
                var st = pl.position; bool through = go30Ok;
                Say($"  I seed 7: W along the way in: {(through ? "THROUGH to his place" : "STOPPED at " + $"({st.x:0.0}, {st.z:0.0}), {Flat(st - spot).magnitude:0.0} m from (44.8, -133.2): {held60}")}; what his body touches: {Drawn7(pl)}");
                if (!through)
                {
                    GateInput.Hold(Key.W, false); var s0 = pl.position; yield return Seconds(5f);
                    Say($"  I seed 7: 5 s with no key: he moved {Flat(pl.position - s0).magnitude:0.00} m by himself (to ({pl.position.x:0.0}, {pl.position.z:0.0}))");
                    yield return Snap55("I_seed7_stop", $"I: seed 7 at night, where he stopped on the way in, at ({st.x:0.0}, {st.z:0.0}); FORCED: placed by the pile, machines removed, warmth and health held");
                    yield return Free62("I seed 7 the way in", start);
                }
                else { yield return Walk60(new List<Vector3> { spot }, 30f); yield return GateInput.LookAt(T.Camera, hb + Vector3.up * 1f, 1.0f, 200); yield return Snap55("I_seed7_place", $"I: seed 7 at night, at (44.8, -133.2) on the way in, looking to his place; he went through"); }
            }

            if (seed == 7) yield return Straight64(r, hb);
            if (seed == 3) yield return Nose64(r, hb);
            if (System.Environment.GetEnvironmentVariable("CW63_ONLY") == "1") { SetHold62(false); yield break; }
            // H: out through the mouth (his place -> the pile by the game's way), round the hull on the ring, in through the mouth
            yield return Place62(hb, "H: at his hull place"); pl = T.Player.transform;
            var wOut = r.WayOnFootR(hb, r.PileAt, 1.8f, CrashWatchRig.BodyR);
            Say($"  H seed {seed}: the game's way out from his place to the pile: {(wOut == null ? "NONE (the grid's)" : wOut.Count + " points")}");
            yield return Leg63("out through the mouth", r.PileAt, wOut != null ? wOut.Skip(1).ToList() : null);
            int k0 = 0; float bd = 1e9f; for (int k = 0; k < ring.Count; k++) { float d = Flat(ring[k] - pl.position).magnitude; if (d < bd) { bd = d; k0 = k; } }
            for (int n = 0; n <= ring.Count; n++) { var to = ring[(k0 + n) % ring.Count]; yield return Leg63($"round the hull, ring point {(k0 + n) % ring.Count + 1} of {ring.Count} ({to.x:0.0}, {to.z:0.0})", to, null); }
            yield return Leg63("to the pile", r.PileAt, null);
            var wIn2 = r.WayOnFootR(r.PileAt, hb, 1.8f, CrashWatchRig.BodyR);
            yield return Leg63("in through the mouth", hb, wIn2 != null ? wIn2.Skip(1).ToList() : null);
            Say($"  H seed {seed}: {stops63} stops; dead end, came free {free63}; HELD, did not come free {holds63}; he ends {Flat(pl.position - hb).magnitude:0.0} m from his place");
            SetHold62(false);
        }
    }
    // F: warmth and health held at 100 every frame from the office side while CW63_HOLD=1 (beside any gate; its checks are not changed)
    [InitializeOnLoad]
    static class HoldGate63
    {
        static bool said;
        static HoldGate63() { if (System.Environment.GetEnvironmentVariable("CW63_HOLD") != "1") return; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
        static void Tick()
        {
            if (!EditorApplication.isPlaying) return; var cb = Object.FindAnyObjectByType<ColdBody>(); if (!cb || cb.Dying) return;
            cb.Warmth = 100f; cb.Health = 100f; if (!said) { said = true; Debug.Log("CWPROBE FORCED by the office (CW63_HOLD=1), beside the gate: his warmth and health held at 100 every editor frame; the gate's checks are not changed"); }
        }
    }
}
