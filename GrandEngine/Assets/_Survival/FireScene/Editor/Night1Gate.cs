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
    public static class Night1Gate
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_night1/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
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
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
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
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name) { yield return Frames(4); float ts = Time.timeScale; Time.timeScale = 0f; still = name; while (still != null) yield return null; Time.timeScale = ts; Log($"still {name}"); }
        static void EndOfFrame()
        {
            if (!running || still == null || !Application.isPlaying) return;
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
            var rows = new (string name, float clockS, WeatherKind wx, float wind)[]
            {
                ("normal day (wind 5)", DayClock.DayS(ds) * 0.4f, WeatherKind.Calm, 5f),
                ("windy day (wind 9)", DayClock.DayS(ds) * 0.4f, WeatherKind.Calm, 9f),
                ("clear night (wind 3)", DayClock.DayS(ds) + ds.turnMin * 60f + 120f, WeatherKind.Clear, 3f),
                ("snowing night (wind 5)", DayClock.DayS(ds) + ds.turnMin * 60f + 120f, WeatherKind.Snowfall, 5f),
            };
            foreach (var r in rows)
            {
                o.Clock.Set(r.clockS); o.Clock.Paused = true; snow.SetWeatherNow(r.wx); snow.Weather.WindAdd = 0f; snow.Weather.WindAdd = Mathf.Max(0f, r.wind - snow.Weather.WindMs);
                yield return Stand(open, open + up, 5f); yield return Frames(30);
                float sum = 0f, heat = 0f, wind = 0f; int n = 0; for (int k = 0; k < 60; k++) { if (w.Env.Fed) { sum += w.Env.FeltC; heat += w.Env.HeatC; wind += w.Env.WindMs; n++; } yield return null; }
                float felt = sum / Mathf.Max(1, n); float sun = r.wx == WeatherKind.Blizzard ? 0.2f : r.wx == WeatherKind.Snowfall ? 0.5f : 1f; float light = o.Clock.Light;
                foreach (var (doing, walk, work) in new[] { ("standing", false, false), ("walking", true, false), ("working", false, true), ("dragging home", true, true) })
                {
                    float e = Cold.Effective(s, felt, light, sun, walk, work); float rate = Cold.Rate(s, e, work, heat / Mathf.Max(1, n));
                    if (rate >= 0f) { Log($"R | {r.name} | {o.Clock.Face} | {felt:0} ({wind / Mathf.Max(1, n):0.0} m/s) | {doing} | gains +{rate:0.00}/s"); continue; }
                    float lose = -rate, toFrost = (100f - Mathf.Max(s.firstFrostAt, s.shiverAt)) / lose, toZero = 100f / lose, dead = toZero + 100f / (lose * s.healthDrainX), back = dead * 0.5f;
                    Log($"R | {r.name} | {o.Clock.Face} | {felt:0} ({wind / Mathf.Max(1, n):0.0} m/s) | {doing} | {M(toFrost)} | {M(toZero)} | {M(dead)} | {M(back)} | {(walk ? back * FreshMs : 0f):0}");
                }
            }
            snow.SetWeatherNow(WeatherKind.Calm); snow.Weather.WindAdd = st.startWindMs; o.Clock.Paused = false;

            // P: perf (real ms a frame, 120 frames) at the camp and at the forest edge
            foreach (var (where, at) in new[] { ("camp", camp - up * 2f), ("forest edge", camp + up * (st.forestM - 3f)), ("in the forest", camp + up * (st.forestM + st.forestDepthM * 0.5f)) })
            {
                yield return Stand(at, at + up * 5f, 5f); yield return Frames(30);
                var sw = new System.Diagnostics.Stopwatch(); double worst = 0, sumMs = 0; long last = 0; sw.Start();
                for (int k = 0; k < 120; k++) { yield return null; long now = sw.ElapsedTicks; double ms = (now - last) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; last = now; if (k > 0) { sumMs += ms; worst = System.Math.Max(worst, ms); } }
                int realT = 0; foreach (var t in ns.Fall.Trees) if (t.Real) realT++;
                Log($"P | {where} | {sumMs / 119.0:0.0} ms a frame avg, worst {worst:0.0} | wood pieces {rig.W.Pieces.Count}, deadfall trees real {realT}/{ns.Fall.Trees.Count} | fire step {rig.StepMs:0.00} ms");
            }
            yield return Stand(camp + up * (st.forestM - 4f), ns.LighthouseAt, 2f);
            o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f); o.Clock.Paused = true; yield return Frames(60);
            yield return Shot("n1_03_lighthouse_from_the_forest_edge_night");
            o.Clock.Set(DayClock.DayS(ds) * 0.3f); yield return Stand(camp - up * 3f, camp + up * 40f, 2f); yield return Frames(30);
            yield return Shot("n1_04_the_forest_from_the_camp_day");
            o.Clock.Set(settingsStart(st)); o.Clock.Paused = false;

            // F: the dying fire left alone (the player stands 3 m off, does nothing; warmth held)
            yield return Stand(camp - up * 3f, camp, 20f); cb.Hold = true;
            float s0 = rig.SceneS, c0 = o.Clock.T; Time.timeScale = 4f; float lastLog = 0f; string torchAt = "";
            while (rig.SceneS - s0 < 900f && ns.Fire(camp).HasValue)
            {
                if (rig.SceneS - s0 - lastLog >= 60f) { lastLog = rig.SceneS - s0; Log($"F | {lastLog / 60f:0} min: ember {Seg(ns.EmberBed)} | torch {Seg(ns.Torch)} | kW {Kw(rig)}"); }
                if (torchAt == "" && ns.Torch != null && !ns.Torch.AnyBurning) torchAt = $"{(rig.SceneS - s0) / 60f:0.0} min";
                yield return null;
            }
            Time.timeScale = 1f; cb.Hold = false;
            Log($"F | the dying fire alone: out after {(rig.SceneS - s0) / 60f:0.0} scene min ({(ns.Fire(camp).HasValue ? "STILL GOING at the cap" : "out")}); the torch stick stopped flaming at {(torchAt == "" ? "-" : torchAt)}; clock {M(Mathf.Repeat(o.Clock.T - c0, DayClock.CycleS(ds)))} min");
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
