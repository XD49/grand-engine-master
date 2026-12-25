using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw59 : OFFICE-FIRST-TEN-3, an office test, not a gate (the Lead, 12-25), on survival/sleeper-1 @ 498873ce1. Bugs only.
    // Scripted input events through the input system (GateInput), NOT a hand play. The director's own start line; nothing forced.
    // The six points: 1 the restart (after a death and after Alt+R), 2 the very first start, 3 the rifle at 20:00 from his camera,
    // 4 the keys with F12 off and on, 5 the texts, 6 the nose pinch (seed 1). Stills: the Game view, HUD included (ScreenCapture),
    // into reports/office/first-ten-3/seed<N>/. Every frame around a restart is logged by Application.onBeforeRender (test side only).
    public static partial class CwProbe
    {
        static bool Cw59 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw59") >= 0;
        static readonly string grab59 = "D:/Game Dev/Grand Engine Master/office-runs/grab/";

        // ---- reading the game's own switches (read only, by reflection: no game code is changed) ----
        static System.Type Ty59(string name) { foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { System.Type[] ts; try { ts = a.GetTypes(); } catch { continue; } foreach (var t in ts) if (t.Name == name && t.Namespace != null && t.Namespace.StartsWith("GE.")) return t; } return null; }
        static readonly Dictionary<string, System.Type> ty59 = new Dictionary<string, System.Type>();
        static System.Type T59(string n) { if (!ty59.TryGetValue(n, out var t)) { t = Ty59(n); ty59[n] = t; } return t; }
        static object Mem59(object o, System.Type t, string name)
        {
            if (t == null) return null; const BindingFlags f = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;
            var fi = t.GetField(name, f); if (fi != null) return fi.GetValue(fi.IsStatic ? null : o);
            var pi = t.GetProperty(name, f); if (pi != null) return pi.GetValue(pi.GetMethod != null && pi.GetMethod.IsStatic ? null : o);
            return null;
        }
        static string All59(string type, string mem)
        {
            var t = T59(type); if (t == null) return $"{type}: no such type";
            const BindingFlags f = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.FlattenHierarchy;
            if (t.GetField(mem, f) != null || t.GetProperty(mem, f) != null) return $"{type}.{mem} {Mem59(null, t, mem)}";
            var objs = Object.FindObjectsByType(t, FindObjectsSortMode.None); if (objs.Length == 0) return $"{type}.{mem} (none in the scene)";
            return $"{type}.{mem} {string.Join("/", objs.Select(o => Mem59(o, t, mem)?.ToString() ?? "?"))}";
        }
        // the five keys' own switches: I (DebugShown), F3 (InfoRowsShown), H (FullHelp, ShowHelp, HelpShown), Insert (TerrainOne.DebugHud), P (PlayLog paused)
        static string Sw59() => string.Join("; ", new[] { All59("WoodFireRig", "DebugShown"), All59("SnowRig", "InfoRowsShown"), All59("WoodFireRig", "FullHelp"), All59("OneRig", "ShowHelp"), All59("ViewOptions", "HelpShown"), All59("TerrainOne", "DebugHud"), All59("PlayLog", "paused") }) + $"; time scale {Time.timeScale:0.00}";
        static object Hud59() { var t = T59("GameHud"); return t != null ? Object.FindAnyObjectByType(t) : null; }
        static string Prompt59()
        {
            var h = Hud59(); if (h == null) return "no HUD"; var s = Mem59(h, h.GetType(), "State"); if (s == null) return "no HUD state";
            string k = Mem59(s, s.GetType(), "PromptKey") as string, w = Mem59(s, s.GetType(), "PromptWord") as string, m = Mem59(s, s.GetType(), "Message") as string;
            return $"prompt key '{k}' word '{w}', message '{m}'";
        }
        static string PackText59()
        {
            var t = T59("WorldHud"); var wh = t != null ? Object.FindAnyObjectByType(t) : null; if (wh == null) return "no WorldHud";
            var v = Mem59(wh, t, "view"); if (v == null) return "no pack view"; return $"pack side text '{Mem59(v, v.GetType(), "Aside")}', open {Mem59(v, v.GetType(), "Open")}";
        }
        // what the crosshair is on: the game's own aimed thing, and the first collider on the screen's middle ray
        static string Cross59()
        {
            var cam = T && T.Camera ? T.Camera.Cam : null; string aimed = W != null && W.Aimed != null ? W.Aimed.Name : "nothing";
            if (!cam) return $"aimed '{aimed}', no camera";
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); string hit = Physics.Raycast(ray, out var h, 8f, ~0, QueryTriggerInteraction.Ignore) ? $"'{h.collider.name}' at {h.distance:0.00} m" : "nothing within 8 m";
            var pl = T.Player.transform.position; return $"he stands at ({pl.x:0.00}, {pl.y:0.00}, {pl.z:0.00}), looking {cam.transform.forward.x:0.00},{cam.transform.forward.y:0.00},{cam.transform.forward.z:0.00}; the game's aimed thing '{aimed}'; the middle ray hits {hit}; the top line '{(W ? W.LastSay : "")}'; {Prompt59()}";
        }
        static string Hands59()
        {
            var pat = CrashWatchPatrol.I; var craft = Object.FindAnyObjectByType<LoopCraft>();
            return $"rifle in his hands {(pat ? pat.HasRifle : false)}, rifle drawn on his body {(pat ? pat.BodyRifleShown : false)} ({(pat ? pat.BodyRifleDrawn() : -1)} renderers on), rifle lies {(pat ? pat.RifleLies : false)}; things in his hands {(W != null ? W.Hands.Count : -1)}, dragged '{(W != null && W.Dragged != null ? W.Dragged.Name : "none")}', axe in hand {(craft ? craft.AxeInHand : false)}";
        }
        static string Beam59()
        {
            var cam = T && T.Camera ? T.Camera.Cam : null; var pat = CrashWatchPatrol.I; var bm = GameObject.Find("drop beam (stand-in)"); var nm = GameObject.Find("drop name (stand-in)");
            // mended (the Lead 12-26): "in his view" was the object's pivot only, and "drawn by a camera" counts any camera (the editor's Scene view too).
            // Now: 21 points along the drawn shape's longest side (its renderer's box, through the middle), each in front of his camera, inside his view and
            // not hidden (a ray from his eye to it meets nothing first). Seen = at least one such point. With the length it covers on his screen in pixels.
            string Vis(GameObject g)
            {
                if (!g) return "NOT FOUND"; var rd = g.GetComponent<Renderer>(); if (!rd || !cam) return $"active {g.activeInHierarchy}, renderer {(rd ? "on " + rd.enabled : "none")}, camera {(cam ? "yes" : "none")}";
                var b = rd.bounds; Vector3 ax = b.size.x >= b.size.y && b.size.x >= b.size.z ? Vector3.right * b.extents.x : b.size.y >= b.size.z ? Vector3.up * b.extents.y : Vector3.forward * b.extents.z;
                var lf = g.GetComponent<LineRenderer>(); var pts = new List<Vector3>();
                if (lf && lf.positionCount >= 2) { var a0 = lf.useWorldSpace ? lf.GetPosition(0) : g.transform.TransformPoint(lf.GetPosition(0)); var a1 = lf.useWorldSpace ? lf.GetPosition(lf.positionCount - 1) : g.transform.TransformPoint(lf.GetPosition(lf.positionCount - 1)); for (int k = 0; k <= 20; k++) pts.Add(Vector3.Lerp(a0, a1, k / 20f)); }
                else for (int k = 0; k <= 20; k++) pts.Add(b.center + ax * (k / 10f - 1f));
                int inView = 0, seen = 0; Vector2 lo = new Vector2(1e9f, 1e9f), hi = new Vector2(-1e9f, -1e9f); var eye = cam.transform.position;
                foreach (var q in pts)
                {
                    var sp = cam.WorldToViewportPoint(q); if (!(sp.z > 0 && sp.x >= 0 && sp.x <= 1 && sp.y >= 0 && sp.y <= 1)) continue; inView++;
                    var d = q - eye; bool hid = Physics.Raycast(eye, d.normalized, out var hit, Mathf.Max(0f, d.magnitude - 0.3f), ~0, QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(g.transform) && !(T.Player && hit.transform.IsChildOf(T.Player.transform));
                    if (hid) continue; seen++; var px = cam.ViewportToScreenPoint(sp); lo = Vector2.Min(lo, px); hi = Vector2.Max(hi, px);
                }
                float len = seen > 1 ? (hi - lo).magnitude : 0f;
                return $"active {g.activeInHierarchy}, renderer on {rd.enabled}; of 21 points along it: {inView} inside his view, {seen} inside it and not hidden; SEEN {(seen > 0 && rd.enabled && g.activeInHierarchy)}; on his screen about {len:0} px long ({cam.pixelWidth}x{cam.pixelHeight}); its middle {(b.center - eye).magnitude:0.0} m from his eye";
            }
            var tm = nm ? nm.GetComponent<TextMesh>() : null;
            return $"the beam: {Vis(bm)}; the name '{(tm ? tm.text : "?")}': {Vis(nm)}; the rifle {(pat && pat.RifleLies ? $"lies at ({pat.RifleAt.x:0.0}, {pat.RifleAt.z:0.0}), {Flat(pat.RifleAt - T.Player.transform.position).magnitude:0.0} m from him; lit by '{pat.RifleLitBy}' {pat.RifleLitM:0.0} m" : "does not lie")}; clock {(O && O.Clock != null ? O.Clock.Face : "?")}";
        }

        // ---- every frame drawn, from the test side (Application.onBeforeRender): when it came, and around a restart a still of each one ----
        struct Fr59 { public int f; public float t; public long wall; public bool busy, stopped, down; public int n; public string scene, file, prompt; }
        static readonly List<Fr59> fr59 = new List<Fr59>(); static bool arm59, perFrame59; static int frShots59; static string frTag59 = "", frDir59 = ""; static float frLastT59 = -1f, frStopT59 = -1f, frStopLen59; static int frStopAt59 = -1;
        static readonly HashSet<string> deadPrompts59 = new HashSet<string>();
        static void Frame59()
        {
            if (!arm59) return; float t = Time.realtimeSinceStartup; bool busy = CrashWatchRestart.Busy;
            var e = new Fr59 { f = Time.frameCount, t = t, wall = System.DateTimeOffset.Now.ToUnixTimeMilliseconds(), busy = busy, stopped = CrashWatchDeath.Stopped, down = CrashWatchDeath.Down, n = CrashWatchRestart.Count, scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name };
            if (CrashWatchDeath.Down || CrashWatchDeath.Stopped) { var p = Prompt59(); e.prompt = p; deadPrompts59.Add(p + $" | top line '{(W ? W.LastSay : "")}'"); }
            if (frLastT59 > 0f && t - frLastT59 > 0.5f && frStopAt59 < 0) { frStopAt59 = fr59.Count; frStopT59 = frLastT59; frStopLen59 = t - frLastT59; perFrame59 = false; }
            if (busy && frStopAt59 < 0 && frShots59 < 40) perFrame59 = true;
            if (perFrame59) { e.file = $"{frTag59}_frame{frShots59++:00}_f{Time.frameCount}.png"; ScreenCapture.CaptureScreenshot(frDir59 + e.file); }
            fr59.Add(e); frLastT59 = t;
        }
        static void Arm59(string tag)
        {
            fr59.Clear(); deadPrompts59.Clear(); frShots59 = 0; frTag59 = tag; frLastT59 = -1f; frStopAt59 = -1; frStopT59 = -1f; perFrame59 = false;
            frDir59 = dir55 + "frames/"; Directory.CreateDirectory(frDir59);
            Application.onBeforeRender -= Frame59; Application.onBeforeRender += Frame59; arm59 = true;
            // the outside picture: a watcher outside Unity (office-runs/grab59.ps1) takes the Unity window off the screen while this file stands; no key or mouse is sent
            try { Directory.CreateDirectory(grab59); File.WriteAllText(grab59 + $"seed{seedNow59}_{tag}.arm", $"{System.DateTime.Now:HH:mm:ss.fff}"); } catch { }
        }
        static void Disarm59(string tag)
        {
            arm59 = false; perFrame59 = false; Application.onBeforeRender -= Frame59;
            var sb = new System.Text.StringBuilder(); sb.AppendLine("frame,real_s,wall_ms,busy,stopped,down,restarts,scene,still,prompt");
            float t0 = fr59.Count > 0 ? fr59[0].t : 0f;
            foreach (var e in fr59) sb.AppendLine($"{e.f},{e.t - t0:0.000},{e.wall},{e.busy},{e.stopped},{e.down},{e.n},{e.scene},{e.file},\"{e.prompt}\"");
            File.WriteAllText(dir55 + $"frames_{tag}.csv", sb.ToString());
            // the longest frame gaps, and the frames drawn while the restart was busy before the stop
            var gaps = new List<(float d, int i)>(); for (int i = 1; i < fr59.Count; i++) gaps.Add((fr59[i].t - fr59[i - 1].t, i));
            var top = gaps.OrderByDescending(g => g.d).Take(4).ToList();
            Say($"  1 {tag}: {fr59.Count} frames drawn from the {(tag.Contains("alt") ? "key" : "death")} to the end of the watch; the longest gaps with no new frame: {string.Join("; ", top.Select(g => $"{g.d:0.00} s after frame {fr59[g.i - 1].f} ({fr59[g.i - 1].t - t0:0.00} s in, busy {fr59[g.i - 1].busy}, scene '{fr59[g.i - 1].scene}', still '{fr59[g.i - 1].file}') to frame {fr59[g.i].f} (scene '{fr59[g.i].scene}')"))}");
            var busyBefore = fr59.Where((e, i) => e.busy && (frStopAt59 < 0 || i < frStopAt59)).ToList();
            Say($"  1 {tag}: frames drawn while the restart was busy BEFORE the first stop over 0.5 s: {busyBefore.Count} ({string.Join(", ", busyBefore.Select(e => $"f{e.f} {e.t - t0:0.00} s '{e.file}' lum {(e.file != null ? Lum57(frDir59 + e.file) : -1f):0.000}"))}); the first stop: {(frStopAt59 >= 0 ? $"{frStopLen59:0.00} s with no new frame, from {frStopT59 - t0:0.00} s in" : "none over 0.5 s")}");
            if (deadPrompts59.Count > 0) Say($"  5 {tag}: what the HUD held while he lay dead (each distinct): {string.Join(" || ", deadPrompts59)}");
        }
        static int seedNow59 = 1;
        static string FireSafe59(CrashWatchRig rr) { try { return rr && T && T.Player && W != null && W.W != null && cb30 ? Fire56(rr.HullFireAt, T.Player.transform.position) : $"not readable yet (rig {(rr ? "yes" : "no")}, player {(T && T.Player ? "yes" : "no")}, wood world {(W != null && W.W != null ? "yes" : "no")})"; } catch (System.Exception e) { return "not readable: " + e.GetType().Name; } }

        // the restart watch: the frame log + the outside picture around Back55 (its stills every 2 s, its samples every 0.5 s, the first picture, W)
        static IEnumerator Back59(string tag, float tD, int n0, Object tr0)
        {
            yield return Back55(tag, tD, n0, tr0);
            Disarm59(tag);
            Say($"  1 {tag}: the game: took {CrashWatchRestart.LastTookS:0.0} s to load, then the black held {CrashWatchRestart.LastHeldS:0.0} s (ready {CrashWatchRestart.LastHeldOk}); why '{CrashWatchRestart.LastWhy}'");
        }
        static IEnumerator After59(string tag)
        {
            yield return Settle55(60f); yield return Seconds(1.0f);
            { float t = Time.time; while (CrashWatchPatrol.I != null && !CrashWatchPatrol.I.RifleLies && !CrashWatchPatrol.I.HasRifle && Time.time - t < 10f) yield return null; }
            var pl = T.Player.transform; var r = CrashWatchRig.I;
            Say($"  3 {tag}: after the restart, before any key: {Hands59()}; {Flat(pl.position - r.SpawnAt).magnitude:0.0} m from the wake spot; {State55()}");
            if (CrashWatchPatrol.I && CrashWatchPatrol.I.RifleLies)
            {
                yield return GateInput.LookAt(T.Camera, CrashWatchPatrol.I.RifleAt + Vector3.up * 0.5f, 1.5f, 200); yield return Seconds(0.5f);
                Say($"  3 {tag}: from where he wakes, looking at the rifle: {Beam59()}");
                yield return Snap55($"{tag}_rifle_from_wake", $"3 {tag}: after the restart, from where he wakes, looking at the rifle");
            }
            Say($"  4 {tag}: the switches after the restart: {Sw59()}; test words {OldHud.Tests}");
        }

        static IEnumerator Run59()
        {
            // ===== 2. THE VERY FIRST START: the first picture, then every 0.5 s for 5 s (no wait for the world: what the player gets) =====
            seedNow59 = seed; dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/first-ten-3/seed{seed}/")); Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", "");
            Application.logMessageReceived += Log55; Application.logMessageReceived -= Black57; Application.logMessageReceived += Black57; blackN57 = -1; notDone55.Clear(); shots55 = 0; fails22 = 0; stuck30 = 0; walked30 = 0f;
            {
                var first = new List<(float t, int f, string file, string note)>(); float t0 = Time.realtimeSinceStartup; int f0 = Time.frameCount; float next = 0f;
                Arm59("first_start"); perFrame59 = false;
                while (Time.realtimeSinceStartup - t0 < 5.05f)
                {
                    float el = Time.realtimeSinceStartup - t0;
                    if (el >= next)
                    {
                        next += 0.5f; shots55++; var file = $"{shots55:00}_first_start_{el:0.0}s.png"; ScreenCapture.CaptureScreenshot(dir55 + file);
                        var rr = CrashWatchRig.I; var fr = Object.FindAnyObjectByType<WoodFireRig>(); var cb = Object.FindAnyObjectByType<ColdBody>();
                        string note = $"2: the very first start, {el:0.00} real s after the probe's first step in Play (frame {Time.frameCount}, {Time.frameCount - f0} after); land {(T ? $"ready {T.Ready}" : "none")}, rig {(rr ? $"built {rr.Built}, crash laid {rr.CrashLaid}" : "none")}, player {(T && T.Player ? "yes" : "no")}, the hull fire {FireSafe59(rr)}, felt {(cb ? cb.FeltNow : -99f):0.0}, restart busy {CrashWatchRestart.Busy}; the fire rig line '{(fr ? fr.SayNow : "no fire rig")}'";
                        first.Add((el, Time.frameCount, file, note));
                    }
                    yield return null;
                }
                yield return Seconds(1.0f);
                foreach (var x in first) { Say($"  still {x.file}: {x.note}; brightness {Lum57(dir55 + x.file):0.000}"); File.AppendAllText(dir55 + "stills.txt", $"{x.file}: {x.note}; brightness {Lum57(dir55 + x.file):0.000}\n"); }
                arm59 = false; Application.onBeforeRender -= Frame59;
                var gaps = new List<(float d, int i)>(); for (int i = 1; i < fr59.Count; i++) gaps.Add((fr59[i].t - fr59[i - 1].t, i));
                Say($"  2: frames drawn in the first {Time.realtimeSinceStartup - t0:0.0} s: {fr59.Count}; the longest gaps: {string.Join("; ", gaps.OrderByDescending(g => g.d).Take(3).Select(g => $"{g.d:0.00} s after {fr59[g.i - 1].t - fr59[0].t:0.00} s"))}");
                try { var arm = grab59 + $"seed{seed}_first_start.arm"; if (File.Exists(arm)) File.Delete(arm); } catch { }
            }
            yield return Up6(); yield return Settle55(240f);
            { float t = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || !CrashWatchRig.I.AxeLaid) && Time.time - t < 120f) yield return null; }
            var r = CrashWatchRig.I; if (r == null || T == null || cb30 == null) { Say("the world did not come up"); Done(2); yield break; }
            Say($"=== OFFICE-FIRST-TEN-3 seed {T.Seed}: scripted input events, NOT a hand play; the director's start line; nothing forced ===");
            Say($"  start: hour switch {CrashWatchRig.DayStartHour}, patrol held {CrashWatchPatrol.ProbeOff}, rifle forced in hand {CrashWatchPatrol.ProbeRifleInHand}, maze kept {CrashWatchRig.ProbeKeepMaze}; test words {OldHud.Tests}");
            Application.logMessageReceived -= Log59; Application.logMessageReceived += Log59;
            deaths59 = 0; armT59 = -1f; Application.onBeforeRender -= Guard59; Application.onBeforeRender += Guard59;   // a death at any time: its frames are logged from the fall
            GateInput.Begin(); yield return Seconds(1.0f);
            Transform pl = null; FollowCamera cam = null; CrashWatchPatrol pat = null; LoopInventory inv = null;
            bool didPack = false, didRifle = false, didKeys = false, didNose = seed != 1, didAltR = false; int lives = 0;

            life:
            pl = T.Player.transform; cam = T.Camera; pat = CrashWatchPatrol.I; inv = Object.FindAnyObjectByType<LoopInventory>(); r = CrashWatchRig.I; GateInput.Begin();
            if (lives == 0)
            {
                yield return Snap55("wake_frame", "2: the first frame after the world is up, before any key");
                Say($"  3 first start: before any key: {Hands59()}; {Flat(pl.position - r.SpawnAt).magnitude:0.0} m from the wake spot; {State55()}");
            }
            yield return GateInput.Click(); yield return Seconds(0.5f);
            if (lives > 0) Say($"  === life {lives + 1}: going on from the first step not done; {State55()} ===");

            // ===== 5a. the pack text, F12 off =====
            if (!didPack)
            {
                Say($"  5: the test words now {OldHud.Tests}");
                yield return F12To59(false);
                yield return GateInput.Tap(Key.Tab); yield return Seconds(0.8f);
                Say($"  5: Tab: the pack shown {(inv ? inv.PackShown : false)}; {PackText59()}");
                yield return Snap55("pack_open_f12_off", $"5: the pack open, F12 off: {PackText59()}");
                yield return GateInput.Tap(Key.Tab); yield return Seconds(0.5f);
                Say($"  5: Tab again: the pack shown {(inv ? inv.PackShown : false)}");
                if (Dead59) goto died; didPack = true;
            }

            // ===== 3. THE RIFLE AT 20:00 from his camera: from where he wakes, halfway, close; then F =====
            if (!didRifle)
            {
                if (pat.RifleLies)
                {
                    var ra = pat.RifleAt; var look = ra + Vector3.up * 0.5f; string L = lives == 0 ? "" : $"life{lives + 1}_";
                    yield return GateInput.LookAt(cam, look, 1.5f, 200); yield return Seconds(0.5f);
                    Say($"  3: from where he wakes: {Beam59()}");
                    yield return Snap55($"{L}rifle_from_wake", "3: from where he wakes, looking at the rifle");
                    var way = r.WayOnFoot(pl.position, ra); Vector3 half = Vector3.Lerp(pl.position, ra, 0.5f);
                    if (way != null && way.Count > 1) { float len = 0f; for (int k = 1; k < way.Count; k++) len += Flat(way[k] - way[k - 1]).magnitude; float h = len * 0.5f, acc = 0f; for (int k = 1; k < way.Count; k++) { float d = Flat(way[k] - way[k - 1]).magnitude; if (acc + d >= h) { half = Vector3.Lerp(way[k - 1], way[k], (h - acc) / Mathf.Max(0.01f, d)); break; } acc += d; } Say($"  3: the way on foot to the rifle: {len:0.0} m, {way.Count} points"); }
                    else Say("  3: no way on foot to the rifle: halfway on the straight line");
                    yield return Way55(half, 0.6f, 90f); if (Dead59) goto died; yield return GateInput.LookAt(cam, look, 1.5f, 200); yield return Seconds(0.5f);
                    Say($"  3: halfway: {Beam59()}"); yield return Snap55($"{L}rifle_halfway", "3: halfway, looking at the rifle");
                    var close = ra + Flat(pl.position - ra).normalized * 1.6f; yield return Way55(close, 0.4f, 60f); if (Dead59) goto died; yield return GateInput.LookAt(cam, look, 1.5f, 200); yield return Seconds(0.5f);
                    Say($"  3: close: {Beam59()}"); yield return Snap55($"{L}rifle_close", "3: close, looking at the rifle");
                    for (int k = 0; k < 4 && !pat.HasRifle && !Dead59; k++)
                    {
                        var by = ra + Quaternion.Euler(0f, k * 90f, 0f) * Flat(pl.position - ra).normalized * 0.8f;
                        yield return GoF55(by, 0.35f, 20f); if (Dead59) break; yield return GateInput.LookAt(cam, ra + Vector3.up * 0.06f, 1.5f, 200); yield return Seconds(0.3f);
                        bool reach = pat.RifleInReach(); string before = Cross59();
                        if (k == 0) yield return Snap55($"{L}rifle_aimed", $"3: aiming at the lying rifle, in reach {reach}");
                        yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                        Say($"  3: F try {k + 1}: in reach {reach}; has the rifle now {pat.HasRifle}; at the F: {before}");
                        if (!pat.HasRifle) { Say($"  3: REFUSED (try {k + 1}): after the F: {Cross59()}"); yield return Snap55($"{L}rifle_refused_{k + 1}", $"3: F try {k + 1} did not give the rifle"); }
                    }
                    if (Dead59) goto died;
                    Say($"  3: the rifle: {Hands59()}; magazines {(pat.Gun ? pat.Gun.RifleMags : -1)}");
                    yield return Snap55($"{L}rifle_after_F", $"3: after F on the rifle: in his hands {pat.HasRifle}");
                }
                else Say($"  3: the rifle does not lie anywhere: {Hands59()}");
                if (Dead59) goto died; didRifle = true;
            }

            // ===== 4. KEYS with F12 off: I, F3, H, Insert, P by their own switches; all other keys; then F12 on: the five again =====
            if (!didKeys)
            {
                string L = lives == 0 ? "" : $"life{lives + 1}_";
                yield return F12To59(false);
                Say($"  4: F12 off: the test words {OldHud.Tests}; the switches: {Sw59()}");
                yield return Snap55($"{L}f12_off", $"4: F12 off: the test words {OldHud.Tests}");
                foreach (var on in new[] { false, true })
                {
                    if (on) { yield return F12To59(true); if (!OldHud.Tests) { notDone55.Add("4: F12 did not turn the test words on"); break; } yield return Snap55($"{L}f12_on", $"4: F12 on: the test words {OldHud.Tests}"); }
                    foreach (var k in new[] { Key.I, Key.F3, Key.H, Key.Insert, Key.P })
                    {
                        if (Dead59) break; string s0 = Sw59(); int l0 = logs59; int rs0 = CrashWatchRestart.Count;
                        yield return GateInput.Tap(k); yield return Wait55(1.0f); if (Dead59) break; string s1 = Sw59(); bool logged = logs59 != l0;
                        Say($"  4: F12 {(on ? "ON" : "off")}, {k}: {(s1 != s0 ? "CHANGED" : "no switch changed")}{(stood55 ? " (game time stood still)" : "")}{(CrashWatchRestart.Count != rs0 ? " (A RESTART CAME IN BETWEEN)" : "")}; the test words {OldHud.Tests}; before [{s0}]; after [{s1}]{(logged ? $"; a game log line: '{lastLog59}'" : "")}");
                        yield return Snap55($"{L}f12_{(on ? "on" : "off")}_{k}", $"4: F12 {(on ? "on" : "off")}, after {k}");
                        if (s1 != s0 || stood55) { yield return GateInput.Tap(k); yield return Wait55(1.0f); Say($"  4: {k} again: [{Sw59()}]"); }
                    }
                    if (Dead59) break;
                    if (on) { yield return F12To59(false); }
                    if (!on)
                    {   // all other keys, as in run 2 (I, H, Insert, P, F3 are above)
                        string Sig() { var p = T && T.Player ? T.Player.transform.position : Vector3.zero; return $"tests {OldHud.Tests}|scale {Time.timeScale:0.00}|cursor {Cursor.lockState}|at {p.x:0.0},{p.z:0.0}|pack {(inv && inv.Inv != null ? inv.Inv.Total : -1)}|restarts {CrashWatchRestart.Count}"; }
                        var fk = new[] { Key.F1, Key.F2, Key.F3, Key.F4, Key.F5, Key.F6, Key.F7, Key.F8, Key.F9, Key.F10, Key.F11 };
                        var letters = new[] { Key.Backquote, Key.I, Key.H, Key.K, Key.L, Key.P, Key.O, Key.N, Key.M, Key.B, Key.J, Key.U, Key.Y, Key.T, Key.Z, Key.X, Key.E, Key.Home, Key.End, Key.Insert, Key.Delete, Key.PageUp, Key.PageDown };
                        var list = new List<(Key k, bool alt)>(); foreach (var k in fk) if (k != Key.F3) list.Add((k, false)); foreach (var k in letters) if (k != Key.I && k != Key.H && k != Key.P && k != Key.Insert) list.Add((k, false));
                        foreach (var k in fk) if (k != Key.F4) list.Add((k, true)); foreach (var k in letters) list.Add((k, true));
                        for (int d = 0; d < 10; d++) list.Add((GateInput.Digit(d), true));
                        int changed = 0, tried = 0;
                        foreach (var (k, alt) in list)
                        {
                            if (Dead59) break; tried++;
                            string name = (alt ? "Alt+" : "") + k; string s0 = Sig(), w0 = Sw59(); int l0 = logs59; float h0 = cb30 ? cb30.Health : -1f;
                            if (alt) { GateInput.Hold(Key.LeftAlt, true); yield return null; } yield return GateInput.Tap(k); if (alt) GateInput.Hold(Key.LeftAlt, false); yield return Wait55(1.0f);
                            if (Dead59) break;
                            if (stood55) { Say($"  4: after {name} game time STOOD STILL (time scale {Time.timeScale:0.00}, editor paused {UnityEditor.EditorApplication.isPaused})"); yield return Snap55($"{L}key_{name.Replace("+", "_")}_time_stood", $"4: game time stood still after {name}"); if (UnityEditor.EditorApplication.isPaused) { notDone55.Add($"4: the editor was paused after {name}; the keys after it not tried"); break; } }
                            string s1 = Sig(), w1 = Sw59(); bool logged = logs59 != l0;
                            if (s1 != s0 || logged || w1 != w0)
                            {
                                changed++; Say($"  4: {name} DID something: {(s1 != s0 ? $"[{s0}] to [{s1}] " : "")}{(w1 != w0 ? $"switches [{w0}] to [{w1}] " : "")}{(logged ? $"a game log line: '{lastLog59}'" : "")} (health {h0:0} to {(cb30 ? cb30.Health : -1f):0}, shown only)");
                                yield return Snap55($"{L}key_{name.Replace("+", "_")}", $"4: after {name}");
                                if (alt) { GateInput.Hold(Key.LeftAlt, true); yield return null; } yield return GateInput.Tap(k); if (alt) GateInput.Hold(Key.LeftAlt, false); yield return Wait55(1.0f);
                                Say($"  4: {name} pressed again: [{Sig()}] [{Sw59()}]");
                            }
                        }
                        if (Dead59) { Say($"  4: he died after {tried} of the other keys: the keys start again in the next life"); break; }
                        Say($"  4: {list.Count} other keys tried with F12 off; {changed} did something (above); every other one changed nothing I measure (the test words, time scale, cursor, where he stands, the pack, restarts, a game log line, the five switches)");
                    }
                }
                if (Dead59) goto died;
                yield return F12To59(false); didKeys = true;
            }

            // ===== 6. THE NOSE PINCH, seed 1: only the stops counted (his place -> the pile -> his place, twice, by the game's way) =====
            if (!didNose)
            {
                var gap = NoseGap55(out string how); Say($"  6: the nose gap: ({gap.x:0.0}, {gap.z:0.0}), {how}");
                int stopsNear = 0, stopsAll = 0; float nearest = 1e9f; var plN = pl;
                for (int lap = 1; lap <= 2 && !Dead59; lap++)
                {
                    foreach (var (to, name) in new[] { (r.PileAt, "the pile"), (r.HullBodyAt, "his place") })
                    {
                        if (Dead59) break; int s0 = stuck30; float t0 = Time.time; int sNear0 = stopsNear;
                        System.Func<bool> watch = () => { if (!plN) return false; float d = Flat(plN.position - gap).magnitude; if (d < nearest) nearest = d; if (stuck30 != wStuck59) { if (d < 4f) stopsNear += stuck30 - wStuck59; wStuck59 = stuck30; } return false; };
                        wStuck59 = stuck30; yield return Way55(to, 0.8f, 120f, watch); if (Dead59) break; if (stuck30 != wStuck59 && Flat(pl.position - gap).magnitude < 4f) stopsNear += stuck30 - wStuck59;
                        stopsAll += stuck30 - s0;
                        Say($"  6: lap {lap}, to {name}: {(go30Ok ? "there" : "NOT there: " + go30Why)} in {Time.time - t0:0} s; stops on this leg {stuck30 - s0} ({stopsNear - sNear0} within 4 m of the gap); at ({pl.position.x:0.0}, {pl.position.z:0.0})");
                    }
                }
                if (Dead59) goto died;
                Say($"  6: the nose pinch: {stopsAll} stops in 2 laps, {stopsNear} of them within 4 m of the gap; nearest to the gap {nearest:0.0} m");
                didNose = true;
            }

            // ===== 1. a death, if none came yet: he stands where he woke, no key, at most 15 min =====
            if (deaths59 == 0)
            {
                yield return Way55(r.SpawnAt, 1.0f, 120f); Release55();
                if (!Dead59)
                {
                    Say($"  1: he stands where he woke, no key, until he dies (at most 15 min): {State55()}");
                    float t = Time.time, said = Time.time; while (!Dead59 && Time.time - t < 900f) { if (Time.time - said > 60f) { said = Time.time; Nearest30(pl.position, out float bd); Say($"  1: {Time.time - t:0} s: {State55()}; nearest machine {bd:0} m"); } yield return null; }
                }
                if (Dead59) goto died;
                notDone55.Add("1: he did not die in 15 min of standing");
            }

            // ===== 1. Alt+R, alive, F12 off =====
            if (!didAltR)
            {
                yield return F12To59(false); yield return Seconds(2f);
                int n1 = CrashWatchRestart.Count; var tr1 = T; Arm59("alt_r_restart"); float tA = Time.realtimeSinceStartup;
                Say($"  1: Alt+R, alive, the test words {OldHud.Tests}: {State55()}");
                GateInput.Hold(Key.LeftAlt, true); yield return null; yield return GateInput.Tap(Key.R); GateInput.Hold(Key.LeftAlt, false);
                yield return Back59("alt_r_restart", tA, n1, tr1); didAltR = true;
                yield return After59("after_alt_r");
            }
            goto end;

            // a death at any step: its frames (armed at the fall), the restart by itself, the checks after it; then the next life goes on
            died:
            Release55();
            {
                string tag = $"death{deaths59 + 1}_restart"; if (!arm59) Arm59(tag); else frTag59 = tag;
                int n0 = CrashWatchRestart.Count; float tD = armT59 > 0f ? armT59 : Time.realtimeSinceStartup; var tr0 = T; deaths59++;
                var crew = CrashWatchSearch.I && pl ? CrashWatchSearch.I.Spots.Where(x => x.Row.model == CrashWatchSettings.FindModel.CrewSlumped || x.Row.model == CrashWatchSettings.FindModel.CrewSide).Select(x => Flat(x.At - pl.position).magnitude).DefaultIfEmpty(-1f).Min() : -1f;
                Say($"  1: he died (death {deaths59}, life {lives + 1}): '{CrashWatchDeath.Line}'; {State55()}; nearest dead crewman {crew:0.0} m, the rifle {(pat && pl && pat.RifleLies ? $"{Flat(pat.RifleAt - pl.position).magnitude:0.0} m" : "not lying")}; {Prompt59()}");
                yield return Back59(tag, tD, n0, tr0); armT59 = -1f;
                yield return After59($"after_death{deaths59}");
                lives++;
                if (deaths59 >= 4) { notDone55.Add("he died 4 times: the steps not done by then were not done"); goto end; }
                goto life;
            }

            end:
            Release55(); GateInput.End(); Application.logMessageReceived -= Log55; Application.logMessageReceived -= Log59; arm59 = false; Application.onBeforeRender -= Frame59; Application.onBeforeRender -= Guard59;
            foreach (var (ok, name) in new[] { (didPack, "5: the pack text"), (didRifle, "3: the rifle"), (didKeys, "4: the keys"), (didNose, "6: the nose pinch"), (deaths59 > 0, "1: a death and its restart"), (didAltR, "1: Alt+R") }) if (!ok) notDone55.Add($"{name}: not finished");
            foreach (var n in notDone55.Distinct()) Say($"  NOT DONE: {n}");
            Say($"RESULT cw59 seed {(T ? T.Seed : seed)}: done; {deaths59} deaths, {CrashWatchRestart.Count} restarts; {shots55} stills; stuck {stuck30} times; {notDone55.Distinct().Count()} parts not done");
            Done(0);
        }
        static bool Dead59 => Dead30 || armT59 > 0f;
        static int wStuck59, deaths59, logs59; static float armT59 = -1f; static string lastLog59 = "";
        static void Log59(string m, string st, LogType t) { if (m.StartsWith("CWPROBE") || m.StartsWith("CW restart")) return; logs59++; lastLog59 = (t == LogType.Log ? "" : t + ": ") + (m.Length > 160 ? m.Substring(0, 160) : m); }
        static void Guard59() { if (!arm59 && CrashWatchDeath.Down) { Arm59($"death{deaths59 + 1}_restart"); armT59 = Time.realtimeSinceStartup; } }
        // F12 until the test words read as asked (the tap is read by the HUD on a later frame), at most 3 taps
        static IEnumerator F12To59(bool on)
        {
            for (int i = 0; i < 3 && OldHud.Tests != on; i++) { yield return GateInput.Tap(Key.F12); float t = Time.realtimeSinceStartup; while (OldHud.Tests != on && Time.realtimeSinceStartup - t < 2f) yield return null; }
            if (OldHud.Tests != on) Say($"  F12: the test words did NOT come {(on ? "on" : "off")} in 3 taps");
        }
    }
}
