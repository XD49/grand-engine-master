using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.FireScene;
using GE.Survival.Fire;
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
            dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/watchbeam/")); Directory.CreateDirectory(dir); File.WriteAllText(dir + "facts.txt", "");
            CwTools.Prepare(); CrashWatchRig.ForceOn = true; WatchBeamRig.ForceOn = true; var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; // in memory only
            EditorSceneManager.OpenScene(ScenePath); running = true; jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code) { running = false; EditorApplication.update -= Step; LoopSceneTools.Land().seed = seedWas; CrashWatchRig.ForceOn = WatchBeamRig.ForceOn = false; WatchBeamRig.ProbeFog = null; Say("exit " + code); EditorApplication.Exit(code); }
        static void Step()
        {
            if (!running) return; if (EditorApplication.timeSinceStartup - t0 > 1200) { Say("TIMEOUT"); Done(2); return; } if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); } catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }
        static void Say(string s) { Debug.Log("WBPROBE " + s); File.AppendAllText(dir + "facts.txt", s + "\n"); }
        static IEnumerator Seconds(float s) { float u = Time.time + s; while (Time.time < u) yield return null; }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static Vector3 Ground(Vector3 p) { p.y = T.Gen.Height(p.x, p.z); return p; }
        static Camera Cam() => T.Camera ? T.Camera.Cam : Camera.main;
        static IEnumerator Weather(string kind)
        {
            var c = O.DaySettings.clock; T.SetFog(fog0); WatchBeamRig.ProbeFog = null; float h = kind.StartsWith("night") ? 0f : 13f; var wk = kind == "day" ? WeatherKind.Clear : kind.EndsWith("blizzard") ? WeatherKind.Blizzard : WeatherKind.Calm;
            float t = Time.time, hold = wk == WeatherKind.Blizzard ? 12f : 6f; O.Clock.Set(CrashWatchRig.HourToT(c, h));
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
            var fc = T.Camera; if (fc) fc.enabled = false; aim(); WatchBeamRig.Hide = false; yield return null; aim(); yield return null; var on = Grab(at, look, name + "_on");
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
        static IEnumerator Run()
        {
            float t = Time.time; T = null;
            while (Time.time - t < 300f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; var n = Object.FindAnyObjectByType<NightScene>(); if (T && T.Ready && O && O.Ready && n && n.Done && R && R.Built && R.CrashLaid) break; yield return null; }
            if (!R || !R.Built || !B) { Say($"did not come up: watcher {(R ? "yes" : "no")}, light {(B ? "yes" : "no")}"); Done(2); yield break; }
            yield return Seconds(3f); fog0 = T.FogMode; var S = B.S; var sp = R.SpawnAt; var toEye = Flat(R.EyeAt - sp).normalized;
            Say($"seed {T.Seed}; eye {R.EyeAt.y - sp.y:0} m above the crash site, {Vector3.Distance(R.EyeAt, sp):0} m away; light {S.widthM:0} m wide; {SystemInfo.graphicsDeviceName}");
            // a flat open place 90 to 220 m from the crash site, in the eye's sight
            Vector3 land = sp; float best = 1e9f; for (int a = 0; a < 36; a++) for (float d = 90f; d <= 220f; d += 26f) { var p = Ground(sp + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * d); float s = T.Gen.SlopeDeg(p.x, p.z, 30f) + T.Gen.SlopeDeg(p.x, p.z, 8f); if (s < best && R.Sight(p + Vector3.up * 2f, R.EyeAt, out _)) { best = s; land = p; } }
            Say($"the light lands {Flat(land - sp).magnitude:0} m from the crash site, slope sum {best:0} deg");
            System.Action aim = () => WatchBeamRig.Set(R.EyeAt, land, S.widthM, S.colour, 1f), aside = () => WatchBeamRig.Set(R.EyeAt, land + Vector3.Cross(Vector3.up, toEye) * 60f, S.widthM, S.colour, 1f);
            var kinds = new[] { "day", "fog", "night", "blizzard", "nightblizzard" };
            foreach (float d in new[] { 5f, 50f, 300f, 1000f })
            {   // he stands on flat ground that far from the light with a clear line to it; the camera is behind him, as in play
                var side = Vector3.Cross(Vector3.up, toEye); var tries = new List<Vector3>();
                if (d < 10f) tries.Add(land);
                else for (float m = 1f; m <= 1.21f; m += 0.1f) for (int a = 0; a < 48; a++) { var p = Ground(land + Quaternion.Euler(0f, a * 7.5f, 0f) * side * d * m); if (T.Gen.SlopeDeg(p.x, p.z, 6f) < 12f && R.Sight(p + Vector3.up * 2.6f, land + Vector3.up * 1f, out _)) tries.Add(p); }
                Vector3 feet = sp; bool ok = false; int tried = 0;
                foreach (var p in tries) { if (tried++ >= 4) break; var to = d < 10f ? side : Flat(land - p); O.Move.Place(p, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); yield return Seconds(12f); feet = T.Player.transform.position; if (Flat(feet - p).magnitude < 15f) { ok = true; break; } }
                if (!ok) { Say($"--- {d:0} m: NO STILL: {tries.Count} flat places with a clear line, he did not stay at the {tried} tried"); continue; }
                var fwd = d < 10f ? side : Flat(land - feet).normalized; var cam = feet - fwd * 5f + Vector3.up * 2.6f; var look = d < 10f ? feet + Vector3.up * 1f : land + Vector3.up;
                Say($"--- {d:0} m: he stands {Flat(feet - land).magnitude:0} m from the middle of the light, the camera 5 m behind him, 2.6 m up ({tries.Count} places had a clear line)");
                foreach (var k in kinds)
                {
                    yield return Weather(k); yield return Pair($"{d:0000}m_{k}", cam, look, aim, $"{d:0} m, {k}");
                    if (d < 10f && (k == "fog" || k == "night")) yield return Pair($"0005m_{k}_outside", cam, look, aside, $"he stands outside the light, {k}");
                    if (d < 10f && (k == "fog" || k == "blizzard")) { yield return Cost("inside the light, " + k, 1920, 1080, cam, look, aim); yield return Cost("inside the light, " + k, 2560, 1440, cam, look, aim); }
                    if (d == 50f && k == "fog") yield return Cost("from 50 m, fog", 1920, 1080, cam, look, aim);
                }
            }
            // the known gap: no shadow yet. The wreck in the light, and the search beam's own landing (nobody calls Set)
            O.Move.Place(sp, 0f); yield return Seconds(12f); yield return Weather("fog"); var wc = Ground(sp + Vector3.Cross(Vector3.up, toEye) * 26f) + Vector3.up * 4f; System.Action wreck = () => WatchBeamRig.Set(R.EyeAt, sp, S.widthM, S.colour, 1f);
            yield return Pair("wreck_fog", wc, sp + Vector3.up * 2f, wreck, "the wreck in the light, day fog (no shadow behind it yet)"); yield return Weather("night"); yield return Pair("wreck_night", wc, sp + Vector3.up * 2f, wreck, "the wreck in the light, night");
            WatchBeamRig.Release(); yield return Seconds(1f); float keep = R.S.beamLandGlow; Say($"following the search beam: lands {(R.BeamLands ? "yes" : "no")}, the light is {Vector3.Distance(B.LandAt, R.BeamLandAt):0.00} m from its landing point, strength {B.Strength:0.0}; old glow slider {keep:0.00}, ribbon end {R.S.beamEndWidthM:0} m (asset: {R.Defaults.beamLandGlow:0.00}, {R.Defaults.beamEndWidthM:0} m)");
            var e = sp + Vector3.up * 3f; if (T.Camera) T.Camera.enabled = false; yield return null; Grab(e, B.LandAt, "search_night_on"); Done(0);
        }
    }
}
