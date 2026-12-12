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
    //  B. stills of each stage (warmth held at 100, 60, 35, 18, 5) at night by the fire, with the look off and on (Ctrl+L, step C);
    //     a warming still (5 -> 50: colour back, frost still melting) and the placeholder death (fading, then awake at the fire).
    //   unity command --project-path . script eval "GE.Survival.FireScene.EditorTools.ColdGate.Run(); 1"
    public static class ColdGate
    {
        const string Dir = "../reports/playtest/2026-12-12_cold1/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/COLD-1 gate (times table + stage stills)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("COLDGATE: stop Play first"); return; }
            running = true; errors = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("COLDGATE " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results)); } catch { }
            Debug.Log($"COLDGATE done ({why}), errors {errors}\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Done("timeout"); return; }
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
                look.HouseYaw = float.NaN; look.Lighthouse = false;
            }
            if (look) look.Set(false); cb.Hold = false;
            o.Clock.Paused = false;
        }
    }
}
