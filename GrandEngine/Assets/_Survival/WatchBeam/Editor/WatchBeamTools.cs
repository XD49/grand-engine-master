using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.FireScene;
using GE.Survival.Fire;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.WatchBeam.EditorTools
{
    // WATCH-BEAM-1: the settings asset (switch OFF), the menu switch, and the stills + cost probe. The probe plays the one world with
    // the Watcher and the light forced on in memory (both assets stay off), writes into reports/watchbeam/. No keys are sent.
    public static class WatchBeamTools
    {
        const string AssetPath = "Assets/_Survival/WatchBeam/Resources/WatchBeam/WatchBeamSettings.asset", ScenePath = "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity";
        static WatchBeamSettings Prepare()
        {
            var s = AssetDatabase.LoadAssetAtPath<WatchBeamSettings>(AssetPath);
            if (!s) { s = ScriptableObject.CreateInstance<WatchBeamSettings>(); AssetDatabase.CreateAsset(s, AssetPath); AssetDatabase.SaveAssets(); } return s;
        }
        public static void PrepareAndQuit() { Prepare(); EditorApplication.Exit(0); }
        [MenuItem("GE/WatchBeam/Switch ON (the gaze lights the snow)")] static void On() => Switch(true);
        [MenuItem("GE/WatchBeam/Switch OFF (as before)")] static void Off() => Switch(false);
        static void Switch(bool on) { var s = Prepare(); s.on = on; EditorUtility.SetDirty(s); AssetDatabase.SaveAssets(); Debug.Log("WATCHBEAM: the switch is " + (on ? "ON" : "OFF")); }

        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static string dir; static int seedWas, fog0;
        static TerrainOne T; static OneRig O; static CrashWatchRig R; static WatchBeamRig B => WatchBeamRig.I;
        public static void ProbeAndQuit()
        {
            wkHold = null; natural = false; CrashWatchRig.HideBeam = true; dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/watchbeam/")); Directory.CreateDirectory(dir); File.WriteAllText(dir + "facts.txt", "");
            CwTools.Prepare(); CrashWatchRig.ForceOn = true; WatchBeamRig.ForceOn = true; var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; // in memory only
            EditorSceneManager.OpenScene(ScenePath); running = true; jobs.Clear(); var args = System.Environment.GetCommandLineArgs(); jobs.Push(System.Array.IndexOf(args, "-wbReal") >= 0 ? RunReal() : System.Array.IndexOf(args, "-wbCheck") >= 0 ? RunCheck() : System.Array.IndexOf(args, "-wbFar") >= 0 ? RunFar() : System.Array.IndexOf(args, "-wbDim") >= 0 ? RunDim() : Run()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code) { running = false; GateInput.End(); EditorApplication.update -= Step; LoopSceneTools.Land().seed = seedWas; CrashWatchRig.ForceOn = WatchBeamRig.ForceOn = false; WatchBeamRig.ProbeFog = null; CrashWatchRig.HideBeam = false; Say("exit " + code); EditorApplication.Exit(code); }
        static void Step()
        {
            if (!running) return; if (EditorApplication.timeSinceStartup - t0 > 1200) { Say("TIMEOUT"); Done(2); return; } if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            Warm(); GateInput.Tick(); try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); } catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }
        static void Say(string s) { Debug.Log("WBPROBE " + s); File.AppendAllText(dir + "facts.txt", s + "\n"); }
        static float warm = 100f; // the cold drains the screen's colour (ColdBody): held warm for the stills, but for one
        static WeatherKind? wkHold; // the world changes the weather again within seconds
        static bool natural; // the game's own look: no weather set, no warmth held
        static void Warm() { if (natural) return; if (wkHold.HasValue && O && O.Snow && O.Snow.Weather != null && O.Snow.Weather.Kind != wkHold.Value) O.Snow.SetWeatherNow(wkHold.Value); var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = warm; cb.Health = 100f; } }
        static IEnumerator Seconds(float s) { float u = Time.time + s; while (Time.time < u) yield return null; }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static Vector3 Ground(Vector3 p) { p.y = T.Gen.Height(p.x, p.z); return p; }
        static Camera Cam() => T.Camera ? T.Camera.Cam : Camera.main;
        static IEnumerator Weather(string kind)
        {
            var c = O.DaySettings.clock; T.SetFog(fog0); WatchBeamRig.ProbeFog = null; float h = kind.StartsWith("night") ? 0f : 13f; var wk = kind == "day" ? WeatherKind.Clear : kind.EndsWith("blizzard") ? WeatherKind.Blizzard : WeatherKind.Calm;
            wkHold = wk; float t = Time.time, hold = wk == WeatherKind.Blizzard ? 12f : 6f; O.Clock.Set(CrashWatchRig.HourToT(c, h));
            while (Time.time - t < hold) { if (O.Snow.Weather.Kind != wk) O.Snow.SetWeatherNow(wk); yield return null; }
            // this scene's own blizzard does not white out here (by day never; at night after the calm dusk minutes): its approved numbers forced
            if (kind == "blizzard") WatchBeamRig.ProbeFog = () => { RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 1f; RenderSettings.fogEndDistance = 14f; };
            if (kind == "nightblizzard") WatchBeamRig.ProbeFog = () => { RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = 0.1f; };
            for (int i = 0; i < 3; i++) { O.Clock.Set(CrashWatchRig.HourToT(c, h)); if (O.Snow.Weather.Kind != wk) O.Snow.SetWeatherNow(wk); yield return null; }
        }
        static Color32[] Grab(Vector3 at, Vector3 look, string name)
        {
            const int W = 1280, H = 720; var cam = Cam(); cam.transform.position = at; cam.transform.LookAt(look); var rt = RenderTexture.GetTemporary(W, H, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(dir + name + ".png", tex.EncodeToPNG()); var px = tex.GetPixels32(); Object.DestroyImmediate(tex); return px;
        }
        static IEnumerator Pair(string name, Vector3 at, Vector3 look, System.Action aim, string note)
        {
            var fc = T.Camera; if (fc) fc.enabled = false; Cam().transform.position = at; aim(); WatchBeamRig.Hide = false; yield return null; aim(); yield return null; var on = Grab(at, look, name + "_on");
            WatchBeamRig.Hide = true; yield return null; yield return null; var off = Grab(at, look, name + "_off"); WatchBeamRig.Hide = false; if (fc) fc.enabled = true;
            int n = 0, mx = 0; for (int i = 0; i < on.Length; i++) { int d = Mathf.Max(Mathf.Abs(on[i].r - off[i].r), Mathf.Max(Mathf.Abs(on[i].g - off[i].g), Mathf.Abs(on[i].b - off[i].b))); if (d > 6) n++; if (d > mx) mx = d; }
            Say($"{name}: {note}; pixels changed by more than 6/255: {100f * n / on.Length:0.0}% (flakes and fire count too), strongest {mx}; day {B.Day:0.00}, blizzard {B.Blizzard:0.00}, fog share at 18 m {B.FogShare(18f):0.00}, at the light {B.FogShare(Vector3.Distance(at, look)):0.00}");
        }
        // ms a drawn frame with N more copies of both passes on top: the slope is the cost of one light (the rest of the frame cancels)
        static IEnumerator Cost(string name, int w, int h, Vector3 at, Vector3 look, System.Action aim)
        {
            var fc = T.Camera; if (fc) fc.enabled = false; aim(); yield return null; aim(); yield return null; const int N = 20; var extra = new List<GameObject>();
            foreach (var r in B.GetComponentsInChildren<MeshRenderer>()) for (int i = 0; i < N; i++) { var g = Object.Instantiate(r.gameObject, r.transform.position, r.transform.rotation); g.transform.localScale = r.transform.lossyScale; extra.Add(g); }
            var cam = Cam(); cam.transform.position = at; cam.transform.LookAt(look); var rt = RenderTexture.GetTemporary(w, h, 24); var old = cam.targetTexture; cam.targetTexture = rt; var tex = new Texture2D(1, 1, TextureFormat.RGB24, false);
            var ms = new[] { new List<double>(), new List<double>() };
            for (int i = 0; i < 90; i++) { int k = i & 1; foreach (var g in extra) g.SetActive(k == 1); var sw = System.Diagnostics.Stopwatch.StartNew(); cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = null; sw.Stop(); if (i >= 10) ms[k].Add(sw.Elapsed.TotalMilliseconds); }
            cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(tex); foreach (var g in extra) Object.DestroyImmediate(g); if (fc) fc.enabled = true; ms[0].Sort(); ms[1].Sort(); double a = ms[0][ms[0].Count / 2], b = ms[1][ms[1].Count / 2];
            Say($"COST {name} {w}x{h}: frame {a:0.00} ms with one light, {b:0.00} ms with {N} more -> {(b - a) / N:0.000} ms for one light (median of 40, wall clock with a GPU read-back)");
        }
        // the director's stills: 3 / 6 / 12 m, the four colours, the day's dimming off and on, the fade in frames. He stands in the light by
        // the panel's own test switch (nobody calls Set). Brightness read off the stills (0..255, mean of a patch)
        static float Patch(Color32[] p, float x0, float x1, float y0, float y1) { double s = 0; int n = 0; for (int y = (int)(y0 * 720); y < (int)(y1 * 720); y++) for (int x = (int)(x0 * 1280); x < (int)(x1 * 1280); x++) { var c = p[y * 1280 + x]; s += 0.2126 * c.r + 0.7152 * c.g + 0.0722 * c.b; n++; } return (float)(s / n); }
        static IEnumerator RunDim()
        {
            float t = Time.time; T = null;
            while (Time.time - t < 300f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; var n = Object.FindAnyObjectByType<NightScene>(); if (T && T.Ready && O && O.Ready && n && n.Done && R && R.Built && R.CrashLaid) break; yield return null; }
            if (!R || !R.Built || !B) { Say("did not come up"); Done(2); yield break; }
            yield return Seconds(3f); fog0 = T.FogMode; var S = B.S; var sp = R.SpawnAt; var toEye = Flat(R.EyeAt - sp).normalized; var side = Vector3.Cross(Vector3.up, toEye); float a0 = S.foundDim;
            Vector3 land = sp; float best = 1e9f; for (int a = 0; a < 36; a++) for (float d = 90f; d <= 220f; d += 26f) { var p = Ground(sp + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * d); float s = T.Gen.SlopeDeg(p.x, p.z, 30f) + T.Gen.SlopeDeg(p.x, p.z, 8f); if (s < best && R.Sight(p + Vector3.up * 2f, R.EyeAt, out _)) { best = s; land = p; } }
            O.Move.Place(land, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Seconds(10f); var feet = T.Player.transform.position; land = feet; WatchBeamRig.Release(); S.onHim = true; var fc = T.Camera;
            Vector3 cam = feet - side * 5f + Vector3.up * 2.6f, look = feet + side * 6f + Vector3.up * 1.2f, wide = feet - side * 20f + Vector3.up * 11f;
            Say($"he stands {Vector3.Distance(R.EyeAt, feet):0} m from the eye, the beam comes in at {Mathf.Asin(-(land - R.EyeAt).normalized.y) * Mathf.Rad2Deg:0} deg");
            foreach (var k in new[] { "day", "night" })
            {
                yield return Weather(k); if (fc) fc.enabled = false;
                IEnumerator Shot(string name) { yield return Seconds(1.5f); var px = Grab(cam, look, name); Say($"{name}: light {(B.LandAt - T.Player.transform.position).magnitude:0.00} m from his feet, found {B.Found:0.00}, view x{B.DimNow:0.00}; mean brightness: ground by him {Patch(px, 0.56f, 0.66f, 0.22f, 0.34f):0}, far snow {Patch(px, 0.3f, 0.7f, 0.72f, 0.8f):0}, sky {Patch(px, 0.55f, 0.8f, 0.9f, 0.99f):0}"); }
                S.pick = BeamColour.Yellow; foreach (float r in new[] { 3f, 6f, 12f }) { S.radiusM = r; yield return Shot($"r{r:00}_{k}_play"); Grab(wide, feet, $"r{r:00}_{k}_wide"); }
                S.radiusM = 6f; foreach (BeamColour c in System.Enum.GetValues(typeof(BeamColour))) { S.pick = c; yield return Shot($"c_{k}_{c}"); Grab(wide, feet, $"c_{k}_{c}_wide"); }
                S.pick = BeamColour.Yellow; if (k == "day") { foreach (var (v, fd) in new[] { ("off", 0f), ("on45", 0.45f), ("on65", 0.65f) }) { S.foundDim = fd; yield return Shot("dim_" + v); } S.foundDim = a0; }
                yield return Cost($"on him, 6 m, {k}, dimming {(k == "day" ? "on" : "off")}", 1920, 1080, cam, look, () => { }); yield return Cost($"on him, 6 m, {k}, dimming {(k == "day" ? "on" : "off")}", 2560, 1440, cam, look, () => { });
                if (fc) fc.enabled = true;
            }
            yield return Weather("day");
            {   // the fade as frames: the light comes onto him, then leaves (a fixed 0.02 s a frame while it is filmed)
                if (fc) fc.enabled = false; float dt0 = Time.captureDeltaTime; void On() => WatchBeamRig.Set(R.EyeAt, land, S.radiusM * 2f, S.Colour, 1f); void Off() => WatchBeamRig.Set(R.EyeAt, land + side * 40f, S.radiusM * 2f, S.Colour, 1f);
                Off(); yield return Seconds(S.foundOutS + 1f); Time.captureDeltaTime = 0.02f; yield return null; Grab(cam, look, "fade_in_0"); Say($"fade in, frame 0: the light is not on him yet, view x{B.DimNow:0.00}"); float s0 = Time.time;
                for (int f = 1; f <= 3; f++) { while (B.Found < f / 3f - 0.001f) { On(); yield return null; } Grab(cam, look, $"fade_in_{f}"); Say($"fade in, frame {f}: {Time.time - s0:0.00} s after the light reached him, view x{B.DimNow:0.00}"); }
                s0 = Time.time; for (int f = 1; f <= 3; f++) { while (B.Found > 1f - f / 3f + 0.001f) { Off(); yield return null; } Grab(cam, look, $"fade_out_{f}"); Say($"fade out, frame {f}: {Time.time - s0:0.00} s after the light left him, view x{B.DimNow:0.00}"); }
                Time.captureDeltaTime = dt0; if (fc) fc.enabled = true;
            }
            // how far the small pool still reads: the light stays at one place, he stands off
            foreach (float d in new[] { 50f, 300f })
            {
                Vector3 st = land; bool ok = false; for (float m = 1f; m <= 1.21f && !ok; m += 0.1f) for (int a = 0; a < 48 && !ok; a++) { var p = Ground(land + Quaternion.Euler(0f, a * 7.5f, 0f) * side * d * m); if (T.Gen.SlopeDeg(p.x, p.z, 6f) < 14f && R.Sight(p + Vector3.up * 2.6f, land + Vector3.up, out _)) { st = p; ok = true; } }
                if (!ok) { Say($"{d:0} m: no clear line"); continue; } var f2 = Flat(land - st).normalized; O.Move.Place(st, Mathf.Atan2(f2.x, f2.z) * Mathf.Rad2Deg); yield return Seconds(12f); st = T.Player.transform.position; Say($"he stands {Vector3.Distance(st, land):0} m from the light");
                foreach (var k in new[] { "day", "night" }) { yield return Weather(k); yield return Pair($"far{d:000}_{k}", st - f2 * 5f + Vector3.up * 2.6f, land, () => WatchBeamRig.Set(R.EyeAt, land, S.radiusM * 2f, S.Colour, 1f), $"the 6 m pool from {d:0} m, {k}"); }
            }
            Done(0);
        }
        // the 6 m light from afar (the shaft carries it), him walking with the light on him by the game's own input path, the search ribbon narrowed
        static IEnumerator RunFar()
        {
            float t = Time.time; T = null;
            while (Time.time - t < 300f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; var n = Object.FindAnyObjectByType<NightScene>(); if (T && T.Ready && O && O.Ready && n && n.Done && R && R.Built && R.CrashLaid) break; yield return null; }
            if (!R || !R.Built || !B) { Say("did not come up"); Done(2); yield break; }
            yield return Seconds(3f); fog0 = T.FogMode; var S = B.S; var sp = R.SpawnAt; var toEye = Flat(R.EyeAt - sp).normalized; var side = Vector3.Cross(Vector3.up, toEye);
            Vector3 land = sp; float best = 1e9f; for (int a = 0; a < 36; a++) for (float d = 90f; d <= 220f; d += 26f) { var p = Ground(sp + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * d); float s = T.Gen.SlopeDeg(p.x, p.z, 30f) + T.Gen.SlopeDeg(p.x, p.z, 8f); if (s < best && R.Sight(p + Vector3.up * 2f, R.EyeAt, out _)) { best = s; land = p; } }
            Say($"light {S.radiusM:0} m radius, {S.pick}, shaft day {S.shaftDay:0.00} night {S.shaftNight:0.00} blizzard {S.airBlizzard:0.00}, {S.airUpM:0} m up");
            var spots = new List<(float d, Vector3 st, Vector3 ld)>();
            foreach (float d in new[] { 50f, 300f }) { bool ok = false; for (float m = 1f; m <= 1.21f && !ok; m += 0.1f) for (int a = 0; a < 48 && !ok; a++) { var p = Ground(land + Quaternion.Euler(0f, a * 7.5f, 0f) * side * d * m); if (T.Gen.SlopeDeg(p.x, p.z, 6f) < 14f && R.Sight(p + Vector3.up * 2.6f, land + Vector3.up, out _)) { spots.Add((d, p, land)); ok = true; } } if (!ok) Say($"{d:0} m: no clear line"); }
            var rnd = new System.Random(7); int far = 0;
            for (int i = 0; i < 6000 && far < 3; i++)
            {
                var st = Ground(sp + Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f) * Vector3.forward * (100f + 900f * (float)rnd.NextDouble())); if (T.Gen.SlopeDeg(st.x, st.z, 6f) > 14f) continue;
                var ld = Ground(st + Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f) * Vector3.forward * 1000f); if (T.Gen.SlopeDeg(ld.x, ld.z, 30f) > 25f) continue;
                if (R.Sight(st + Vector3.up * 2f, ld + Vector3.up, out _) && R.Sight(ld + Vector3.up * 2f, R.EyeAt, out _)) { spots.Add((1000f, st, ld)); far++; }
            }
            bool got = false;
            foreach (var (d, st, ld) in spots)
            {
                if (d > 900f && got) continue; var f2 = Flat(ld - st).normalized; O.Move.Place(st, Mathf.Atan2(f2.x, f2.z) * Mathf.Rad2Deg); yield return Seconds(12f); var feet = T.Player.transform.position;
                if (Flat(feet - st).magnitude > 15f) { Say($"{d:0} m: he slid off this place"); continue; } if (d > 900f) got = true;
                Say($"--- he stands {Vector3.Distance(feet, ld):0} m from the light; his feet are {feet.y - T.Gen.Height(feet.x, feet.z):0.00} m above the generator's ground"); var at = feet - f2 * 5f + Vector3.up * 2.6f; System.Action aim = () => WatchBeamRig.Set(R.EyeAt, ld, S.radiusM * 2f, S.Colour, 1f);
                foreach (var k in new[] { "day", "fog", "night", "blizzard", "nightblizzard" })
                {
                    yield return Weather(k); yield return Pair($"far{d:0000}_{k}", at, ld + Vector3.up * (d * 0.06f), aim, $"6 m, {k}");
                    if (k == "day" && d < 900f) { foreach (BeamColour c in System.Enum.GetValues(typeof(BeamColour))) { S.pick = c; yield return Pair($"farc{d:0000}_{c}", at, ld + Vector3.up * (d * 0.06f), aim, $"day, {c}"); } S.pick = BeamColour.Yellow; }
                    if (k == "day" || k == "night") yield return Cost($"from {d:0} m, {k}", 2560, 1440, at, ld + Vector3.up * (d * 0.06f), aim);
                }
            }
            // he walks 16 m with the light on him: W held on the virtual keyboard, the game's own camera
            foreach (var k in new[] { "day", "night" })
            {
                O.Move.Place(land, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Seconds(10f); yield return Weather(k); WatchBeamRig.Release(); S.onHim = true; GateInput.Begin(); yield return null; yield return null; yield return Seconds(1f);
                var body = T.Player.transform; var from = body.position; var walk = GateInput.WalkTo(T.Camera, body, from + side * 16f, 0.8f, 25f); float gap = 0f, low = 1f, s0 = Time.time; int fr = 0, shot = 0;
                while (walk.MoveNext()) { if (walk.Current is IEnumerator tail) { while (tail.MoveNext()) yield return null; continue; } yield return null; fr++; gap = Mathf.Max(gap, Vector3.Distance(B.LandAt, body.position)); if (Time.time - s0 > 1.5f) low = Mathf.Min(low, B.Found); if (shot < 4 && Flat(body.position - from).magnitude > 1f + shot * 4.5f) { var c = Cam().transform; Grab(c.position, c.position + c.forward * 10f, $"walk_{k}_{shot++}"); } }
                Say($"walk, {k}: he went {Flat(body.position - from).magnitude:0.0} m in {Time.time - s0:0.0} s, {fr} frames; the light was never more than {gap:0.000} m from his feet, found never under {low:0.00}; search ribbon {(R.S.beamOn ? "SHOWN" : "away")}"); GateInput.End(); S.onHim = false; yield return Seconds(0.3f);
            }
            // nobody calls Set: the light follows the search beam, its ribbon narrowed to the pool
            CrashWatchRig.HideBeam = false; yield return Seconds(1f); Say($"following the search beam: ribbon back {R.S.beamOn}, its end {R.S.beamEndWidthM:0} m (asset {R.Defaults.beamEndWidthM:0}), old glow {R.S.beamLandGlow:0.00}; the light {Vector3.Distance(B.LandAt, R.BeamLandAt):0.00} m from its landing point");
            foreach (var k in new[] { "day", "night" })
            {
                yield return Weather(k); float w0 = Time.time; Vector3 e = T.Player.transform.position + Vector3.up * 2.6f; while (Time.time - w0 < 60f && !(R.BeamLands && R.Sight(e, B.LandAt + Vector3.up * 2f, out _))) yield return null; bool seen = R.Sight(e, B.LandAt + Vector3.up * 2f, out _); var fc = T.Camera; if (fc) fc.enabled = false; Cam().transform.position = e; yield return null; yield return null; float dd = Vector3.Distance(e, B.LandAt);
                WatchBeamRig.Hide = false; Grab(e, B.LandAt + Vector3.up * dd * 0.12f, $"search_{k}"); Say($"search_{k}: the landing point is {dd:0} m off, in clear sight {seen}"); if (fc) fc.enabled = true;
            }
            Done(0);
        }
        static string PathOf(Transform x) { string s = x.name; while (x.parent) { x = x.parent; s = x.name + "/" + s; } return s; }
        // a click on the virtual mouse (Input System), no OS input
        static IEnumerator Press(string key, System.Func<string> state)
        {
            if (!B.ButtonAt.TryGetValue(key, out var r)) { Say($"button {key}: not drawn"); yield break; } string was = state(); var p = r.center;
            yield return GateInput.ClickAt(new Vector2(p.x, B.ScreenH - p.y)); for (int i = 0; i < 4; i++) yield return null; string a = state(); Say($"button {key}: {was} -> {a}{(a == was ? "  NO CHANGE" : "")}");
        }
        static int Specks(Color32[] p) { int n = 0; for (int y = 410; y < 455; y++) for (int x = 588; x < 634; x++) if (p[(719 - y) * 1280 + x].r < 110) n++; return n; }
        // the stills for the director: the game's own day (13:00) and night, nothing set but the clock; what was set is written on each still
        static string warmNote = "warmth not held";
        static void Tag(string name, string what) { var cb = Object.FindAnyObjectByType<ColdBody>(); File.AppendAllText(dir + "labels.txt", $"{name}|{what}|Weather: {O.Snow.Weather.Kind} (the game's own), {O.Clock.Face}. Set by the test: the time; {warmNote}{(cb ? $" ({cb.Warmth:0})" : "")}\n"); }
        static IEnumerator RunReal()
        {
            bool only = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-wbOnly1000") >= 0; natural = true; File.WriteAllText(dir + "labels.txt", ""); float t = Time.time; T = null;
            while (Time.time - t < 300f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; var n = Object.FindAnyObjectByType<NightScene>(); if (T && T.Ready && O && O.Ready && n && n.Done && R && R.Built && R.CrashLaid) break; yield return null; }
            if (!R || !R.Built || !B) { Say("did not come up"); Done(2); yield break; }
            yield return Seconds(3f); var S = B.S; var sp = R.SpawnAt; var toEye = Flat(R.EyeAt - sp).normalized; var side = Vector3.Cross(Vector3.up, toEye); var fc = T.Camera; var cb = Object.FindAnyObjectByType<ColdBody>(); var ck = O.DaySettings.clock; float hour = 13f; var body = T.Player.transform;
            Vector3 land = sp; float best = 1e9f; for (int a = 0; a < 36; a++) for (float d = 90f; d <= 220f; d += 26f) { var p = Ground(sp + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * d); float s = T.Gen.SlopeDeg(p.x, p.z, 30f) + T.Gen.SlopeDeg(p.x, p.z, 8f); if (s < best && R.Sight(p + Vector3.up * 2f, R.EyeAt, out _)) { best = s; land = p; } }
            var spots = new List<(float d, Vector3 st, Vector3 ld)>(); var rnd = new System.Random(7); int far = 0;
            foreach (float d in new[] { 50f, 300f }) { bool ok = false; for (float m = 1f; m <= 1.21f && !ok; m += 0.1f) for (int a = 0; a < 48 && !ok; a++) { var p = Ground(land + Quaternion.Euler(0f, a * 7.5f, 0f) * side * d * m); if (T.Gen.SlopeDeg(p.x, p.z, 6f) < 14f && R.Sight(p + Vector3.up * 2.6f, land + Vector3.up, out _)) { spots.Add((d, p, land)); ok = true; } } if (!ok) Say($"{d:0} m: no clear line"); }
            for (int i = 0; i < 20000 && far < 14; i++)
            {
                var st = Ground(sp + Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f) * Vector3.forward * (100f + 900f * (float)rnd.NextDouble())); if (T.Gen.SlopeDeg(st.x, st.z, 6f) > 9f || T.Gen.SlopeDeg(st.x, st.z, 25f) > 9f) continue;
                var ld = Ground(st + Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f) * Vector3.forward * 1000f); if (T.Gen.SlopeDeg(ld.x, ld.z, 30f) > 25f) continue;
                if (R.Sight(st + Vector3.up * 2f, ld + Vector3.up, out _) && R.Sight(ld + Vector3.up * 2f, R.EyeAt, out _)) { spots.Add((1000f, st, ld)); far++; }
            }
            // seconds pass with the clock kept at the hour; he is only topped up when the cold would change the screen (and it is written on the still)
            bool keep = true; IEnumerator Pass(float sec) { float u = Time.time + sec; while (Time.time < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); if (keep && cb && (cb.Warmth < cb.Cold.shiverAt + 5f || cb.Health < 99.5f)) { cb.Warmth = 100f; cb.Health = 100f; warmNote = "warmth put back to 100 when low"; } yield return null; } }
            string Sky() => $"{O.Snow.Weather.Kind}, clear sky {O.Snow.Weather.ClearSky:0.00}, camera {Cam().clearFlags}, fog {RenderSettings.fogMode} {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, density {RenderSettings.fogDensity:0.000}, air {RenderSettings.fogColor}, sun {(RenderSettings.sun ? RenderSettings.sun.intensity : -1f):0.00}, wind {O.Snow.Weather.WindMs:0.0} m/s, fall {O.Snow.Weather.FallCmPerHour:0.00} cm/h, warmth {(cb ? cb.Warmth : -1f):0}, health {(cb ? cb.Health : -1f):0}";
            Vector3 cam = default, look = default, wide = default, feet = default;
            IEnumerator Stand() { O.Move.Place(land, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Pass(10f); feet = body.position; WatchBeamRig.Release(); S.onHim = true; cam = feet - side * 5f + Vector3.up * 2.6f; look = feet + side * 6f + Vector3.up * 1.2f; wide = feet - side * 20f + Vector3.up * 11f; }
            IEnumerator Shot(string name, string what, bool both) { yield return Pass(3f); if (fc) fc.enabled = false; Cam().transform.position = cam; yield return null; yield return null; Tag(name, what); var px = Grab(cam, look, name); if (both) { Tag(name + "_wide", what); Grab(wide, feet, name + "_wide"); } Say($"{name}: light {Vector3.Distance(B.LandAt, body.position):0.00} m from his feet, found {B.Found:0.00}, view x{B.DimNow:0.00}; ground by him {Patch(px, 0.56f, 0.66f, 0.22f, 0.34f):0}, far snow {Patch(px, 0.3f, 0.7f, 0.72f, 0.8f):0}, sky {Patch(px, 0.55f, 0.8f, 0.9f, 0.99f):0}"); if (fc) fc.enabled = true; }
            IEnumerator Colours(string k) { S.radiusM = 6f; foreach (BeamColour c in System.Enum.GetValues(typeof(BeamColour))) { S.pick = c; yield return Shot($"near_{k}_{c}", $"{c}, 6 m, he is in it", true); } S.pick = BeamColour.Yellow; }
            IEnumerator WarmPair(string k)
            {
                keep = false; warmNote = "warmth not held"; S.pick = BeamColour.Yellow; S.radiusM = 6f; yield return Shot($"warm_{k}_free", "his own warmth", false); Say($"   his own: {Sky()}"); float w = cb.Warmth, hl = cb.Health;
                cb.Warmth = 100f; cb.Health = 100f; cb.Hold = true; warmNote = "warmth HELD at 100"; yield return Shot($"warm_{k}_held", "warmth held at 100", false); cb.Hold = false; cb.Warmth = w; cb.Health = hl; warmNote = "warmth not held"; keep = true;
            }
            if (only) spots.RemoveAll(x => x.d < 900f);
            foreach (var k in only ? new[] { "day", "night" } : new[] { "day", "dusk", "night" })
            {
                hour = k == "day" ? 13f : k == "dusk" ? 19.6f : 0f; if (k != "night") yield return Stand();
                if (k == "dusk") yield return Pass(12f);
                if (k == "night") { keep = false; Time.timeScale = 4f; float w0 = Time.time; while (Time.time - w0 < 400f && !(O.Snow.Weather.Kind != WeatherKind.Clear && Time.time - w0 > 230f)) { if (cb.Health < 60f) { cb.Health = 60f; warmNote = "health kept from falling under 60"; } yield return Pass(0.5f); } Time.timeScale = 1f; yield return Pass(8f); if (Vector3.Distance(body.position, feet) > 3f) { Say("he moved in the wait (blown or woke elsewhere)"); yield return Stand(); } }
                Say($"--- {k}: {O.Clock.Face}, {Sky()}"); if (k == "dusk") { yield return Colours(k); Say($"   after: {Sky()}"); continue; }
                if (!only) { yield return WarmPair(k); if (k == "day") { foreach (float r in new[] { 3f, 6f, 12f }) { S.radiusM = r; yield return Shot($"r{r:00}_day", $"Yellow, radius {r:0} m", true); } S.radiusM = 6f; } yield return Colours(k); } S.onHim = false; bool got = false;
                foreach (var (d, st, ld) in spots)
                {
                    if (d > 900f && got) continue; var f2 = Flat(ld - st).normalized; O.Move.Place(st, Mathf.Atan2(f2.x, f2.z) * Mathf.Rad2Deg); yield return Pass(12f); var ft = body.position; if (Flat(ft - st).magnitude > 15f) { Say($"{d:0} m: he left this place: {Flat(ft - st).magnitude:0} m away, {ft.y - st.y:0.0} m in height, warmth {cb.Warmth:0}, dying {cb.Dying}"); continue; } if (d > 900f) got = true;
                    var at = ft - f2 * 5f + Vector3.up * 2.6f; var lk = ld + Vector3.up * (d * 0.06f); Say($"he stands {Vector3.Distance(ft, ld):0} m from the light: {Sky()}");
                    foreach (BeamColour c in System.Enum.GetValues(typeof(BeamColour))) { S.pick = c; Tag($"far{d:0000}_{k}_{c}_on", $"{c}, 6 m, from {d:0} m"); yield return Pair($"far{d:0000}_{k}_{c}", at, lk, () => { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); WatchBeamRig.Set(R.EyeAt, ld, S.radiusM * 2f, S.Colour, 1f); }, $"{k}, {c}"); }
                    S.pick = BeamColour.Yellow; WatchBeamRig.Release(); yield return Pass(0.5f);
                }
                yield return null;
            }
            // the dark flecks: the same view at night over snow he has not walked, then after he has walked it once
            if (!only)
            {
                keep = true; var l0 = land; land = Ground(land + toEye * 9f); yield return Stand(); yield return Shot("steps_before", "Yellow, 6 m, snow not walked yet", false); GateInput.Begin(); yield return null; yield return null; var fr = body.position; var walk = GateInput.WalkTo(fc, body, fr + side * 7f, 0.8f, 20f);
                while (walk.MoveNext()) { if (walk.Current is IEnumerator tail) { while (tail.MoveNext()) yield return null; continue; } yield return null; }
                GateInput.End(); Say($"he walked {Flat(body.position - fr).magnitude:0.0} m along the view line"); yield return Stand(); yield return Shot("steps_after", "Yellow, 6 m, after he walked straight ahead and was put back", false);
            }
            Done(0);
        }
        static IEnumerator RunCheck()
        {
            float t = Time.time; T = null;
            while (Time.time - t < 300f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; var n = Object.FindAnyObjectByType<NightScene>(); if (T && T.Ready && O && O.Ready && n && n.Done && R && R.Built && R.CrashLaid) break; yield return null; }
            if (!R || !R.Built || !B) { Say("did not come up"); Done(2); yield break; }
            yield return Seconds(3f); fog0 = T.FogMode; var S = B.S; var sp = R.SpawnAt; var toEye = Flat(R.EyeAt - sp).normalized; var side = Vector3.Cross(Vector3.up, toEye);
            Vector3 land = sp; float best = 1e9f; for (int a = 0; a < 36; a++) for (float d = 90f; d <= 220f; d += 26f) { var p = Ground(sp + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * d); float s = T.Gen.SlopeDeg(p.x, p.z, 30f) + T.Gen.SlopeDeg(p.x, p.z, 8f); if (s < best && R.Sight(p + Vector3.up * 2f, R.EyeAt, out _)) { best = s; land = p; } }
            O.Move.Place(land, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Seconds(10f); var body = T.Player.transform; GateInput.Begin(); yield return null; yield return null;
            // 2. the panel's buttons
            string St() => $"open {B.PanelOpen}, {S.pick}, on him {S.onHim}"; yield return Seconds(0.5f); yield return GateInput.Tap(UnityEngine.InputSystem.Key.Escape); Say($"after Esc the cursor is {Cursor.lockState}"); yield return Press("panel", St); yield return Seconds(0.3f);
            foreach (var k in new[] { "White", "Orange", "Blue", "Yellow", "onHim" }) yield return Press(k, St); yield return Seconds(0.3f); Say($"after the test button: the light is {Vector3.Distance(B.LandAt, body.position):0.00} m from his feet, search ribbon {(R.S.beamOn ? "SHOWN" : "away")}"); yield return Press("onHim", St); yield return Press("panel", St); GateInput.End();
            // the flecks: the order of the far run again (blizzard, the day walk, the night walk); stopped where they show, then each thing away in turn
            yield return Weather("nightblizzard"); yield return Seconds(8f); float nearLow = 0f; bool found = false;
            foreach (var k in new[] { "day", "night" })
            {
                O.Move.Place(land, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Seconds(10f); yield return Weather(k); WatchBeamRig.Release(); S.onHim = true; GateInput.Begin(); yield return null; yield return null; yield return Seconds(1f);
                var from = body.position; var walk = GateInput.WalkTo(T.Camera, body, from + side * 16f, 0.8f, 25f); int shot = 0;
                while (!found && walk.MoveNext())
                {
                    if (walk.Current is IEnumerator tail) { while (tail.MoveNext()) yield return null; continue; } yield return null; if (k != "night" || shot >= 14 || Flat(body.position - from).magnitude < 0.5f + shot) continue;
                    var c = Cam().transform; int n = Specks(Grab(c.position, c.position + c.forward * 10f, $"fleck_walk_{shot++}")); Say($"flecks, night, {Flat(body.position - from).magnitude:0.0} m: {n} dark pixels"); found = n > 25;
                }
                GateInput.End(); if (!found) { S.onHim = false; continue; }
                Time.timeScale = 0f; yield return null; yield return null; var ct = Cam().transform; Vector3 cp = ct.position, cl = cp + ct.forward * 10f; int n0 = Specks(Grab(cp, cl, "fleck_frozen")); Say($"frozen: {n0} dark pixels");
                float near0 = Cam().nearClipPlane; for (float d = 0.5f; d < 60f; d *= 1.15f) { Cam().nearClipPlane = d; if (Specks(Grab(cp, cl, "fleck_tmp")) < n0 / 4) { Say($"gone once nothing nearer than {d:0.0} m is drawn (he is {Vector3.Distance(cp, body.position + Vector3.up * 1.4f):0.0} m off)"); break; } nearLow = d; } Cam().nearClipPlane = near0;
                var hits = new List<(int, string)>(); int tried = 0;
                foreach (var r in Object.FindObjectsByType<Renderer>()) { if (!r.enabled || !r.gameObject.activeInHierarchy || r.transform.IsChildOf(B.transform)) continue; if (r.bounds.SqrDistance(cp) > 3600f) continue; tried++; r.enabled = false; int n = Specks(Grab(cp, cl, "fleck_tmp")); r.enabled = true; if (n < n0 * 0.8f) hits.Add((n, $"{PathOf(r.transform)} [{r.GetType().Name}, {(r.sharedMaterial ? r.sharedMaterial.name : "no material")}], size {r.bounds.size}, {Vector3.Distance(r.bounds.center, body.position):0.0} m from him")); }
                hits.Sort((x, y) => x.Item1.CompareTo(y.Item1)); Say($"{tried} drawn things within 60 m tried, {hits.Count} of them take flecks away:"); foreach (var h in hits.GetRange(0, Mathf.Min(8, hits.Count))) Say($"   {n0} -> {h.Item1}: {h.Item2}");
                if (hits.Count == 0) foreach (var m in Object.FindObjectsByType<MonoBehaviour>()) { if (!m || !m.isActiveAndEnabled || m == B || !(m.GetType().Namespace ?? "").StartsWith("GE.") || m is WatchBeamRig) continue; m.enabled = false; yield return null; yield return null; int n = Specks(Grab(cp, cl, "fleck_tmp")); if (m) m.enabled = true; yield return null; if (n < n0 * 0.8f) Say($"   script off, {n0} -> {n}: {m.GetType().FullName} on {PathOf(m.transform)}"); }
                WatchBeamRig.Hide = true; yield return null; yield return null; Grab(cp, cl, "fleck_nolight"); WatchBeamRig.Hide = false; Time.timeScale = 1f; File.Delete(dir + "fleck_tmp.png");
            }
            if (!found) Say("the flecks did not come this time"); S.onHim = false;
            WatchBeamRig.Set(R.EyeAt, land, 12f, S.Colour, 0f); yield return null; yield return null; Say($"let go: ribbon colour {R.S.beamColour} (asset {R.Defaults.beamColour}), end {R.S.beamEndWidthM:0} m, glow {R.S.beamLandGlow:0.00}, on {R.S.beamOn}"); Done(0);
        }
        static IEnumerator Run()
        {
            float t = Time.time; T = null;
            while (Time.time - t < 300f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; var n = Object.FindAnyObjectByType<NightScene>(); if (T && T.Ready && O && O.Ready && n && n.Done && R && R.Built && R.CrashLaid) break; yield return null; }
            if (!R || !R.Built || !B) { Say($"did not come up: watcher {(R ? "yes" : "no")}, light {(B ? "yes" : "no")}"); Done(2); yield break; }
            yield return Seconds(3f); fog0 = T.FogMode; var S = B.S; var sp = R.SpawnAt; var toEye = Flat(R.EyeAt - sp).normalized;
            Say($"seed {T.Seed}; eye {R.EyeAt.y - sp.y:0} m above the crash site, {Vector3.Distance(R.EyeAt, sp):0} m away; light {S.radiusM:0} m radius; {SystemInfo.graphicsDeviceName}");
            // a flat open place 90 to 220 m from the crash site, in the eye's sight
            Vector3 land = sp; float best = 1e9f; for (int a = 0; a < 36; a++) for (float d = 90f; d <= 220f; d += 26f) { var p = Ground(sp + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * d); float s = T.Gen.SlopeDeg(p.x, p.z, 30f) + T.Gen.SlopeDeg(p.x, p.z, 8f); if (s < best && R.Sight(p + Vector3.up * 2f, R.EyeAt, out _)) { best = s; land = p; } }
            Say($"the light lands {Flat(land - sp).magnitude:0} m from the crash site, slope sum {best:0} deg");
            System.Action aim = () => WatchBeamRig.Set(R.EyeAt, land, S.radiusM * 2f, S.Colour, 1f), aside = () => WatchBeamRig.Set(R.EyeAt, land + Vector3.Cross(Vector3.up, toEye) * 60f, S.radiusM * 2f, S.Colour, 1f);
            var kinds = new[] { "day", "fog", "night", "blizzard", "nightblizzard" };
            foreach (float d in new[] { 5f, 50f, 300f, 1000f })
            {   // he stands on flat ground that far from the light with a clear line to it; the camera is behind him, as in play
                var side = Vector3.Cross(Vector3.up, toEye); var tries = new List<Vector3>();
                if (d < 10f) tries.Add(land);
                else for (float m = 1f; m <= (d > 900f ? 1.31f : 1.21f); m += 0.1f) for (int a = 0; a < 48; a++) { var p = Ground(land + Quaternion.Euler(0f, a * 7.5f, 0f) * side * d * m); if (T.Gen.SlopeDeg(p.x, p.z, 6f) < (d > 900f ? 28f : 12f) && R.Sight(p + Vector3.up * 2.6f, land + Vector3.up * 1f, out _)) tries.Add(p); }
                Vector3 feet = sp; bool ok = false; int tried = 0;
                foreach (var p in tries) { if (tried++ >= 4) break; var to = d < 10f ? side : Flat(land - p); O.Move.Place(p, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); yield return Seconds(12f); feet = T.Player.transform.position; if (Flat(feet - p).magnitude < 15f) { ok = true; break; } }
                bool there = ok; if (!ok && tries.Count > 0) { feet = tries[0]; ok = true; Say($"{d:0} m: he did not stay at the {tried} places tried: the camera alone stands there"); }
                if (!ok) { Say($"--- {d:0} m: NO STILL: {tries.Count} flat places with a clear line, he did not stay at the {tried} tried"); continue; }
                var fwd = d < 10f ? side : Flat(land - feet).normalized; var cam = feet - fwd * 5f + Vector3.up * 2.6f; var look = d < 10f ? feet + Vector3.up * 1f : land + Vector3.up;
                Say($"--- {d:0} m: {(there ? "he stands" : "the place is")} {Flat(feet - land).magnitude:0} m from the middle of the light, the camera 5 m behind, 2.6 m up ({tries.Count} places had a clear line)");
                foreach (var k in kinds)
                {
                    yield return Weather(k); yield return Pair($"{d:0000}m_{k}", cam, look, aim, $"{d:0} m, {k}");
                    if (d < 10f && k == "fog") { warm = 25f; yield return Seconds(4f); yield return Pair("0005m_fog_freezing", cam, look, aim, "he is at 25 warmth: the cold takes the screen's colour"); warm = 100f; yield return Seconds(4f); }
                    if (d < 10f && (k == "fog" || k == "night")) yield return Pair($"0005m_{k}_outside", cam, look, aside, $"he stands outside the light, {k}");
                    if (d < 10f && (k == "fog" || k == "blizzard")) { yield return Cost("inside the light, " + k, 1920, 1080, cam, look, aim); yield return Cost("inside the light, " + k, 2560, 1440, cam, look, aim); }
                    if (d == 50f && k == "night") yield return Cost("from 50 m, night", 1920, 1080, cam, look, aim); if (d < 10f && k == "night") { yield return Cost("inside the light, night", 1920, 1080, cam, look, aim); yield return Cost("inside the light, night", 2560, 1440, cam, look, aim); }
                    if (d == 50f && k == "fog") yield return Cost("from 50 m, fog", 1920, 1080, cam, look, aim);
                }
            }
            // the known gap: no shadow yet. The wreck in the light, and the search beam's own landing (nobody calls Set)
            O.Move.Place(sp, 0f); yield return Seconds(12f); yield return Weather("fog"); var wc = Ground(sp + Vector3.Cross(Vector3.up, toEye) * 26f) + Vector3.up * 4f; System.Action wreck = () => WatchBeamRig.Set(R.EyeAt, sp, S.radiusM * 2f, S.Colour, 1f);
            yield return Pair("wreck_fog", wc, sp + Vector3.up * 2f, wreck, "the wreck in the light, day fog (no shadow behind it yet)"); yield return Weather("night"); yield return Pair("wreck_night", wc, sp + Vector3.up * 2f, wreck, "the wreck in the light, night");
            CrashWatchRig.HideBeam = false; WatchBeamRig.Release(); yield return Seconds(1f); float keep = R.S.beamLandGlow; Say($"following the search beam: lands {(R.BeamLands ? "yes" : "no")}, the light is {Vector3.Distance(B.LandAt, R.BeamLandAt):0.00} m from its landing point, strength {B.Strength:0.0}; old glow slider {keep:0.00}, ribbon end {R.S.beamEndWidthM:0} m (asset: {R.Defaults.beamLandGlow:0.00}, {R.Defaults.beamEndWidthM:0} m)");
            var e = sp + Vector3.up * 3f; if (T.Camera) T.Camera.enabled = false; yield return null; Grab(e, B.LandAt, "search_night_on"); Done(0);
        }
    }
}
