using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // LOOK-TEST proof: Survival_Fire2 at night in a blizzard, a campfire made and kept at ~15 kW (the gate's only hand on the
    // model: dry wood made at the camp and lit), then from the player's camera, each view with the look test OFF then ON:
    //   1 at the fire (2.6 m)  2 15 m away looking back  3 40 m away looking back  4 the spotlights (flashlight into the dark,
    //   the lighthouse beam). Plus 1 again with the bounce off (what the bounce adds). Each state: 120 real frames timed
    //   (main thread, GPU if the editor gives it, batches, draw calls). No keys: the gate places the body and turns the camera.
    //   unity command --project-path . script eval "GE.Survival.FireScene.EditorTools.LookTestGate.Run(); 1"
    public static partial class LookTestGate
    {
        static string Dir = "../reports/playtest/2026-12-12_look/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0, limit = 1500; static int errors;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/LOOK-TEST gate (stills + frame time)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("LOOKGATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-12_look/"; limit = 1500; Start(Gate());
        }
        static void Start(IEnumerator gate)
        {
            running = true; errors = 0; results.Clear(); still = null; targetKw = 15f;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene("Assets/_Survival/Scenes/Survival_Fire2.unity");
            jobs.Clear(); jobs.Push(gate); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("LOOKGATE " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            foreach (var r in recs) r.Dispose(); recs.Clear();
            Debug.Log($"LOOKGATE done ({why}), errors {errors}\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > limit) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); }
        }

        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) { Keep(); yield return null; } }
        // the HUD's "feels like" is a 3 s average with a hold band: let it settle at the new spot before the first still
        static IEnumerator Settle(float s) { float t = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < t) { Keep(); yield return null; } }
        static float night; static WoodFireRig rig; static float lastStoke = -1e9f; static int stoked;
        static void Keep()
        {
            var o = O; if (o && o.Clock != null) o.Clock.Set(night);
            if (!rig) return; WoodGroup g = Biggest(rig); bool big = targetKw > 30f;
            if (g == null || g.Kw >= targetKw || rig.SceneS - lastStoke < (big ? 6f : 60f)) return; lastStoke = rig.SceneS;
            for (int n = 0; n < (big ? 3 : 1); n++)
            {
                var m = g.At + Vector3.up * (0.15f + 0.08f * n); var d = Quaternion.Euler(0f, 60f * stoked++, 0f) * Vector3.forward * (big ? 0.45f : 0.3f);
                var pc = rig.W.Make(g.Kw < 6f && !big ? "branch" : "log", 0.12f, m - d, m + d); rig.W.Pieces.Add(pc);
                if (big) Burn(pc, 1f); // the big fire is fed already burning (a gate shortcut to reach ~100 kW in minutes)
            }
        }
        static float targetKw = 15f;
        static void Burn(WoodPiece p, float share) { int from = Mathf.FloorToInt(p.S.Length * (1f - share)); for (int k = from; k < p.S.Length; k++) { var s = p.S[k]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[k] = s; } }
        static WoodGroup Biggest(WoodFireRig r) { WoodGroup b = null; foreach (var g in r.W.Groups) if (!g.Held && (b == null || g.Kw > b.Kw)) b = g; return b; }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; rig = R; if (!o || !o.Ready || !rig || !rig.Ready) { Log("scene not ready"); yield break; }
            if (!grab) { grab = rig.gameObject.AddComponent<Grabber>(); }
            var ds = o.DaySettings.clock; night = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            o.Snow.SetWeatherNow(WeatherKind.Calm); o.Snow.Weather.WindAdd = 0f; stoked = 0; lastStoke = -1e9f;
            // the campfire: dry wood laid at the camp and lit with a match, kept at ~15 kW (wood added at most once a minute)
            var c = rig.CampAt + Vector3.up * 0.05f; WoodPiece first = null;
            string[] lay = { "twig", "twig", "twig", "twig", "stick", "stick", "stick", "branch", "branch", "log", "log" };
            for (int k = 0; k < lay.Length; k++) { var d = Quaternion.Euler(0f, 37f * k, 0f) * Vector3.forward * (0.12f + 0.02f * k); var p = rig.W.Make(lay[k], 0.12f, c - d + Vector3.up * 0.04f * k, c + d + Vector3.up * 0.04f * k); rig.W.Pieces.Add(p); if (first == null) first = p; }
            Log($"lit: {rig.W.Light(first, first.Mid, true)}");
            // grown in calm air (a match fire in a 15 m/s gale goes out), then the blizzard once it is a campfire
            Time.captureDeltaTime = 0.2f; float till = rig.SceneS + 420f; WoodGroup g0 = null;
            while (rig.SceneS < till && ((g0 = Biggest(rig)) == null || g0.Kw < 12f)) { Keep(); yield return null; }
            Log($"calm growth: {(g0 != null ? g0.Kw : 0f):0.0} kW at {rig.SceneS:0} s");
            o.Snow.SetWeatherNow(WeatherKind.Blizzard); o.Snow.Weather.WindAdd = 0f; till = rig.SceneS + 60f; while (rig.SceneS < till) { Keep(); yield return null; }
            Time.captureDeltaTime = 1f / 30f;
            var g = Biggest(rig); Log($"night {night:0} s, {o.Snow.Weather.Kind}, wind {o.Snow.Weather.WindMs:0.0} m/s, fire {(g != null ? g.Kw : 0f):0.0} kW flame {(g != null ? g.FlameM : 0f):0.00} m");
            if (g == null || g.Kw < 3f) { Log("STUCK no campfire"); yield break; }
            var lt = LookTest.I; if (!lt) { Log("STUCK no LookTest in the scene"); yield break; }
            var fire = g.At; var away = new Vector2(fire.x - rig.StoreAt.x, fire.z - rig.StoreAt.z); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector2.down;
            var a3 = new Vector3(away.x, 0f, away.y);
            yield return View(lt, "1_fire", fire, fire + a3 * 2.6f, 16f, true);
            // 1b: side on, 2 m off, the fire on the body's left: the bounce shows on what faces the fire and down
            var across = new Vector3(-a3.z, 0f, a3.x);
            yield return View(lt, "1b_side", fire + across * 2f + a3 * 6f, fire + across * 2f, 10f, true);
            yield return View(lt, "2_15m", fire, fire + a3 * 15f, 6f, false);
            yield return View(lt, "3_40m", fire, fire + a3 * 40f, 3f, false);
            // 4: the spotlights, 15 m out, turned 120 deg off the fire: the flashlight into the dark, the lighthouse beam across the air
            var side = Quaternion.Euler(0f, 120f, 0f) * -a3;
            yield return View(lt, "4_spot", fire + a3 * 15f + side * 12f, fire + a3 * 15f, -3f, false);
        }

        // one view: the body at 'from' facing 'at', the camera behind it; OFF then ON (then ON without the bounce, if asked)
        static IEnumerator View(LookTest lt, string name, Vector3 at, Vector3 from, float pitch, bool bounceOff)
        {
            var o = O; var v = o.Valley; from.y = v.Ground.SurfaceHeight(from.x, from.z);
            var dir = at - from; dir.y = 0f; float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            o.Move.Place(from, yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = pitch;
            o.Snow.WindDeg = yaw + 90f; // the wind across the view, left to right, as in the reference (the gate's choice of view)
            lt.Set(false); lt.Flashlight = name.StartsWith("4_"); yield return Frames(45); yield return Settle(6f); yield return Measure(name + "_off"); yield return Shot(name + "_off");
            lt.Set(true); lt.BounceOn = true; yield return Frames(75); yield return Measure(name + "_on"); yield return Shot(name + "_on");
            Log($"  {name}: {lt.Report(v.Camera.Cam)}");
            if (bounceOff)
            {
                lt.BounceOn = false; foreach (var b in Object.FindObjectsByType<FakeBounce>(FindObjectsSortMode.None)) b.enabled = false;
                yield return Frames(10); yield return Shot(name + "_on_nobounce");
                lt.BounceOn = true; foreach (var b in Object.FindObjectsByType<FakeBounce>(FindObjectsSortMode.None)) b.enabled = true;
            }
            lt.Set(false);
        }

        static readonly List<ProfilerRecorder> recs = new List<ProfilerRecorder>();
        static IEnumerator Measure(string name)
        {
            if (recs.Count == 0)
            {
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Main Thread Frame Time", 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, "GPU Frame Time", 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count", 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count", 8));
            }
            Time.captureDeltaTime = 0f; yield return Frames(10);
            const int N = 120; double t = Time.realtimeSinceStartupAsDouble; var sums = new double[recs.Count]; var got = new int[recs.Count]; var dts = new List<double>();
            double last = t;
            for (int k = 0; k < N; k++)
            {
                Keep(); yield return null; double now = Time.realtimeSinceStartupAsDouble; dts.Add((now - last) * 1000.0); last = now;
                for (int i = 0; i < recs.Count; i++) if (recs[i].Valid && recs[i].Count > 0) { sums[i] += recs[i].LastValue; got[i]++; }
            }
            dts.Sort(); double avg = 0; foreach (var d in dts) avg += d; avg /= dts.Count;
            string R(int i, double scale, string fmt) => got[i] > 0 ? (sums[i] / got[i] * scale).ToString(fmt) : "n/a";
            Log($"time {name}: frame {avg:0.00} ms (p50 {dts[dts.Count / 2]:0.00}, p95 {dts[(int)(dts.Count * 0.95)]:0.00}) | main thread {R(0, 1e-6, "0.00")} ms | GPU {R(1, 1e-6, "0.00")} ms | batches {R(2, 1, "0")} draw calls {R(3, 1, "0")} setpass {R(4, 1, "0")} | wood step {rig.StepMs:0.000} ms | felt now {O.Snow.Now.FeltC:0.0} C (HUD shows {O.Snow.ShownFeltC:0}), wind toward {O.Snow.WindToward}");
            Time.captureDeltaTime = 1f / 30f;
        }

        static IEnumerator Shot(string name)
        {
            still = name; while (still != null) { Keep(); yield return null; }
            Log($"still {name}");
        }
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
    }
}
