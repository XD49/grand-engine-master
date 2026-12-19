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
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-watcher/")); Directory.CreateDirectory(outDir); pre = $"seed{seed}_";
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
            CrashWatchRig.ForceOn = false; CrashWatchRig.ShowOverride = -1f; CrashWatchRig.ProbeClearAir = false;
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
        static void Say(string s) { Debug.Log("CWPROBE " + s); File.AppendAllText(outDir + $"facts_seed{seed}{(off ? "_off" : "")}.txt", s + "\n"); }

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
                var p = T.Player.transform.position; Shot("off_spawn", p + Vector3.up * 2.3f - T.Player.transform.forward * 1.8f, p + T.Player.transform.forward * 30f + Vector3.up * 2f, "switch OFF: the start as before");
                Say($"OFF draw {DrawMs():0.00} ms a frame at 1280x720 (the start, as it comes up)");
                Done(Object.FindAnyObjectByType<CrashWatchRig>() ? 1 : 0); yield break;
            }
            var r = CrashWatchRig.I; t = Time.time;
            while ((r == null || !r.Built || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; }
            if (r == null || !r.Built) { Say("the Watcher did not build"); Done(2); yield break; }
            yield return Seconds(2f);
            var g = T.Gen; var sp = r.SpawnAt;
            Say($"=== seed {T.Seed} ===");
            Say($"clock at the start {O.Clock.Face} (wanted {set.startHour:0}:00); start fog mode {fog0}; wood pieces {W.W.Pieces.Count}");
            Say($"mountain: highest ground within {set.searchRadiusM:0} m is {r.PeakAbove:0} m above the spawn, {r.PeakDist:0} m away at {r.PeakAt:0}; {r.ModelNote}");
            { // how sharp the peak is: the mean drop 200 m and 400 m out
                float d2 = 0f, d4 = 0f; for (int k = 0; k < 16; k++) { float a = k * Mathf.PI / 8f; var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); d2 += r.PeakAt.y - g.Height(r.PeakAt.x + dir.x * 200f, r.PeakAt.z + dir.z * 200f); d4 += r.PeakAt.y - g.Height(r.PeakAt.x + dir.x * 400f, r.PeakAt.z + dir.z * 400f); }
                Say($"peak shape: mean drop {d2 / 16f:0} m at 200 m out, {d4 / 16f:0} m at 400 m out (the concept's seat wall is about 63 deg = 390 m drop per 200 m)");
            }
            Say($"crash site: yaw {r.CrashYaw:0} (flattest of 24), ground under its fires and hulls {r.CrashGround.x:+0.0;-0.0} .. {r.CrashGround.y:+0.0;-0.0} m about the spawn, steepest under a part {r.CrashSteepest:0} deg; {r.FirePoints.Count} fires");
            { float far = 0f; var prev = sp; string hops = ""; for (int i = 0; i < r.FirePoints.Count; i++) { float best = Flat(r.FirePoints[i] - sp).magnitude; for (int j = 0; j < i; j++) best = Mathf.Min(best, Flat(r.FirePoints[i] - r.FirePoints[j]).magnitude); far = Mathf.Max(far, best); hops += $"{best:0.0} "; }
              Say($"fire hops (each fire to the nearest earlier one or the spawn): {hops}m; longest {far:0.0} m (limit 30)"); }

            var heights = lite ? new[] { 300f } : new[] { 300f, 600f, 1000f };
            var eye = sp + Vector3.up * 1.7f;
            foreach (float H in heights)
            {
                set.heightM = H; set.artSeat = false; r.Seat();
                bool seeEye = r.Sight(eye, r.EyeAt, out float be), seeTop = r.Sight(eye, new Vector3(r.SeatAt.x, r.HeadTopY, r.SeatAt.z), out float bt), seeSeat = r.Sight(eye, r.SeatAt + Vector3.up * 5f, out float bs);
                float dist = Flat(r.SeatAt - sp).magnitude;
                Say($"H {H:0}: seat {r.SeatDropGot:0} m below the peak (wanted {r.SeatDropWanted:0}), {dist:0} m from the spawn; head top {r.HeadTopY - r.PeakAt.y:+0;-0} m against the peak; stands {Mathf.Atan2(H, dist) * Mathf.Rad2Deg:0.0} deg tall from the spawn; line of sight over the generator's ground: eye {(seeEye ? "clear" : $"BLOCKED at {be:0} m")}, head top {(seeTop ? "clear" : $"BLOCKED at {bt:0} m")}, seat {(seeSeat ? "clear" : $"BLOCKED at {bs:0} m")}");
                foreach (var kind in new[] { "clear", "fog", "night" })
                {
                    yield return Cond(kind);
                    Shot($"h{H:0}_{kind}", EyeCam(r, sp), r.MidAt, $"from the spawn, Watcher {H:0} m, {kind}{(kind == "night" ? " 20:00" : " day 13:00")}; body show {r.ShowNow:0.00}, far clip {Cam().farClipPlane:0}");
                    if (!lite && H == 300f && kind != "clear")
                    {
                        CrashWatchRig.ShowOverride = 0f; yield return Seconds(0.3f);
                        Shot($"h{H:0}_{kind}_eyeonly", EyeCam(r, sp), r.MidAt, $"from the spawn, Watcher {H:0} m, {kind}: body show 0 = the fog's own rule, only the eye cuts through");
                        CrashWatchRig.ShowOverride = -1f; yield return Seconds(0.3f);
                    }
                    if (!lite && kind == "clear" && H <= 600f)
                    {
                        set.artSeat = true; r.Seat(); yield return Seconds(0.3f);
                        Shot($"h{H:0}_clear_artseat", EyeCam(r, sp), r.MidAt, $"from the spawn, Watcher {H:0} m, clear day, WITH the concept's own mountain (Art's seat + backrest) scaled with it");
                        set.artSeat = false; r.Seat(); yield return Seconds(0.3f);
                    }
                }
            }
            set.heightM = 300f; r.Seat();

            // the crash site at 20:00 from the first fire, and from above
            if (r.FirePoints.Count > 0)
            {
                var f1 = r.FirePoints[0]; Vector3 mid = Vector3.zero; foreach (var f in r.FirePoints) mid += f; mid /= r.FirePoints.Count;
                var away = Flat(f1 - mid).normalized; if (away.sqrMagnitude < 0.1f) away = Flat(sp - f1).normalized;
                yield return Cond("night");
                Shot("crash_2000_from_fire1", f1 + away * 3.5f + Vector3.up * 1.8f, mid + Vector3.up * 1.2f, "the crash site at 20:00, standing by the first fire, looking down the trail");
                Shot("crash_2000_from_spawn", sp + Vector3.up * 1.8f - Flat(f1 - sp).normalized * 2.5f, f1 + Vector3.up * 1f, "the crash site at 20:00, from the spawn toward the first fire");
                Shot("crash_2000_above", mid + Vector3.up * 70f + away * 30f, mid, "the crash site at 20:00 from 70 m up (how many of the fires read)");
                yield return Cond("fog");
                Shot("crash_day_above", mid + Vector3.up * 70f + away * 30f, mid, "the crash site by day from 70 m up (the layout on the generator's ground)");
                Shot("crash_day_from_spawn", sp + Vector3.up * 1.8f - Flat(f1 - sp).normalized * 2.5f, f1 + Vector3.up * 1f, "the crash site by day, from the spawn toward the first fire");
                int alight = 0; foreach (var f in r.FirePoints) { bool hot = false; foreach (var p in W.W.Pieces) { if (Vector3.Distance(p.Mid, f) > 1.5f) continue; foreach (var s in p.S) if (s.S == GE.Survival.Fire.SegState.Burning) hot = true; } if (hot) alight++; }
                Say($"fires still burning after the stills ({Time.time - t:0} s of play): {alight} of {r.FirePoints.Count}");
            }

            // ms: all on / the Watcher away (and its far land, glow, far clip) / the crash site away too
            foreach (var kind in new[] { "fog", "night" })
            {
                yield return Cond(kind); var fc = T.Camera; if (fc) fc.enabled = false; var c2 = Cam(); c2.transform.position = EyeCam(r, sp); c2.transform.LookAt(r.MidAt);
                float all = DrawMs(), far1 = c2.farClipPlane; r.Hide(true, false); yield return Seconds(1f); c2.transform.position = EyeCam(r, sp); c2.transform.LookAt(r.MidAt);
                float noW = DrawMs(), far2 = c2.farClipPlane; r.Hide(false, false); yield return Seconds(0.5f);
                Say($"ms {kind}: a drawn frame at 1280x720 from the spawn toward the Watcher: all on {all:0.00} ms (far clip {far1:0}), Watcher + far land away {noW:0.00} ms (far clip {far2:0}) -> the Watcher costs {all - noW:+0.00;-0.00} ms");
                if (fc) fc.enabled = true;
            }
            {
                yield return Cond("night"); var fc = T.Camera; if (fc) fc.enabled = false; var c2 = Cam(); var f1 = r.FirePoints.Count > 0 ? r.FirePoints[0] : sp + Vector3.forward * 8f;
                void Aim() { c2.transform.position = sp + Vector3.up * 1.8f - Flat(f1 - sp).normalized * 2.5f; c2.transform.LookAt(f1 + Vector3.up); }
                Aim(); float withW = DrawMs(); var swU = System.Diagnostics.Stopwatch.StartNew(); int f0 = Time.frameCount; yield return Seconds(3f); float upd1 = (float)swU.Elapsed.TotalMilliseconds / Mathf.Max(1, Time.frameCount - f0);
                r.Hide(true, false); yield return Seconds(1f); Aim(); float noW = DrawMs();
                // the 1 km stills need the Watcher back: take them before the crash site goes
                r.Hide(false, false); if (fc) fc.enabled = true;
                Say($"ms night, looking at the crash site from the spawn: all on {withW:0.00} ms, Watcher away {noW:0.00} ms; the whole game loop (no drawing, batch) {upd1:0.00} ms a frame with the site's fires");
            }

            // one from 1 km
            {
                var dir0 = Flat(sp - r.SeatAt).normalized; var dir = dir0; var at = r.SeatAt + dir * 1000f; at.y = g.Height(at.x, at.z); float turned = 0f;
                // a place 1 km from the seat that can see it: the spawn's side first, then turned 10 degrees at a time
                foreach (float da in new[] { 0f, 10f, -10f, 20f, -20f, 30f, -30f, 45f, -45f, 60f, -60f, 80f, -80f })
                { var d2 = Quaternion.Euler(0f, da, 0f) * dir0; var p2 = r.SeatAt + d2 * 1000f; p2.y = g.Height(p2.x, p2.z); if (r.Sight(p2 + Vector3.up * 2.6f, r.MidAt, out _)) { dir = d2; at = p2; turned = da; break; } }
                Say($"1 km stills: taken {Flat(at - r.SeatAt).magnitude:0} m from the seat, {turned:0} deg off the line to the spawn, ground there {at.y - sp.y:+0;-0} m against the spawn");
                float yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg; O.Move.Place(at, yaw); if (T.Camera) T.Camera.Yaw = yaw;
                yield return Seconds(12f); var feet = T.Player.transform.position;
                foreach (float H in heights)
                {
                    set.heightM = H; r.Seat(); if (H > 600f) continue;
                    yield return Cond("clear"); Shot($"1km_h{H:0}_clear", EyeCam(r, feet), r.MidAt, $"from 1 km in front of the seat, Watcher {H:0} m, clear day ");
                    yield return Cond("fog"); Shot($"1km_h{H:0}_fog", EyeCam(r, feet), r.MidAt, $"from 1 km in front of the seat, Watcher {H:0} m, fog day; body show {r.ShowNow:0.00}");
                    if (!lite && H == 300f) { yield return Cond("night"); Shot($"1km_h{H:0}_night", EyeCam(r, feet), r.MidAt, $"from 1 km, Watcher {H:0} m, night 20:00"); }
                }
                set.heightM = 300f; r.Seat();
            }
            // last: the crash site away, to weigh it
            {
                O.Move.Place(sp, 0f); yield return Seconds(8f); yield return Cond("night"); var fc = T.Camera; if (fc) fc.enabled = false; var c2 = Cam(); var f1 = r.FirePoints.Count > 0 ? r.FirePoints[0] : sp + Vector3.forward * 8f;
                void Aim() { c2.transform.position = sp + Vector3.up * 1.8f - Flat(f1 - sp).normalized * 2.5f; c2.transform.LookAt(f1 + Vector3.up); }
                r.Hide(true, false); yield return Seconds(1f); Aim(); float withSite = DrawMs(); var swU = System.Diagnostics.Stopwatch.StartNew(); int f0 = Time.frameCount; yield return Seconds(3f); float upd1 = (float)swU.Elapsed.TotalMilliseconds / Mathf.Max(1, Time.frameCount - f0);
                r.Hide(true, true); yield return Seconds(2f); Aim(); float noSite = DrawMs(); swU.Restart(); f0 = Time.frameCount; yield return Seconds(3f); float upd2 = (float)swU.Elapsed.TotalMilliseconds / Mathf.Max(1, Time.frameCount - f0);
                Say($"ms crash site (night, from the spawn, Watcher away): with the site {withSite:0.00} ms a drawn frame, without {noSite:0.00} ms -> the site + fires cost {withSite - noSite:+0.00;-0.00} ms drawn; game loop {upd1:0.00} -> {upd2:0.00} ms a frame (batch, no drawing)");
                if (fc) fc.enabled = true;
            }
            Done(0);
        }
        static int CountMine() { int n = 0; foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None)) if (go.name.StartsWith("CW ") || go.name.StartsWith("Crash site") || go.name.StartsWith("Watcher") || go.name.StartsWith("CrashWatch")) n++; return n; }
    }
}
