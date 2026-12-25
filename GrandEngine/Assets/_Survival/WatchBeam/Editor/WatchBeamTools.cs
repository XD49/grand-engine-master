using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.FireScene;
using GE.Survival.Fire;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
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
        const bool Full = false; // all of the older stills too
        const string AssetPath = "Assets/_Survival/WatchBeam/Resources/WatchBeam/WatchBeamSettings.asset", ScenePath = "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity";
        static WatchBeamSettings Prepare()
        {
            var s = AssetDatabase.LoadAssetAtPath<WatchBeamSettings>(AssetPath);
            if (!s) { s = ScriptableObject.CreateInstance<WatchBeamSettings>(); AssetDatabase.CreateAsset(s, AssetPath); AssetDatabase.SaveAssets(); } return s;
        }
        public static void PrepareAndQuit()
        {   // the import does not compile the passes for the card: do it here, so a broken one never reaches a window (it draws magenta)
            Prepare(); int bad = 0; foreach (var one in new[] { "WatchBeamLight" }) { var sh = Resources.Load<Shader>("WatchBeam/" + one); if (!sh) { Debug.LogError("Shader error: " + one + " is missing"); bad++; }
            else { var m = new Material(sh); for (int i = 0; i < sh.passCount; i++) ShaderUtil.CompilePass(m, i, true); foreach (var x in ShaderUtil.GetShaderMessages(sh)) if (x.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) { Debug.LogError($"Shader error in {one}: {x.message} line {x.line}"); bad++; } Debug.Log($"WATCHBEAM: {one}: {sh.passCount} shader passes compiled, {bad} errors"); } }
            EditorApplication.Exit(bad == 0 ? 0 : 3);
        }
        [MenuItem("GE/WatchBeam/Switch ON (the gaze lights the snow)")] static void On() => Switch(true);
        [MenuItem("GE/WatchBeam/Switch OFF (as before)")] static void Off() => Switch(false);
        static void Switch(bool on) { var s = Prepare(); s.on = on; EditorUtility.SetDirty(s); AssetDatabase.SaveAssets(); Debug.Log("WATCHBEAM: the switch is " + (on ? "ON" : "OFF")); }

        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static string dir; static int seedWas;
        static TerrainOne T; static OneRig O; static CrashWatchRig R; static WatchBeamRig B => WatchBeamRig.I;
        static bool raid; public static void RaidAndQuit() { raid = true; ProbeAndQuit(); } // the swarm in the light: cost, count, look
        static bool tracks; public static void TracksAndQuit() { raid = tracks = true; ProbeAndQuit(); } // what trodden snow costs every camera, and the moving shadows
        static bool live; public static void LiveAndQuit() { live = true; TracksAndQuit(); } // the frames while machines tread the snow, the sheets' memory, the shadow check put to the test
        static bool prints, saveOnly; public static void PrintsAndQuit() { prints = true; TracksAndQuit(); } public static void SaveAndQuit() { saveOnly = true; PrintsAndQuit(); } static bool load; public static void LoadAndQuit() { load = true; SaveAndQuit(); } static bool back; public static void BackAndQuit() { back = true; LoadAndQuit(); } static bool times; public static void LoadTimesAndQuit() { times = true; LoadAndQuit(); } /* only the loads: no raid, eight raids, sixteen; what is drawn in the loading frame and whether a piece in view ever comes late */ static bool split; public static void SplitAndQuit() { split = true; LoadAndQuit(); } // LOAD-1 and the split of a walking raid's frame // the footprints smoothed alone; save and load with joined snow; why a raid's frames slow down
        public static void ProbeAndQuit()
        {
            dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/watchbeam/")); Directory.CreateDirectory(dir); File.WriteAllText(dir + "facts.txt", "");
            CwTools.Prepare(); CrashWatchRig.ForceOn = true; WatchBeamRig.ForceOn = true; var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; // in memory only
            EditorSceneManager.OpenScene(ScenePath); running = true; jobs.Clear(); jobs.Push(RunLock()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code) { running = false; GateInput.End(); EditorApplication.update -= Step; LoopSceneTools.Land().seed = seedWas; CrashWatchRig.ForceOn = WatchBeamRig.ForceOn = false; WatchBeamRig.ProbeFog = null; CrashWatchRig.HideBeam = false; Say("exit " + code); EditorApplication.Exit(code); }
        static GE.Survival.Camp.PlayLog hush; static double beatAt, movedAt; static float beatT = -1f;
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.isPlaying && !hush) { hush = Object.FindAnyObjectByType<GE.Survival.Camp.PlayLog>(); if (hush) hush.enabled = false; } // else the game pauses itself when someone clicks another window
            double rt = EditorApplication.timeSinceStartup; if (EditorApplication.isPlaying && rt - beatAt > 20) // a frozen game clock says so and ends the run
            {
                beatAt = rt; if (Time.time != beatT || movedAt < t0) movedAt = rt; beatT = Time.time; Debug.Log($"WBBEAT real {rt - t0:0} s, game {Time.time:0.0} s, frame {Time.frameCount}, scale {Time.timeScale}, paused {EditorApplication.isPaused}, focused {Application.isFocused}, in background {Application.runInBackground}, jobs {jobs.Count}");
                if (rt - movedAt > 120) { Say("FROZEN: the game clock stood still for 120 s"); Done(4); return; }
            }
            if (EditorApplication.timeSinceStartup - t0 > (raid ? 3000 : 1200)) { Say("TIMEOUT"); Done(2); return; } if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            GateInput.Tick(); try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); } catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }
        static void Say(string s) { Debug.Log("WBPROBE " + s); File.AppendAllText(dir + "facts.txt", s + "\n"); }
        static IEnumerator Seconds(float s) { float u = Time.time + s; while (Time.time < u) yield return null; }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static Vector3 Ground(Vector3 p) { p.y = T.Gen.Height(p.x, p.z); return p; }
        static Camera Cam() => T.Camera ? T.Camera.Cam : Camera.main;
        static System.Action Machine; // a machine drawn as the swarm draws its own (instanced boxes), each time a still is taken
        static Color32[] Grab(Vector3 at, Vector3 look, string name)
        {
            const int W = 1280, H = 720; var cam = Cam(); cam.transform.position = at; cam.transform.LookAt(look); var rt = RenderTexture.GetTemporary(W, H, 24); var old = cam.targetTexture; // drawn in full range like the game's own view (an 8-bit target makes URP cut every light above 1), then stored
            var hd = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.DefaultHDR); cam.targetTexture = hd; Machine?.Invoke(); cam.Render(); Graphics.Blit(hd, rt); RenderTexture.ReleaseTemporary(hd); RenderTexture.active = rt;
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
        static IEnumerator Cost(string name, int w, int h, Vector3 at, Vector3 look, System.Action aim, int part = 6, bool pools = true)
        {
            var fc = T.Camera; if (fc) fc.enabled = false; aim(); yield return null; aim(); yield return null; WatchBeamRig.ProbePart = part; const int N = 20; var extra = new List<GameObject>();
            if (pools) foreach (var r in B.GetComponentsInChildren<MeshRenderer>()) for (int i = 0; i < N; i++) { var g = Object.Instantiate(r.gameObject, r.transform.position, r.transform.rotation); g.transform.localScale = r.transform.lossyScale; extra.Add(g); }
            var cam = Cam(); cam.transform.position = at; cam.transform.LookAt(look); var rt = RenderTexture.GetTemporary(w, h, 24); var old = cam.targetTexture; cam.targetTexture = rt; var tex = new Texture2D(1, 1, TextureFormat.RGB24, false);
            var ms = new[] { new List<double>(), new List<double>() };
            for (int i = 0; i < 90; i++) { int k = i & 1; yield return null; aim(); cam.transform.position = at; cam.transform.LookAt(look); foreach (var g in extra) g.SetActive(k == 1); WatchBeamRig.ProbeCopies = k == 1 ? N : 0; Machine?.Invoke(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); /* one swarm a frame, and the frame before is done */ var sw = System.Diagnostics.Stopwatch.StartNew(); cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = null; sw.Stop(); if (i >= 10) ms[k].Add(sw.Elapsed.TotalMilliseconds); foreach (var g in extra) g.SetActive(false); WatchBeamRig.ProbeCopies = 0; }
            WatchBeamRig.ProbeCopies = 0; WatchBeamRig.ProbePart = 6; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(tex); foreach (var g in extra) Object.DestroyImmediate(g); if (fc) fc.enabled = true; ms[0].Sort(); ms[1].Sort(); double a = ms[0][ms[0].Count / 2], b = ms[1][ms[1].Count / 2];
            Say($"COST {name} {w}x{h}: frame {a:0.00} ms with one light, {b:0.00} ms with {N} more -> {(b - a) / N:0.000} ms for one light (median of 40, wall clock with a GPU read-back; the shadow picture is in it)");
        }
        // a click on the virtual mouse (Input System), no OS input
        static IEnumerator Press(string key, System.Func<string> state)
        {
            if (!B.ButtonAt.TryGetValue(key, out var r)) { Say($"button {key}: not drawn"); yield break; } string was = state(); var p = r.center;
            yield return GateInput.ClickAt(new Vector2(p.x, B.ScreenH - p.y)); for (int i = 0; i < 4; i++) yield return null; string a = state(); Say($"button {key}: {was} -> {a}{(a == was ? "  NO CHANGE" : "")}");
        }
        static float Patch(Color32[] p, float x0, float x1, float y0, float y1) { double s = 0; int n = 0; for (int y = (int)(y0 * 720); y < (int)(y1 * 720); y++) for (int x = (int)(x0 * 1280); x < (int)(x1 * 1280); x++) { var c = p[y * 1280 + x]; s += 0.2126 * c.r + 0.7152 * c.g + 0.0722 * c.b; n++; } return (float)(s / n); }
        static string forced = ""; static string warmNote = "";
        // what the still shows | what the test set, written on it (sheet2.ps1 draws both)
        static void Tag(string name, string what) { var cb = Object.FindAnyObjectByType<ColdBody>(); File.AppendAllText(dir + "labels.txt", $"{name}|{what}|Weather: {O.Snow.Weather.Kind} (the game's own), {O.Clock.Face}. Set by the test: {forced}{warmNote}{(cb ? $" (warmth {cb.Warmth:0}, health {cb.Health:0})" : "")}\n"); }
        static int Differ(Color32[] a, Color32[] b, out int most) { int n = 0; most = 0; for (int i = 0; i < a.Length; i++) { int d = Mathf.Max(Mathf.Abs(a[i].r - b[i].r), Mathf.Max(Mathf.Abs(a[i].g - b[i].g), Mathf.Abs(a[i].b - b[i].b))); if (d > 0) n++; if (d > most) most = d; } return n; }
        const string Source = "CrashWatchSettings.asset (blob 64567ed5) with its code defaults: end width 160 m, landing glow 1, white 0.86 / 0.93 / 1";
        // CrashWatch's Play copy against the asset, every setting
        static void Values(string when)
        {
            var a = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); int n = 0, bad = 0;
            foreach (var f in typeof(CrashWatchSettings).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)) { n++; object x = f.GetValue(a), y = f.GetValue(R.S); bool same = f.FieldType.IsValueType || f.FieldType == typeof(string) || x == null || y == null ? Equals(x, y) : f.FieldType.IsSubclassOf(typeof(Object)) ? Equals(x, y) : EditorJsonUtility.ToJson(new Box { o = x }) == EditorJsonUtility.ToJson(new Box { o = y }); if (!same) { bad++; Say($"   DIFFERS {f.Name}: asset {x}, Play copy {y}"); } }
            Say($"SETTINGS {when}: {n} CrashWatch settings compared with the asset, {bad} differ; beamOn {R.S.beamOn} (asset {a.beamOn}), beamColour {R.S.beamColour} (asset {a.beamColour}), end width {R.S.beamEndWidthM} (asset {a.beamEndWidthM}), landing glow {R.S.beamLandGlow} (asset {a.beamLandGlow})");
        }
        [System.Serializable] sealed class Box { [SerializeReference] public object o; }
        // the SAME frame drawn three times: with WatchBeam in the scene, once more (what the drawing itself varies), and with WatchBeam away
        static void Same(string name, string what, Vector3 at, Vector3 look)
        {
            Tag(name + "_with", what + ", WatchBeam in the scene"); Tag(name + "_without", what + ", WatchBeam away, same frame. Approved look: CrashWatchSettings 64567ed5 (160 m, glow 1, white)");
            var a = Grab(at, look, name + "_with"); var a2 = Grab(at, look, name + "_again"); B.gameObject.SetActive(false); var b = Grab(at, look, name + "_without"); B.gameObject.SetActive(true); if (B.Pictured) Say("   FAULT: a shadow picture is held while it searches"); CrashWatchRig.HideBeam = true; var c = Grab(at, look, name + "_noribbon"); CrashWatchRig.HideBeam = false;
            int n1 = Differ(a, a2, out int m1), n2 = Differ(a, b, out int m2), n3 = Differ(a, c, out int m3); int drawn = 0; foreach (var r in B.GetComponentsInChildren<MeshRenderer>()) if (r.enabled) drawn++;
            Say($"SAME {name} ({O.Clock.Face}, {O.Snow.Weather.Kind}): with against without: {n2} of {a.Length} pixels differ, most {m2}/255; with against with (control): {n1}, most {m1}; the search ribbon itself is {n3} pixels here, most {m3}; WatchBeam draws {drawn} parts, view x{B.DimNow:0.000}, lock {B.Lock:0.00}, beam lands {R.BeamLands} {Vector3.Distance(at, R.BeamLandAt):0} m off");
        }
        static IEnumerator RunLock()
        {
            GE.Survival.Core.OldHud.ShowTests = true; // its buttons are drawn; Play clears the switch
            forced = "time, camera, place; "; File.WriteAllText(dir + "labels.txt", ""); float t = Time.time; T = null; CrashWatchRig.HideBeam = false;
            while (Time.time - t < 300f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; var n = Object.FindAnyObjectByType<NightScene>(); if (T && T.Ready && O && O.Ready && n && n.Done && R && R.Built && R.CrashLaid) break; yield return null; }
            if (!R || !R.Built || !B) { Say("did not come up"); Done(2); yield break; }
            Say("the approved search look: " + Source); yield return Seconds(3f); var S = B.S; var sp = R.SpawnAt; var toEye = Flat(R.EyeAt - sp).normalized; var side = Vector3.Cross(Vector3.up, toEye); var fc = T.Camera; var cb = Object.FindAnyObjectByType<ColdBody>(); var ck = O.DaySettings.clock; float hour = 13f; var body = T.Player.transform;
            Vector3 land = sp; float best = 1e9f; for (int a = 0; a < 36; a++) for (float d = 90f; d <= 220f; d += 26f) { var p = Ground(sp + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * d); float s = T.Gen.SlopeDeg(p.x, p.z, 30f) + T.Gen.SlopeDeg(p.x, p.z, 8f); if (s < best && R.Sight(p + Vector3.up * 2f, R.EyeAt, out _)) { best = s; land = p; } }
            var spots = new List<(float d, Vector3 st, Vector3 ld)>(); var rnd = new System.Random(7); int far = 0;
            foreach (float d in new[] { 50f, 300f }) { bool ok = false; for (float m = 1f; m <= 1.21f && !ok; m += 0.1f) for (int a = 0; a < 48 && !ok; a++) { var p = Ground(land + Quaternion.Euler(0f, a * 7.5f, 0f) * side * d * m); if (T.Gen.SlopeDeg(p.x, p.z, 6f) < 14f && R.Sight(p + Vector3.up * 2.6f, land + Vector3.up, out _)) { spots.Add((d, p, land)); ok = true; } } if (!ok) Say($"{d:0} m: no clear line"); }
            for (int i = 0; i < 20000 && far < 14; i++)
            {
                var st = Ground(sp + Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f) * Vector3.forward * (100f + 900f * (float)rnd.NextDouble())); if (T.Gen.SlopeDeg(st.x, st.z, 6f) > 9f || T.Gen.SlopeDeg(st.x, st.z, 25f) > 9f) continue;
                var ld = Ground(st + Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f) * Vector3.forward * 1000f); if (T.Gen.SlopeDeg(ld.x, ld.z, 30f) > 25f) continue;
                if (R.Sight(st + Vector3.up * 2f, ld + Vector3.up, out _) && R.Sight(ld + Vector3.up * 2f, R.EyeAt, out _)) { spots.Add((1000f, st, ld)); far++; }
            }
            spots.Sort((x, y) => y.d.CompareTo(x.d)); // the far one first: nothing has moved him yet
            // seconds pass with the clock kept at the hour; he is topped up only when the cold would change the screen or kill him (then it is written on the still)
            IEnumerator Pass(float sec) { float u = Time.time + sec; while (Time.time < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); if (cb && (cb.Warmth < cb.Cold.shiverAt + 5f || cb.Health < 99.5f)) { cb.Warmth = 100f; cb.Health = 100f; warmNote = "warmth and health topped up"; } yield return null; } }
            string Sky() => $"{O.Snow.Weather.Kind}, fog {RenderSettings.fogMode} density {RenderSettings.fogDensity:0.000}, wind {O.Snow.Weather.WindMs:0.0} m/s, fall {O.Snow.Weather.FallCmPerHour:0.00} cm/h, sun {(RenderSettings.sun ? RenderSettings.sun.intensity : -1f):0.00}, warmth {(cb ? cb.Warmth : -1f):0}, health {(cb ? cb.Health : -1f):0}";
            Vector3 cam = default, look = default, wide = default, feet = default;
            // Set(): the search dims and draws nothing wherever he stands; the lock dims; a roof stops the dimming; a wall puts the light out
            IEnumerator Rules()
            {
                string St() => $"strength {B.Strength:0.00}, parts drawn {Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Count(m => m.enabled && m.name.StartsWith("watch beam"))}, view x{B.DimNow:0.00}, blocked {B.Blocked}, roof {B.UnderRoof}, ribbon {R.S.beamColour}";
                IEnumerator Try(string n, float w, bool f, float s) { float t = Time.time + s; while (Time.time < t) { WatchBeamRig.Set(R.EyeAt, body.position, w, S.white, 1f, f); yield return null; } Say($"RULE {n}: {St()}"); }
                GameObject Slab(Vector3 at, Vector3 size, Vector3 fwd) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "probe slab"; g.transform.SetPositionAndRotation(at, Quaternion.LookRotation(fwd)); g.transform.localScale = size; return g; }
                yield return Try("searching, he stands inside a 160 m light", 160f, false, 3f); yield return Try("found, open sky", 12f, true, 3f); var to = Flat(R.EyeAt - body.position).normalized;
                var roof = Slab(body.position + Vector3.up * 3.2f - to * 0.8f, new Vector3(3f, 0.2f, 3f), to); yield return Try("found, a slab roof over him", 12f, true, 4f); Object.Destroy(roof); yield return Try("roof taken away", 12f, true, 3f);
                var wall = Slab(body.position + to * 2f + Vector3.up * 2f, new Vector3(6f, 6f, 0.3f), to); yield return Try("found, a wall between him and the eye", 12f, true, 4f); Object.Destroy(wall); yield return Try("wall taken away", 12f, true, 3f);
                yield return Try("found ends (fades)", 12f, false, 4f); WatchBeamRig.Release(); yield return Pass(1f); Values("day, after Set() and Release()");
            }
            // how bright the things in the pool are: three strengths on one framing, with a crate and a tree of the game's own put in the pool
            IEnumerator Strengths(string k)
            {
                var fwd = side; var rt = Vector3.Cross(Vector3.up, side).normalized; float Top(Vector3 p) => Physics.Raycast(p + Vector3.up * 6f, Vector3.down, out var h, 12f, ~0, QueryTriggerInteraction.Ignore) ? h.point.y : body.position.y;
                var made = new List<GameObject>(); Vector3 cp = body.position + fwd * 1.2f + rt * 1.9f, tp = body.position + fwd * 2.2f - rt * 2.4f; cp.y = Top(cp); tp.y = Top(tp); string props = "";
                var src = Resources.Load<GameObject>("Props/SupplyCrateA/SupplyCrateA"); if (src) { var g = Object.Instantiate(src, cp, Quaternion.Euler(0f, 25f, 0f)); var bb = new Bounds(cp, Vector3.zero); foreach (var r in g.GetComponentsInChildren<Renderer>()) bb.Encapsulate(r.bounds); g.transform.localScale *= 0.9f / Mathf.Max(0.05f, bb.size.y); made.Add(g); bb = new Bounds(cp, Vector3.zero); foreach (var r in g.GetComponentsInChildren<Renderer>()) { bb.Encapsulate(r.bounds); props += r.sharedMaterial ? r.sharedMaterial.shader.name + " " : "no material "; } g.transform.position += Vector3.up * (cp.y - bb.min.y - 0.05f); }
                var tree = Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).FirstOrDefault(m => m.sharedMesh && m.sharedMesh.name == "tree cone"); if (tree) { var g = Object.Instantiate(tree.gameObject, tp - Vector3.up * 0.2f, Quaternion.identity); made.Add(g); }
                foreach (var g in made) foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false; Say($"STRENGTH {k}: crate {(bool)src} ({props.Trim()}), tree {(bool)tree}"); yield return Pass(1f);
                float L(Color32[] px, Vector3 p, int half) { var ct = Cam().transform; var v = Quaternion.Inverse(ct.rotation) * (p - ct.position); float f = 360f / Mathf.Tan(Cam().fieldOfView * 0.5f * Mathf.Deg2Rad); int x = (int)(640f + v.x / v.z * f), y = (int)(360f + v.y / v.z * f); double s = 0; int n = 0; for (int j = y - half; j <= y + half; j++) for (int i = x - half; i <= x + half; i++) if (i >= 0 && j >= 0 && i < 1280 && j < 720) { var c = px[j * 1280 + i]; s += 0.2126 * c.r + 0.7152 * c.g + 0.0722 * c.b; n++; } return n > 0 ? (float)(s / n) : -1f; }
                float l0 = S.litInside, d0 = S.foundDim; string keep = forced; void One(string n, string what) { forced = keep; Tag(n, what); var px = Grab(cam, look, n); Vector3 b0 = body.position, sn = b0 + fwd * 1f - rt * 0.9f, ou = b0 + fwd * 14f - rt * 2f; sn.y = Top(sn); ou.y = Top(ou); int full = px.Count(c => c.r > 250 && c.g > 250 && c.b > 250);
                    Say($"BRIGHT {n}: him {L(px, b0 + Vector3.up * 1.25f, 9):0}, crate {L(px, cp + Vector3.up * 0.45f, 9):0}, tree {L(px, tp + Vector3.up * 1.4f, 4):0}, snow in the pool {L(px, sn, 8):0}, snow outside {L(px, ou, 8):0} of 255; view x{B.DimNow:0.00}; burnt out {100f * full / px.Length:0.0}%"); forced = keep; }
                // the machine: a body and four bent legs, instanced
                Vector3 mp = body.position + fwd * 2.6f + rt * 3.6f; mp.y = Top(mp); var cubeGo = GameObject.CreatePrimitive(PrimitiveType.Cube); var cube = cubeGo.GetComponent<MeshFilter>().sharedMesh; Object.DestroyImmediate(cubeGo); var mm = new Material(Shader.Find("Universal Render Pipeline/Lit")) { enableInstancing = true }; mm.SetColor("_BaseColor", new Color(0.16f, 0.16f, 0.17f)); var ms = new List<Matrix4x4>(); var my = Quaternion.LookRotation(-fwd + rt * 0.4f);
                ms.Add(Matrix4x4.TRS(mp + Vector3.up * 0.75f, my, new Vector3(0.7f, 0.4f, 1.1f))); for (int l = 0; l < 4; l++) { float sx = l % 2 == 0 ? -1f : 1f, sz = l < 2 ? 1f : -1f; Vector3 h = mp + my * new Vector3(sx * 0.35f, 0.65f, sz * 0.4f), ft = mp + my * new Vector3(sx * 0.75f, 0f, sz * 0.6f), kn = (h + ft) * 0.5f + my * new Vector3(sx * 0.2f, 0.25f, 0f); foreach (var (a, z) in new[] { (h, kn), (kn, ft) }) ms.Add(Matrix4x4.TRS((a + z) * 0.5f, Quaternion.LookRotation(z - a), new Vector3(0.07f, 0.07f, (z - a).magnitude))); }
                var rp = new RenderParams(mm) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On, receiveShadows = true, worldBounds = new Bounds(mp, Vector3.one * 8f) }; Machine = () => Graphics.RenderMeshInstanced(rp, cube, 0, ms);
                // both sides of him, and his shadow against the snow by it: the points are found from the light's own direction
                void Sides(string n, string what, Vector3 at, Vector3 lk) { forced = keep; Tag(n, what); var px = Grab(at, lk, n); Vector3 b0 = body.position, d = B.Rays, f = Flat(d).normalized; Vector3 On(float m, float s) { var p = b0 + f * m + Vector3.Cross(Vector3.up, f) * s; p.y = Top(p); return p; } float half = 1.1f * new Vector2(d.x, d.z).magnitude / Mathf.Max(0.05f, -d.y); var c = Vector3.up * 1.25f;
                    Say($"SIDES {n}: light comes down at {Mathf.Asin(-d.y) * Mathf.Rad2Deg:0.0} deg; his lit side {L(px, b0 + c - f * 0.14f, 2):0}, dark side {L(px, b0 + c + f * 0.14f, 2):0}; his shadow {L(px, On(Mathf.Min(half, 4.5f), 0f), 3):0}, snow 0.8 m beside it {L(px, On(Mathf.Min(half, 4.5f), 0.8f), 3):0} / {L(px, On(Mathf.Min(half, 4.5f), -0.8f), 3):0}; snow outside {L(px, b0 + (lk - at).normalized * 1f + Flat(lk - at).normalized * 14f, 6):0} of 255; view x{B.DimNow:0.00}"); }
                keep = forced + "crate, tree and machine put there; "; S.onHim = false; yield return Pass(4f); One($"cast_{k}_0", "No lock light"); Sides($"side_{k}_0", "From the side, no lock light", body.position + fwd * 5.5f + rt * 1.6f + Vector3.up * 1.7f, body.position + rt * 1.3f + Vector3.up * 0.6f); S.onHim = true; yield return Pass(4f);
                foreach (var (n, v) in new[] { ("1", 2.5f), ("2", 4f) }) { S.litInside = v; yield return Pass(0.5f); One($"cast_{k}_{n}", $"New: strength {v}, world x{B.DimNow:0.00}"); Sides($"side_{k}_{n}", $"From the side, strength {v}", body.position + fwd * 5.5f + rt * 1.6f + Vector3.up * 1.7f, body.position + rt * 1.3f + Vector3.up * 0.6f); }
                Sides($"back_{k}", "Looking toward the Watcher, strength 4", body.position + rt * 7f + fwd * 1.5f + Vector3.up * 2.4f, body.position + Vector3.up * 0.7f);
                ScreenCapture.CaptureScreenshot(dir + $"screen_{k}.png"); for (int f = 0; f < 5; f++) yield return null;
                if (k == "day") { S.foundDim = 0.65f; yield return Pass(0.5f); One("cast_day_3", "Strength 4, world dimmed more: x0.35"); S.foundDim = 0f; yield return Pass(0.5f); One("cast_day_4", "Strength 4, world NOT dimmed"); S.foundDim = d0; }
                S.litInside = 4f; yield return Pass(0.5f); { yield return Cost($"lock light with shadows, crate, tree, machine, {k}", 1920, 1080, cam, look, () => { }); yield return Cost($"lock light with shadows, crate, tree, machine, {k}", 2560, 1440, cam, look, () => { }); if (fc) fc.enabled = false; }
                // the Watcher low on the horizon: the lowest free line to an eye 2 km off, across the view as before
                { float le = 99f; Vector3 lowEye = default; for (float e = 6f; e < 24f && le > 90f; e += 1f) foreach (float off in new[] { 0f, 15f, -15f, 30f, -30f, 45f, -45f, 180f, 165f, 195f, 150f, 210f }) { var f = Quaternion.Euler(0f, off, 0f) * -rt; var p = body.position + f * 2000f + Vector3.up * 2000f * Mathf.Tan(e * Mathf.Deg2Rad); if (R.Sight(body.position + Vector3.up * 1.7f, p, out _)) { le = e; lowEye = p; break; } }
                  S.onHim = false; yield return Pass(1.5f); float u = Time.time + 3f; while (Time.time < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); WatchBeamRig.Set(lowEye, body.position, S.radiusM * 2f, S.white, 1f, true); yield return null; }
                  var fl = Flat(body.position - lowEye).normalized; var ac = Vector3.Cross(Vector3.up, fl); Say($"low Watcher: {le:0} deg above the horizon, blocked {B.Blocked}"); keep += "the Watcher's eye put low; "; Sides($"low_{k}", $"The Watcher low: {le:0} deg, strength 4", body.position - ac * 8f + fl * 2.5f + Vector3.up * 2.6f, body.position + fl * 3f + Vector3.up * 0.3f); WatchBeamRig.Release(); yield return Pass(0.5f); Say($"after release: picture held {B.Pictured}"); }
                Machine = null; Object.Destroy(mm);
                S.litInside = l0; foreach (var g in made) Object.Destroy(g);
            }
            // ---- the game's own swarm (SwarmRig + SwarmLife, drawn by its own Draw) round him while he is locked on ----
            IEnumerator Raid(string k)
            {
                var go = new GameObject("probe swarm"); var rig = go.AddComponent<SwarmRig>(); go.AddComponent<SwarmLife>(); rig.SetSite(body.position); rig.FollowPlayer = true; if (cb) cb.Hold = true; string keep = forced; forced += "swarm sent at him, he cannot be hurt, lock pressed; ";
                for (int i = 0; i < 200 && (rig.Host == null || !rig.Host.Ready); i++) yield return null; Say($"RAID {k}: ground from {rig.Host?.GetType().Name}, size x{rig.SizeK}"); if (rig.Host == null) yield break;
                var draw = typeof(SwarmRig).GetMethod("Draw", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); Machine = () => draw.Invoke(rig, null); // a still is taken outside the game's own frame: its draw calls are put again
                float Off(Vector3 p) { var q = p - B.LandAt; q -= B.Rays * Vector3.Dot(q, B.Rays); return q.magnitude; }
                (int pool, int box) In() { int a = 0, b = 0; for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i)) { if (Flat(rig.Pos[i] - B.LandAt).magnitude < 6f) a++; if (Off(rig.Pos[i] + Vector3.up * 0.8f) < 8f) b++; } return (a, b); }
                IEnumerator Send(int n, float from, float sec)
                {   // as the sleeper sends a wave: groups of six at most, clumps and lines, from four sides
                    rig.Frozen = false; rig.Clear(); int left = n, gi = 0; while (left > 0) { int m = Mathf.Min(6, left); left -= m; float a = 30f + gi * 90f + (gi / 4) * 23f, r = from + (gi / 4) * 4f; var p = Ground(body.position + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r); rig.SpawnGroup(p, body.position - p, m, gi % 3 == 0 ? SwarmRig.Shape.Line : SwarmRig.Shape.Clump); gi++; }
                    Time.timeScale = 3f; yield return Pass(sec); Time.timeScale = 1f; yield return Pass(1f);
                }
                // real frames of the running game, the view drawn at this size
                IEnumerator Frames(string n, int w, int h, float sec)
                {
                    var c = Cam(); c.transform.position = cam; c.transform.LookAt(look); var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.DefaultHDR); var old = c.targetTexture; c.targetTexture = rt; yield return Pass(0.5f); var fts = new[] { new List<float>(), new List<float>() }; float upd = 0f; int turn = 0, tf = 0, f0 = Time.frameCount; float u = Time.unscaledTime + sec;
                    while (Time.unscaledTime < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); if (Time.frameCount != f0) { f0 = Time.frameCount; if (++tf > 8) { fts[turn].Add(Time.unscaledDeltaTime * 1000f); upd += rig.UpdateMs; } if (tf >= 28) { tf = 0; turn ^= 1; WatchBeamRig.Hide = turn == 1; } } yield return null; } WatchBeamRig.Hide = false;
                    c.targetTexture = old; RenderTexture.ReleaseTemporary(rt); string L1(List<float> ft) { ft.Sort(); float P(float q) => ft[Mathf.Clamp((int)(ft.Count * q), 0, ft.Count - 1)]; return $"middle {P(0.5f):0.0} ms, average {ft.Average():0.0}, 95% {P(0.95f):0.0}, 99% {P(0.99f):0.0}"; } Say($"FRAME {k} {n} {w}x{h}: light ON {L1(fts[0])} | light OFF {L1(fts[1])} ({fts[0].Count}+{fts[1].Count} frames by turns of 20; swarm's own CPU {upd / Mathf.Max(1, fts[0].Count + fts[1].Count):0.00} ms)");
                }
                IEnumerator Verts(string n)
                {
                    var rec = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "Vertices Count"); var dc = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "Draw Calls Count"); double[] v = new double[2], d = new double[2];
                    for (int m = 0; m < 2; m++) { WatchBeamRig.ProbeCopies = m * 10; WatchBeamRig.ProbePart = 2; yield return Pass(0.3f); int c = 0, f0 = Time.frameCount; while (c < 20) { if (Time.frameCount != f0) { f0 = Time.frameCount; v[m] += rec.LastValue; d[m] += dc.LastValue; c++; } yield return null; } }
                    WatchBeamRig.ProbeCopies = 0; WatchBeamRig.ProbePart = 6; rec.Dispose(); dc.Dispose(); Say($"PICTURE {k} {n}: one shadow picture draws {(v[1] - v[0]) / 200:0} vertices in {(d[1] - d[0]) / 200:0.0} draw calls");
                }
                var pr = O.Move.Prints; string J() { var j = pr.JoinState; return $"{pr.Tiles} trodden pieces, {j.joined} in {j.sheets} sheets, {j.loose} by themselves"; }
                // moving: 48 frames in a row, 1/30 s apart, each drawn four times in the same moment: as it is, with nothing throwing a shadow, with no
                // light, and with ONE machine taken away. Two readings of how much of the light a shadow takes: BESIDE = against lit snow as far from the
                // pool's middle and in no shadow, and the unlit snow outside; SAME PLACE = the same pixels without the shadows and without the light
                IEnumerator Moving()
                {
                    const int Sends = 3; float dt0 = Time.captureDeltaTime; Time.captureDeltaTime = 1f / 30f; var top = body.position + Vector3.up * 14f - side * 2f; const int F = 48 * Sends; float reach = new Vector3(rig.BodyM.x, rig.BodyM.y, rig.BodyM.z).magnitude * 0.5f + 0.15f; int covered = 0; int seen = 0, noRef = 0, faint = 0, faint2 = 0, tries = 0, caughtB = 0, caughtS = 0, triesB = 0, falseB = 0, falseS = 0; var last = new Dictionary<int, (int fr, float b, float s, string how)>(); var jumps = new List<string>();
                    var beside = new List<float>(); var same = new List<float>(); var bare = new List<float>(); int lostB = 0, lostS = 0, jumpB = 0, jumpS = 0, bareLost = 0;
                    bool Hits(Vector3 from, out Vector3 at) { at = from; for (float t = 0.2f; t < 12f; t += 0.05f) { at = from + B.Rays * t; if (rig.Host.Ground.SurfaceHeight(at.x, at.z) >= at.y) return true; } return false; }
                    for (int fr = 0; fr < F; fr++)
                    {
                        if (fr % 48 == 0) { Time.captureDeltaTime = dt0; rig.Clear(); yield return Send(6, 22f, 12f + fr / 48); rig.Frozen = false; Time.captureDeltaTime = 1f / 30f; last.Clear(); }
                        // the game runs one frame, then one more in which the swarm neither moves nor draws itself: what is drawn below is all there is of it
                        IEnumerator Next() { int f0 = Time.frameCount; while (Time.frameCount == f0) yield return null; } yield return Next(); rig.enabled = false; yield return Next(); string n = $"move_{k}_{fr:00}"; var mid = Flat(B.LandAt); var mats = B.GetComponentsInChildren<MeshRenderer>().Select(x => x.sharedMaterial).ToArray();
                        var feet2 = new List<(Vector3 a, Vector3 b)>(); for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i)) { var c = rig.Pos[i] + Vector3.up * (rig.BellyM + rig.BodyM.z * 0.5f); if (Hits(c, out var g)) feet2.Add((Flat(rig.Pos[i]), Flat(rig.Pos[i]) + Flat(g - rig.Pos[i]) * 1.5f)); } { if (Hits(body.position + Vector3.up * 1.7f, out var g)) feet2.Add((Flat(body.position), Flat(g))); }
                        bool Free(Vector3 p) { p = Flat(p); foreach (var (a, b) in feet2) { var d = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, d) / Mathf.Max(0.01f, d.sqrMagnitude)); if ((a + d * t - p).magnitude < 1.1f) return false; } return true; }
                        var them = new List<(int i, Vector3 g)>();
                        for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i))
                        {
                            var c = rig.Pos[i] + Vector3.up * (rig.BellyM + rig.BodyM.z * 0.5f); if (!Hits(c, out var g0) || Flat(g0 - B.LandAt).magnitude > 4f || Flat(g0 - rig.Pos[i]).magnitude < 0.9f) continue; bool clear = true; for (int j = 0; j < rig.Count; j++) if (rig.IsAlive(j) && Flat(rig.Pos[j] - g0).magnitude < 0.9f) clear = false; if (Flat(body.position - g0).magnitude < 0.7f) clear = false; if (clear) them.Add((i, g0));
                        }
                        // the one taken away is drawn first: what is drawn later in this moment may not lend it its shadow
                        int gone = them.Count > 0 ? them[fr % them.Count].i : -1; Color32[] pGone = null; if (gone >= 0) { var keepP = rig.Pos[gone]; rig.Pos[gone] = keepP + Vector3.down * 400f; if (fr % 12 == 0) Tag(n + "_gone", $"PROOF, frame {fr}: one machine and its shadow taken away on purpose"); pGone = Grab(top, body.position, n + "_gone"); rig.Pos[gone] = keepP; }
                        if (fr % 8 == 0) Tag(n, $"Moving, frame {fr} (1/15 s each)"); var px = Grab(top, body.position, n); WatchBeamRig.ProbeNoCast = true; if (fr % 12 == 0) Tag(n + "_none", $"PROOF, frame {fr}: every shadow taken away on purpose"); var pNone = Grab(top, body.position, n + "_none"); WatchBeamRig.ProbeNoCast = false;
                        foreach (var m in mats) { var c = m.GetVector("_WbCol"); m.SetVector("_WbCol", new Vector4(c.x, c.y, c.z, 0f)); } var pOff = Grab(top, body.position, n + "_off"); rig.enabled = true; // put back by the light itself in its next frame
                        var ct = Quaternion.Inverse(Cam().transform.rotation); float fl = 360f / Mathf.Tan(Cam().fieldOfView * 0.5f * Mathf.Deg2Rad);
                        bool Px(Vector3 p, out int x, out int y) { x = y = 0; p.y = rig.Host.Ground.SurfaceHeight(p.x, p.z) + 0.02f; var z = ct * (p - top); if (z.z < 0.5f) return false; x = (int)(640f + z.x / z.z * fl); y = (int)(360f + z.y / z.z * fl); return x >= 2 && y >= 2 && x <= 1277 && y <= 717; }
                        float At(Color32[] q, Vector3 p) { if (!Px(p, out int x, out int y)) return -1f; double t = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { var o = q[(y + j) * 1280 + x + i]; t += 0.2126 * o.r + 0.7152 * o.g + 0.0722 * o.b; } return (float)(t / 9); }
                        // BESIDE: -2 no free lit snow at its distance, -3 too faint there
                        float Beside(Color32[] q, Vector3 g0, out string how) { var arm = Flat(g0) - mid; double lit = 0; int nl = 0; for (int a = 1; a <= 6; a++) foreach (float sg in new[] { 1f, -1f }) { if (nl >= 2) break; var p = mid + Quaternion.Euler(0f, sg * a * 15f, 0f) * arm; float v = Free(p) ? At(q, p) : -1f; if (v > 0f) { lit += v; nl++; } } how = ""; if (nl == 0) return -2f; float sn = (float)(lit / nl), ou = At(q, mid + arm.normalized * 8.5f), sh = At(q, g0); if (ou < 0f) ou = At(q, mid - arm.normalized * 8.5f); how = $"shadow {sh:0}, lit snow beside {sn:0} ({nl} places), unlit {ou:0}"; return ou < 0f || sn - ou < 12f ? -3f : (sn - sh) / (sn - ou); }
                        float SameAt(Color32[] q, Vector3 g0, out string how) { float sh = At(q, g0), no = At(pNone, g0), of = At(pOff, g0); how = $"same place {sh:0}, without shadows {no:0}, without light {of:0}"; return no - of < 12f ? -3f : (no - sh) / (no - of); }
                        foreach (var (i, g0) in them)
                        {
                            if (!Px(g0, out int sx, out int sy)) continue; bool hid = false; for (int j = 0; j < rig.Count; j++) if (rig.IsAlive(j)) { var c = rig.Pos[j] + Vector3.up * (rig.BellyM + rig.BodyM.z * 0.5f); var d = g0 - top; float t = Mathf.Clamp01(Vector3.Dot(c - top, d) / d.sqrMagnitude); if ((top + d * t - c).magnitude < reach) hid = true; } if (hid) { covered++; continue; } // a machine's body stands before the place: no snow to read
                            if (i == gone) { tries++; float s1 = SameAt(pGone, g0, out _), b1 = Beside(pGone, g0, out _); if (s1 > -1.5f && s1 < 0.35f) caughtS++; if (b1 > -1.5f) { triesB++; if (b1 < 0.35f) caughtB++; } } else { float s1 = SameAt(pGone, g0, out _), b1 = Beside(pGone, g0, out _); if (s1 > -1.5f && s1 < 0.35f) falseS++; if (b1 > -1.5f && b1 < 0.35f) falseB++; }
                            seen++; float vb = Beside(px, g0, out string hb), vs = SameAt(px, g0, out string hs), v0 = Beside(pNone, g0, out _); float near = 99f; for (int j = 0; j < rig.Count; j++) if (j != i && rig.IsAlive(j)) near = Mathf.Min(near, Flat(rig.Pos[j] - g0).magnitude);
                            string how = $"frame {fr}: beside {vb * 100f:0}% same place {vs * 100f:0}% | {hb} | {hs} | pixel {sx},{719 - sy}, {(Flat(g0) - mid).magnitude:0.0} m out, next machine {near:0.0} m off, him {Flat(body.position - g0).magnitude:0.0} m off, it stands at {rig.Pos[i].x:0.00} {rig.Pos[i].z:0.00}";
                            if (vb == -2f) noRef++; else if (vb == -3f) faint++; else { beside.Add(vb); if (vb < 0.35f) { lostB++; jumps.Add($"LOST beside, machine {i}: {how}"); } if (v0 > -1.5f) { bare.Add(v0); if (v0 < 0.35f) bareLost++; } }
                            if (vs == -3f) faint2++; else { same.Add(vs); if (vs < 0.35f) { lostS++; jumps.Add($"LOST same place, machine {i}: {how}"); } }
                            if (last.TryGetValue(i, out var w) && w.fr == fr - 1) { bool jb = vb > -1.5f && w.b > -1.5f && Mathf.Abs(vb - w.b) > 0.35f, js = vs > -1.5f && w.s > -1.5f && Mathf.Abs(vs - w.s) > 0.35f; if (jb) jumpB++; if (js) jumpS++; if (jb || js) jumps.Add($"JUMP {(jb ? "beside " : "")}{(js ? "same place" : "")}, machine {i}:\n      {w.how}\n      {how}"); } last[i] = (fr, vb, vs, how);
                        }
                    }
                    Time.captureDeltaTime = dt0; string L(List<float> l) { l.Sort(); return l.Count == 0 ? "none" : $"middle {l[l.Count / 2] * 100f:0}%, least {l[0] * 100f:0}%, most {l[l.Count - 1] * 100f:0}%"; }
                    Say($"MOVING {k}: {seen} shadows in {F} frames, {covered} more lay behind a machine's body. BESIDE: {beside.Count} judged ({noRef} had no free lit snow at their distance, {faint} too faint), {lostB} lost, {jumpB} jumps, {L(beside)}. SAME PLACE: {same.Count} judged ({faint2} too faint), {lostS} lost, {jumpS} jumps, {L(same)}");
                    Say($"PROOF {k}, every shadow taken away: BESIDE calls {bareLost} of {bare.Count} lost ({L(bare)}). One machine's taken away: BESIDE catches {caughtB} of {triesB} it could judge ({tries} tries), SAME PLACE {caughtS} of {tries}; wrongly calls another one lost: beside {falseB}, same place {falseS}");
                    foreach (var j in jumps.Take(30)) Say("   " + j);
                }
                // frames of the running game while machines tread the snow: no sheets made at all (as before) and sheets, by turns A B B A
                IEnumerator Treading(int n, bool lit)
                {
                    WatchBeamRig.Hide = !lit; var c = Cam(); c.transform.position = cam; c.transform.LookAt(look); var rt = RenderTexture.GetTemporary(2560, 1440, 24, RenderTextureFormat.DefaultHDR); var old = c.targetTexture; c.targetTexture = rt; var ft = new[] { new List<float>(), new List<float>() }; var late = new[] { new List<float>(), new List<float>() }; var jn = new List<float>(); int[] slow = new int[2]; var bad = new List<(float j, float f, float m)>(); int built = 0; var blocks = "";
                    var rl = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Scripts, "GE.Prints.Late");
                    foreach (int q in new[] { 0, 1, 1, 0, 0, 1, 1, 0 })
                    {
                        pr.ProbeJoin(q == 1); yield return Send(n, 30f, 3f); rig.Frozen = false; var fs = new List<float>(); var js = new List<float>(); int f0 = Time.frameCount, r0 = pr.Rebuilds; float u = Time.time + 12f;
                        while (Time.time < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); if (cb) { cb.Health = 100f; if (cb.Warmth < cb.Cold.shiverAt + 5f) cb.Warmth = 100f; } if (Time.frameCount != f0) { f0 = Time.frameCount; fs.Add(Time.unscaledDeltaTime * 1000f); js.Add(pr.JoinState.ms); late[q].Add(rl.LastValue * 1e-6f); } yield return null; }
                        built += pr.Rebuilds - r0; var o = fs.OrderBy(x => x).ToList(); float md = o[o.Count / 2]; blocks += $" {(q == 1 ? "sheets" : "none")} {md:0.0}/{o[(int)(o.Count * 0.99f)]:0.0} ({pr.Rebuilds - r0})"; ft[q].AddRange(fs); foreach (float x in fs) if (x > md * 1.5f) slow[q]++;
                        if (q == 1) for (int i = 1; i < fs.Count - 1; i++) if (js[i] > 0f) { jn.Add(js[i]); if (js[i] > 1.5f) bad.Add((js[i], Mathf.Max(fs[i], fs[i + 1]), md)); }
                    }
                    pr.ProbeJoin(true); rl.Dispose(); c.targetTexture = old; RenderTexture.ReleaseTemporary(rt); WatchBeamRig.Hide = false;
                    string P(List<float> l) { l.Sort(); float Q(float x) => l[Mathf.Clamp((int)(l.Count * x), 0, l.Count - 1)]; return $"middle {Q(0.5f):0.00}, average {l.Average():0.00}, 95% {Q(0.95f):0.00}, 99% {Q(0.99f):0.00}, worst {l[l.Count - 1]:0.00}"; }
                    Say($"TREAD {k}, {n} machines, lock light {(lit ? "ON" : "OFF")}, 2560x1440, ms a frame: NO SHEETS {P(ft[0])} ({ft[0].Count} frames, {slow[0]} over 1.5 x the middle) | SHEETS {P(ft[1])} ({ft[1].Count} frames, {slow[1]} over 1.5 x the middle); a new charge each turn (middle/99%, pieces drawn anew):{blocks}; {built} pieces drawn anew in all");
                    if (late[0].Count > 0) Say($"   all of the snow drawing's processor time a frame, ms: no sheets {P(late[0])} | sheets {P(late[1])}"); if (jn.Count > 0) Say($"   joining, ms, in the {jn.Count} frames that made a sheet: {P(jn)}; {bad.Count} over 1.5 ms:{string.Join(";", bad.OrderByDescending(x => x.j).Take(12).Select(x => $" {x.j:0.0} in a frame of {x.f:0.0} (middle {x.m:0.0})"))}");
                }
                void Memory(string n)
                {
                    long tm = 0, sm = 0, tv = 0, sv = 0; int tn = 0, sn = 0; foreach (var mf in pr.GetComponentsInChildren<MeshFilter>(true)) { var m = mf.sharedMesh; if (!m) continue; long by = UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(m), raw = 0; for (int i = 0; i < m.vertexBufferCount; i++) raw += (long)m.vertexCount * m.GetVertexBufferStride(i); if (m.subMeshCount > 0) raw += m.GetIndexCount(0) * 2; if (mf.name.StartsWith("Snow prints sheet")) { sm += by; sv += raw; sn++; } else { tm += by; tv += raw; tn++; } }
                    Say($"MEMORY {k} {n}: {tn} pieces {tm / 1048576f:0.0} MB (their points and corners alone {tv / 1048576f:0.0}), {sn} sheets on top {sm / 1048576f:0.0} MB ({sv / 1048576f:0.0}); {J()}; the editor's meshes and all {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576f:0} MB");
                }
                // ---- trodden snow: its pieces drawn one by one (before) and joined in sheets (now), the same snow in the same moment ----
                IEnumerator Counts(string n)
                {
                    foreach (bool lit in new[] { false, true })
                    {
                        string o = ""; foreach (bool one1 in new[] { true, false })
                        {
                            WatchBeamRig.Hide = !lit; pr.ProbeApart(one1); var c = Cam(); c.transform.position = cam; c.transform.LookAt(look); yield return Pass(0.3f); var rs = new[] { "Draw Calls Count", "SetPass Calls Count", "Vertices Count" }.Select(q => Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, q)).ToArray(); var v = new double[3]; int m = 0, f0 = Time.frameCount;
                            while (m < 30) { if (Time.frameCount != f0) { f0 = Time.frameCount; for (int q = 0; q < 3; q++) v[q] += rs[q].LastValue; m++; } yield return null; } foreach (var q in rs) q.Dispose(); o += $"{(one1 ? " one by one" : " | joined")}: {v[0] / m:0} draw calls, {v[1] / m:0} set-ups, {v[2] / m / 1000:0}k vertices";
                        }
                        Say($"DRAWS {k} {n}, lock light {(lit ? "ON" : "OFF")}, the whole frame:{o}");
                    }
                    pr.ProbeApart(false); WatchBeamRig.Hide = false; Say($"   {J()}");
                    foreach (bool one1 in new[] { true, false }) { pr.ProbeApart(one1); yield return Verts($"{n}, snow {(one1 ? "one by one" : "joined")}"); yield return Cost($"{k}, {n}, snow {(one1 ? "one by one" : "joined")}: the lock light", 2560, 1440, cam, look, () => { }); if (fc) fc.enabled = false; } pr.ProbeApart(false);
                    foreach (bool lit in new[] { false, true }) yield return Weigh(n, lit);
                }
                // the whole view drawn, by turns one by one and joined; the clock stops when the picture is done
                IEnumerator Weigh(string n, bool lit)
                {
                    WatchBeamRig.Hide = !lit; yield return Pass(0.3f); var c = Cam(); var rt = RenderTexture.GetTemporary(2560, 1440, 24, RenderTextureFormat.DefaultHDR); var old = c.targetTexture; c.targetTexture = rt; var tex = new Texture2D(1, 1, TextureFormat.RGBAHalf, false); var ms = new[] { new List<double>(), new List<double>() }; var cpu = new[] { new List<double>(), new List<double>() };
                    for (int i = 0; i < 170; i++) { int q = i & 1; yield return null; O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); pr.ProbeApart(q == 0); c.transform.position = cam; c.transform.LookAt(look); Machine?.Invoke(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); var sw = System.Diagnostics.Stopwatch.StartNew(); c.Render(); double t = sw.Elapsed.TotalMilliseconds; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = null; if (i >= 10) { ms[q].Add(sw.Elapsed.TotalMilliseconds); cpu[q].Add(t); } }
                    pr.ProbeApart(false); c.targetTexture = old; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(tex); WatchBeamRig.Hide = false; double Md(List<double> l) { l.Sort(); return l[l.Count / 2]; } double a0 = Md(ms[0]), a1 = Md(ms[1]); Say($"VIEW {k} {n}, lock light {(lit ? "ON" : "OFF")}, 2560x1440: one by one {a0:0.00} ms (processor {Md(cpu[0]):0.00}), joined {a1:0.00} ms (processor {Md(cpu[1]):0.00}): {a0 - a1:0.00} ms saved (median of 80 each, by turns)");
                }
                void Alike(string n)
                {
                    var a = Grab(cam, look, $"x_{k}_join1"); var b = Grab(cam, look, $"x_{k}_join2"); pr.ProbeApart(true); var c = Grab(cam, look, $"x_{k}_apart"); pr.ProbeApart(false); int d0 = Differ(a, b, out int m0), d1 = Differ(b, c, out int m1); Say($"ALIKE {k} {n}: joined against itself {d0} pixels differ (most {m0}); joined against one by one {d1} (most {m1}) of {a.Length}");
                }
                // three looks of one frozen moment: as approved, all smoothed, footprints alone. HIM = the pixels that are his (they change when he is not drawn)
                IEnumerator Looks(string n, bool body2)
                {
                    IEnumerator W() { for (int i = 0; i < 12; i++) yield return null; } Time.timeScale = 0f; int px0 = S.shadowPx; bool sb = S.smoothBody; yield return W(); var eye2 = body.position + side * 2.4f + Vector3.up * 1.7f; var at2 = body.position + Vector3.up * 0.8f;
                    foreach (var (v, a, b) in body2 ? new[] { ("close", eye2, at2), ("wide", cam, look) } : new[] { ("wide", cam, look) })
                    {
                        string id = $"p_{k}_{n}_{v}"; var g = new List<Color32[]>(); foreach (var (nm, sm, bo, sz, what) in new[] { ("approved", false, false, 2048, "AS APPROVED 12-24, shadow picture 2048"), ("again", false, false, 2048, "the same again"), ("today", true, true, 1024, "TODAY: all smoothed, 1024"), ("prints", true, false, 1024, "FOOTPRINTS ALONE smoothed, 1024"), ("prints2048", true, false, 2048, "FOOTPRINTS ALONE smoothed, 2048") })
                        { S.smooth = sm; S.smoothBody = bo; S.shadowPx = sz; yield return W(); Tag($"{id}_{nm}", what); g.Add(Grab(a, b, $"{id}_{nm}")); }
                        // whose pixels: him, and trodden snow, each found by not drawing it
                        var rs = body.GetComponentsInChildren<Renderer>().Where(q => q.enabled).ToArray(); var cast = rs.Select(q => q.shadowCastingMode).ToArray(); WatchBeamRig.Hide = true; foreach (var q in rs) q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; yield return W(); var with = Grab(a, b, "x1"); foreach (var q in rs) q.enabled = false; yield return W(); var gone = Grab(a, b, "x2"); for (int i = 0; i < rs.Length; i++) { rs[i].enabled = true; rs[i].shadowCastingMode = cast[i]; }
                        pr.SetDrawn(false); yield return W(); var bare = Grab(a, b, "x3"); pr.SetDrawn(true); WatchBeamRig.Hide = false; yield return W();
                        int D1(Color32 x, Color32 y) => Mathf.Max(Mathf.Abs(x.r - y.r), Mathf.Max(Mathf.Abs(x.g - y.g), Mathf.Abs(x.b - y.b))); float L(Color32 c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
                        var him = new bool[with.Length]; int hn = 0; for (int i = 0; i < him.Length; i++) if (D1(with[i], gone[i]) > 3) { him[i] = true; hn++; }
                        string Line(Color32[] q) { int inHim = 0, inHimBig = 0, most = 0, out0 = 0, text = 0; for (int i = 0; i < q.Length; i++) { int d = D1(q[i], g[0][i]); if (d == 0) continue; if (i / 1280 >= 620) { text++; continue; } if (him[i]) { inHim++; if (d > 6) inHimBig++; most = Mathf.Max(most, d); } else out0++; } var hs = new List<float>(); for (int i = 0; i < q.Length; i++) if (him[i] && i / 1280 < 620) hs.Add(L(q[i])); hs.Sort(); float P(float f) => hs.Count == 0 ? -1f : hs[(int)((hs.Count - 1) * f)];
                            return $"on him {inHim} of {hn} pixels differ from the approved (over 6 steps: {inHimBig}, most {most}), elsewhere {out0}, in the text rows at the top {text}; his brightness of 255: average {(hs.Count > 0 ? hs.Average() : -1f):0}, darkest quarter up to {P(0.25f):0}, middle {P(0.5f):0}, brightest quarter from {P(0.75f):0}"; }
                        for (int i = 0; i < g.Count; i++) Say($"LOOK {id} {new[] { "approved", "approved again", "today", "prints only 1024", "prints only 2048" }[i]}: {Line(g[i])}"); int bn = 0; for (int i = 0; i < bare.Length; i++) if (D1(bare[i], with[i]) > 3) bn++; Say($"   trodden snow changes {bn} pixels of this view");
                    }
                    S.smooth = true; S.smoothBody = sb; S.shadowPx = px0; Time.timeScale = 1f; yield return Pass(0.5f);
                }
                IEnumerator Prices(string n)
                {
                    bool sb = S.smoothBody; int px0 = S.shadowPx; foreach (int turn in new[] { 0, 1 }) foreach (var (nm, sm, bo, sz) in new[] { ("as approved 2048", false, false, 2048), ("as approved 1024", false, false, 1024), ("all smoothed 1024", true, true, 1024), ("prints only 1024", true, false, 1024), ("prints only 2048", true, false, 2048) }) { S.smooth = sm; S.smoothBody = bo; S.shadowPx = sz; yield return Pass(0.3f); yield return Cost($"{k} {n}, {nm}, turn {turn + 1}", 2560, 1440, cam, look, () => { }); if (fc) fc.enabled = false; }
                    S.smooth = true; S.smoothBody = sb; S.shadowPx = px0;
                }
                // the debug save and load (F5 / F9's own calls, another file) with the snow joined: he goes 600 m off, more snow is trodden, then it is loaded
                IEnumerator SaveLoad()
                {
                    string file = Path.Combine(Path.GetTempPath(), "watchbeam_probe.sav"); rig.Clear(); yield return Pass(4f); var at = body.position; float[] Depths() { var o = new float[301 * 301]; for (int j = 0; j < 301; j++) for (int i = 0; i < 301; i++) o[j * 301 + i] = O.Move.Prints.PressDepth(at.x - 15f + i * 0.1f, at.z - 15f + j * 0.1f); return o; } string St() => $"{pr.PressedPoints} pressed points, {pr.HiddenPoints} hidden, {J()}, window moved {pr.ShiftsTaken} times"; IEnumerator W() { for (int i = 0; i < 12; i++) yield return null; }
                    S.onHim = false; yield return Pass(4f); Time.timeScale = 0f; yield return W(); var d0 = Depths(); string s0 = St(); int p0 = pr.PressedPoints, h0 = pr.HiddenPoints; Tag($"save_{k}_before", "Before the save"); var g0 = Grab(cam, look, $"save_{k}_before"); string said = O.SaveDebug(file); Time.timeScale = 1f; Say($"SAVE {k}: {said}; {s0}");
                    S.onHim = true; yield return Send(20, 14f, 8f); rig.Clear(); yield return Pass(2f); var dm = Depths(); int ch = 0; for (int i = 0; i < d0.Length; i++) if (Mathf.Abs(d0[i] - dm[i]) > 0.001f) ch++; Say($"   20 more machines trod: {St()}; {ch} of {d0.Length} places changed"); S.onHim = false;
                    O.Move.Place(Ground(at + side * 600f), 0f); yield return Pass(6f); Say($"   600 m off: {St()}"); said = O.LoadDebug(file); var d1 = Depths(); int bad = 0; float most = 0f; for (int i = 0; i < d0.Length; i++) { float e = Mathf.Abs(d0[i] - d1[i]); if (e > 0.001f) bad++; most = Mathf.Max(most, e); }
                    Say($"LOAD {k}: {said}; {St()}; pressed points {p0} -> {pr.PressedPoints}, hidden {h0} -> {pr.HiddenPoints}; press depth of {d0.Length} places round him: {bad} differ by more than 1 mm, most {most * 1000f:0.0} mm; he is {Vector3.Distance(at, body.position):0.00} m from where he saved");
                    if (fc) fc.enabled = false; yield return Pass(3f); Time.timeScale = 0f; yield return W(); Tag($"save_{k}_after", "After the load"); var g1 = Grab(cam, look, $"save_{k}_after"); int n1 = 0, m1 = 0; for (int i = 0; i < 620 * 1280; i++) { int e = Mathf.Max(Mathf.Abs(g0[i].r - g1[i].r), Mathf.Max(Mathf.Abs(g0[i].g - g1[i].g), Mathf.Abs(g0[i].b - g1[i].b))); if (e > 6) n1++; m1 = Mathf.Max(m1, e); } Say($"   3 s after the load: {St()}; picture before the save against after the load: {n1} pixels differ by more than 6 (flakes, breath and his pose count too), most {m1}"); Alike("after the load"); Time.timeScale = 1f; yield return Heal(file, side, at, g0); File.Delete(file); S.onHim = true; yield return Pass(3f);
                }
                // after a load the trodden pieces are drawn a few a frame: how long until the snow is whole, joined and one by one (as before there were sheets)
                IEnumerator Heal(string file, Vector3 side, Vector3 at, Color32[] g0)
                {
                    IEnumerator W() { for (int i = 0; i < 12; i++) yield return null; }
                    foreach (bool join in new[] { true, false, true, false })
                    {
                        pr.ProbeJoin(join); O.Move.Place(Ground(at + side * 600f), 0f); yield return Pass(6f); O.LoadDebug(file); float t1 = Time.realtimeSinceStartup, last = t1; int r0 = pr.Rebuilds, r1 = r0, fr = 0, f0 = Time.frameCount; string at3 = "";
                        while (Time.realtimeSinceStartup - last < 2f && Time.realtimeSinceStartup - t1 < 90f) { yield return null; fr = Time.frameCount - f0; if (pr.Rebuilds != r1) { r1 = pr.Rebuilds; last = Time.realtimeSinceStartup; } if (at3 == "" && Time.realtimeSinceStartup - t1 > 3f) at3 = $"{pr.Tiles} pieces after 3 s"; }
                        Time.timeScale = 0f; yield return W(); string nm = $"heal_{k}_{(join ? "joined" : "single")}"; Tag(nm, $"After the load, when the last piece is drawn; {(join ? "joined" : "one by one")}"); var g1 = Grab(cam, look, nm); int n1 = 0; for (int i = 0; i < 620 * 1280; i++) if (Mathf.Max(Mathf.Abs(g0[i].r - g1[i].r), Mathf.Max(Mathf.Abs(g0[i].g - g1[i].g), Mathf.Abs(g0[i].b - g1[i].b))) > 6) n1++; Time.timeScale = 1f;
                        Say($"HEAL {k}, {(join ? "joined" : "one by one, as before there were sheets")}: {at3}; the last piece drawn {last - t1:0.0} s after the load, {r1 - r0} drawn in all, {fr} frames watched; then {n1} pixels differ by more than 6 from the picture before the save");
                    }
                    pr.ProbeJoin(true);
                }
                // where a walking raid's frame goes: as it is; the machines leave no tracks; the machines neither walk nor are drawn. A new charge each time
                IEnumerator Split(int n)
                {
                    WatchBeamRig.Hide = true; var life = Object.FindFirstObjectByType<GE.Survival.Swarm.SwarmLife>(); var c = Cam(); c.transform.position = cam; c.transform.LookAt(look); var rt = RenderTexture.GetTemporary(2560, 1440, 24, RenderTextureFormat.DefaultHDR); var old = c.targetTexture; c.targetTexture = rt; int st = life.settings.stampsPerFrame;
                    var names = new[] { "GE.Chunks.Ring", "GE.Chunks.Recheck", "GE.Chunks.Flush", "GE.Chunks.Bake", "GE.Chunks.Sums", "GE.Chunks.Hide", "GE.Chunks.Send", "GE.Chunks.Collider", "GE.Prints.Late", "GE.Prints.Join", "GE.SnowRig.Late" }; string[] ms = { "as it is", "no tracks left", "machines off (not walking, not drawn, no tracks)", "no machines sent" };
                    // by name, so the probe also builds on a ground without them (before 0b4eb5815)
                    var gc = O.Valley.Chunks; var tg = gc.GetType(); var fT = tg.GetField("TimeParts"); var fW = tg.GetProperty("LastWaiting"); var fDi = tg.GetField("dirty", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); if (fT != null) fT.SetValue(gc, true); Say($"SPLIT {k}: the ground's own part timers {(fT != null ? "on" : "not in this code")}; MaxRebuildsPerFrame {tg.GetField("MaxRebuildsPerFrame")?.GetValue(gc) ?? tg.GetProperty("MaxRebuildsPerFrame")?.GetValue(gc)}"); void Mem(string w) => Say($"SPLIT {k}, memory {w}: scripts {System.GC.GetTotalMemory(true) / 1048576f:0.0} MB after a clean-up, engine {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576f:0.0} MB"); Mem("before the raids");
                    for (int turn = 0; turn < 3; turn++) for (int m = 0; m < 4; m++)
                    {
                        if (m == 3) { rig.Clear(); yield return Pass(1f); } else yield return Send(n, 30f, 3f); life.settings.stampsPerFrame = m == 0 ? st : 0; if (m == 2) rig.enabled = false; yield return Pass(1f);
                        var rs = names.Select(q => Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Scripts, q)).ToArray(); var mt = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, "Main Thread"); var rth = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, "Render Thread"); var gp = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "GPU Frame Time"); var dc = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "Draw Calls Count");
                        var v = new double[names.Length]; double M = 0, R = 0, G = 0, D = 0, sw = 0, lf = 0; int fn = 0, f0 = Time.frameCount, r0 = pr.Rebuilds, c0 = O.Valley.Chunks.Rebuilds, b0 = O.Valley.Chunks.Bakes; var fs = new List<float>(); var wq = new List<int>(); var wl = new List<int>(); float u = Time.time + 6f; int fx = 0; float ft0 = Time.fixedTime;
                        while (Time.time < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); if (cb) { cb.Health = 100f; if (cb.Warmth < cb.Cold.shiverAt + 5f) cb.Warmth = 100f; } if (Time.frameCount != f0) { f0 = Time.frameCount; fn++; fs.Add(Time.unscaledDeltaTime * 1000f); wq.Add(((HashSet<int>)fDi.GetValue(gc)).Count); if (fW != null) wl.Add((int)fW.GetValue(gc)); for (int i = 0; i < v.Length; i++) v[i] += rs[i].LastValue * 1e-6; M += mt.LastValue * 1e-6; R += rth.LastValue * 1e-6; G += gp.LastValue * 1e-6; D += dc.LastValue; if (m < 2) { sw += rig.UpdateMs; lf += life.LifeMs; } } yield return null; }
                        fx = Mathf.RoundToInt((Time.fixedTime - ft0) / Time.fixedDeltaTime); fs.Sort(); string Wait(List<int> w) => w.Count == 0 ? "not in this code" : $"average {w.Average():0.0}, most {w.Max()}, over 2 in {w.Count(x => x > 2) * 100f / w.Count:0}% of frames"; double N = System.Math.Max(1, fn);
                        Say($"SPLIT {k} turn {turn + 1}, {(m == 3 ? 0 : n)} machines, {ms[m]}: frame middle {fs[fs.Count / 2]:0.0} ms, average {fs.Average():0.0}; main thread {M / N:0.0}, render thread {R / N:0.0}, graphics card {G / N:0.0} (0 = not measured); draw calls {D / N:0}; averages a frame: {string.Join(", ", names.Select((q, i) => $"{q.Substring(3)} {v[i] / N:0.00}"))}, swarm walk and draw lists {sw / N:0.00}, swarm life {lf / N:0.00}; {(pr.Rebuilds - r0) / N:0.0} snow pieces, {(O.Valley.Chunks.Rebuilds - c0) / N:0.0} ground chunks, {(O.Valley.Chunks.Bakes - b0) / N:0.0} colliders, {fx / N:0.0} physics steps a frame; {fn} frames; chunks waiting before the late step: {Wait(wq)}; LastWaiting: {Wait(wl)}; worst frame {fs[fs.Count - 1]:0.0}");
                        foreach (var q in rs) q.Dispose(); mt.Dispose(); rth.Dispose(); gp.Dispose(); dc.Dispose(); rig.enabled = true; life.settings.stampsPerFrame = st;
                    }
                    if (fT != null) fT.SetValue(gc, false); Mem("after the raids"); c.targetTexture = old; RenderTexture.ReleaseTemporary(rt); WatchBeamRig.Hide = false; rig.Clear(); yield return Pass(1f);
                }
                // LOAD-1: the slabs timed to the end after a big raid, what drawing them sooner costs, and which snow points differ
                IEnumerator BigLoad(int n)
                {
                    const System.Reflection.BindingFlags P = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var tp = typeof(GE.Survival.Core.SnowPrints); var fD = tp.GetField("dirty", P); var fP = tp.GetField("press", P); var key = tp.GetMethod("Key", P); var cD = typeof(GE.Survival.Core.GroundChunks).GetField("dirty", P);
                    int Left() => ((HashSet<int>)fD.GetValue(pr)).Count; int LeftC() => ((HashSet<int>)cD.GetValue(O.Valley.Chunks)).Count; var blocks = (GE.Survival.Core.PrintBlocks)fP.GetValue(pr); string file = Path.Combine(Path.GetTempPath(), "watchbeam_probe.sav");
                    if (n > 0) for (int i = 0; i < 4; i++) yield return Send(n, 22f + 6f * i, 16f); rig.Clear(); yield return Pass(4f); var at = body.position; S.onHim = false; yield return Pass(2f); Time.timeScale = 0f; yield return Pass(0f); for (int i = 0; i < 12; i++) yield return null;
                    int Q = 301 * 301; (float[] raw, bool[] rim, float[] said) Read() { var a = new float[Q]; var b = new bool[Q]; var d = new float[Q]; var D = pr.Data; for (int j = 0; j < 301; j++) for (int i = 0; i < 301; i++) { float x = at.x - 15f + i * 0.1f, z = at.z - 15f + j * 0.1f; int fi = Mathf.RoundToInt((x - D.Origin.x) / pr.Fine), fj = Mathf.RoundToInt((z - D.Origin.y) / pr.Fine), q = j * 301 + i; a[q] = pr.PressAt(fi, fj); b[q] = blocks.IsRim((long)key.Invoke(pr, new object[] { fi, fj })); d[q] = pr.PressDepth(x, z); } return (a, b, d); }
                    var r0 = Read(); int rims0 = blocks.Rims; Tag($"big_{k}_before", "Before the save, four raids' tracks"); Grab(cam, look, $"big_{k}_before"); Say($"BIG {k}, {(n > 0 ? "after four raids" : "no raid")}: {O.SaveDebug(file)}; {pr.PressedPoints} pressed points of which {rims0} soft edge, {pr.HiddenPoints} hidden, {pr.Tiles} trodden pieces"); Time.timeScale = 1f; float keep3 = pr.BudgetMs;
                    foreach (var (nm, bud, all) in new[] { ("as it is, 3 ms a frame", keep3, false), ("8 ms a frame", 8f, false), ("16 ms a frame", 16f, false), ("all in the loading frame", keep3, true), ("as it is, 3 ms a frame, again", keep3, false) })
                    {
                        O.Move.Place(Ground(at + side * 600f), 0f); yield return Pass(6f); pr.BudgetMs = bud; float w0 = Time.realtimeSinceStartup; O.LoadDebug(file); float wl = (Time.realtimeSinceStartup - w0) * 1000f; int left0 = Left(), leftc0 = LeftC(); float full = 0f; if (all) { var sw = System.Diagnostics.Stopwatch.StartNew(); pr.Flush(); full = (float)sw.Elapsed.TotalMilliseconds; }
                        if (nm.EndsWith("a frame") && bud == keep3) { var r1 = Read(); int dif = 0, were = 0, raw = 0; float most = 0f; for (int i = 0; i < Q; i++) { if (Mathf.Abs(r1.raw[i] - r0.raw[i]) > 0.001f) raw++; float e = Mathf.Abs(r1.said[i] - r0.said[i]); if (e > 0.001f) { dif++; if (r0.rim[i]) were++; most = Mathf.Max(most, e); } } Say($"POINTS {k}: right after the load {dif} of {Q} points differ, most {most * 1000f:0.0} mm; {were} of them were soft edge before the save; the stored depth itself differs at {raw}; soft edge points {rims0} -> {blocks.Rims}"); }
                        float t1 = Time.realtimeSinceStartup, tw = -1f, tc = -1f; var fr = new List<float>(); int f0 = Time.frameCount; bool shot = false; var o = new List<string>(); float next = 0f; int first = -1;
                        while (Time.realtimeSinceStartup - t1 < 60f && (tw < 0f || Time.realtimeSinceStartup - t1 < tw + 1f)) { yield return null; if (first < 0) first = Left(); float t = Time.realtimeSinceStartup - t1; if (tw < 0f && Time.frameCount - f0 > 1) fr.Add(Time.unscaledDeltaTime * 1000f); if (t >= next && tw < 0f) { o.Add($"{t:0.0} s {Left()}"); next += 1f; } if (tc < 0f && LeftC() == 0) tc = t; if (tw < 0f && Left() == 0) tw = t; if (!shot && t > 1f && bud == keep3 && !all) { shot = true; Tag($"big_{k}_1s", "1 s after the load"); Grab(cam, look, $"big_{k}_1s"); } }
                        fr.Sort(); Say($"LOADTIME {k}, {(n > 0 ? "after four raids" : "no raid")}, {nm}: {wl / 1000f + (all ? full / 1000f : 0f) + tw:0.0} s from the key until every snow piece is drawn; {first} of {left0} still waiting one frame after the load"); Say($"BIGLOAD {k}, {nm}: the load itself {wl:0} ms; {left0} snow pieces and {leftc0} ground chunks waiting{(all ? $", drawn at once in {full:0} ms" : "")}; the last piece drawn {tw:0.0} s after the load (ground chunks {tc:0.0} s); frames until then middle {(fr.Count > 0 ? fr[fr.Count / 2] : 0f):0.0} ms, worst {(fr.Count > 0 ? fr[fr.Count - 1] : 0f):0.0}, {fr.Count} frames; still waiting: {string.Join(", ", o)}");
                    }
                    pr.BudgetMs = keep3; Tag($"big_{k}_whole", "After the load, every piece drawn"); Grab(cam, look, $"big_{k}_whole"); File.Delete(file); S.onHim = true;
                }
                // the loading frame draws what he can see: the standing picture's time, and in every picture drawn after it the pieces in view that are not there yet
                IEnumerator NearLoads(int n)
                {
                    const System.Reflection.BindingFlags P = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var tp = typeof(GE.Survival.Core.SnowPrints); var fD = tp.GetField("dirty", P); var fM = tp.GetField("meshes", P); var tX = tp.GetField("tilesX", P); var ends = tp.GetMethod("LoadEnds", P);
                    string file = Path.Combine(Path.GetTempPath(), "watchbeam_probe.sav"); if (fc) fc.enabled = true; var home = body.position; int pics = 0, slabs = 0, slabPics = 0, plain = 0, close = 0; float plainM = 1e9f; bool watch = false, bad = false; int Px = 1280 * 720;
                    string Eye() { var c = Cam(); var t = c.transform; return $"camera {t.position} angles {t.eulerAngles} lens {c.fieldOfView:0}, he {body.position}, fog {RenderSettings.fogMode} {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, density {RenderSettings.fogDensity:0.000}"; }
                    // asked by itself, not by the game's own test: a trodden metre with no piece yet whose middle or a corner lies in the picture just drawn. Its ground dropped = a slab. Not dropped = the plain ground
                    void After(UnityEngine.Rendering.ScriptableRenderContext _, Camera c)
                    {
                        if (!watch || c != Cam()) return; pics++; var dirty = (HashSet<int>)fD.GetValue(pr); var ms = (Dictionary<int, MeshFilter>)fM.GetValue(pr); int w = (int)tX.GetValue(pr), here = 0, pl = 0, cl = 0; float sp = pr.TileCells * pr.Data.Cell;
                        foreach (var t in dirty)
                        {
                            if (ms.ContainsKey(t)) continue; bool inV = false; float d = 0f;
                            for (int q = 0; q < 5 && !inV; q++) { float x = pr.Data.Origin.x + (t % w + (q == 4 ? 0.5f : q % 2)) * sp, z = pr.Data.Origin.y + (t / w + (q == 4 ? 0.5f : q / 2)) * sp; var v = c.WorldToViewportPoint(new Vector3(x, pr.Data.SurfaceHeight(x, z), z)); inV = v.z > c.nearClipPlane && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f; d = Flat(new Vector3(x, 0f, z) - c.transform.position).magnitude; }
                            if (!inV || (RenderSettings.fogMode == FogMode.ExponentialSquared && d * RenderSettings.fogDensity > 2.45f)) continue; /* the night fog leaves 1 part in 400 of it */ bool hid = false, drop = false; int ti = t % w * pr.TileCells, tj = t / w * pr.TileCells; for (int b = 0; b <= pr.TileCells; b++) for (int a = 0; a <= pr.TileCells; a++) if (pr.IsHidden(ti + a, tj + b)) { hid = true; drop |= pr.Dropped(ti + a, tj + b); }
                            if (!hid) continue; if (drop) here++; else { pl++; plainM = Mathf.Min(plainM, d); } if (d < 58f) cl++;
                        }
                        slabs = Mathf.Max(slabs, here); plain = Mathf.Max(plain, pl); close = Mathf.Max(close, cl); if (here > 0) slabPics++;
                    }
                    // the way he faces to have the most trodden metres in the picture
                    float Most() { var ms = (Dictionary<int, MeshFilter>)fM.GetValue(pr); int w = (int)tX.GetValue(pr); var by = new int[24]; foreach (var t in ms.Keys) { float x = pr.Data.Origin.x + (t % w + 0.5f) - home.x, z = pr.Data.Origin.y + (t / w + 0.5f) - home.z, a = Mathf.Atan2(x, z) * Mathf.Rad2Deg; for (int i = 0; i < 24; i++) if (Mathf.Abs(Mathf.DeltaAngle(a, i * 15f)) < 50f) by[i]++; } int b = 0; for (int i = 1; i < 24; i++) if (by[i] > by[b]) b = i; return b * 15f; }
                    // the frames after a load and what they are made of; the look at every waiting piece (After) is off, it costs frame time itself
                    IEnumerator Frames(string many, bool walk)
                    {
                        O.Move.Place(Ground(home + side * 600f), 0f); yield return Pass(6f); var had = new List<Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle>(); Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetAvailable(had);
                        var want = new[] { "EditorLoop", "PlayerLoop", "BehaviourUpdate", "LateBehaviourUpdate", "FixedBehaviourUpdate", "Physics.Processing", "Physics.Simulate", "GC.Collect", "UniversalRenderTotal", "Inl_UniversalRenderTotal", "Gfx.WaitForPresentOnGfxThread", "GE.Chunks.Ring", "GE.Chunks.Recheck", "GE.Chunks.Flush", "GE.Chunks.Bake", "GE.Prints.Late", "GE.Prints.Join", "GE.SnowRig.Late", "GE.FarLand.Late", "GE.MoveRig.Late", "GE.Skirts.Late" };
                        var nm = new List<string>(); var rs = new List<Unity.Profiling.ProfilerRecorder>(); foreach (var q in want) foreach (var h in had) { var d = Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetDescription(h); if (d.Name != q || d.UnitType != Unity.Profiling.ProfilerMarkerDataUnit.TimeNanoseconds) continue; nm.Add(q); rs.Add(Unity.Profiling.ProfilerRecorder.StartNew(d.Category, q)); break; }
                        int main = nm.Count; var deep = new System.Text.RegularExpressions.Regex(@"^((Initialization|EarlyUpdate|FixedUpdate|PreUpdate|Update|PreLateUpdate|PostLateUpdate)\.|Gfx\.|Mesh\.|Shader\.|Semaphore\.|Loading\.|CreateGraphics|CreateGpu|Application\.)");
                        foreach (var h in had) { var d = Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetDescription(h); if (nm.Count > main + 300 || nm.Contains(d.Name) || d.UnitType != Unity.Profiling.ProfilerMarkerDataUnit.TimeNanoseconds || !deep.IsMatch(d.Name)) continue; nm.Add(d.Name); rs.Add(Unity.Profiling.ProfilerRecorder.StartNew(d.Category, d.Name)); }
                        O.LoadDebug(file); int f0 = Time.frameCount; while (Time.frameCount < f0 + 2) yield return null; float t0 = Time.realtimeSinceStartup, m = 0f, tw = -1f; var rows = new List<(float at, float ms, int left, int wait, int chunks, int pieces, double[] v)>(); int p0 = pr.Rebuilds, c0 = O.Valley.Chunks.Rebuilds;
                        while (Time.realtimeSinceStartup - t0 < 25f)
                        {
                            if (walk) { m += 3f * Mathf.Min(Time.deltaTime, 0.05f); O.Move.Place(Ground(home + side * m), 0f); } yield return null; float t = Time.realtimeSinceStartup - t0; if (tw < 0f && pr.WaitingFromLoad == 0) tw = t;
                            rows.Add((t, Time.unscaledDeltaTime * 1000f, pr.WaitingFromLoad, pr.Waiting, O.Valley.Chunks.Rebuilds - c0, pr.Rebuilds - p0, rs.Select(r => r.LastValue * 1e-6).ToArray())); p0 = pr.Rebuilds; c0 = O.Valley.Chunks.Rebuilds;
                        }
                        foreach (var r in rs) r.Dispose(); { int pl = nm.IndexOf("PlayerLoop"); double Co(int s) { var x = rows.Skip(1).Take(rows.Count - 3).Select((r, i) => (a: r.v[pl], b: (double)rows[i + 1 + s].ms)).ToList(); double ma = x.Average(q => q.a), mb = x.Average(q => q.b); return x.Sum(q => (q.a - ma) * (q.b - mb)) / System.Math.Sqrt(x.Sum(q => (q.a - ma) * (q.a - ma)) * x.Sum(q => (q.b - mb) * (q.b - mb)) + 1e-9); } if (pl >= 0 && rows.Count > 20) { Say($"ALIGN {k}, {many}: frame length against PlayerLoop: same row {Co(0):0.00}, the next row's length {Co(1):0.00}"); if (Co(1) > Co(0)) { for (int i = 0; i + 1 < rows.Count; i++) { var r = rows[i]; r.ms = rows[i + 1].ms; rows[i] = r; } rows.RemoveAt(rows.Count - 1); } } } string w = walk ? "he goes off at 3 m/s" : "stands still"; Say($"FRAMES {k}, {many}, {w}: the last piece {tw:0.0} s after the load");
                        string Parts(System.Func<int, double> g) => string.Join(", ", nm.Take(main).Select((q, i) => (q, x: g(i))).Where(a => a.x >= 0.05).Select(a => $"{a.q.Replace("GE.", "")} {a.x:0.0}"));
                        var cut = new[] { 0f, 1f, 3f, 6f, 10f, 15f, 25f };
                        for (int c = 0; c + 1 < cut.Length; c++) { var g = rows.Where(r => r.at >= cut[c] && r.at < cut[c + 1]).ToList(); if (g.Count == 0) continue; var fs = g.Select(r => r.ms).OrderBy(x => x).ToList(); Say($"FRAMES {k}, {many}, {w}, {cut[c]:0}-{cut[c + 1]:0} s: {g.Count} frames, middle {fs[fs.Count / 2]:0.0}, 95 of 100 under {fs[(int)(fs.Count * 0.95f)]:0.0}, worst {fs[fs.Count - 1]:0.0}, over 25 ms {fs.Count(x => x > 25f)}; a frame: {g.Average(r => r.pieces):0} pieces, {g.Average(r => r.chunks):0.0} chunks, waiting {g.Average(r => r.wait):0} ({g.Average(r => r.left):0} from the load); {Parts(i => g.Average(r => r.v[i]))}"); }
                        foreach (var r in rows.OrderByDescending(r => r.ms).Take(6)) Say($"FRAMES {k}, {many}, {w}, a worst one: {r.ms:0.0} ms at {r.at:0.00} s: {r.pieces} pieces, {r.chunks} chunks; {Parts(i => r.v[i])}; deeper: {string.Join(", ", nm.Select((q, i) => (q, x: r.v[i])).Skip(main).OrderByDescending(a => a.x).Take(9).Select(a => $"{a.q} {a.x:0.0}"))}");
                    }
                    // SNOW-EDGE-2: the same load once more under Unity's profiler, for the names of what fills the slow frames (its own cost is in the frames: judge the times by FRAMES)
                    IEnumerator Named(string many, bool walk)
                    {
                        O.Move.Place(Ground(home + side * 600f), 0f); yield return Pass(6f); FrameNames.Begin(); yield return null; yield return null; O.LoadDebug(file); int f0 = Time.frameCount; while (Time.frameCount < f0 + 2) yield return null; float t0 = Time.realtimeSinceStartup, m = 0f;
                        while (Time.realtimeSinceStartup - t0 < 10.5f) { if (walk) { m += 3f * Mathf.Min(Time.deltaTime, 0.05f); O.Move.Place(Ground(home + side * m), 0f); } yield return null; }
                        FrameNames.Stop(); yield return null; FrameNames.Tell($"{k}, {many}, {(walk ? "he goes off at 3 m/s" : "stands still")}", FrameNames.Read(true), Say); FrameNames.End(); yield return Pass(1f);
                    }
                    void Keep(string nm) { var to = System.Environment.GetEnvironmentVariable("GE_NEAR_SAVES"); if (to != null) { Directory.CreateDirectory(to); File.Copy(file, Path.Combine(to, nm + ".sav"), true); } }
                    bool parts = System.Environment.GetEnvironmentVariable("GE_NEAR_PARTS") != null; string limits = System.Environment.GetEnvironmentVariable("GE_NIGHT_LIMITS"); bool names = System.Environment.GetEnvironmentVariable("GE_NEAR_NAMES") != null || limits != null; string clean = Path.Combine(Path.GetTempPath(), "watchbeam_clean.sav");
                    if (k != "day" && !parts && File.Exists(clean))
                    {   // the night without a track: the save from before the first raid, its hour put to the night, saved again
                        O.SaveDebug(file); Keep("night_full"); int full = pr.Tiles; O.LoadDebug(clean); yield return Pass(8f); O.Move.Place(home, Most()); S.onHim = false; yield return Pass(1f); int bare = pr.Tiles; string full2 = Path.Combine(Path.GetTempPath(), "watchbeam_full.sav"); File.Copy(file, full2, true); O.SaveDebug(file); Keep("night_clean");
                        Say($"NEAR {k}, no tracks: {bare} trodden pieces ({full} with the day's raids); {Eye()}"); if (names && limits == null) { yield return Named("no tracks", false); yield return Named("no tracks", true); } yield return Frames("no tracks", false); yield return Frames("no tracks", true);
                        O.LoadDebug(full2); yield return Pass(8f); Say($"NEAR {k}: the day's tracks are back, {pr.Tiles} trodden pieces"); File.Delete(full2); File.Delete(clean);
                    }
                    UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += After; int sent = 0; bool quick = System.Environment.GetEnvironmentVariable("GE_NEAR_QUICK") != null, only = System.Environment.GetEnvironmentVariable("GE_NEAR_FRAMES") != null;
                    foreach (int raids in parts ? (k == "day" ? new[] { 0, 16 } : new int[0]) : quick ? (k == "day" ? new[] { 4 } : new int[0]) : k == "day" ? (names ? new[] { 0, 8, 16 } : new[] { 0, 4, 8, 16 }) : new[] { 16 })
                    {
                        if (k == "day") for (; sent < raids; sent++) { if (sent % 4 == 0) { O.Move.Place(Ground(home + side * (45f * (sent / 4))), 0f); yield return Pass(1f); } yield return Send(n, 22f + 6f * (sent % 4), 16f); }
                        rig.Clear(); O.Move.Place(home, 0f); yield return Pass(4f); O.Move.Place(home, Most()); S.onHim = false; yield return Pass(1f); string many = k == "day" ? $"{raids} raids" : "the day's 16 raids' tracks";
                        Color32[] Shot(string nm, string say) { nm = $"near_{k}_{raids}_{nm}"; Tag(nm, $"{many}: {say}"); var ct = Cam().transform; return Grab(ct.position, ct.position + ct.forward * 10f, nm); }
                        Shot("before", "before the save"); Say($"NEAR {k}, {many}: {O.SaveDebug(file)}; {pr.Tiles} trodden pieces; {Eye()}");
                        if (k == "day" && raids == 0) File.Copy(file, clean, true); Keep($"{k}_{raids}"); if (parts) // what is inside the two slow parts that are not the snow
                        {
                            var fire = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); PartTimes.Trees(Object.FindAnyObjectByType<GE.Survival.Terrain.TerrainOne>(), body.position, Say); yield return null; yield return PartTimes.Fire(fire, 10f, many + ", no load before", Say);
                            O.Move.Place(Ground(home + side * 600f), 0f); yield return Pass(6f); O.LoadDebug(file); yield return null; yield return null; yield return PartTimes.Fire(fire, 10f, many + ", from the load on", Say);
                            { var land1 = Object.FindAnyObjectByType<GE.Survival.Terrain.TerrainOne>(); IEnumerator Away() { O.Move.Place(Ground(home + side * 600f), 0f); yield return Pass(4f); }
                              yield return PartTimes.TreeLoads(land1, Cam, Away, () => O.LoadDebug(file), m => O.Move.Place(Ground(home + side * m), 0f), nm => Shot("trees_" + nm, "the loading frame's own picture, trees laid the " + nm + " way"), Say); } PartTimes.Trees(Object.FindAnyObjectByType<GE.Survival.Terrain.TerrainOne>(), body.position, Say); continue;
                        }
                        if (names && limits == null) { yield return Named(many, false); yield return Named(many, true); } yield return Frames(many, false); yield return Frames(many, true);
                        if (k == "night" && limits != null) // the far pieces' most ms a frame, one after the other in the same run, the usual one again last
                        {
                            float usual = pr.LoadBudgetMs;
                            foreach (var l in (limits + "," + usual.ToString(System.Globalization.CultureInfo.InvariantCulture)).Split(',')) { pr.LoadBudgetMs = float.Parse(l, System.Globalization.CultureInfo.InvariantCulture); yield return Frames($"{many}; most {l} ms a frame", false); yield return Frames($"{many}; most {l} ms a frame", true); }
                            pr.LoadBudgetMs = usual;
                        }
                        if (only || names) continue;
                        foreach (var how in new[] { "stands still", "stands still, again", "turns once round in a second", "goes off at 5 m/s", "the picture held", "the picture held, from 12 m up", "the picture held, the old way", "the far pieces as before, 3 ms a frame and no look at the view" })
                        {
                            bool old = how.StartsWith("the far") || how.EndsWith("the old way"), turn = how.StartsWith("turns"), hold = how.StartsWith("the picture held"), up = how.EndsWith("m up"); O.Move.Place(Ground(home + side * 600f), 0f); yield return Pass(6f);
                            pics = slabs = slabPics = plain = close = 0; plainM = 1e9f; watch = true; float w0 = Time.realtimeSinceStartup; O.LoadDebug(file); float wl = Time.realtimeSinceStartup - w0; int left0 = pr.Waiting; if (old) ends.Invoke(pr, null);
                            float yaw = fc ? fc.Yaw : 0f; int f0 = Time.frameCount; while (Time.frameCount < f0 + 2) yield return null; float stand = Time.realtimeSinceStartup - w0, t1 = Time.realtimeSinceStartup, tw = -1f; int now = pr.LoadFramePieces; float nowMs = pr.LoadFrameMs;
                            if (hold)
                            {   // the same moment drawn with what is there, once more (what the drawing itself varies), and with every piece there
                                watch = false; Time.timeScale = 0f; int wait = old ? pr.Waiting : pr.WaitingFromLoad; string xt = up ? "_up" : old ? "_old" : ""; if (up) { if (fc) fc.enabled = false; Cam().transform.position += Vector3.up * 12f; } var a = Shot("early" + xt, "the first moment after the load"); var a2 = Shot("again" + xt, "the same moment again"); pr.Flush(); O.Valley.Chunks.Flush(); var b = Shot("whole" + xt, "the same moment, every piece drawn"); Time.timeScale = 1f; if (up && fc) fc.enabled = true;
                                int D(Color32[] x, Color32[] y, int over) { int c = 0; for (int i = 0; i < x.Length; i++) if (Mathf.Max(Mathf.Abs(x[i].r - y[i].r), Mathf.Max(Mathf.Abs(x[i].g - y[i].g), Mathf.Abs(x[i].b - y[i].b))) > over) c++; return c; }
                                int[] rows = new int[720]; for (int i = 0; i < Px; i++) if (Mathf.Max(Mathf.Abs(a[i].r - b[i].r), Mathf.Max(Mathf.Abs(a[i].g - b[i].g), Mathf.Abs(a[i].b - b[i].b))) > 6) rows[i / 1280]++; int lo = System.Array.FindIndex(rows, r => r > 0), hi = System.Array.FindLastIndex(rows, r => r > 0);
                                Differ(a, b, out int mx); Differ(a, a2, out int mx2); Say($"NEARPIC {k}, {many}, {how}: {wait} pieces still to come; between the first moment and every piece drawn {D(a, b, 6)} pixels of {Px} differ by more than 6 of 255, {D(a, b, 15)} by more than 15, most {mx} (picture rows {lo}-{hi} from the bottom); the same picture twice: {D(a, a2, 6)}, most {mx2}; {Eye()}"); yield return Pass(1f); continue;
                            }
                            var fs = new List<float>(); bool s3 = false;
                            while (Time.realtimeSinceStartup - t1 < 60f && (tw < 0f || Time.realtimeSinceStartup - t1 < 3.2f))
                            {
                                if (how.StartsWith("goes")) O.Move.Place(Ground(home + side * Mathf.Min(60f, 5f * (Time.realtimeSinceStartup - t1))), 0f); float t = Time.realtimeSinceStartup - t1; if (turn && fc && t < 1.2f) fc.ResetView(yaw + 360f * Mathf.Min(1f, t)); yield return null; if (tw < 0f) fs.Add(Time.unscaledDeltaTime * 1000f); t = Time.realtimeSinceStartup - t1;
                                if (tw < 0f && (old ? pr.Waiting < 30 : pr.WaitingFromLoad == 0)) tw = t; if (!s3 && how == "stands still" && t > 3f) { s3 = true; watch = false; Shot("3s", "3 s after the load"); watch = true; }
                            }
                            watch = false; fs.Sort(); bool ok = slabs == 0 && close == 0; if (!old && !ok) bad = true;
                            Say($"NEARLOAD {k}, {many}, {how}: the picture stands {stand:0.00} s (the load itself {wl:0.00}); {left0} pieces waited{(old ? "" : $", {now} drawn in the loading frame in {nowMs:0} ms, most in one frame later {pr.LoadLaterMost}, longest {pr.LoadLaterMs:0.0} ms")}; the last one drawn {tw:0.0} s later, frames until then middle {fs[fs.Count / 2]:0} ms, worst {fs[fs.Count - 1]:0}; {(old ? "(the old way)" : ok ? "ok" : "NOT")}: in view without their piece: slabs {slabs} at most, in {slabPics} of {pics} pictures; nearer than 58 m {close}; plain ground {plain}{(plain > 0 ? $", the nearest {plainM:0} m off" : "")}");
                        }
                    }
                    UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= After; Say($"NEARLOAD {k}: {(bad ? "FAILED" : "PASSED")}"); File.Delete(file); S.onHim = true; if (fc) fc.enabled = false;
                }
                // LOAD-1 item 3: he walks off until the tracks' land has left, and walks back at 5 m/s: soft edges, waiting pieces, frames
                IEnumerator WalkBack(int n)
                {
                    const System.Reflection.BindingFlags P = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var tp = typeof(GE.Survival.Core.SnowPrints); var blocks = (GE.Survival.Core.PrintBlocks)tp.GetField("press", P).GetValue(pr); var key = tp.GetMethod("Key", P);
                    for (int i = 0; i < 4; i++) yield return Send(n, 22f + 6f * i, 16f); rig.Clear(); yield return Pass(4f); var at = body.position; S.onHim = false; yield return Pass(2f); int Q = 301 * 301;
                    (bool[] rim, float[] raw, float[] said) Read() { var b = new bool[Q]; var a = new float[Q]; var d = new float[Q]; var D = pr.Data; for (int q = 0; q < Q; q++) { float x = at.x - 15f + q % 301 * 0.1f, z = at.z - 15f + q / 301 * 0.1f; int fi = Mathf.RoundToInt((x - D.Origin.x) / pr.Fine), fj = Mathf.RoundToInt((z - D.Origin.y) / pr.Fine); b[q] = blocks.IsRim((long)key.Invoke(pr, new object[] { fi, fj })); a[q] = pr.PressAt(fi, fj); d[q] = pr.PressDepth(x, z); } return (b, a, d); }
                    var r0 = Read(); int rims0 = blocks.Rims, pts0 = pr.PressedPoints, hid0 = pr.HiddenPoints; float gone = 0f, m = 0f; int pLast = pts0, hLast = hid0; var o = new List<string>();
                    while (m < 700f && (gone == 0f || m < gone + 40f)) { m += 20f * Mathf.Min(Time.deltaTime, 0.05f); O.Move.Place(Ground(at + side * m), 0f); yield return null; if (pr.HiddenPoints != hLast) { o.Add($"{m:0} m {pr.HiddenPoints}"); hLast = pr.HiddenPoints; } if (gone == 0f && pr.HiddenPoints == 0) gone = m; }
                    Say($"WALKBACK {k}: {pts0} pressed points of which {rims0} soft edge, {hid0} hidden; he walks off, hidden points left at: {string.Join(", ", o)}; all gone at {gone:0} m (0 = never)");
                    o.Clear(); var fr = new List<float>(); int most = 0; float mostAt = 0f, since = -1f, lastAt = 0f, t0 = Time.realtimeSinceStartup; bool shot = false; hLast = pr.HiddenPoints;
                    while (m > 0f)
                    {
                        m = Mathf.Max(0f, m - 5f * Mathf.Min(Time.deltaTime, 0.05f)); O.Move.Place(Ground(at + side * m), 0f); yield return null; int w = pr.Waiting; fr.Add(Time.unscaledDeltaTime * 1000f);
                        if (pr.HiddenPoints != hLast) { o.Add($"{m:0} m {pr.HiddenPoints - hLast:+0;-0} hidden, {w} waiting"); hLast = pr.HiddenPoints; }
                        if (w > most) { most = w; mostAt = m; } if (w > 0) { if (since < 0f) since = Time.realtimeSinceStartup; lastAt = m; } else if (since >= 0f) { o.Add($"drawn after {Time.realtimeSinceStartup - since:0.0} s, at {m:0} m"); since = -1f; }
                        if (!shot && w > 200) { shot = true; var eye = Ground(at + side * m) + Vector3.up * 2f + side * 3f; Tag($"back_{k}_waiting", $"Walking back, {m:0} m from the tracks' middle, {w} pieces waiting"); Grab(eye, at, $"back_{k}_waiting"); }
                    }
                    fr.Sort(); Say($"WALKBACK {k}: back at 5 m/s: {string.Join("; ", o)}; most waiting {most} at {mostAt:0} m, the last waiting piece at {lastAt:0} m from the middle; frames middle {fr[fr.Count / 2]:0.0} ms, worst {fr[fr.Count - 1]:0.0}, {fr.Count} frames in {Time.realtimeSinceStartup - t0:0} s");
                    var r1 = Read(); int dif = 0, were = 0, raw = 0; float far = 0f; for (int q = 0; q < Q; q++) { if (Mathf.Abs(r1.raw[q] - r0.raw[q]) > 0.001f) raw++; float e = Mathf.Abs(r1.said[q] - r0.said[q]); if (e > 0.001f) { dif++; if (r0.rim[q]) were++; far = Mathf.Max(far, e); } }
                    Say($"WALKBACK {k}: soft edge points {rims0} -> {blocks.Rims}, pressed {pts0} -> {pr.PressedPoints}, hidden {hid0} -> {pr.HiddenPoints}; {dif} of {Q} points read another trodden depth, most {far * 1000f:0.0} mm; {were} of them were soft edge; the stored depth differs at {raw}");
                    yield return Pass(2f); Tag($"back_{k}_whole", "Back at the tracks, every piece drawn"); Grab(cam, look, $"back_{k}_whole"); S.onHim = true;
                }
                // one charge left to itself, then charge after charge: the frame against how much snow is trodden anew and how many machines still walk
                IEnumerator Slow(int n)
                {
                    WatchBeamRig.Hide = true; var c = Cam(); c.transform.position = cam; c.transform.LookAt(look); var rt = RenderTexture.GetTemporary(2560, 1440, 24, RenderTextureFormat.DefaultHDR); var old = c.targetTexture; c.targetTexture = rt; var was = new Vector3[rig.Pos.Length];
                    foreach (bool again in new[] { false, true, false })
                    {
                        string o = ""; yield return Send(n, 30f, 3f); rig.Frozen = false; for (int b = 0; b < 8; b++)
                        {
                            if (again && b > 0) { yield return Send(n, 30f, 3f); rig.Frozen = false; } var fs = new List<float>(); int f0 = Time.frameCount, r0 = pr.Rebuilds; float t1 = Time.time, u = t1 + 6f, sw = 0f; System.Array.Copy(rig.Pos, was, was.Length);
                            while (Time.time < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); if (cb) { cb.Health = 100f; if (cb.Warmth < cb.Cold.shiverAt + 5f) cb.Warmth = 100f; } if (Time.frameCount != f0) { f0 = Time.frameCount; fs.Add(Time.unscaledDeltaTime * 1000f); sw += rig.UpdateMs; } yield return null; }
                            int go2 = 0, al = 0; for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i)) { al++; if (Flat(rig.Pos[i] - was[i]).magnitude > 1f) go2++; } fs.Sort(); o += $"\n      {b * 6}-{b * 6 + 6} s: middle {fs[fs.Count / 2]:0.0} ms, {pr.Rebuilds - r0} pieces drawn anew, {go2} of {al} machines moved over 1 m, swarm's own processor time {sw / Mathf.Max(1, fs.Count):0.0} ms";
                        }
                        Say($"SLOW {k}, {n} machines, {(again ? "a new charge before each block" : "ONE charge left to itself")}:{o}");
                    }
                    c.targetTexture = old; RenderTexture.ReleaseTemporary(rt); WatchBeamRig.Hide = false; rig.Clear(); yield return Pass(1f);
                }
                if (tracks)
                {
                    QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; int most = new SleeperSettings().maxAlive; S.onHim = true; yield return Pass(5f); Say($"shadow picture {S.shadowPx}, smooth {S.smooth}; {J()}");
                    if (prints)
                    {
                        if (load) { if (back) yield return WalkBack(most); else if (times) yield return NearLoads(most); else { yield return Split(most); if (!split) yield return BigLoad(most); } S.onHim = false; Machine = null; rig.Clear(); yield return Pass(4f); Object.Destroy(go); if (cb) cb.Hold = false; forced = keep; yield break; }
                        if (saveOnly) { yield return Send(most, 22f, 20f); yield return SaveLoad(); S.onHim = false; Machine = null; rig.Clear(); yield return Pass(4f); Object.Destroy(go); if (cb) cb.Hold = false; forced = keep; yield break; }
                        yield return Looks("alone", true); yield return Prices("he alone"); yield return Send(6, 22f, 14f); rig.Frozen = true; yield return Looks("raid6", false); rig.Frozen = false; if (k == "day") yield return Slow(most); else yield return Send(most, 22f, 20f);
                        yield return Send(most, 22f, 16f); rig.Frozen = true; yield return Pass(2f); yield return Prices($"{most} machines"); rig.Frozen = false; yield return SaveLoad();
                        S.onHim = false; Machine = null; rig.Clear(); yield return Pass(4f); Object.Destroy(go); if (cb) cb.Hold = false; forced = keep; yield break;
                    }
                    if (live)
                    {
                        Memory("before the raid"); rig.Frozen = false; yield return Send(most, 22f, 20f); foreach (bool lit in new[] { false, true }) yield return Treading(most, lit); yield return Pass(3f); Memory("after it");
                        rig.Clear(); yield return Pass(2f); yield return Moving(); S.onHim = false; Machine = null; rig.Clear(); yield return Pass(4f); Object.Destroy(go); if (cb) cb.Hold = false; forced = keep; yield break;
                    }
                    yield return Counts("0 machines, before the raid");
                    {   // the raid while it runs: how much is joined then, and what joining costs
                        rig.Frozen = false; rig.Clear(); yield return Send(most, 22f, 20f); float u = Time.time + 20f; double lo = 0; int m = 0, f0 = Time.frameCount, most2 = 0; var js = new List<float>(); while (Time.time < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); if (cb) cb.Health = 100f; if (Time.frameCount != f0) { f0 = Time.frameCount; var j = pr.JoinState; lo += j.loose; most2 = Mathf.Max(most2, j.loose); if (j.ms > 0f) js.Add(j.ms); m++; } yield return null; }
                        js.Sort(); Say($"LIVE {k}, {most} machines treading: {J()}; by themselves on average {lo / m:0}, at most {most2}; a sheet was made in {js.Count} of {m} frames, middle {(js.Count > 0 ? js[js.Count / 2] : 0f):0.00} ms, worst {(js.Count > 0 ? js[js.Count - 1] : 0f):0.00} ms");
                    }
                    rig.Frozen = true; yield return Pass(3f); yield return Counts($"{most} machines"); Time.timeScale = 0f; for (int i = 0; i < 6; i++) yield return null; Alike($"{most} machines"); Time.timeScale = 1f;
                    rig.Clear(); yield return Pass(2f); yield return Counts("0 machines, the raid's tracks left"); Time.timeScale = 0f; for (int i = 0; i < 6; i++) yield return null; Alike("tracks left"); Time.timeScale = 1f;
                    yield return Moving(); S.onHim = false; Machine = null; rig.Clear(); yield return Pass(4f); Object.Destroy(go); if (cb) cb.Hold = false; forced = keep; yield break;
                }
                QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; S.onHim = false; yield return Pass(4f);
                int max = new SleeperSettings().maxAlive, wave = Mathf.RoundToInt(new SleeperSettings().wave.y); Say($"RAID: a wave is at most {wave}, alive at once at most {max}; first raid {40}");
                foreach (int n in new[] { 0, wave, 20, 60, max })
                {
                    yield return Send(n, 22f, n == 0 ? 1f : 16f); S.onHim = true; yield return Pass(4f); var (a, b) = In(); Say($"--- {k}, {n} alive: {a} within 6 m of him, {b} in the shadow picture's box; blocked {B.Blocked}, hunters {rig.Chasers}");
                    if (n != wave) foreach (var (w, h) in new[] { (1920, 1080), (2560, 1440) }) yield return Cost($"{k}, {n} machines", w, h, cam, look, () => { });
                    else yield return Cost($"{k}, {n} machines", 2560, 1440, cam, look, () => { });
                    yield return Verts($"{n} machines");
                    foreach (var (w, h) in new[] { (1920, 1080), (2560, 1440) }) yield return Frames($"{n} machines", w, h, 10f);
                }
                // all of them far out of the pool: what the picture still pays for them
                yield return Send(max, 45f, 0.1f); rig.Frozen = true; S.onHim = true; yield return Pass(3f); { var (a, b) = In(); Say($"--- {k}, {max} held 45 m off: {a} within 6 m, {b} in the box"); } yield return Verts($"{max} machines far off"); yield return Cost($"{k}, {max} machines far off", 2560, 1440, cam, look, () => { });
                rig.Clear(); yield return Pass(1f); yield return Verts("machines gone, their tracks left"); yield return Cost($"{k}, machines gone, their tracks left", 2560, 1440, cam, look, () => { }); yield return Frames("machines gone, their tracks left", 2560, 1440, 10f);
                {   // the same frozen moment through the wide and the close-cut picture
                    yield return Send(20, 22f, 16f); rig.Frozen = true; Time.timeScale = 0f; for (int i = 0; i < 4; i++) yield return null; WatchBeamRig.ProbeWide = true; for (int i = 0; i < 4; i++) yield return null; var w1 = Grab(cam, look, "x1"); for (int i = 0; i < 4; i++) yield return null; var w2 = Grab(cam, look, "x2"); WatchBeamRig.ProbeWide = false; for (int i = 0; i < 4; i++) yield return null; var c1 = Grab(cam, look, "x3"); Time.timeScale = 1f;
                    int Big(Color32[] p, Color32[] q) { int c = 0; for (int i = 0; i < p.Length; i++) if (Mathf.Max(Mathf.Abs(p[i].r - q[i].r), Mathf.Abs(p[i].g - q[i].g)) > 6) c++; return c; } int d0 = Differ(w1, w2, out int m0), d1 = Differ(w2, c1, out int m1); Say($"CUT {k}: wide against itself {d0} pixels differ (most {m0}, over 6: {Big(w1, w2)}); wide against close-cut {d1} (most {m1}, over 6: {Big(w2, c1)}) of {w1.Length}");
                }
                // the picture's size: alone and in the raid, and what each part weighs
                int px0 = S.shadowPx;
                foreach (int n in new[] { 0, 60 })
                {
                    yield return Send(n, 22f, n == 0 ? 1f : 16f); rig.Frozen = true; yield return Pass(1f); yield return Verts($"{n} machines, before the sizes"); yield return Cost($"SIZE {k} {n} machines: only the pool on the screen", 2560, 1440, cam, look, () => { }, 0); yield return Cost($"SIZE {k} {n} machines: only the surface directions", 2560, 1440, cam, look, () => { }, 4, false);
                    foreach (int s in new[] { 2048, 1024, 512, 256 }) { S.shadowPx = s; yield return Pass(0.3f); yield return Cost($"SIZE {k} {n} machines, {s}: all", 2560, 1440, cam, look, () => { }); yield return Cost($"SIZE {k} {n} machines, {s}: the empty picture", 2560, 1440, cam, look, () => { }, 1, false); yield return Cost($"SIZE {k} {n} machines, {s}: the picture with all in it", 2560, 1440, cam, look, () => { }, 2, false); }
                    S.shadowPx = px0;
                }
                // his shadow close up at each size, alone, then with some machines
                var f = Flat(B.Rays).normalized; var ac = Vector3.Cross(Vector3.up, f); if (Vector3.Dot(ac, cam - body.position) < 0f) ac = -ac; float len = 1.8f * new Vector2(B.Rays.x, B.Rays.z).magnitude / Mathf.Max(0.05f, -B.Rays.y); Vector3 mid = body.position + f * Mathf.Min(len * 0.55f, 3.5f); mid.y = rig.Host.Ground.SurfaceHeight(mid.x, mid.z);
                rig.Clear(); yield return Pass(1f); Say($"his shadow is {len:0.0} m long");
                foreach (int s in new[] { 2048, 1024, 512, 256 }) { S.shadowPx = s; yield return Pass(0.4f); Tag($"size_{k}_{s}", $"Shadow picture {s} x {s}"); Grab(mid + ac * 2.6f + Vector3.up * 2.1f, mid + Vector3.up * 0.25f, $"size_{k}_{s}"); }
                yield return Send(20, 22f, 16f); rig.Frozen = true; yield return Pass(0.5f);
                foreach (int s in new[] { 2048, 1024, 512, 256 }) { S.shadowPx = s; yield return Pass(0.4f); Tag($"sizeraid_{k}_{s}", $"20 machines, shadow picture {s} x {s}"); Grab(cam, look, $"sizeraid_{k}_{s}"); } S.shadowPx = px0;
                // the raid itself: 20 and the largest number, and each machine's lit and dark faces
                foreach (int n in new[] { 20, max })
                {
                    yield return Send(n, 22f, n > 20 ? 45f : 20f); rig.Frozen = true; yield return Pass(0.3f); var (a, b) = In(); foreach (var (v, at, lk) in new[] { ("a", cam, look), ("b", body.position + side * 7f + Vector3.up * 3f, body.position + Vector3.up * 0.4f), ("c", body.position + f * 10f + ac * 3f + Vector3.up * 5.5f, body.position) })
                    {
                        Tag($"raid_{k}_{n}_{v}", $"{n} machines, {a} within 6 m of him"); var px = Grab(at, lk, $"raid_{k}_{n}_{v}"); double[] sum = new double[2]; int[] cnt = new int[2]; var ct = Quaternion.Inverse(Quaternion.LookRotation(lk - at)); float fl = 360f / Mathf.Tan(Cam().fieldOfView * 0.5f * Mathf.Deg2Rad);
                        for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i) && Off(rig.Pos[i]) < 4f)
                        {
                            var bm = rig.BodyM; var q = Quaternion.Euler(0f, rig.Yaw(i), 0f); var c = rig.Pos[i] + Vector3.up * (rig.BellyM + bm.z * 0.5f); foreach (var (d, e) in new[] { (Vector3.forward, bm.x), (Vector3.back, bm.x), (Vector3.left, bm.y), (Vector3.right, bm.y), (Vector3.up, bm.z) })
                            { var nn = q * d; var p = c + nn * e * 0.5f; if (Vector3.Dot(nn, at - p) < 0.3f) continue; float g = -Vector3.Dot(nn, B.Rays); int s = g > 0.35f ? 0 : g < -0.1f ? 1 : -1; if (s < 0) continue; var z = ct * (p - at); if (z.z < 0.5f) continue; int x = (int)(640f + z.x / z.z * fl), y = (int)(360f + z.y / z.z * fl); if (x < 1 || y < 1 || x > 1278 || y > 718) continue; var o = px[y * 1280 + x]; sum[s] += 0.2126 * o.r + 0.7152 * o.g + 0.0722 * o.b; cnt[s]++; }
                        }
                        Say($"FACES {k} {n} view {v}: toward the eye {(cnt[0] > 0 ? sum[0] / cnt[0] : -1):0} ({cnt[0]} faces), away {(cnt[1] > 0 ? sum[1] / cnt[1] : -1):0} ({cnt[1]}) of 255");
                    }
                }
                yield return Moving();
                S.onHim = false; Machine = null; rig.Clear(); yield return Pass(4f); Say($"after release: picture held {B.Pictured}, drawn {WatchBeamRig.ProbeCopies}"); Object.Destroy(go); if (cb) cb.Hold = false; forced = keep;
            }
            // the self-lock: how long a pass of the search light is on him, then the test itself with real walking and sprinting
            IEnumerator Self()
            {
                var fr = Ground(land + side * 3f); O.Move.Place(fr, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Pass(6f); float t0s = Time.time, s0 = -1f, best2 = 0f, sum = 0f; int n = 0; string all = ""; Time.timeScale = 3f; Time.captureDeltaTime = 0.02f;
                while (Time.time - t0s < 200f) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); if (cb && (cb.Warmth < cb.Cold.shiverAt + 5f || cb.Health < 99.5f)) { cb.Warmth = 100f; cb.Health = 100f; } if (B.InSearch) { if (s0 < 0f) s0 = Time.time; } else if (s0 >= 0f) { float d = Time.time - s0; s0 = -1f; n++; sum += d; best2 = Mathf.Max(best2, d); all += $" {d:0.00}"; } yield return null; }
                Time.timeScale = 1f; Say($"SELF-LOCK: he stood still 200 s (4 sweeps): the search light was on him {n} times, {sum:0.0} s in all, longest {best2:0.00} s; each:{all}");
                S.autoLock = true; float a0 = Time.time; bool wasF = fc && fc.enabled; if (fc) fc.enabled = true; while (!S.onHim && Time.time - a0 < 200f) yield return Pass(0.02f); Say($"   toggle on: {(S.onHim ? "locked by itself" : "did NOT lock")} after {Time.time - a0:0.0} s"); if (!S.onHim) { S.autoLock = false; Time.captureDeltaTime = 0f; yield break; }
                yield return Pass(2f); Time.captureDeltaTime = 0f; string was = forced; forced = "time, place; the self-lock test is ON; light's follow speed on the slider at 1.2 m/s (default 2.3); "; S.followMps = 1.2f; void Eye(string nm, string what) { Tag(nm, what); var c = Cam().transform; Grab(c.position, c.position + c.forward * 10f, nm); } Eye("self_1", "Locked by itself, 2 s after, he stands");
                GateInput.Begin(); yield return null; yield return null; var go = body.position; float far2 = 0f; bool held = true;
                IEnumerator Go(Vector3 to, float max, bool sprint, bool stopAtRelease) { if (sprint) GateInput.Hold(UnityEngine.InputSystem.Key.LeftShift, true); var w = GateInput.WalkTo(fc, body, to, 1f, max); float g0 = Time.time, x0 = -1f; var p0 = body.position; far2 = 0f; bool shot = !S.onHim; while (w.MoveNext()) { if (w.Current is IEnumerator tail) { while (tail.MoveNext()) yield return null; } else yield return null; float off = Flat(body.position - B.LandAt).magnitude; far2 = Mathf.Max(far2, off); if (x0 < 0f && off > S.radiusM) x0 = Time.time - g0; if (sprint && !shot && off > S.radiusM + 1f && S.onHim) { shot = true; Eye("self_3", "He gets out of the light"); } if (!S.onHim && stopAtRelease) { Say($"   let go {Time.time - g0:0.0} s after he set off ({Flat(body.position - p0).magnitude:0} m, {Flat(body.position - p0).magnitude / (Time.time - g0):0.0} m/s); he left the light at {x0:0.0} s"); break; } if (cb && cb.Health < 99.5f) cb.Health = 100f; } held = S.onHim; if (sprint) GateInput.Hold(UnityEngine.InputSystem.Key.LeftShift, false); }
                float w0 = Time.time; yield return Go(go + side * 14f, 20f, false, false); Say($"   he walked {Flat(body.position - go).magnitude:0} m in {Time.time - w0:0.0} s = {Flat(body.position - go).magnitude / (Time.time - w0):0.0} m/s, the light follows at {S.followMps:0.0}: {(held ? "still locked" : "LET GO")}, farthest {far2:0.0} m from the middle"); Eye("self_2", "He walks, the light follows");
                yield return Go(body.position + side * 60f, 30f, true, true); if (held) Say($"   Shift held: NOT let go, farthest {far2:0.0} m, outside {B.OutFor:0.0} s"); GateInput.End(); S.autoLock = false; S.onHim = false; yield return Pass(2f); Values("day, after the self-lock let go"); forced = was; if (fc) fc.enabled = wasF;
            }
            // he stands past his own track, so the prints of a 7 m walk lie in the light
            IEnumerator Stand(bool walk)
            {
                O.Move.Place(land, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Pass(10f); feet = body.position;
                if (walk)
                {
                    GateInput.Begin(); yield return null; yield return null; var fr = body.position; var w = GateInput.WalkTo(fc, body, fr + side * 6f, 0.8f, 20f); while (w.MoveNext()) { if (w.Current is IEnumerator tail) { while (tail.MoveNext()) yield return null; continue; } yield return null; }
                    GateInput.End(); Say($"he walked {Flat(body.position - fr).magnitude:0.0} m along the view line, then was put back"); O.Move.Place(land + side * 1.5f, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Pass(6f); feet = body.position;
                }
                cam = feet - side * 5f + Vector3.up * 2.6f; look = feet + side * 6f + Vector3.up * 1.2f; wide = feet - side * 20f + Vector3.up * 11f;
            }
            void Pic(string name, string what, bool both) { Tag(name, what); var px = Grab(cam, look, name); if (both) { Tag(name + "_wide", what); Grab(wide, feet, name + "_wide"); } Say($"{name}: light {Vector3.Distance(B.LandAt, body.position):0.00} m from his feet, lock {B.Lock:0.00}, strength {B.Strength:0.00}, view x{B.DimNow:0.00}; ground by him {Patch(px, 0.56f, 0.6f, 0.36f, 0.42f):0}, ground near {Patch(px, 0.6f, 0.75f, 0.05f, 0.15f):0}, far snow {Patch(px, 0.3f, 0.7f, 0.72f, 0.8f):0}, sky {Patch(px, 0.55f, 0.8f, 0.9f, 0.99f):0}"); }
            void Search(string k, string when) { var at = feet - side * 5f + Vector3.up * 2.6f; Same($"search_{k}", $"Searching, {when}", at, R.BeamLandAt); Values($"{k}, {when}"); }
            foreach (var k in new[] { "day", "night" })
            {
                hour = k == "day" ? 13f : 0f; yield return Stand(k == "day");
                if (k == "night") { Time.timeScale = 4f; float w0 = Time.time; while (Time.time - w0 < 400f && !(O.Snow.Weather.Kind != WeatherKind.Clear && Time.time - w0 > 230f)) yield return Pass(0.5f); Time.timeScale = 1f; forced = "time (night wait at 4x), camera, place; "; yield return Pass(8f); yield return Stand(true); }
                Say($"--- {k}: {O.Clock.Face}, {Sky()}"); if (fc) fc.enabled = false; if (raid) { yield return Raid(k); if (fc) fc.enabled = true; continue; } Search(k, "before any lock-on");
                if (k == "day")
                {
                    if (fc) fc.enabled = true; string St() => $"open {B.PanelOpen}, locked {S.onHim}, blocker {(S.blocker ? "ON" : "off")}, self-lock {(S.autoLock ? "ON" : "off")}"; GateInput.Begin(); yield return null; yield return null; yield return Seconds(0.5f); yield return GateInput.Tap(UnityEngine.InputSystem.Key.Escape); Say($"after Esc the cursor is {Cursor.lockState}");
                    foreach (var b in new[] { "panel", "auto", "auto", "lock", "lock", "block", "block" }) { yield return Press(b, St); yield return Seconds(b == "lock" ? 2f : 0.3f); if (b == "lock") Say($"   2 s later: lock {B.Lock:0.00}, light {Vector3.Distance(B.LandAt, body.position):0.00} m from his feet, strength {B.Strength:0.00}, ribbon colour {R.S.beamColour}"); }
                    foreach (var b in new[] { "panel" }) yield return Press(b, St); GateInput.End(); yield return Pass(4f); if (fc) fc.enabled = false; Values("day, after the panel's locks and releases");
                }
                // the lock as frames, in white
                {
                    string n = $"lock_{k}_white"; float dt0 = Time.captureDeltaTime; Time.captureDeltaTime = 0.02f; string w = "White"; string was = forced; forced += "lock-on pressed; ";
                    Pic(n + "_0", $"{w}: searching, 0.0 s", false); S.onHim = true; float s0 = Time.time; foreach (float u in new[] { 0.4f, 0.7f, 1.2f }) { while (Time.time - s0 < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); yield return null; } Pic($"{n}_{u * 10f:0}", $"{w}: {u:0.0} s after lock-on", false); }
                    Time.captureDeltaTime = dt0; yield return Pass(3f); Pic($"near_{k}_white", "White, 6 m, locked on him", true);
                    { yield return Cost($"on him, {k}, {O.Snow.Weather.Kind}", 1920, 1080, cam, look, () => { }); yield return Cost($"on him, {k}, {O.Snow.Weather.Kind}", 2560, 1440, cam, look, () => { }); if (fc) fc.enabled = false; }
                    yield return Strengths(k); S.onHim = false; yield return Pass(4f); forced = was;
                }
                Search(k + "_after", "after release"); if (k == "day") yield return Rules();
                if (!Full) { if (fc) fc.enabled = true; Values(k + ", at the end"); continue; } // the far stills and the self-lock: closed, unchanged
                if (k == "day") yield return Self(); if (fc) fc.enabled = true; bool got = false; string f0 = forced; forced = "time, camera, place, light put there (search ribbon hidden by it), no death while put there; ";
                foreach (var (d, st, ld) in spots)
                {
                    if (d > 900f && got) continue; var f2 = Flat(ld - st).normalized; float yw = Mathf.Atan2(f2.x, f2.z) * Mathf.Rad2Deg; int dead = cb ? cb.Deaths : 0; if (cb) cb.Hold = true; O.Move.Place(st, yw); yield return Pass(4f); O.Move.Place(Ground(st), yw); yield return Pass(8f); if (cb) cb.Hold = false; if (cb && cb.Deaths > dead) Say($"   he died being put there: {cb.Cause}"); var ft = body.position; if (Flat(ft - st).magnitude > 15f) { Say($"{d:0} m: he left this place {st:0}, now at {ft:0}, dying {(cb ? cb.Dying : false)}"); continue; } if (d > 900f) got = true;
                    var at = ft - f2 * 5f + Vector3.up * 2.6f; var lk = ld + Vector3.up * (d * 0.06f); Say($"he stands {Vector3.Distance(ft, ld):0} m from the light: {Sky()}");
                    float dim0 = S.foundDim; S.foundDim = 0f; // he is not in this light: no dimming in the far stills
                    { const string c = "White"; Tag($"far{d:0000}_{k}_{c}_on", $"White, 6 m, from {d:0} m"); yield return Pair($"far{d:0000}_{k}_{c}", at, lk, () => { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); WatchBeamRig.Set(R.EyeAt, ld, S.radiusM * 2f, S.white, 1f, true); }, $"{k}, {c}"); }
                    WatchBeamRig.Release(); S.foundDim = dim0; yield return Pass(0.5f);
                }
                forced = f0; yield return Pass(3f); Values(k + ", at the end");
            }
            Done(0);
        }
    }
}
