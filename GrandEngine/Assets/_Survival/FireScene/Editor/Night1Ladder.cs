using System.Collections;
using System.Collections.Generic;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Weather;
using GE.Survival.WeatherLook;
using UnityEditor;
using UnityEditor.Media;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // SNOW-LADDER stills + clips (the Lead 12-13), Survival_Night1 at the forest edge, one camera, noon and mid-night:
    //  ladder: 1 floor snow, 2 ordinary front, 3 front peak, 4 blizzard, 5 worst blizzard (snowfall + wind together);
    //  blow row: the wind alone (5 / 10 / 15 / 20 m/s) with the snowfall held at the floor;
    //  cost: median frame ms with the ladder's layers on vs off per step, then each lever off at step 5. Scratch tool.
    public static class Night1Ladder
    {
        static string Dir => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? (ProofOnly ? "../reports/playtest/2026-12-13_snowproof/" : "../reports/playtest/2026-12-13_ladder/");
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static MediaEncoder enc; static Texture2D rgba; static int clipFrames; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        static string AirTag() { var si = Object.FindAnyObjectByType<SnowIntensity>(); var f = si && si.Settings ? SnowIntensity.FlakeColour(si.Settings, Object.FindAnyObjectByType<DayLook>() ? Object.FindAnyObjectByType<DayLook>().Day : 0f) : Color.clear; return $"air luma {SnowIntensity.AirLuma:0.00}, flake {f.r:0.00}/{f.g:0.00}/{f.b:0.00} | "; }
        static bool Big; // stills at 2x (scaled to 1080p after)
        public static bool ProofOnly; // LOOK-D proof stills only (no clips, no cost table)
        [MenuItem("Survival/N1 snow proof stills")] public static void RunProof() { ProofOnly = true; Run(); }
        public static void RunProofAndQuit() { ProofOnly = true; RunAndQuit(); }
        public static bool LampBOnly; // LAMP-B stills + the two cost lines only
        public static void RunLampBAndQuit() { ProofOnly = true; LampBOnly = true; RunAndQuit(); }
        [MenuItem("Survival/N1 snow ladder")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("LADDER: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir)) if (f.EndsWith(".png") || f.EndsWith(".mp4")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static bool Passed => errors == 0 && fails == 0 && ended == "done";
        public static bool Busy => running; public static bool Ok => Passed; // Night1LookAll chains the look tools in one Unity start
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(Passed ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("LADDER " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            if (enc != null) { enc.Dispose(); enc = null; }
            SnowIntensity.ForceFallCmH = -1f;
            string verdict = $"LADDER done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
            results.Insert(0, verdict);
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results)); } catch { }
            Debug.Log(verdict + "\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 2400) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name) { yield return Frames(4); still = name; while (still != null) yield return null; }
        static IEnumerator Clip(string name, int frames)
        {
            clipFrames = frames; still = "clip:" + name; while (still != null) yield return null;
            Log($"clip {name}.mp4 ({frames} frames, 30 fps)");
        }
        static void EndOfFrame()
        {
            if (!running || still == null || !Application.isPlaying) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(Big && !still.StartsWith("clip:") ? 2 : 1); if (!shot) return;
            if (!still.StartsWith("clip:")) { System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null; return; }
            int w = shot.width & ~1, h = shot.height & ~1;
            if (enc == null)
            {
                var a = new VideoTrackAttributes { frameRate = new MediaRational(30), width = (uint)w, height = (uint)h, includeAlpha = false, bitRateMode = VideoBitrateMode.High };
                enc = new MediaEncoder(Dir + still.Substring(5) + ".mp4", a);
                if (rgba) Object.DestroyImmediate(rgba); rgba = new Texture2D(w, h, TextureFormat.RGBA32, false);
            }
            if (rgba.width != w || rgba.height != h) rgba.Reinitialize(w, h);
            rgba.SetPixels(shot.GetPixels(0, 0, w, h)); rgba.Apply(false); enc.AddFrame(rgba); Object.DestroyImmediate(shot);
            if (--clipFrames <= 0) { enc.Dispose(); enc = null; still = null; }
        }
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; EndOfFrame(); } }
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static float Median(List<float> a) { a.Sort(); return a.Count == 0 ? 0f : a[a.Count / 2]; }
        static IEnumerator Ms(List<float> into, int n) { into.Clear(); yield return Frames(20); for (int i = 0; i < n; i++) { into.Add(Time.unscaledDeltaTime * 1000f); yield return null; } }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 180f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || (ns = Object.FindAnyObjectByType<NightScene>()) == null || ns.LighthouseAt == Vector3.zero)) yield return null;
            var o = O; if (ns == null || ns.LighthouseAt == Vector3.zero) { Log("STUCK Night1 not laid"); yield break; }
            if (!grab) grab = o.gameObject.AddComponent<Grabber>();
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var si = o.GetComponent<SnowIntensity>(); if (!si) { Log("FAIL no SnowIntensity on the rig (Resources/SnowIntensity.asset missing?)"); yield break; }
            var dl = o.GetComponent<DayLook>(); float dayEase0 = dl ? dl.Settings.easeS : 0f; if (dl) dl.Settings.easeS = 0f;
            var ds = o.DaySettings.clock; var snow = o.Snow; var v = o.Valley;
            float noon = DayClock.DayS(ds) * 0.5f, midnight = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            // the forest edge: 36 m upwind of the camp, looking at the dead forest (41-52 m)
            var edge = ns.Camp + ns.Upwind * 34f; var look = ns.Camp + ns.Upwind * 50f; var d0 = Flat(look - edge); float yaw = Mathf.Atan2(d0.x, d0.z) * Mathf.Rad2Deg;
            var gy = snow.Field != null ? snow.Field.Data : null;
            o.Move.Place(edge, yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = 6f; yield return Frames(30);

            IEnumerator Set(WeatherKind k, float fall, float wind, float clock)
            {
                o.Clock.Set(clock); o.Clock.Paused = true; snow.SetWeatherNow(k); snow.Weather.WindAdd = 0f; yield return Frames(2);
                snow.Weather.WindAdd = wind - (snow.Weather.WindMs - snow.Weather.WindAdd); SnowIntensity.ForceFallCmH = fall;
                o.Move.Place(edge, yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = 6f;
                yield return Frames(3); si.Snap(); yield return Frames(180); // let the view fill
            }
            string State(string tag) => $"{tag}: intensity {si.Value:0.00}, wind {snow.Weather.WindMs:0.0} m/s, fall {SnowIntensity.ForceFallCmH:0.0} cm/h, sheet {si.Sheet:0.00}, lift {si.Lift:0.00}, gust {si.Gust:+0.00;-0.00}, fog {RenderSettings.fogStartDistance:0.0}-{RenderSettings.fogEndDistance:0} m, alive streaks {si.AliveStreaks}, near {si.AliveNear}, ground {si.AliveBlow}, all {si.Alive}";

            // LOOK-D proof (Lead 12-13): snow always falls and is seen by day at every step; at night the lights show it
            if (ProofOnly)
            {
                var steps = new (string name, WeatherKind k, float fall, float wind)[] { ("1_floor_snow", WeatherKind.Snowfall, 0.2f, 5f), ("3_front_peak", WeatherKind.Snowfall, 2f, 9f), ("5_worst_blizzard", WeatherKind.Blizzard, 10f, 20f) };
                if (LampBOnly)
                {
                    var tbB = ToolBar.I; if (!tbB) { Log("FAIL no ToolBar"); yield break; }
                    Big = true; tbB.SetLamp(true);
                    foreach (int k3 in new[] { 0, 1 }) foreach (float pitch in new[] { 0f, 20f })
                    {
                        var st = steps[k3]; yield return Set(st.k, st.fall, st.wind, midnight); v.Camera.Pitch = pitch; yield return Frames(40);
                        string n = $"lampB_step{(k3 == 0 ? 1 : 3)}_{(pitch > 1f ? "down20" : "level")}"; yield return Shot(n);
                        var cm = v.Camera.Cam; var pp = v.Player.transform.position; var f = cm.transform.forward; f.y = 0f; f.Normalize(); string g = "";
                        foreach (float dm in new[] { 4f, 8f, 12f }) { var q = pp + f * dm; if (FakeBounce.Hit(q + Vector3.up * 20f, Vector3.down, 60f, out var gh)) q = gh; var vp = cm.WorldToViewportPoint(q); g += $" g{dm:0}=({vp.x:0.000},{vp.y:0.000},{vp.z:0.0})"; }
                        Log($"{n}: core {tbB.LampIntensityNow:0.0}, fill {tbB.Settings.spillIntensity}, throw {tbB.Settings.throwIntensity}, ground viewport{g}");
                    }
                    Big = false;
                    // COST (Lead 12-13): mean frame ms over 240 frames, layer on vs off (editor play mode: relative numbers)
                    IEnumerator Cost(string tag, System.Action<bool> setOn)
                    {
                        float[] ms = new float[2];
                        for (int k = 0; k < 2; k++) { setOn(k == 1); yield return Frames(90); float sum = 0f; for (int i = 0; i < 240; i++) { yield return null; sum += Time.unscaledDeltaTime; } ms[k] = sum / 240f * 1000f; }
                        setOn(true); Log($"COST {tag}: off {ms[0]:0.00} ms, on {ms[1]:0.00} ms, delta {ms[1] - ms[0]:+0.00;-0.00} ms, alive on {si.Alive}");
                    }
                    { var st = steps[1]; yield return Set(st.k, st.fall, st.wind, midnight); v.Camera.Pitch = 6f; yield return Frames(30); }
                    yield return Cost("night ladder snow, lamp on, step 3", on => { si.StreaksOn = on; si.NearOn = on; si.BlowOn = on; });
                    tbB.SetLamp(false);
                    { var st = steps[1]; yield return Set(st.k, st.fall, st.wind, noon); }
                    yield return Cost("day near + soft layers, step 3", on => { si.NearOn = on; });
                    yield break;
                }
                // FLAKE strip (Lead 12-13): flakes x1.11 / 1.22 / 1.32 the ground (screen 0.80 / 0.88 / 0.95 on ground 0.72), day steps 1 and 3, big stills
                { float keep = si.Settings.flakeOverGround; Big = true;
                  foreach (var u in new[] { 1.15f, 1.30f, 1.45f }) for (int k2 = 0; k2 < 2; k2++) { si.Settings.flakeOverGround = u; var st = steps[k2]; yield return Set(st.k, st.fall, st.wind, noon); string n = $"flake_{(int)(u * 100)}_step{(k2 == 0 ? 1 : 3)}"; yield return Shot(n); Log(AirTag() + $"{n}: ground {SnowIntensity.Luma(SnowIntensity.GroundSnow(si.Settings)):0.000} air {SnowIntensity.AirLuma:0.000}"); }
                  si.Settings.flakeOverGround = keep;
                  // BODY FOG (director 12-13): steps 1 and 5, before (0) / after
                  var bf = si.Settings.bodyFog;
                  foreach (int k2 in new[] { 0, 2 }) for (int on1 = 0; on1 < 2; on1++) { si.Settings.bodyFog = on1 == 1 ? bf : Vector2.zero; var st = steps[k2]; yield return Set(st.k, st.fall, st.wind, noon); string n = $"bodyfog_{(on1 == 1 ? "after" : "before")}_step{(k2 == 0 ? 1 : 5)}"; yield return Shot(n); var cp = v.Camera.Cam.transform.position; float cb1 = Vector3.Distance(cp, v.Player.transform.position); float fs = RenderSettings.fogStartDistance, fe = RenderSettings.fogEndDistance; Log($"{n}: fog {RenderSettings.fogMode} {fs:0.0}-{fe:0.0} m, cam-body {cb1:0.0} m, fog at body {Mathf.Clamp01((cb1 - fs) / Mathf.Max(0.01f, fe - fs)):0.000}"); }
                  si.Settings.bodyFog = bf; Big = false; }
                foreach (var st in steps) { yield return Set(st.k, st.fall, st.wind, noon); string n = $"proof_day_{st.name}"; yield return Shot(n); Log(AirTag() + State(n) + $", min screen {si.Streaks.R.minParticleSize:0.0000}"); }
                var tb = ToolBar.I; var toFire = Flat(ns.Camp - (ns.Camp + ns.Upwind * 2.5f)); float yawF = Mathf.Atan2(toFire.x, toFire.z) * Mathf.Rad2Deg;
                // the head light in the dark (light snow, away from the fire, looking at the dead forest)
                yield return Set(WeatherKind.Snowfall, 1f, 7f, midnight); if (tb) tb.SetLamp(true); yield return Frames(30); yield return Shot("proof_night_head_light"); Log(AirTag() + State("proof_night_head_light") + $", lamp {(tb ? tb.LampIntensityNow : -1f):0}");
                if (tb) { v.Camera.Pitch = 14f; yield return Frames(30); yield return Shot("proof_night_head_light_7m"); Log(AirTag() + $"proof_night_head_light_7m: lamp {tb.LampIntensityNow:0.0}"); v.Camera.Pitch = 6f; }
                // BODY FOG at night (director 12-13): steps 1 and 5, before / after, head light on, big stills
                if (tb) { var bn = si.Settings.bodyFogNight; Big = true; tb.SetLamp(true);
                  foreach (int k2 in new[] { 0, 2 }) for (int on2 = 0; on2 < 2; on2++) { si.Settings.bodyFogNight = on2 == 1 ? bn : Vector2.zero; var st = steps[k2]; yield return Set(st.k, st.fall, st.wind, midnight); yield return Frames(30); string n = $"bodyfog_night_{(on2 == 1 ? "after" : "before")}_step{(k2 == 0 ? 1 : 5)}"; yield return Shot(n); Log(AirTag() + $"{n}: fog {RenderSettings.fogMode} d {RenderSettings.fogDensity:0.000}, haze {si.HazeAlpha:0.000}, intensity {si.Value:0.00}"); }
                  si.Settings.bodyFogNight = bn; Big = false; }
                // HEAD LIGHT pass 4 (Lead 12-13): fill 8 / 16 / 32 (uncapped), night steps 1 and 3, level and 20 deg down, 1080p
                if (tb) { var tbs = tb.Settings; float keepF = tbs.spillIntensity; Big = true; tb.SetLamp(true);
                  foreach (var fI in new[] { 8f, 16f, 32f }) foreach (int k3 in new[] { 0, 1 }) foreach (float pitch in new[] { 0f, 20f }) { tbs.spillIntensity = fI; var st = steps[k3]; yield return Set(st.k, st.fall, st.wind, midnight); v.Camera.Pitch = pitch; yield return Frames(40); string n = $"lamp_fill{(int)fI}_step{(k3 == 0 ? 1 : 3)}_{(pitch > 1f ? "down20" : "level")}"; yield return Shot(n); Log($"{n}: core {tb.LampIntensityNow:0.0}, fill {fI}, beam-only ladder {SnowIntensity.LampBeam}, ladder alive {si.Alive}"); }
                  tbs.spillIntensity = keepF; v.Camera.Pitch = 6f; Big = false; }
                if (tb) tb.SetLamp(false);
                // by the fire: 2.5 m upwind of the camp, looking at it
                yield return Set(WeatherKind.Snowfall, 1f, 7f, midnight); o.Move.Place(ns.Camp + ns.Upwind * 2.5f, yawF); v.Camera.Yaw = yawF; v.Camera.Pitch = 8f; yield return Frames(60); yield return Shot("proof_night_by_the_fire"); Big = true; yield return Shot("proof_night_by_the_fire_big"); Big = false; Log(AirTag() + State("proof_night_by_the_fire"));
                // dusk: the end of the day, the sky's light low
                float dusk = DayClock.DayS(ds) * 0.96f; yield return Set(WeatherKind.Snowfall, 1f, 7f, dusk); yield return Shot("proof_dusk"); Log(AirTag() + State("proof_dusk") + $", day share {(dl ? dl.Day : -1f):0.00}, night look on {(LookTest.I ? LookTest.I.On : false)} weight {(LookTest.I ? LookTest.I.Weight : -1f):0.00} fog {RenderSettings.fogMode} d {RenderSettings.fogDensity:0.000}, min screen {si.Streaks.R.minParticleSize:0.0000}");
                // NIGHT-LOOK (Lead 12-13): five frames across the dusk band (daylight 0.42 .. 0.28): no step
                {
                    var targets = new[] { 0.42f, 0.38f, 0.35f, 0.32f, 0.28f }; float dS = DayClock.DayS(ds);
                    for (int ti = 0; ti < targets.Length; ti++)
                    {
                        float best = dS * 0.75f, bd = 9f; for (float tt = dS * 0.75f; tt < dS; tt += dS / 2000f) { float l = DayClock.Daylight(ds, tt); float e = Mathf.Abs(l - targets[ti]); if (e < bd && DayClock.Daylight(ds, tt + 1f) < l) { bd = e; best = tt; } }
                        yield return Set(WeatherKind.Snowfall, 1f, 7f, best); yield return Shot($"dusk_band_{ti}");
                        var lt0 = LookTest.I; Log(AirTag() + $"dusk_band_{ti}: daylight {o.Clock.Light:0.00}, look on {(lt0 ? lt0.On : false)} weight {(lt0 ? lt0.Weight : -1f):0.00}, fog {RenderSettings.fogMode} d {RenderSettings.fogDensity:0.0000} col {RenderSettings.fogColor}, ambient {RenderSettings.ambientLight}");
                    }
                }
                // NIGHT-LOOK (Lead 12-13): the approved night (look test step C, 0.513) vs the scene's own night, same view and clock
                {
                    var lt = LookTest.I; o.Move.Place(ns.Camp + ns.Upwind * 6f, yawF); v.Camera.Yaw = yawF; v.Camera.Pitch = 8f;
                    yield return Set(WeatherKind.Snowfall, 1f, 7f, midnight); yield return Frames(30);
                    Log($"night look: auto {(lt ? lt.AutoNight : false)}, on by itself at 01:00: {(lt ? lt.On : false)}");
                    if (lt) { lt.AutoNight = false; lt.Set(false); } yield return Frames(30); yield return Shot("night_scene_own_look");
                    Log(AirTag() + $"night_scene_own_look: fog {RenderSettings.fogMode} {RenderSettings.fogColor}, ambient {RenderSettings.ambientLight}");
                    if (lt) lt.Set(true); yield return Frames(30); yield return Shot("night_approved_look_C");
                    Log(AirTag() + $"night_approved_look_C: fog {RenderSettings.fogMode} {RenderSettings.fogColor} d {RenderSettings.fogDensity}, ambient {RenderSettings.ambientLight}");
                    if (lt) { lt.AutoNight = true; }
                    yield return Set(WeatherKind.Snowfall, 1f, 7f, noon); yield return Frames(30); Log($"night look at noon (auto): on {(lt ? lt.On : false)} (must be False)");
                    if (lt && lt.On) Log("FAIL: the night look stayed on by day");
                }
                if (dl) dl.Settings.easeS = dayEase0; SnowIntensity.ForceFallCmH = -1f;
                yield break;
            }
            var ladder = new (string name, WeatherKind k, float fall, float wind)[] {
                ("1_floor_snow", WeatherKind.Snowfall, 0.2f, 5f), ("2_ordinary_front", WeatherKind.Snowfall, 1f, 7f), ("3_front_peak", WeatherKind.Snowfall, 2f, 9f),
                ("4_blizzard", WeatherKind.Blizzard, 8f, 15f), ("5_worst_blizzard", WeatherKind.Blizzard, 10f, 20f) };
            var blowRow = new (string name, float wind)[] { ("wind_low_5ms", 5f), ("wind_medium_10ms", 10f), ("wind_strong_15ms", 15f), ("wind_blizzard_20ms", 20f) };
            var times = new (string name, float t)[] { ("day", noon), ("night", midnight) };

            foreach (var tm in times)
            {
                foreach (var st in ladder)
                {
                    yield return Set(st.k, st.fall, st.wind, tm.t);
                    string n = $"ladder_{st.name}_{tm.name}"; yield return Shot(n); Log(State(n)); yield return Clip(n, 120);
                }
                foreach (var b in blowRow)
                {
                    yield return Set(WeatherKind.Snowfall, 0.2f, b.wind, tm.t);
                    string n = $"blow_{b.name}_{tm.name}"; yield return Shot(n); Log(State(n)); yield return Clip(n, 120);
                }
            }

            // cost at the forest edge, noon, real frame time (vsync off): the ladder's layers on vs off per step, then each lever off at step 5
            int vs0 = QualitySettings.vSyncCount, fr0 = Application.targetFrameRate; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
            Time.captureDeltaTime = 0f; var on = new List<float>(); var off = new List<float>();
            void All(bool b) { si.StreaksOn = si.NearOn = si.BlowOn = b; }
            foreach (var st in ladder)
            {
                Time.captureDeltaTime = 1f / 30f; All(true); yield return Set(st.k, st.fall, st.wind, noon); Time.captureDeltaTime = 0f;
                yield return Ms(on, 150); int alive = si.Alive;
                All(false); yield return Frames(200); yield return Ms(off, 150); All(true);
                Log($"cost {st.name}: {Median(on):0.00} ms with the layers ({alive} alive) vs {Median(off):0.00} ms without (no snow drawn): +{Median(on) - Median(off):0.00} ms");
            }
            {
                var st = ladder[4]; Time.captureDeltaTime = 1f / 30f; All(true); yield return Set(st.k, st.fall, st.wind, noon); Time.captureDeltaTime = 0f;
                yield return Ms(on, 150); float full = Median(on); Log($"cost step 5 all on: {full:0.00} ms, alive {si.Alive}");
                foreach (var lever in new[] { "streaks", "near", "ground" })
                {
                    si.StreaksOn = lever != "streaks"; si.NearOn = lever != "near"; si.BlowOn = lever != "ground";
                    yield return Frames(200); yield return Ms(off, 150); Log($"cost step 5 without {lever}: {Median(off):0.00} ms (saves {full - Median(off):0.00} ms), alive {si.Alive}");
                    All(true); yield return Frames(200);
                }
            }
            QualitySettings.vSyncCount = vs0; Application.targetFrameRate = fr0;
            if (dl) dl.Settings.easeS = dayEase0;
            Log($"camera at the forest edge {edge}, yaw {yaw:0}, loose snow under the camera {(gy != null ? LooseAt(gy, edge) : -1f):0.00} m");
        }
        static float LooseAt(GE.Survival.Core.GroundData g, Vector3 p) { g.Nearest(p.x, p.z, out int i, out int j); return g.InRange(i, j) ? g.LooseAt(i, j) : -1f; }
    }
}
