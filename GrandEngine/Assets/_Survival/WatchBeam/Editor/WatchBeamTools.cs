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
        public static void PrepareAndQuit()
        {   // the import does not compile the passes for the card: do it here, so a broken one never reaches a window (it draws magenta)
            Prepare(); var sh = Resources.Load<Shader>("WatchBeam/WatchBeamLight"); int bad = 0; if (!sh) { Debug.LogError("Shader error: WatchBeamLight is missing"); bad++; }
            else { var m = new Material(sh); for (int i = 0; i < sh.passCount; i++) ShaderUtil.CompilePass(m, i, true); foreach (var x in ShaderUtil.GetShaderMessages(sh)) if (x.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) { Debug.LogError($"Shader error in WatchBeamLight: {x.message} line {x.line}"); bad++; } Debug.Log($"WATCHBEAM: {sh.passCount} shader passes compiled, {bad} errors"); }
            EditorApplication.Exit(bad == 0 ? 0 : 3);
        }
        [MenuItem("GE/WatchBeam/Switch ON (the gaze lights the snow)")] static void On() => Switch(true);
        [MenuItem("GE/WatchBeam/Switch OFF (as before)")] static void Off() => Switch(false);
        static void Switch(bool on) { var s = Prepare(); s.on = on; EditorUtility.SetDirty(s); AssetDatabase.SaveAssets(); Debug.Log("WATCHBEAM: the switch is " + (on ? "ON" : "OFF")); }

        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static string dir; static int seedWas;
        static TerrainOne T; static OneRig O; static CrashWatchRig R; static WatchBeamRig B => WatchBeamRig.I;
        public static void ProbeAndQuit()
        {
            dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/watchbeam/")); Directory.CreateDirectory(dir); File.WriteAllText(dir + "facts.txt", "");
            CwTools.Prepare(); CrashWatchRig.ForceOn = true; WatchBeamRig.ForceOn = true; var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; // in memory only
            EditorSceneManager.OpenScene(ScenePath); running = true; jobs.Clear(); jobs.Push(RunLock()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code) { running = false; GateInput.End(); EditorApplication.update -= Step; LoopSceneTools.Land().seed = seedWas; CrashWatchRig.ForceOn = WatchBeamRig.ForceOn = false; WatchBeamRig.ProbeFog = null; CrashWatchRig.HideBeam = false; Say("exit " + code); EditorApplication.Exit(code); }
        static void Step()
        {
            if (!running) return; if (EditorApplication.timeSinceStartup - t0 > 1200) { Say("TIMEOUT"); Done(2); return; } if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            GateInput.Tick(); try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); } catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }
        static void Say(string s) { Debug.Log("WBPROBE " + s); File.AppendAllText(dir + "facts.txt", s + "\n"); }
        static IEnumerator Seconds(float s) { float u = Time.time + s; while (Time.time < u) yield return null; }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static Vector3 Ground(Vector3 p) { p.y = T.Gen.Height(p.x, p.z); return p; }
        static Camera Cam() => T.Camera ? T.Camera.Cam : Camera.main;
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
            var a = Grab(at, look, name + "_with"); var a2 = Grab(at, look, name + "_again"); B.gameObject.SetActive(false); var b = Grab(at, look, name + "_without"); B.gameObject.SetActive(true); CrashWatchRig.HideBeam = true; var c = Grab(at, look, name + "_noribbon"); CrashWatchRig.HideBeam = false;
            int n1 = Differ(a, a2, out int m1), n2 = Differ(a, b, out int m2), n3 = Differ(a, c, out int m3); int drawn = 0; foreach (var r in B.GetComponentsInChildren<MeshRenderer>()) if (r.enabled) drawn++;
            Say($"SAME {name} ({O.Clock.Face}, {O.Snow.Weather.Kind}): with against without: {n2} of {a.Length} pixels differ, most {m2}/255; with against with (control): {n1}, most {m1}; the search ribbon itself is {n3} pixels here, most {m3}; WatchBeam draws {drawn} parts, view x{B.DimNow:0.000}, lock {B.Lock:0.00}, beam lands {R.BeamLands} {Vector3.Distance(at, R.BeamLandAt):0} m off");
        }
        static IEnumerator RunLock()
        {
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
                Say($"--- {k}: {O.Clock.Face}, {Sky()}"); if (fc) fc.enabled = false; Search(k, "before any lock-on");
                if (k == "day")
                {
                    if (fc) fc.enabled = true; string St() => $"open {B.PanelOpen}, locked {S.onHim}, test {(S.turnOrange ? "ON" : "off")}, sound {(B.SoundOn ? "PLAYS" : "silent")}, {S.pick}"; GateInput.Begin(); yield return null; yield return null; yield return Seconds(0.5f); yield return GateInput.Tap(UnityEngine.InputSystem.Key.Escape); Say($"after Esc the cursor is {Cursor.lockState}");
                    foreach (var b in new[] { "panel", "lock", "lock", "turn", "lock" }) { yield return Press(b, St); yield return Seconds(b == "lock" ? 2f : 0.3f); if (b == "lock") Say($"   2 s later: lock {B.Lock:0.00}, light {Vector3.Distance(B.LandAt, body.position):0.00} m from his feet, strength {B.Strength:0.00}, ribbon colour {R.S.beamColour}"); }
                    foreach (var b in new[] { "lock", "turn", "panel" }) yield return Press(b, St); GateInput.End(); yield return Pass(4f); if (fc) fc.enabled = false; Values("day, after the panel's locks and releases");
                }
                // the lock as frames, white and the orange test
                foreach (bool or in new[] { false, true })
                {
                    string n = $"lock_{k}_{(or ? "orange" : "white")}"; S.turnOrange = or; float dt0 = Time.captureDeltaTime; Time.captureDeltaTime = 0.02f; string w = or ? "TEST orange" : "White"; string was = forced; forced += "lock-on pressed; ";
                    Pic(n + "_0", $"{w}: searching, 0.0 s", false); S.onHim = true; float s0 = Time.time; foreach (float u in new[] { 0.4f, 0.7f, 1.2f }) { while (Time.time - s0 < u) { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); yield return null; } Pic($"{n}_{u * 10f:0}", $"{w}: {u:0.0} s after lock-on", false); }
                    Time.captureDeltaTime = dt0; yield return Pass(3f); Pic($"near_{k}_{(or ? "orange" : "white")}", $"{(or ? "TEST: orange" : "White")}, 6 m, locked on him", true); if (or) Say($"   the stand-in sound {(B.SoundOn ? "is playing" : "is over")}");
                    if (!or) { yield return Cost($"on him, {k}, {O.Snow.Weather.Kind}", 1920, 1080, cam, look, () => { }); yield return Cost($"on him, {k}, {O.Snow.Weather.Kind}", 2560, 1440, cam, look, () => { }); if (fc) fc.enabled = false; }
                    S.onHim = false; yield return Pass(4f); S.turnOrange = false; forced = was;
                }
                Search(k + "_after", "after release");
                if (fc) fc.enabled = true; bool got = false; string f0 = forced; forced = "time, camera, place, light put there (search ribbon hidden by it), no death while put there; ";
                foreach (var (d, st, ld) in spots)
                {
                    if (d > 900f && got) continue; var f2 = Flat(ld - st).normalized; float yw = Mathf.Atan2(f2.x, f2.z) * Mathf.Rad2Deg; int dead = cb ? cb.Deaths : 0; if (cb) cb.Hold = true; O.Move.Place(st, yw); yield return Pass(4f); O.Move.Place(Ground(st), yw); yield return Pass(8f); if (cb) cb.Hold = false; if (cb && cb.Deaths > dead) Say($"   he died being put there: {cb.Cause}"); var ft = body.position; if (Flat(ft - st).magnitude > 15f) { Say($"{d:0} m: he left this place {st:0}, now at {ft:0}, dying {(cb ? cb.Dying : false)}"); continue; } if (d > 900f) got = true;
                    var at = ft - f2 * 5f + Vector3.up * 2.6f; var lk = ld + Vector3.up * (d * 0.06f); Say($"he stands {Vector3.Distance(ft, ld):0} m from the light: {Sky()}");
                    foreach (var c in new[] { BeamColour.White, BeamColour.Orange }) { S.pick = c; Tag($"far{d:0000}_{k}_{c}_on", $"{(c == BeamColour.White ? "White" : "TEST: orange")}, 6 m, from {d:0} m"); yield return Pair($"far{d:0000}_{k}_{c}", at, lk, () => { O.Clock.Set(CrashWatchRig.HourToT(ck, hour)); WatchBeamRig.Set(R.EyeAt, ld, S.radiusM * 2f, S.Colour, 1f); }, $"{k}, {c}"); }
                    S.pick = BeamColour.White; WatchBeamRig.Release(); yield return Pass(0.5f);
                }
                forced = f0; yield return Pass(3f); Values(k + ", at the end");
            }
            Done(0);
        }
    }
}
