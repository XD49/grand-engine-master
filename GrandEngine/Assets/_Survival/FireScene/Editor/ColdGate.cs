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
    // COLD-1 gate (Survival_Cold1, needs a visible Play run; about 4 min):
    //  A. the times table through the REAL felt code: the body put in each place and weather, the walker's own felt reading
    //     (Walker.Env.FeltC: air, wind chill, wind shelter, fire heat) averaged over 2 s, then the rule (Fire/Cold.cs) for standing,
    //     walking and working: minutes from full to dead (or from empty to full when it gains).
    //  B. stills of each stage (warmth held at 100, 60, 35, 18, 5) at night by the fire, with the look off and on (L, step C);
    //     a warming still (5 -> 50: colour back, frost still melting) and the placeholder death (fading, then awake at the fire).
    //   unity command --project-path . script eval "GE.Survival.FireScene.EditorTools.ColdGate.Run(); 1"
    public static class ColdGate
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-12_cold1/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/COLD-1 gate (times table + stage stills)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("COLDGATE: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GE.Survival.Snow.GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        // windowed, quits Unity when done: exit 0 = PASS (no errors, nothing STUCK or FAIL, ran to the end), 1 = FAIL
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static bool Passed => errors == 0 && fails == 0 && ended == "done";
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(Passed ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("COLDGATE " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GE.Survival.Snow.GateRun.End();
            Shader.SetGlobalFloat("_GE_AirOld", 0f); if (beamEye) Object.DestroyImmediate(beamEye.gameObject); if (beamRt) Object.DestroyImmediate(beamRt); if (beamTex) Object.DestroyImmediate(beamTex);
            string verdict = $"COLDGATE done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
            results.Insert(0, verdict);
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results)); } catch { }
            Debug.Log(verdict + "\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1400) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name) { yield return Frames(4); still = name; while (still != null) yield return null; Log($"still {name}"); }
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
        static string Min(float s) => float.IsInfinity(s) ? "never" : s >= 3600f ? ">60" : (s / 60f).ToString("0.0");

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; ColdScene cs = null; ColdBody cb = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (cs = R.GetComponent<ColdScene>()) == null || !cs.Done)) yield return null;
            var o = O; var rig = R; if (cs == null || !cs.Done) { Log("STUCK scene not ready"); yield break; }
            cb = rig.GetComponent<ColdBody>(); if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var s = cb.Cold; var w = o.Valley.Player.GetComponent<Walker>(); var ds = o.DaySettings.clock; var snow = o.Snow;
            var t = cs.WindToward3; var camp = rig.CampAt; var side = Vector3.Cross(Vector3.up, t); var wall = snow.WallCollider;
            Log($"rule: neutral {s.neutralC:0} C, k {s.k:0.000} x gap^{s.pow:0.0}, gain x{s.gainX:0}, walk +{s.walkC:0}, work +{s.workC:0}, sun +{s.sunC:0} x daylight; wind toward {snow.WindDeg:0} deg; camp {Flat(camp - wall.transform.position).magnitude:0.0} m downwind of the wall");
            // let the fire take
            float burnTill = Time.time + 40f; while (Time.time < burnTill && (rig.W.Groups.Count == 0 || rig.W.Groups[0].Kw < 12f)) yield return null;
            float kw = 0f; foreach (var g in rig.W.Groups) kw = Mathf.Max(kw, g.Kw); Log($"the fire: {kw:0} kW");

            // A: the table
            Log("A | place | clock | weather | felt C (real) | sun | standing | walking | working   (minutes: to dead from full, or +to full from empty)");
            var open = camp - side * 22f;
            var rows = new (string name, float clockS, WeatherKind wx, Vector3 at, bool wallOn)[]
            {
                ("open, calm morning (just after dawn)", DayClock.StartT(ds), WeatherKind.Calm, open, true),
                ("open, calm mid-day", DayClock.DayS(ds) * 0.5f, WeatherKind.Calm, open, true),
                ("open, calm afternoon (warmest)", DayClock.DayS(ds) * 0.65f, WeatherKind.Calm, open, true),
                ("open, calm night (early)", DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Calm, open, true),
                ("open, calm night (before dawn)", DayClock.CycleS(ds) - 30f, WeatherKind.Calm, open, true),
                ("open, snowfall night", DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Snowfall, open, true),
                ("open, blizzard night", DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Blizzard, open, true),
                ("open, blizzard morning", DayClock.StartT(ds), WeatherKind.Blizzard, open, true),
                ("fire 1.5 m, calm night, no wall", DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Calm, camp + t * 1.5f, false),
                ("fire 1.5 m, blizzard night, no wall", DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Blizzard, camp + t * 1.5f, false),
                ("fire 1.5 m, blizzard night, wall up (lee)", DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Blizzard, camp + t * 1.5f, true),
                ("fire 3 m, blizzard night, wall up (lee)", DayClock.DayS(ds) + ds.turnMin * 60f + 60f, WeatherKind.Blizzard, camp + t * 3f, true),
            };
            foreach (var r in rows)
            {
                o.Clock.Set(r.clockS); o.Clock.Paused = true; snow.SetWeatherNow(r.wx); wall.enabled = r.wallOn;
                yield return Stand(r.at, camp, 5f); yield return Frames(20);
                float sum = 0f; int n = 0; for (int k = 0; k < 60; k++) { if (w.Env.Fed) { sum += w.Env.FeltC; n++; } yield return null; }
                float felt = n > 0 ? sum / n : float.NaN; float sun = r.wx == WeatherKind.Blizzard ? 0.2f : r.wx == WeatherKind.Snowfall ? 0.5f : 1f; float light = o.Clock.Light;
                string Cell(bool walk, bool work) { float e = Cold.Effective(s, felt, light, sun, walk, work); float r1 = Cold.Rate(s, e); return r1 >= 0f ? "+" + Min(Cold.SecondsTo(s, 0f, 100f, e)) : Min(Cold.SecondsTo(s, 100f, 0f, e)); }
                Log($"A | {r.name} | {o.Clock.Face} | {r.wx} | {felt:0} (wind {w.Env.WindMs:0.0} m/s, shelter {w.Env.Shelter:0.00}, fire +{w.Env.HeatC:0}) | +{s.sunC * light * sun:0} | {Cell(false, false)} | {Cell(true, false)} | {Cell(false, true)}");
            }
            wall.enabled = true; o.Clock.Paused = false;

            // B: stage stills at night by the fire, calm; look off then on
            o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f); o.Clock.Paused = true; snow.SetWeatherNow(WeatherKind.Calm);
            yield return Frames(360); // the HUD's wind average and the blizzard's last flakes settle (12 s)
            var view = camp + t * 3.2f + side * 1.2f;
            var look = LookTest.I;
            foreach (bool on in new[] { false, true })
            {
                if (look) look.Set(on); yield return Frames(20);
                foreach (float wv in new[] { 100f, 60f, 35f, 18f, 5f })
                {
                    cb.Hold = true; cb.Warmth = wv; yield return Stand(view, camp, 8f); yield return Frames(10);
                    yield return Shot($"cold_{(on ? "look" : "plain")}_{wv:000}_{cb.Stage.ToString().ToLower()}");
                    if (!on) Log($"stage {wv:0} {cb.Stage}: ice {cb.frostLook} amount {cb.IceAmount:0.00}");
                }
                // warming up: from 5 to 50 at once; the colour comes back now, the frost a few seconds later
                cb.Hold = true; cb.Warmth = 5f; yield return Frames(10); cb.Hold = false; cb.Warmth = 50f; yield return Frames(30);
                yield return Shot($"cold_{(on ? "look" : "plain")}_warming_1s_frost{cb.FrostShown:00}_legs{cb.LegsShown:00}");
                cb.Hold = true; cb.Warmth = 100f;
            }
            if (look) look.Set(false);
            // the ice in daylight (calm mid-day, look off): shivering and freezing; then variant A once for comparison (night, look on)
            o.Clock.Set(DayClock.DayS(ds) * 0.5f); yield return Frames(60);
            foreach (float wv in new[] { 35f, 18f }) { cb.Hold = true; cb.Warmth = wv; yield return Stand(view, camp, 8f); yield return Frames(10); yield return Shot($"cold_day_{wv:000}_{cb.Stage.ToString().ToLower()}"); }
            o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f); yield return Frames(30);
            if (look) look.Set(true); cb.frostLook = ColdBody.FrostLook.IceA; cb.Warmth = 18f; yield return Frames(20); yield return Shot("cold_look_018_iceA_for_comparison");
            cb.frostLook = ColdBody.FrostLook.IceB; if (look) look.Set(false); cb.Warmth = 100f;
            // the placeholder death: in the open, carrying a branch
            yield return Stand(open, camp, 6f);
            WoodPiece carried = null; foreach (var p in rig.W.Pieces) if (p.Kind == "branch" && !p.AnyHot) { carried = p; break; }
            if (carried != null) { carried.Held = true; rig.Hands.Add(carried); }
            cb.Hold = false; cb.Warmth = 0.2f; float d0 = Time.time; int deaths = cb.Deaths;
            while (!cb.Dying && Time.time - d0 < 3f) yield return null;
            yield return Frames(45); yield return Shot("cold_death_falling");
            while (cb.Dying && Time.time - d0 < 10f) yield return null; yield return Frames(10);
            var fell = carried != null ? Flat(carried.Mid - open).magnitude : -1f;
            Log($"death (placeholder): died {cb.Deaths - deaths} time(s); woke {Flat(w.transform.position - camp).magnitude:0.0} m from the fire at warmth {cb.Warmth:0}; the carried branch lies {fell:0.0} m from where he fell (held {(carried != null && carried.Held ? "yes" : "no")})");
            cb.Hold = true; yield return Frames(10); var c2 = o.Valley.Camera; var d2 = Flat(camp - w.transform.position); c2.Yaw = Mathf.Atan2(d2.x, d2.z) * Mathf.Rad2Deg; c2.Pitch = 8f; yield return Shot("cold_death_awake_at_fire");

            // C (fix 4): fire light behind the wind wall, the body's fire shadow, and what the shadow costs; shadows off then on
            var fs = Object.FindAnyObjectByType<FireLampShadows>(); cb.Warmth = 100f; cb.Hold = true;
            // the look keeps its fake bounces off by default (they leak through walls), so leg C turns them on to test the dimming
            if (look) { look.BounceOn = true; look.Set(true); }
            if (!fs) Log("C: no FireLampShadows in the scene");
            else
            {
                foreach (bool sh in new[] { false, true })
                {
                    fs.shadowsOn = sh; yield return Frames(30); string tag = sh ? "shadow_on" : "shadow_off";
                    // past the fire, looking back over the wall at the snow on its far side
                    yield return Stand(camp + t * 3.5f, wall.transform.position - t * 6f, 14f); yield return Frames(20);
                    float ms0 = Time.realtimeSinceStartup; int f0 = Time.frameCount; yield return Frames(120);
                    float ms = (Time.realtimeSinceStartup - ms0) * 1000f / Mathf.Max(1, Time.frameCount - f0);
                    yield return Shot($"leak_wall_{tag}");
                    // round the end of the wall, looking at its far side's foot
                    yield return Stand(wall.transform.position - t * 5f + side * 4f, wall.transform.position - t * 1f, 12f); yield return Frames(20); yield return Shot($"leak_wall_far_side_{tag}");
                    // his view: low behind the wall on its far side, looking out over the snow in the wall's lee from the fire
                    yield return Stand(wall.transform.position - t * 2.2f, wall.transform.position - t * 9f, 6f); yield return Frames(20); yield return Shot($"leak_behind_wall_{tag}");
                    int hidB = fs.BouncesHidden;
                    // beside the fire facing away: the body's shadow on the snow ahead
                    yield return Stand(camp + side * 1.4f, camp + side * 8f, 18f); yield return Frames(20); yield return Shot($"body_shadow_{tag}");
                    Log($"C {tag}: {fs.Shadowed} of {fs.Lamps} fire lamps shadowed, {hidB} bounce(s) dimmed behind the wall; {ms:0.0} ms a frame at the wall view (editor, look on)");
                }
            }
            if (look) { look.Set(false); look.BounceOn = false; }
            // D (fix 1): the flashlight follows the crosshair, 34 deg: on the wall's dark far side, 10 m from it, level / 25 up / 25 down
            if (look)
            {
                look.Set(true); look.Flashlight = true; if (fs) fs.shadowsOn = true;
                var c3 = o.Valley.Camera;
                yield return Stand(wall.transform.position - t * 10f, wall.transform.position, 0f); yield return Frames(20);
                foreach (float pitch in new[] { 0f, -25f, 25f })
                {
                    c3.Pitch = pitch; yield return Frames(30);
                    var fl = look.FlashLight; float flPitch = fl ? -Mathf.Asin(Mathf.Clamp(fl.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg : float.NaN;
                    string tag = pitch == 0f ? "level" : pitch < 0f ? "25up" : "25down";
                    Log($"D flashlight {tag}: camera pitch {-pitch:0} deg (up +), beam pitch {-flPitch:0} deg, cone {(fl ? fl.spotAngle : 0f):0} deg");
                    yield return Shot($"flashlight_{tag}");
                }
                look.Flashlight = false; c3.Pitch = 8f;

                // E (fix 2): standing in the lighthouse beam (held still), looking away, across and straight at the lamp; old fade vs new
                look.Lighthouse = true; yield return Frames(10);
                var h = look.HouseLight;
                if (!h) Log("E: no lighthouse");
                else
                {
                    var baseP = h.transform.position; baseP.y = o.Valley.Ground.SurfaceHeight(baseP.x, baseP.z);
                    var toCamp = Flat(camp - baseP).normalized; var beamDir = Quaternion.Euler(0f, 60f, 0f) * toCamp;
                    look.HouseYaw = Mathf.Atan2(beamDir.x, beamDir.z) * Mathf.Rad2Deg; yield return Frames(10);
                    // where the beam's axis is at chest height over the ground
                    float hit = look.settings.lighthouseHitM, H = h.transform.position.y - baseP.y, dIn = Mathf.Clamp(hit * (1f - 1.9f / Mathf.Max(0.1f, H)), 5f, hit);
                    var inBeam = baseP + beamDir * dIn; var right = new Vector3(beamDir.z, 0f, -beamDir.x);
                    foreach (bool oldFade in new[] { true, false })
                    {
                        Shader.SetGlobalFloat("_GE_BeamFadeBoth", oldFade ? 1f : 0f); string tag = oldFade ? "old" : "new";
                        yield return Stand(inBeam, inBeam + beamDir * 10f, 4f); yield return Frames(20); yield return Shot($"lighthouse_in_beam_away_{tag}");
                        yield return Stand(inBeam, inBeam + right * 10f, 4f); yield return Frames(20); yield return Shot($"lighthouse_in_beam_across_{tag}");
                        yield return Stand(inBeam, baseP, 4f); var cl = o.Valley.Camera.Cam.transform; var toLamp = h.transform.position - cl.position;
                        o.Valley.Camera.Pitch = -Mathf.Atan2(toLamp.y, Flat(toLamp).magnitude) * Mathf.Rad2Deg; yield return Frames(20); yield return Shot($"lighthouse_in_beam_at_lamp_{tag}");
                    }
                    Shader.SetGlobalFloat("_GE_BeamFadeBoth", 0f);
                    Log($"E lighthouse: lamp {H:0.0} m up, beam {h.transform.eulerAngles.x:0} deg down, cone {h.spotAngle:0} deg; stood {dIn:0} m out on the beam");
                }
                if (h) yield return BeamTurn(o, look, h, camp, ds);
                look.HouseYaw = float.NaN; look.Lighthouse = false;
            }
            if (look) look.Set(false); cb.Hold = false;
            o.Clock.Paused = false;
        }

        // F (Lead 12-13; the director: far away the lighthouse cone popped in and out as he only turned the camera). Cause: the view's
        // far plane (~45 m, the fog's end + 5, square to the view): the cone's part past it was clipped, and the whole cone skipped
        // once its bounds were past it, so the cut moved with the turn. Here: turn in place at distances from the lamp; a gate camera
        // that copies the view (its far plane too) draws the scene with and without the cone; the cone's pixels per 2 deg step. Old = as before the fix (the
        // shader's _GE_AirOld and the cone's own bounds), new = the fix. A pop = one step that changes the count by over a third of
        // the turn's peak. FAIL if the new way pops.
        const int EyeW = 320, EyeH = 180;
        static Camera beamEye; static RenderTexture beamRt; static Texture2D beamTex;
        static Color32[] beamOff;
        static Color32[] EyeShot()
        {
            beamEye.Render(); var prev = RenderTexture.active; RenderTexture.active = beamRt; beamTex.ReadPixels(new Rect(0, 0, EyeW, EyeH), 0, 0, false); beamTex.Apply(false); RenderTexture.active = prev;
            return beamTex.GetPixels32();
        }
        // the cone's pixels as the view sees them (hills and the body in front hide it): the scene drawn twice in the same frame,
        // with and without the cone; a pixel counts when the cone adds more than 3 (of 255) to it
        static int BeamPixels(Camera main, Renderer beam, Vector3 at, float yaw, float pitch, out double sum)
        {
            if (!beamEye)
            {
                beamRt = new RenderTexture(EyeW, EyeH, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); beamTex = new Texture2D(EyeW, EyeH, TextureFormat.RGBA32, false);
                beamEye = new GameObject("Gate beam eye").AddComponent<Camera>(); beamEye.enabled = false;
            }
            beamEye.CopyFrom(main); beamEye.targetTexture = beamRt; LookTest.OwnDepth(beamEye);
            beamEye.transform.SetPositionAndRotation(at, Quaternion.Euler(pitch, yaw, 0f));
            beam.enabled = false; beamOff = EyeShot(); beam.enabled = true; var on = EyeShot();
            int n = 0; sum = 0;
            for (int i = 0; i < on.Length; i++)
            {
                int m = Mathf.Max(on[i].r - beamOff[i].r, Mathf.Max(on[i].g - beamOff[i].g, on[i].b - beamOff[i].b));
                if (m > 3) { n++; sum += m; }
            }
            return n;
        }
        static void OldBeam(Renderer beam, bool old)
        {
            Shader.SetGlobalFloat("_GE_AirOld", old ? 1f : 0f);
            if (old) beam.ResetLocalBounds(); else beam.localBounds = new Bounds(Vector3.zero, Vector3.one * 1e5f);
        }
        static IEnumerator BeamTurn(OneRig o, LookTest look, Light h, Vector3 camp, DayClockSettings ds)
        {
            Renderer beam = null; foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.name == "Lighthouse beam") beam = r;
            if (!beam) { Log("F FAIL: no lighthouse beam renderer"); yield break; }
            var baseP = h.transform.position; baseP.y = o.Valley.Ground.SurfaceHeight(baseP.x, baseP.z);
            var toCamp = Flat(camp - baseP).normalized; var beamDir = Quaternion.Euler(0f, 60f, 0f) * toCamp; var perp = new Vector3(-beamDir.z, 0f, beamDir.x);
            look.HouseYaw = Mathf.Atan2(beamDir.x, beamDir.z) * Mathf.Rad2Deg; yield return Frames(10);
            var mid = baseP + beamDir * look.settings.lighthouseHitM * 0.5f + Vector3.up * 3f;
            var main = o.Valley.Camera.Cam; var snow = o.Snow; var csv = new System.Text.StringBuilder("weather,mode,dist_m,turn_deg,cone_px,cone_sum\n");
            float[] dists = { 15f, 35f, 55f, 90f, 130f }; int newPops = 0;
            Log($"F lighthouse turn: far plane {main.farClipPlane:0} m (the old cut), air light fades {look.settings.airFarM - look.settings.airFadeM:0}..{look.settings.airFarM:0} m; cone {beam.bounds.size.magnitude:0} m bounds; a pop = a 2 deg step changing the cone's pixels by over 1/3 of the turn's peak");
            Log("F light (look-test night look; clock, snow) | mode | from the lamp m | peak px | px facing | pops");
            foreach (var wx in new[] { "night", "day", "blizzard" })
            {
                if (wx == "day") o.Clock.Set(DayClock.DayS(ds) * 0.5f); else o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f);
                snow.SetWeatherNow(wx == "blizzard" ? WeatherKind.Blizzard : WeatherKind.Calm); yield return Frames(90);
                // the lighthouse lives only in the look test, whose look is night whatever the clock: the rows say so
                string tag = "lt-" + (wx == "day" ? "noon" : "night") + (wx == "blizzard" ? "-blizzard" : ""), label = $"look-test night, clock {o.Clock.Face}{(wx == "blizzard" ? ", blizzard" : "")}";
                foreach (float d in dists)
                {
                    var at = baseP + perp * d; yield return Stand(at, mid, 2f); yield return Frames(15);
                    var eyeAt = main.transform.position; var to = mid - eyeAt; float yaw0 = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, pitch = -Mathf.Atan2(to.y, Flat(to).magnitude) * Mathf.Rad2Deg;
                    foreach (bool old in new[] { true, false })
                    {
                        OldBeam(beam, old); int peak = 0, pops = 0, facing = 0; var counts = new List<int>();
                        for (int k = -50; k <= 50; k++)
                        {
                            int n = BeamPixels(main, beam, eyeAt, yaw0 + k * 2f, pitch, out double sum); if (k == 0) facing = n;
                            peak = Mathf.Max(peak, n); counts.Add(n); csv.Append($"{tag},{(old ? "old" : "new")},{d:0},{k * 2},{n},{sum:0}\n");
                        }
                        // against the whole turn's peak (the cone sliding in at the frame's edge is a few percent a step)
                        for (int k = 1; k < counts.Count; k++) if (Mathf.Abs(counts[k] - counts[k - 1]) * 3 > peak && peak > 150) pops++;
                        if (!old) newPops += pops;
                        Log($"F {label} | {(old ? "old" : "new")} | {d:0} | {peak} | {facing} | {pops}");
                        // stills from the play camera turning in place: 30 deg left, facing, 30 deg right (old: only the night at 55 and 90 m)
                        if (!old || (wx == "night" && (d == 55f || d == 90f)))
                            foreach (int turn in new[] { -30, 0, 30 })
                            {
                                var c = o.Valley.Camera; c.Yaw = yaw0 + turn; c.Pitch = Mathf.Max(-20f, pitch); yield return Frames(12);
                                BeamPixels(main, beam, main.transform.position, main.transform.eulerAngles.y, main.transform.eulerAngles.x, out _);
                                yield return Shot($"beam_{tag}_{d:000}m_{(old ? "old" : "new")}_turn{(turn < 0 ? "L" : turn > 0 ? "R" : "0")}{Mathf.Abs(turn):00}");
                            }
                    }
                }
            }
            OldBeam(beam, false);
            // the cost: frame time facing the lamp from 90 m at night, old then new
            o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f); snow.SetWeatherNow(WeatherKind.Calm); yield return Stand(baseP + perp * 90f, mid, 2f);
            foreach (bool old in new[] { true, false })
            {
                OldBeam(beam, old); yield return Frames(30); float t1 = Time.realtimeSinceStartup; int f1 = Time.frameCount; yield return Frames(150);
                Log($"F cost {(old ? "old" : "new")}: {(Time.realtimeSinceStartup - t1) * 1000f / Mathf.Max(1, Time.frameCount - f1):0.00} ms a frame at 90 m (editor, look on)");
            }
            OldBeam(beam, false);
            try { System.IO.File.WriteAllText(Dir + "beam_turn.csv", csv.ToString()); } catch (System.Exception e) { Log("F FAIL: csv " + e.Message); }
            Log(newPops == 0 ? "F PASS: the cone never pops on a turn (new)" : $"F FAIL: {newPops} pop(s) on a turn (new)");
        }
    }
}
