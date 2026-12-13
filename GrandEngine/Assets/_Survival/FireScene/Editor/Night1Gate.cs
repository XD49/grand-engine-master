using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT-1 gate, leg 1 (day 1 numbers; windowed Play, fixed 1/30 s frames via GateRun):
    //  L. the layout: kit, matches, the dying fire, snags and stand (distances), the lighthouse, the deadfall stock and what is real.
    //  R. the REACH rows through the real felt code (Walker.Env): normal day, windy day, clear night, snowing night; for each
    //     standing / walking / working: minutes to the first frost, to warmth 0, to death (health), the turn-back point (half of the
    //     way to death) and its metres at the fresh-snow walk (0.7 m/s); and the loaded walk home (dragging) as its own row.
    //  P. perf: real frame ms at the camp and at the forest edge (all the deadfall there made real).
    //  F. the dying fire left alone: scene seconds (= real seconds at x1) until no fire is left at the camp; the torch stick's state.
    //  stills: start view, the dying fire, the forest from the camp, the lighthouse from the forest edge at night.
    public static partial class Night1Gate
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_night1/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended; static double limitS = 1500;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();
        const float FreshMs = 0.7f;

        [MenuItem("Survival/NIGHT-1 gate leg 1 (layout, reach, perf, dying fire)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("NIGHT1GATE: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            limitS = 1500; jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static bool Passed => errors == 0 && fails == 0 && ended == "done";
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(Passed ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("NIGHT1GATE " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; Time.timeScale = 1f; GateRun.End();
            string verdict = $"NIGHT1GATE done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
            results.Insert(0, verdict);
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results)); } catch { }
            Debug.Log(verdict + "\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > limitS) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name) { yield return Frames(4); float ts = Time.timeScale; Time.timeScale = 0f; still = name; while (still != null) yield return null; Time.timeScale = ts; Log($"still {name}"); }
        static int frameEvery, frameN, clipN;
        static void StartFrames()
        {
            int.TryParse(System.Environment.GetEnvironmentVariable("NIGHT1_FRAMES") ?? "0", out frameEvery); frameN = 0; clipN = 0;
            if (frameEvery > 0) System.IO.Directory.CreateDirectory("Logs/night1_frames");
        }
        static void EndOfFrame()
        {
            if (!running || !Application.isPlaying) return;
            // the report-3 clip (NIGHT1_FRAMES=n): every n-th frame as a jpg to Logs/night1_frames/, encoded outside (Blender)
            if (still == null && frameEvery > 0 && frameN++ % frameEvery == 0)
            {
                var f = ScreenCapture.CaptureScreenshotAsTexture(); if (!f) return;
                System.IO.File.WriteAllBytes($"Logs/night1_frames/f{clipN++:000000}.jpg", f.EncodeToJPG(80)); Object.DestroyImmediate(f); return;
            }
            if (still == null) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null;
        }
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; EndOfFrame(); } }
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static Vector3 OnGround(Vector3 p) { p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }
        static IEnumerator Stand(Vector3 at, Vector3 look, float pitch)
        {
            at = OnGround(at); var d = Flat(look - at); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw); var c = O.Valley.Camera; c.Yaw = yaw; c.Pitch = pitch; yield return Frames(8);
        }
        static string M(float s) => float.IsInfinity(s) || float.IsNaN(s) ? "never" : (s / 60f).ToString("0.0");

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            var o = O; var rig = R; if (ns == null || !ns.Done) { Log("STUCK scene not ready"); yield break; }
            var cb = rig.GetComponent<ColdBody>(); if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            yield return Frames(30);
            var st = ns.settings; var s = cb.Cold; var w = o.Valley.Player.GetComponent<Walker>(); var ds = o.DaySettings.clock; var snow = o.Snow;
            var camp = ns.Camp; var up = ns.Upwind; var side = Vector3.Cross(Vector3.up, up);

            // L: layout
            Log($"L | kit [{string.Join(", ", st.startKit)}], matches {rig.Matches} (asset {st.startMatches}); clock {o.Clock.Face}; wind {snow.Weather.WindMs:0.0} m/s; air {snow.AirC:0.0} C");
            Log($"L | dying fire: ember {ns.EmberBed?.Kind} {ns.EmberBed?.Kg:0.00} kg {Seg(ns.EmberBed)}, torch {ns.Torch?.Kind} {Seg(ns.Torch)}; pieces in the world {rig.W.Pieces.Count}");
            if (rig.Matches != st.startMatches) Log("FAIL matches at the start");
            if (ns.Torch == null || !ns.Torch.AnyBurning) Log("FAIL the torch stick is not burning at the start");
            string ds1 = ""; foreach (var t in ns.Snags) ds1 += $"{Flat(t.At - camp).magnitude:0} "; Log($"L | snags at m: {ds1}");
            float smin = 1e9f, smax = 0f; foreach (var t in ns.Stand) { float d = Flat(t.At - camp).magnitude; smin = Mathf.Min(smin, d); smax = Mathf.Max(smax, d); }
            Log($"L | stand: {ns.Stand.Count} dead trees, {smin:0}-{smax:0} m; lighthouse {Flat(ns.LighthouseAt - camp).magnitude:0} m; axe trees {rig.GetComponent<WoodAxe>().Trees.Count}");
            int stock = 0, real = 0; foreach (var t in ns.Fall.Trees) { stock += t.Stock; if (t.Real) real++; }
            Log($"L | deadfall: {ns.Fall.Trees.Count} trees, real {real}, stock not yet real {stock}, pieces made {ns.Fall.Made}");
            yield return Stand(camp - up * 2.2f, camp + up * 10f, 6f); yield return Shot("n1_01_start_toward_the_forest");
            yield return Stand(camp - up * 1.4f + side * 0.6f, camp, 30f); yield return Shot("n1_02_the_dying_fire");

            // R: the reach rows (clock held, felt from the walker)
            Log("R | row | clock | felt C (wind, fire) | doing | first frost | warmth 0 | dead | turn back | turn-back m at 0.7 m/s");
            var open = camp + side * 25f;
            // COLD-ZERO-1: the start area's own weather (wind < 0 = the area's, set by the scene); the old wilder rows went with HARD-1's weather
            var mk = st.mild.kind;
            var rows = new (string name, float clockS, WeatherKind wx, float wind)[]
            {
                ("start area, start (08:50)", st.startMinAfterDawn * 60f, mk, -1f),
                ("start area, day (40 %)", DayClock.DayS(ds) * 0.4f, mk, -1f),
                ("start area, early night", DayClock.DayS(ds) + ds.turnMin * 60f + 120f, mk, -1f),
                ("start area, end of the night", DayClock.CycleS(ds) - 120f, mk, -1f),
            };
            foreach (var r in rows)
            {
                o.Clock.Set(r.clockS); o.Clock.Paused = true;
                // a later area's row: another kind (the scene leaves its wind alone); the start area's own: the scene sets it
                if (r.wind >= 0f) { var wk = r.wx == mk ? WeatherKind.Calm : r.wx; snow.SetWeatherNow(wk); snow.Weather.WindAdd = 0f; snow.Weather.WindAdd = Mathf.Max(0f, r.wind - snow.Weather.WindMs); if (wk != r.wx) Log($"R | note: {r.name} drawn as {wk} (the start area's kind is held by the scene)"); }
                else snow.SetWeatherNow(mk);
                yield return Stand(open, open + up, 5f); yield return Frames(30);
                float sum = 0f, heat = 0f, wind = 0f; int n = 0; for (int k = 0; k < 60; k++) { if (w.Env.Fed) { sum += w.Env.FeltC; heat += w.Env.HeatC; wind += w.Env.WindMs; n++; } yield return null; }
                float felt = sum / Mathf.Max(1, n); float sun = r.wx == WeatherKind.Blizzard ? 0.2f : r.wx == WeatherKind.Snowfall ? 0.5f : 1f; float light = o.Clock.Light;
                // COLD-ZERO-1: the felt number alone moves the bar: one row for any activity
                var doings = s.zeroRule ? new[] { ("any activity", false, false) } : new[] { ("standing", false, false), ("walking", true, false), ("working", false, true), ("dragging home", true, true) };
                foreach (var (doing, walk, work) in doings)
                {
                    float e = Cold.Effective(s, felt, light, sun, walk, work); float rate = s.zeroRule ? Cold.ZeroRate(s, felt) : Cold.Rate(s, e, work, heat / Mathf.Max(1, n));
                    if (rate >= 0f) { Log($"R | {r.name} | {o.Clock.Face} | {felt:0} ({wind / Mathf.Max(1, n):0.0} m/s) | {doing} | gains +{rate:0.00}/s"); continue; }
                    float lose = -rate, toFrost = (100f - Mathf.Max(s.firstFrostAt, s.shiverAt)) / lose, toZero = 100f / lose, dead = toZero + 100f / (lose * s.healthDrainX), back = dead * 0.5f;
                    Log($"R | {r.name} | {o.Clock.Face} | {felt:0} ({wind / Mathf.Max(1, n):0.0} m/s) | {doing} | {M(toFrost)} | {M(toZero)} | {M(dead)} | {M(back)} | {(walk ? back * FreshMs : 0f):0}");
                }
            }
            if (st.hardWeather) { snow.SetWeatherNow(st.startWeather); snow.Weather.WindAdd = st.startWindMs; } else { snow.SetWeatherNow(mk); snow.Weather.WindAdd = 0f; }
            o.Clock.Paused = false;

            // the deadfall by the first snag, seen from 5 m (Lead 12-13: none spawned under the snow; how many show)
            if (ns.Snags.Count > 0 && ns.Fall.Trees.Count > 0)
            {
                var sn = ns.Fall.Trees[0]; yield return Stand(sn.At - up * 5f, sn.At, 22f); yield return Frames(30);
                var cam = Camera.main; int under = 0, half = 0, inView = 0;
                foreach (var p in sn.Lying)
                {
                    var m = (p.A + p.B) * 0.5f; float surf = snow.Field.Data.SurfaceHeight(m.x, m.z), top = m.y + p.R;
                    if (top < surf) under++; else if (m.y >= surf) half++;
                    var v = cam ? cam.WorldToViewportPoint(m) : Vector3.back; if (top >= surf && v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f) inView++;
                }
                Log($"L | deadfall by the 8 m snag: {sn.Lying.Count} pieces; under the snow {under}, at least half above it {half}; in the frame from 5 m and not buried {inView}");
                if (under > 0) Log("FAIL a deadfall piece lies under the snow surface");
                yield return Shot("n1_05_deadfall_under_the_first_snag");
            }
            // P: perf (real ms a frame, 120 frames) at the camp and at the forest edge, with the normal snow budgets (not the gate's unlimited ones)
            GateRun.End();
            foreach (var (where, at) in new[] { ("camp", camp - up * 2f), ("forest edge", camp + up * (st.forestM - 3f)), ("in the forest", camp + up * (st.forestM + st.forestDepthM * 0.5f)) })
            {
                yield return Stand(at, at + up * 5f, 5f); yield return Frames(30);
                var sw = new System.Diagnostics.Stopwatch(); double worst = 0, sumMs = 0; long last = 0; sw.Start();
                for (int k = 0; k < 120; k++) { yield return null; long now = sw.ElapsedTicks; double ms = (now - last) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; last = now; if (k > 0) { sumMs += ms; worst = System.Math.Max(worst, ms); } }
                int realT = 0; foreach (var t in ns.Fall.Trees) if (t.Real) realT++;
                Log($"P | {where} | {sumMs / 119.0:0.0} ms a frame avg, worst {worst:0.0} | wood pieces {rig.W.Pieces.Count}, deadfall trees real {realT}/{ns.Fall.Trees.Count} | fire step {rig.StepMs:0.00} ms");
            }
            GateRun.Begin();
            yield return Stand(camp + up * (st.forestM - 4f), ns.LighthouseAt, 2f);
            o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f); o.Clock.Paused = true; yield return Frames(60);
            yield return Shot("n1_03_lighthouse_from_the_forest_edge_night");
            o.Clock.Set(DayClock.DayS(ds) * 0.3f); yield return Stand(camp - up * 3f, camp + up * 40f, 2f); yield return Frames(30);
            yield return Shot("n1_04_the_forest_from_the_camp_day");
            o.Clock.Set(settingsStart(st)); o.Clock.Paused = false;

            // M: MELT-REACH (director 12-13): the pit edge by the rule, play minutes (the wood's own clock: not burnSpeed, not the x48 day clock)
            {
                var fs = rig.W.Set; Log($"M | rule: edge speed = {fs.pitSpeedUp:0} x max(0, {fs.radShare:0.0} x kW / (4 pi d^2) - {fs.pitLossKwM2:0.00}) / ({fs.snowRho:0} kg/m3 x {fs.meltKjPerKg:0} kJ/kg); start {fs.pitStartM:0.0} m; play time");
                foreach (float kw in new[] { 1f, 5f, 10f })
                {
                    float r = fs.pitStartM, t = 0f; string row = "";
                    foreach (float at in new[] { 5f, 20f, 60f }) { while (t < at * 60f) { r += GE.Survival.Fire.FirePits.EdgeSpeed(fs, kw, r); t += 1f; } row += $" {at:0} min {r:0.00} m |"; }
                    Log($"M | pit at {kw:0} kW steady:{row} limit {GE.Survival.Fire.FirePits.LimitM(fs, kw):0.00} m");
                }
                // the lean-to the player builds: a fire 1.5 m in front of the opening, its snow wall full; one night = {night} play min, one day+night = {day} min
                float nightS = ds.nightMin * 60f, dayS = (ds.dayMin + ds.nightMin) * 60f;
                foreach (float kw in new[] { 5f, 10f })
                {
                    var lt = new GE.Survival.FireScene.Build.LeanTo(Vector3.zero, 0f, (x, z) => 0f); for (int i = 0; i < lt.SnowFill.Length; i++) lt.SnowFill[i] = 1f;
                    var fireAt = lt.Origin - lt.Back * 1.5f + Vector3.up * 0.3f; float near = 1e9f; for (int c = 0; c < GE.Survival.FireScene.Build.LeanTo.SnowCols; c++) for (int rr = 0; rr < GE.Survival.FireScene.Build.LeanTo.SnowRows; rr++) near = Mathf.Min(near, Vector3.Distance(lt.PanelCentre(c, rr), fireAt));
                    float touch = -1f, atNight = -1f, t = 0f, full = lt.SnowM3;
                    while (t < dayS)
                    {
                        for (int c = 0; c < GE.Survival.FireScene.Build.LeanTo.SnowCols; c++) for (int rr = 0; rr < GE.Survival.FireScene.Build.LeanTo.SnowRows; rr++)
                            lt.MeltBy(c, rr, GE.Survival.Fire.FirePits.NetKwM2(fs, kw, Mathf.Max(0.3f, Vector3.Distance(lt.PanelCentre(c, rr), fireAt) - 0.3f)), 1f);
                        t += 1f; if (touch < 0f && lt.SnowM3 < full * 0.999f) touch = t; if (atNight < 0f && t >= nightS) atNight = lt.SnowM3 / full;
                    }
                    Log($"M | lean-to, fire {kw:0} kW 1.5 m in front of the opening (nearest panel {near:0.00} m): wall first touched {(touch < 0f ? "never" : M(touch))}; left after one night ({ds.nightMin:0} play min) {atNight * 100f:0}%, after a day+night ({ds.dayMin + ds.nightMin:0} min) {lt.SnowM3 / full * 100f:0}%");
                }
                // a real fire in the scene: four burning logs on open snow, 5 play min on the wood's own step; the pit edge read and shot
                var pitAt = camp + side * 9f; pitAt.y = o.Valley.Ground.SurfaceHeight(pitAt.x, pitAt.z); var plogs = new List<WoodPiece>();
                for (int k = 0; k < 4; k++)
                {
                    var dir = Quaternion.Euler(0f, 45f * k, 0f) * Vector3.forward; var lg = rig.W.MakeOf("log", 8f, 0.6f, 0f, pitAt - dir * 0.3f, pitAt + dir * 0.3f); rig.W.Pieces.Add(lg);
                    rig.PlaceAt(lg, pitAt + Vector3.up * (0.05f + 0.08f * k), dir);
                    for (int i = 0; i < lg.S.Length; i++) { var sg = lg.S[i]; sg.S = SegState.Burning; sg.Heat = 1f; sg.Charred = true; sg.Water = 0f; sg.SnowKg = 0f; lg.S[i] = sg; }
                    plogs.Add(lg);
                }
                float depth0 = snow.Field.Data.SnowDepth(pitAt.x + 1.5f, pitAt.z), pt = 0f, kwSum = 0f; int kn = 0;
                while (pt < 300f)
                {
                    for (int k = 0; k < 20; k++) { rig.W.Step(WoodFireRig.StepS, rig.WindToward, rig.WindMs, rig.FallCmH); rig.Bodies.AfterModelStep(); pt += WoodFireRig.StepS; }
                    float kwn = 0f; foreach (var lg in plogs) foreach (var sg in lg.S) kwn += sg.Kw; kwSum += kwn; kn++;
                    yield return Frames(1);
                }
                var pit = rig.W.Pits.Near(new Vector2(pitAt.x, pitAt.z));
                Log($"M | real fire, 4 logs 8 cm: {kwSum / Mathf.Max(1, kn):0.0} kW average over 5 play min -> pit edge {(pit != null ? pit.R : 0f):0.00} m (snow there {depth0:0.00} m deep)");
                yield return Stand(pitAt - up * 3.2f + side * 1.2f, pitAt, 42f); yield return Shot("n1_06_pit_edge_steps_5min");
                foreach (var lg in plogs) rig.W.Pieces.Remove(lg);
            }
            // T: a torch taken out: how long a held stick flames, by its thickness (the asset's torchCm picks one)
            foreach (float cm in new[] { 2f, 2.5f, 3f, 3.5f, 4f })
            {
                yield return Stand(camp - up * 1.2f, camp, 10f);
                var tdir = side; var tp = rig.W.MakeOf("stick", cm, 0.7f, st.deadfall.wet, camp - tdir * 0.35f, camp + tdir * 0.35f); rig.W.Pieces.Add(tp); rig.PlaceAt(tp, camp + side * 1.5f, tdir);
                rig.W.Light(tp, tp.B, false); yield return Frames(3);
                tp.Held = true; rig.Hands.Add(tp);
                yield return Stand(camp + up * 8f, camp + up * 20f, 5f);
                float h0 = rig.SceneS; Time.timeScale = 4f;
                while (rig.SceneS - h0 < 300f && tp.AnyBurning) yield return null;
                Time.timeScale = 1f;
                Log($"T | a held stick {cm:0.0} cm x 0.7 m ({tp.Kg:0.00} kg left): flames {(rig.SceneS - h0) / 60f:0.0} min{(tp.AnyBurning ? " (still at the cap)" : "")}, carried to the 8 m snag");
                rig.Hands.Remove(tp); tp.Held = false; rig.W.Pieces.Remove(tp);
            }
            // the start torch as laid (the asset's torchCm), taken out at once (the start laid again first)
            yield return Stand(camp - up * rig.layAhead, camp, 5f); var bed0 = ns.EmberBed; ns.Relay(); while (ns.EmberBed == bed0) yield return null; yield return Frames(5); camp = ns.Camp;
            yield return Stand(camp - up * 1.2f, camp, 10f);
            if (ns.Torch != null && ns.Torch.AnyBurning)
            {
                var tt = ns.Torch; tt.Held = true; rig.Hands.Add(tt); float h1 = rig.SceneS; Time.timeScale = 4f;
                yield return Stand(camp + up * 8f, camp + up * 20f, 5f);
                while (rig.SceneS - h1 < 300f && tt.AnyBurning) yield return null;
                Time.timeScale = 1f; Log($"T | the start torch ({tt.Cm:0.0} cm) taken out at once: flames {(rig.SceneS - h1) / 60f:0.0} min");
                rig.Hands.Remove(tt); tt.Held = false; rig.W.Pieces.Remove(tt);
            }
            // F: the dying fire left alone, from a FRESH start (R: the valley, its snow and the wood rebuilt, the same seed), twice: the
            // bots need one number. (Laid again in place, it moved 1.5 -> 3.1 min: the snow under it had been melted / dug by the legs before.)
            var outs = new List<float>();
            for (int run = 0; run < 2; run++)
            {
                var bed1 = ns.EmberBed; o.StartOver(); while (ns.EmberBed == bed1 || ns.EmberBed == null) yield return null; yield return Frames(5); camp = ns.Camp;
                yield return Stand(camp - up * 3f, camp, 20f); cb.Hold = true;
                float s0 = rig.SceneS; Time.timeScale = 4f; float lastLog = 0f; string torchAt = "";
                while (rig.SceneS - s0 < 900f && ns.Fire(camp).HasValue)
                {
                    if (rig.SceneS - s0 - lastLog >= 60f) { lastLog = rig.SceneS - s0; Log($"F | run {run + 1}, {lastLog / 60f:0} min: ember {Seg(ns.EmberBed)} | torch {Seg(ns.Torch)} | kW {Kw(rig)}"); }
                    if (torchAt == "" && ns.Torch != null && !ns.Torch.AnyBurning) torchAt = $"{(rig.SceneS - s0) / 60f:0.0} min";
                    yield return null;
                }
                Time.timeScale = 1f; cb.Hold = false; outs.Add((rig.SceneS - s0) / 60f);
                Log($"F | run {run + 1}: the dying fire alone, fresh start: out after {outs[run]:0.0} scene min ({(ns.Fire(camp).HasValue ? "STILL GOING at the cap" : "out")}); the torch stick stopped flaming at {(torchAt == "" ? "-" : torchAt)}; air {snow.AirC:0} C, wind {snow.Weather.WindMs:0.0} m/s");
            }
            Log($"F | the dying fire alone, pinned: {outs[0]:0.0} / {outs[1]:0.0} min");
            if (Mathf.Abs(outs[0] - outs[1]) > 0.15f) Log($"FAIL the dying fire is not the same twice from a fresh start: {outs[0]:0.00} vs {outs[1]:0.00} min");
        }
        static float settingsStart(NightSettings st) => st.startMinAfterDawn * 60f;
        static string Kw(WoodFireRig r) { float k = 0f; foreach (var g in r.W.Groups) k = Mathf.Max(k, g.Kw); return k.ToString("0.0"); }
        static string Seg(WoodPiece p)
        {
            if (p == null) return "-"; int b = 0, e = 0, a = 0; foreach (var s in p.S) { if (s.S == SegState.Burning) b++; else if (s.S == SegState.Ember) e++; else if (s.S == SegState.Ash) a++; }
            return $"{p.Kind} {p.Kg:0.00} kg: {b} flame / {e} ember / {a} ash of {p.S.Length}";
        }
    }
}
