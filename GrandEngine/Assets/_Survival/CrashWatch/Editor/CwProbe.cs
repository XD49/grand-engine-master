using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.FireScene;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WORLD-CW-1 probe: -cwSeed N (default 1), -cwLite (300 m only, no extras), -cwOff (the switch off: prove nothing is made).
    // Plays Survival_Loop on seed N with the switch forced on in memory (the asset stays off), writes the facts and the
    // stills into reports/world/crash-watcher/, and weighs the Watcher and the crash site in ms a drawn frame.
    public static class CwProbe
    {
        const string ScenePath = "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, lite, off; static double t0; static int seed = 1, seedWas = 1; static string outDir, pre;
        static float h0; static bool art0; static CrashWatchSettings set;

        public static void RunAndQuit()
        {
            var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-cwSeed");
            if (ai >= 0 && ai + 1 < args.Length && int.TryParse(args[ai + 1], out int sd)) seed = sd;
            lite = System.Array.IndexOf(args, "-cwLite") >= 0; off = System.Array.IndexOf(args, "-cwOff") >= 0;
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-watcher/")); Directory.CreateDirectory(outDir); pre = $"cw2_seed{seed}_";
            set = CwTools.Prepare(); h0 = set.heightM; art0 = set.artSeat;
            CrashWatchRig.ForceOn = !off; CrashWatchRig.ShowOverride = -1f;
            var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = seed; // in memory only
            EditorSceneManager.OpenScene(ScenePath);
            running = true; jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; LoopSceneTools.Land().seed = seedWas; if (set) { set.heightM = h0; set.artSeat = art0; }
            CrashWatchRig.ForceOn = false; CrashWatchRig.ShowOverride = -1f; CrashWatchRig.ProbeClearAir = false; CrashWatchRig.HideBeam = false; GE.Survival.Camp.DayFog.ForceLift = -1f;
            Debug.Log($"CWPROBE seed {seed} done, exit {code}"); EditorApplication.Exit(code);
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Say("TIMEOUT"); Done(2); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }
        static void Say(string s) { Debug.Log("CWPROBE " + s); File.AppendAllText(outDir + $"facts2_seed{seed}{(off ? "_off" : "")}.txt", s + "\n"); }

        static TerrainOne T => Object.FindAnyObjectByType<TerrainOne>();
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static NightScene N => Object.FindAnyObjectByType<NightScene>();
        static WoodFireRig W => Object.FindAnyObjectByType<WoodFireRig>();
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static int fog0;

        static Camera Cam() { var fc = T.Camera; return fc ? fc.Cam : Camera.main; }
        static void Shot(string name, Vector3 camAt, Vector3 lookAt, string note)
        {
            var fc = T.Camera; var cam = Cam(); if (fc) fc.enabled = false;
            cam.transform.position = camAt; cam.transform.LookAt(lookAt);
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(outDir + pre + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            if (fc) fc.enabled = true;
            File.AppendAllText(outDir + "stills.txt", $"{pre}{name}.png: {note}\n"); Debug.Log($"CWPROBE still {pre}{name}: {note}");
        }
        // ms for one drawn frame at 1280x720 from the game camera where it stands (a pixel read back each time, so the GPU has finished)
        static float DrawMs(int n = 40)
        {
            var cam = Cam(); var rt = RenderTexture.GetTemporary(1280, 720, 24); var old = cam.targetTexture; cam.targetTexture = rt; var tex = new Texture2D(1, 1, TextureFormat.RGB24, false);
            var ms = new List<double>();
            for (int i = 0; i < n + 5; i++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew(); cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(640, 360, 1, 1), 0, 0); RenderTexture.active = null; sw.Stop();
                if (i >= 5) ms.Add(sw.Elapsed.TotalMilliseconds);
            }
            cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(tex);
            ms.Sort(); return (float)ms[ms.Count / 2];
        }
        static IEnumerator Cond(string kind)
        {
            var c = O.DaySettings.clock; CrashWatchRig.ProbeClearAir = kind == "clear";
            if (kind == "night") { O.Clock.Set(CrashWatchRig.HourToT(c, 20f)); T.SetFog(fog0); O.Snow.SetWeatherNow(WeatherKind.Calm); }
            else if (kind == "clear") { O.Clock.Set(CrashWatchRig.HourToT(c, 13f)); T.SetFog(2); O.Snow.SetWeatherNow(WeatherKind.Clear); }
            else { O.Clock.Set(CrashWatchRig.HourToT(c, 13f)); T.SetFog(fog0); O.Snow.SetWeatherNow(WeatherKind.Calm); }
            yield return Seconds(5f);
            if (kind == "night") O.Clock.Set(CrashWatchRig.HourToT(c, 20f)); else O.Clock.Set(CrashWatchRig.HourToT(c, 13f));
            yield return Seconds(1f);
        }
        static Vector3 EyeCam(CrashWatchRig r, Vector3 feet) { var fwd = Flat(r.MidAt - feet).normalized; return feet + Vector3.up * 2.6f + fwd * 1.5f; }

        static IEnumerator Run()
        {
            float t = Time.time;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || !N.Done) && Time.time - t < 180f) yield return null;
            if (T == null || !T.Ready || N == null || !N.Done) { Say("the scene did not come up"); Done(2); yield break; }
            yield return Seconds(3f);
            fog0 = T.FogMode; var cam = Cam();
            if (off)
            {
                int roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().rootCount;
                Say($"OFF run, seed {T.Seed}: CrashWatchRig in the scene: {(Object.FindAnyObjectByType<CrashWatchRig>() ? "YES (WRONG)" : "none")}; objects named CW/Crash/Watcher: {CountMine()}; clock {O.Clock.Face}; far clip {cam.farClipPlane:0} m; fog mode {T.FogMode}; wood pieces {W.W.Pieces.Count}; scene roots {roots}; player {T.Player.transform.position:0.00}");
                Done(Object.FindAnyObjectByType<CrashWatchRig>() ? 1 : 0); yield break;
            }
            var r = CrashWatchRig.I; t = Time.time;
            while ((r == null || !r.Built || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; }
            if (r == null || !r.Built) { Say("the Watcher did not build"); Done(2); yield break; }
            yield return Seconds(2f);
            var g = T.Gen; var sp = r.SpawnAt; float H = set.heightM; var eye = sp + Vector3.up * 1.7f;
            Say($"=== WORLD-CW-2, seed {T.Seed} ===");
            Say($"the clock as the start was laid: {r.StartFace} (wanted {set.startHour:0}:00); read {Time.time - t:0} s of play later: {O.Clock.Face} (the night runs 12 clock hours in {O.DaySettings.clock.nightMin:0} min, so 5 s of play = 6 clock minutes: CW-1's '20:06' was the late reading, not a late start)");
            Say($"mountain: highest ground within {set.searchRadiusM:0} m is {r.PeakAbove:0} m above the spawn, {r.PeakDist:0} m away");
            float dist0 = Flat(r.SeatAt - sp).magnitude;
            bool seeEye = r.Sight(eye, r.EyeAt, out float be);
            Say($"Watcher {H:0} m: seat {dist0:0} m from the spawn, {r.SeatDropGot:0} m below the peak; head top {r.HeadTopY - sp.y:0} m above the spawn, {r.HeadTopY - r.PeakAt.y:+0;-0} m against the peak; stands {Mathf.Atan2(H, dist0) * Mathf.Rad2Deg:0.0} deg tall from the spawn; eye {Vector3.Distance(eye, r.EyeAt):0} m from the spawn's eye, line over the generator's ground {(seeEye ? "clear" : $"BLOCKED at {be:0} m")}");

            // 3. the day fog as the one world really draws it
            string Fog() => $"half gone at {r.FogReach(0.5f):0} m, 90% at {r.FogReach(0.9f):0} m, 99% at {r.FogReach(0.99f):0} m, total at {r.FogReach(0.999f):0} m; share at 250 m {r.FogShare(250f):P0}, 500 m {r.FogShare(500f):P0}, 1000 m {r.FogShare(1000f):P0}, the Watcher's seat ({dist0:0} m) {r.FogShare(dist0):P0}; Unity fog {RenderSettings.fogMode} {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, density {RenderSettings.fogDensity:0.000}";
            var df = Object.FindAnyObjectByType<GE.Survival.Camp.DayFog>(); var ts = T.Settings;
            yield return Cond("fog");
            Say($"DAY FOG (normal day, calm, 13:00): {Fog()}");
            if (df) Say($"  its parts: day fog {(df.On ? "on" : "OFF")}; near fade clear/half/ninety/knee {df.Points.x:0}/{df.Points.y:0}/{df.Points.z:0}/{df.Points.w:0} m (x the start site's sight {ts.siteSightMul:0.0}); tail ends {df.TailEndM:0} m, its level {df.Cap:P0}; the distance haze {ts.siteHazeM.x:0}-{ts.siteHazeM.y:0} m is CUT at far land {ts.farRadius:0} m x {ts.farFogShut:0.00} = {ts.farRadius * ts.farFogShut:0} m: that cut is what makes the day total");
            Shot("spawn_day_fog", EyeCam(r, sp), r.MidAt, $"from the spawn, normal day fog 13:00, Watcher {H:0} m; fog at the seat {r.FogShare(dist0):P0}");
            Shot("spawn_day_fog_wide", EyeCam(r, sp), Vector3.Lerp(r.EyeAt, sp, 0.5f), "from the spawn, normal day fog, aimed half way down the gaze (the beam's length in frame)");
            // the sweep: the same view a quarter and a half swing later
            yield return Seconds(set.beamSweepS * 0.25f); O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f));
            Shot("spawn_day_fog_sweep2", EyeCam(r, sp), r.MidAt, "from the spawn, normal day fog, a quarter swing later (the beam has moved)");
            O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Seconds(6f); O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); yield return Seconds(1f);
            Say($"CLEAR SPELL (the game's own Clear weather, same fog mode): {Fog()}");
            Shot("spawn_clear_spell_game", EyeCam(r, sp), r.MidAt, $"from the spawn, the game's own Clear weather 13:00; fog at the seat {r.FogShare(dist0):P0}");
            if (df) { GE.Survival.Camp.DayFog.ForceLift = 1f; yield return Seconds(2f); Say($"FOG LIFT (the day fog's own once-a-day lift, forced full): {Fog()}"); Shot("spawn_fog_lift", EyeCam(r, sp), r.MidAt, $"from the spawn, the day fog's own lift at full; fog at the seat {r.FogShare(dist0):P0}"); GE.Survival.Camp.DayFog.ForceLift = -1f; }
            yield return Cond("clear");
            Say($"FORCED CLEAR (probe only: fog mode 2 and the land's fog pushed out; the game has no weather that does this): {Fog()}");
            Shot("spawn_clear_forced", EyeCam(r, sp), r.MidAt, $"from the spawn, a forced clear day (probe only), Watcher {H:0} m");
            yield return Cond("night");
            Say($"NIGHT 20:00: {Fog()}");
            Shot("spawn_night", EyeCam(r, sp), r.MidAt, $"from the spawn, night 20:00, Watcher {H:0} m (body by the fog's own rule)");
            Shot("spawn_night_wide", EyeCam(r, sp), Vector3.Lerp(r.EyeAt, sp, 0.5f), "from the spawn, night, aimed half way down the gaze");
            if (r.FirePoints.Count > 0) Shot("crash_2000_from_spawn", sp + Vector3.up * 1.8f - Flat(r.FirePoints[0] - sp).normalized * 2.5f, r.FirePoints[0] + Vector3.up, "the crash site at 20:00 from the spawn");

            // the beam's cost
            foreach (var kind in new[] { "fog", "night" })
            {
                yield return Cond(kind); var fc = T.Camera; if (fc) fc.enabled = false; var c2 = Cam();
                void Aim() { c2.transform.position = EyeCam(r, sp); c2.transform.LookAt(r.MidAt); }
                Aim(); float all = DrawMs(60); CrashWatchRig.HideBeam = true; yield return Seconds(0.5f); Aim(); float noBeam = DrawMs(60); CrashWatchRig.HideBeam = false; yield return Seconds(0.5f); Aim(); float all2 = DrawMs(60);
                r.Hide(true, false); yield return Seconds(1f); Aim(); float noW = DrawMs(60); r.Hide(false, false); yield return Seconds(0.5f);
                Say($"ms {kind}: a drawn frame 1280x720 from the spawn toward the Watcher: all on {all:0.00} / {all2:0.00} ms (twice), beam away {noBeam:0.00} ms -> the beam costs {(all + all2) * 0.5f - noBeam:+0.00;-0.00} ms; Watcher + far land + far clip away {noW:0.00} ms -> all of it costs {(all + all2) * 0.5f - noW:+0.00;-0.00} ms. The beam is one ribbon of 48 triangles, additive, no light.");
                if (fc) fc.enabled = true;
            }

            // walking toward it: 500, 1000, 1500 m closer along the straight line to the seat
            float headM = 52f * H / 304f;
            foreach (float closer in new[] { 500f, 1000f, 1500f })
            {
                if (closer > dist0 - 200f) { Say($"approach {closer:0} m closer: skipped, the seat is only {dist0:0} m away"); continue; }
                var dir = Flat(r.SeatAt - sp).normalized; var at = sp + dir * closer; at.y = g.Height(at.x, at.z);
                float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; O.Move.Place(at, yaw); if (T.Camera) T.Camera.Yaw = yaw;
                yield return Seconds(12f); var feet = T.Player.transform.position; var e2 = feet + Vector3.up * 1.7f;
                float dEye = Vector3.Distance(e2, r.EyeAt), dSeat = Flat(r.SeatAt - feet).magnitude; bool see = r.Sight(e2, r.EyeAt, out float bl);
                yield return Cond("fog");
                Say($"approach {closer:0} m closer: ground {feet.y - sp.y:+0;-0} m against the spawn; {dSeat:0} m from the seat, {dEye:0} m from the eye; it stands {Mathf.Atan2(H, dSeat) * Mathf.Rad2Deg:0} deg tall, the head {2f * Mathf.Atan2(headM * 0.5f, dEye) * Mathf.Rad2Deg:0.0} deg across, the eye looked up at {Mathf.Asin(Mathf.Clamp((r.EyeAt.y - e2.y) / dEye, -1f, 1f)) * Mathf.Rad2Deg:0} deg; line to the eye {(see ? "clear" : $"BLOCKED at {bl:0} m")}; normal day fog at the head {r.FogShare(dEye):P0}, at its feet {r.FogShare(dSeat):P0}");
                Shot($"closer{closer:0}_day_fog", EyeCam(r, feet), r.EyeAt, $"{closer:0} m closer, normal day fog, aimed at the head; fog at the head {r.FogShare(dEye):P0}");
                Shot($"closer{closer:0}_day_fog_body", EyeCam(r, feet), r.MidAt, $"{closer:0} m closer, normal day fog, aimed at the middle of the body");
                yield return Cond("clear");
                Shot($"closer{closer:0}_clear_forced", EyeCam(r, feet), r.EyeAt, $"{closer:0} m closer, forced clear day (probe only), aimed at the head: what the face would be without fog");
                yield return Cond("night");
                Shot($"closer{closer:0}_night", EyeCam(r, feet), r.EyeAt, $"{closer:0} m closer, night 20:00, aimed at the head");
            }
            // where the face first reads in normal day fog, by the fog's own numbers: the head's fog share along the walk
            { yield return Cond("fog"); string line = ""; var dir = Flat(r.SeatAt - sp).normalized;
              for (float c = 0f; c < dist0 - 100f; c += 250f) { var p = sp + dir * c; p.y = g.Height(p.x, p.z) + 1.7f; float d = Vector3.Distance(p, r.EyeAt); line += $"{c:0} m: {1f - r.FogShare(d):P0} left ({d:0} m to the eye, ground {p.y - 1.7f - sp.y:+0;-0}); "; }
              Say("the head through normal day fog along the straight walk (share of it left): " + line); }
            Done(0);
        }
        static int CountMine() { int n = 0; foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None)) if (go.name.StartsWith("CW ") || go.name.StartsWith("Crash site") || go.name.StartsWith("Watcher") || go.name.StartsWith("CrashWatch")) n++; return n; }
    }
}
