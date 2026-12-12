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
    // COLD-1 (3)-(5) stills, windowed (the frost overlay and the edge figure are OnGUI, so only a screen capture shows them):
    //   (3) rays on the lighthouse glare: in the beam looking at the lamp, rays 0 / half / full, plus full again 0.4 s later (shimmer)
    //   (4) the ice overlay at three cold levels (35 / 18 / 5) at night, look on: before (soft 0, specks 0) and after (the defaults)
    //   (5) body frost from behind at warmth 100 / 60 / 30 / 10 by day, at night and in a blizzard (tube A); one still of D at 25
    // Output: PROBE_OUT (default Temp/Cold1Look/). about 3 min.
    //   Unity.exe -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Cold1LookProbe.RunAndQuit -logFile look.log
    public static class Cold1LookProbe
    {
        static string Dir => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "Temp/Cold1Look/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, quit; static double t0; static int errors;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/COLD-1 look stills (rays, overlay, body frost)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("COLDLOOK: stop Play first"); return; }
            running = true; errors = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { quit = true; Run(); }
        // the COLD-1 gate from the command line: runs ColdGate and quits on its "COLDGATE done" line (exit 0 only if "done (done), errors 0")
        public static void ColdGateAndQuit()
        {
            Application.logMessageReceived += (msg, st, t) =>
            {
                if (!msg.StartsWith("COLDGATE done")) return;
                int code = msg.StartsWith("COLDGATE done (done), errors 0") ? 0 : 1;
                EditorApplication.delayCall += () => EditorApplication.Exit(code);
            };
            ColdGate.Run();
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 6) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("COLDLOOK " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results) + $"\ndone ({why}), errors {errors}"); } catch { }
            Debug.Log($"COLDLOOK done ({why}), errors {errors}\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
            if (quit) EditorApplication.delayCall += () => EditorApplication.Exit(errors == 0 && why == "done" ? 0 : 1);
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 600) { Done("timeout"); return; }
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
        static IEnumerator Stand(Vector3 at, Vector3 look, float pitch)
        {
            at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z); var d = Flat(look - at); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw); var c = O.Valley.Camera; c.Yaw = yaw; c.Pitch = pitch; yield return Frames(8);
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; ColdScene cs = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (cs = R.GetComponent<ColdScene>()) == null || !cs.Done)) yield return null;
            var o = O; var rig = R; if (cs == null || !cs.Done) { Log("STUCK scene not ready"); yield break; }
            var cb = rig.GetComponent<ColdBody>(); if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var ds = o.DaySettings.clock; var snow = o.Snow; var look = LookTest.I;
            var t = cs.WindToward3; var camp = rig.CampAt; var side = Vector3.Cross(Vector3.up, t);
            float night = DayClock.DayS(ds) + ds.turnMin * 60f + 60f, noon = DayClock.DayS(ds) * 0.5f;
            float burnTill = Time.time + 40f; while (Time.time < burnTill && (rig.W.Groups.Count == 0 || rig.W.Groups[0].Kw < 12f)) yield return null;
            o.Clock.Set(night); o.Clock.Paused = true; snow.SetWeatherNow(WeatherKind.Calm); yield return Frames(200);
            cb.Hold = true; cb.Warmth = 100f;
            var bf = Object.FindAnyObjectByType<ColdBodyFrost>();
            float give2 = Time.realtimeSinceStartup + 20f; while (Time.realtimeSinceStartup < give2 && (!bf || bf.Log == "")) { yield return null; bf = Object.FindAnyObjectByType<ColdBodyFrost>(); }
            Log(bf ? "body: " + bf.Log : "body: NO ColdBodyFrost (mannequin off?)");

            // (3) rays on the glare
            if (look) look.Set(true); look.Lighthouse = true; yield return Frames(10);
            var h = look.HouseLight;
            if (!h) Log("(3) no lighthouse");
            else
            {
                var baseP = h.transform.position; baseP.y = o.Valley.Ground.SurfaceHeight(baseP.x, baseP.z);
                var toCamp = Flat(camp - baseP).normalized; var beamDir = Quaternion.Euler(0f, 60f, 0f) * toCamp;
                look.HouseYaw = Mathf.Atan2(beamDir.x, beamDir.z) * Mathf.Rad2Deg; yield return Frames(10);
                float hit = look.settings.lighthouseHitM, H = h.transform.position.y - baseP.y, dIn = Mathf.Clamp(hit * (1f - 1.9f / Mathf.Max(0.1f, H)), 5f, hit);
                yield return Stand(baseP + beamDir * dIn, baseP, 4f); var cl = o.Valley.Camera.Cam.transform; var toLamp = h.transform.position - cl.position;
                o.Valley.Camera.Pitch = -Mathf.Atan2(toLamp.y, Flat(toLamp).magnitude) * Mathf.Rad2Deg; yield return Frames(20);
                float r0 = look.settings.houseGlareRays;
                foreach (float rv in new[] { 0f, 0.5f, 1f }) { look.settings.houseGlareRays = rv; yield return Frames(6); Log($"(3) rays {rv:0.0}: glare peak {look.GlareK:0.00}"); yield return Shot($"rays_{rv * 100f:000}"); }
                Time.captureDeltaTime = 0f; float tw = Time.realtimeSinceStartup + 0.4f; while (Time.realtimeSinceStartup < tw) yield return null; Time.captureDeltaTime = 1f / 30f;
                yield return Shot("rays_100_later"); look.settings.houseGlareRays = r0;
                // walking across the beam: the rays follow the glare's bell (strongest at the peak)
                var right = new Vector3(beamDir.z, 0f, -beamDir.x); var mid = baseP + beamDir * dIn;
                foreach (float off in new[] { 3f, 6f })
                {
                    yield return Stand(mid + right * off, baseP + right * off * 0.3f, 4f); toLamp = h.transform.position - o.Valley.Camera.Cam.transform.position;
                    o.Valley.Camera.Pitch = -Mathf.Atan2(toLamp.y, Flat(toLamp).magnitude) * Mathf.Rad2Deg; yield return Frames(15);
                    Log($"(3) {off:0} m off the beam's middle: glare {look.GlareK:0.00}"); yield return Shot($"rays_default_off_{off:0}m");
                }
                look.HouseYaw = float.NaN;
            }
            look.Lighthouse = false;

            // (4) the overlay: night, look on, by the fire (ColdGate's stage view)
            var view = camp + t * 3.2f + side * 1.2f; float so = cb.overlaySoft, sd = cb.speckDensity;
            foreach (float wv in new[] { 35f, 18f, 5f })
            {
                cb.Warmth = wv; yield return Stand(view, camp, 8f); yield return Frames(20);
                cb.overlaySoft = 0f; cb.speckDensity = 0f; yield return Frames(3); yield return Shot($"overlay_{wv:000}_before");
                foreach (float sv in new[] { 0.5f, 0.75f, 1f }) { cb.overlaySoft = sv; cb.speckDensity = sd; yield return Frames(3); yield return Shot($"overlay_{wv:000}_soft{sv * 100f:000}"); }
                cb.overlaySoft = so; cb.speckDensity = sd;
            }
            if (look) look.Set(false);

            // (5) body frost from behind; the frost overlay off for these (the body is the subject), the edge figure stays
            var spot = camp - side * 6f; var ahead = spot - side * 10f;
            foreach (var (tag, clk, wx, lookOn) in new[] { ("day", noon, WeatherKind.Calm, false), ("night", night, WeatherKind.Calm, true), ("blizzard", noon, WeatherKind.Blizzard, false) })
            {
                o.Clock.Set(clk); snow.SetWeatherNow(wx); if (look) look.Set(lookOn); yield return Frames(90);
                foreach (float wv in new[] { 100f, 60f, 30f, 10f })
                {
                    cb.Warmth = wv; yield return Stand(spot, ahead, 10f); yield return Frames(25);
                    if (bf) Log($"(5) {tag} {wv:0}%: frost {bf.FrostH:0.00} m up, tube {bf.TubeShare * 100f:0}%, edge figure {(bf.EdgeShown ? "shown" : "hidden")}");
                    if (bf && bf.Tube && tag == "day" && wv == 100f)
                    {
                        var cam = o.Valley.Camera.Cam; var tp = bf.Tube.position; var w = o.Valley.Player.transform; var vp = cam.WorldToViewportPoint(tp);
                        var fr = bf.Fill ? bf.Fill.GetComponent<Renderer>() : null; var body = bf.GetComponentInChildren<SkinnedMeshRenderer>();
                        Log($"(5) tube: active {bf.Tube.gameObject.activeInHierarchy}, at {tp} = chest {(bf.Chest ? bf.Chest.position : Vector3.zero)} + back {Vector3.Dot(tp - (bf.Chest ? bf.Chest.position : tp), -w.forward):0.00} m, parent {bf.Tube.parent.name} scale {bf.Tube.lossyScale}, fill {(fr ? $"on {fr.enabled}, bounds {fr.bounds.size}, shader {fr.sharedMaterial.shader.name}" : "none")}; on screen {vp}; camera at {cam.transform.position}; body bounds {(body ? body.bounds.ToString() : "none")}");
                    }
                    float iceS = cb.iceAtFullCover; cb.iceAtFullCover = 0f; yield return Frames(2);
                    yield return Shot($"body_{tag}_{wv:000}"); cb.iceAtFullCover = iceS;
                }
            }
            if (bf)
            {
                o.Clock.Set(night); snow.SetWeatherNow(WeatherKind.Calm); if (look) look.Set(true); yield return Frames(60);
                bf.read = ColdBodyFrost.Read.EdgeD; cb.Warmth = 60f; yield return Stand(spot, ahead, 10f); yield return Frames(20); yield return Shot("body_night_060_D_fallback");
                bf.read = ColdBodyFrost.Read.TubeA;
            }
            if (look) look.Set(false); cb.Hold = false; o.Clock.Paused = false;
        }
    }
}
