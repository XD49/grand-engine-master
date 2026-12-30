using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // SOOT-1 in the crash world, from the menu's own start. With snow.soot on (a -mySwitches file and -soOn): the one call writes, adds up and keeps its ceilings; digging takes the
    // soot; the days cover it by the rows; a save and load give it back; what it costs; and the stills for the director. Without -soOn: the call does nothing and nothing is kept, drawn or saved.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.SootGate.RunAndQuit -soOut <file> [-soOn -mySwitches <file>] [-soStill <folder>] [-soSeed n]      needs GE_PLAYLOG_TEST=1
    public static class SootGate
    {
        static string file; static bool on; static int bad, lastF; static double t0; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static System.Reflection.PropertyInfo blackUp; static readonly List<string> errors = new List<string>();
        static void Say(string s) { Debug.Log("SOOT " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static bool Has(string n) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), n) >= 0;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            on = Has("-soOn"); { var L = LoopSceneTools.Land(); seedWas = L.seed; if (int.TryParse(Arg("-soSeed"), out int sd)) L.seed = sd; } file = Path.GetFullPath(Arg("-soOut")); Directory.CreateDirectory(Path.GetDirectoryName(file)); File.Delete(file); Say($"=== seed {LoopSceneTools.Land().seed}, snow.soot {(on ? "ON" : "at its default")} ===");
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("GE.Survival.CrashWatch.CrashWatchRestart", false); if (t != null) blackUp = t.GetProperty("BlackUp"); }
            Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; jobs.Push(Run()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Heard(string s, string st, LogType t) { if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) errors.Add(s); }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Check(false, "timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
            try { var j = jobs.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator k) jobs.Push(k); } else { jobs.Pop(); if (jobs.Count == 0) Done(); } }
            catch (System.Exception e) { Check(false, "exception " + e); Done(); }
        }
        static int seedWas;
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; LoopSceneTools.Land().seed = seedWas; Check(errors.Count == 0, $"no error in the log ({errors.Count})"); foreach (var e in errors.Take(6)) Say("  " + e);
            Say(bad == 0 ? "SOOT GATE PASS" : $"SOOT GATE FAIL {bad}"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static IEnumerator Secs(float s) { float t = Time.time; while (Time.time - t < s) yield return null; }
        static void Still(Camera cam, Vector3 eye, Vector3 at, string path)
        {
            var p0 = cam.transform.position; var q0 = cam.transform.rotation; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at - eye)); var rt = new RenderTexture(1600, 900, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = was; cam.transform.SetPositionAndRotation(p0, q0);
            var a = RenderTexture.active; RenderTexture.active = rt; var tx = new Texture2D(1600, 900, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); RenderTexture.active = a; File.WriteAllBytes(path, tx.EncodeToPNG()); Object.DestroyImmediate(tx); rt.Release(); Object.DestroyImmediate(rt); Say("  still " + Path.GetFileName(path));
        }
        static bool HasSoot(string path) { var b = File.ReadAllBytes(path); for (int i = 0; i + 4 < b.Length; i++) if (b[i] == 4 && b[i + 1] == 's' && b[i + 2] == 'o' && b[i + 3] == 'o' && b[i + 4] == 't') return true; return false; }

        // the components that write soot as the game runs, by name (a branch may not have them yet); a new writer gets its name here
        static readonly string[] writerNames = { "GE.Survival.FireScene.FireSoot" };
        static List<MonoBehaviour> Writers() => Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(m => m && System.Array.IndexOf(writerNames, m.GetType().FullName) >= 0).ToList();

        static IEnumerator Run()
        {
            TerrainOne t; OneRig one; while (true) { t = Object.FindAnyObjectByType<TerrainOne>(); one = Object.FindAnyObjectByType<OneRig>(); if (t && t.Ready && one && one.Ready && blackUp != null && !(bool)blackUp.GetValue(null)) break; yield return null; }
            yield return Secs(3f); Check(SnowSoot.On == on, $"snow.soot is {(SnowSoot.On ? "on" : "off")}"); var g = t.Ground; var pl = t.Player.transform; var S = SnowSoot.S; string dir = Path.Combine(Application.temporaryCachePath, "soot"); Directory.CreateDirectory(dir); string sv = Path.Combine(dir, "a.bin"), clean = Path.Combine(dir, "clean.bin");
            // the game's own soot writers: with the row off there must be none. With it on they are taken out and what they wrote is covered, before the clean save: from here on every mark is this gate's own
            var writers = Writers(); if (!on) Check(writers.Count == 0, $"no soot writer in the scene ({writers.Count})");
            else
            {
                Say($"  soot writers in the game: {(writers.Count == 0 ? "none" : string.Join(", ", writers.Select(w => w.GetType().Name)))}; {SnowSoot.Tiles} tiles written before the checks. TAKEN OUT and covered for this gate");
                foreach (var w in writers) Object.Destroy(w); yield return null; SnowSoot.Cover(9f); yield return Secs(3f); Check(Writers().Count == 0 && SnowSoot.Tiles == 0, $"clean snow to start from, and nobody else writes in 3 s: {SnowSoot.Tiles} tiles");
            }
            // flat, deep, unbroken snow away from the crash's own things
            Vector3 spot = Vector3.zero; float best = 1e9f; for (int k = 0; k < 400; k++) { float an = k * 2.4f, r = 130f + k * 0.15f, x = pl.position.x + Mathf.Cos(an) * r, z = pl.position.z + Mathf.Sin(an) * r; if (!g.Contains(x, z)) continue; float h = g.SurfaceHeight(x, z), rough = 0f, least = 9f; for (int q = 0; q < 12; q++) { float qx = x + Mathf.Cos(q * 0.52f) * 3f, qz = z + Mathf.Sin(q * 0.52f) * 3f; rough += Mathf.Abs(g.SurfaceHeight(qx, qz) - h); least = Mathf.Min(least, g.SnowDepth(qx, qz)); } if (Physics.CheckSphere(new Vector3(x, h + 2f, z), 1.8f)) rough += 5f; if (least > 0.25f && rough < best) { best = rough; spot = new Vector3(x, h, z); } }
            Check(best < 1e8f, $"flat deep snow found {Vector3.Distance(spot, pl.position):0} m from him"); Say("  " + one.SaveDebug(clean)); long len0 = new FileInfo(clean).Length;
            if (!on)
            {
                Check(!SnowSoot.Add(spot, 3f, 1f) && SnowSoot.Tiles == 0 && SnowSoot.Read(spot.x, spot.z) == 0f, "the call answers false and keeps nothing"); yield return Secs(1f); Check(Shader.GetGlobalVector("_GE_Soot") == Vector4.zero && Shader.GetGlobalTexture("_GE_SootNear") == null, "the shader is told nothing, no picture is made"); one.SaveDebug(sv); Check(!HasSoot(sv), "the save holds no soot"); yield break;
            }
            float At(float m) => SnowSoot.Read(spot.x + m, spot.z);
            Check(SnowSoot.Add(spot, 3f, 1f), "the call answers true"); Check(At(0f) == 1f && At(1.25f) > 0.98f && At(2.25f) > 0.3f && At(2.25f) < 0.7f && At(3.25f) == 0f, $"full to half the radius, thinning to nothing at it: {At(0f):0.00} {At(1.25f):0.00} {At(2.25f):0.00} {At(3.25f):0.00} at 0, 1.25, 2.25, 3.25 m");
            for (int k = 0; k < 5; k++) SnowSoot.Add(spot, 3f, 1f); Check(At(0f) == 1f, $"six full marks on one place are still {At(0f):0.00}"); SnowSoot.Add(spot, 3f, 4f); Check(At(0f) > 3.9f, $"a mark of 4 on it: {At(0f):0.00}"); SnowSoot.Add(spot, 3f, 0.1f); Check(At(0f) > 3.9f, "a small one after it takes nothing away");
            var sp2 = spot + new Vector3(8f, 0f, 0f); float A2() { float s = 0f; int n = 0; for (float x = -0.5f; x <= 0.5f; x += 0.25f) for (float z = -0.5f; z <= 0.5f; z += 0.25f) { s += SnowSoot.Read(sp2.x + x, sp2.z + z); n++; } return s / n; } for (int k = 0; k < 150; k++) SnowSoot.Add(sp2, 1.5f, 1f / 300f); float half = A2(); Check(Mathf.Abs(half - 0.5f) < 0.08f, $"150 calls of 1/300 add up to {half:0.00} (a fire's slow ash)");
            // digging takes it
            g.Nearest(spot.x, spot.z, out int gi, out int gj); float was = SnowSoot.Read(g.Origin.x + gi * g.Cell, g.Origin.y + gj * g.Cell); g.AddSnow(gi, gj, -0.1f); float now = SnowSoot.Read(g.Origin.x + gi * g.Cell, g.Origin.y + gj * g.Cell); Check(was > 3f && now == 0f, $"10 cm of snow dug away takes its soot: {was:0.00} to {now:0.00}"); g.AddSnow(gi, gj, 0.1f);
            // the days: by the rows, through the game's own clock. FORCED: the rows a hundred times faster, so that seconds tell
            var ns = Object.FindAnyObjectByType<NightScene>(); if (ns) ns.enabled = false; /* FORCED: the night scene puts its own weather back within a frame; it is off from here on */ one.Snow.SetWeatherNow(WeatherKind.Calm); float c0 = S.fadeCalmDay, b0 = S.fadeBlizzardDay, cyc = DayClock.CycleS(one.Clock.S), e = 1.5f; IEnumerator Run2(string what, float row, float[] got) { float a0 = At(e), k0 = one.Clock.T; yield return Secs(6f); float d = Mathf.Repeat(one.Clock.T - k0, cyc) / cyc, w = d * row, h2 = a0 - At(e); got[0] = h2; Check(row == 0f ? h2 == 0f : Mathf.Abs(h2 - w) < 0.06f, $"{what}: {h2:0.000} covered in {d:0.00000} of a day, the row says {w:0.000}"); }
            { var N = Object.FindAnyObjectByType<NightScene>(FindObjectsInactive.Include); if (N && N.Settings.freeDay) { float bz = Mathf.Max(0f, DayClock.NightS(one.Clock.S) - N.Settings.duskCalmMin * 60f) / cyc, day = N.Settings.nightKind == WeatherKind.Blizzard ? bz * b0 + (1f - bz) * c0 : c0; Say($"  an ordinary game day here has {bz * 100f:0} % blizzard (every night, {N.Settings.nightKind}): it covers {day:0.00}, so a full fire ring lasts {1f / day:0.0} ordinary days and the crash is fully black for {3f / day:0.0} and gone after {4f / day:0.0}"); } }
            var o = new float[1]; SnowSoot.Add(spot, 4f, 4f); S.fadeCalmDay = 100f; S.fadeBlizzardDay = 0f; yield return Run2("calm, FORCED row 100", 100f, o); S.fadeCalmDay = 0f; yield return Run2("a row of 0 never fades", 0f, o); S.fadeBlizzardDay = 200f; one.Snow.SetWeatherNow(WeatherKind.Blizzard); yield return null; yield return Run2("blizzard, FORCED row 200", 200f, o); one.Snow.SetWeatherNow(WeatherKind.Calm); S.fadeCalmDay = c0; S.fadeBlizzardDay = b0;
            Say($"  with the rows as they are: a full fire ring (1) is gone after {1f / c0:0.0} calm days or {1f / b0:0.00} days of blizzard; the crash (4) is still fully black after {3f / c0:0.0} calm days and gone after {4f / c0:0.0}, or {4f / b0:0.0} days of blizzard"); Check((4f - 7f * c0) >= 1f, $"the crash's 4 after a week of calm: {4f - 7f * c0:0.00}, still full black");
            // the save
            var far = spot + new Vector3(900f, 0f, 0f); SnowSoot.Add(far, 6f, 2f); var q0 = Enumerable.Range(-12, 25).Select(k => At(k * 0.25f)).ToArray(); int tl = SnowSoot.Tiles; S.fadeCalmDay = 0f; Say("  " + one.SaveDebug(sv)); Check(HasSoot(sv) && !HasSoot(clean), $"the save holds the soot: {SnowSoot.LastSaveBytes} bytes for {tl} tiles of 32 m; the clean save holds none"); SnowSoot.Cover(9f); Check(SnowSoot.Tiles == 0, "FORCED: all covered");
            Say("  " + one.LoadDebug(sv)); yield return Secs(3f); Check(SnowSoot.Tiles == tl && q0.SequenceEqual(Enumerable.Range(-12, 25).Select(k => At(k * 0.25f))) && SnowSoot.Read(far.x, far.z) == 2f, $"the load gives every cell back, the mark 900 m off too ({SnowSoot.Tiles} tiles)"); Say("  " + one.LoadDebug(clean)); yield return Secs(3f); Check(SnowSoot.Tiles == 0, "a save from before it: clean snow"); S.fadeCalmDay = c0;
            // what it costs: the same place burning for 200 frames
            float ms = 0f, top = 0f; for (int k = 0; k < 200; k++) { SnowSoot.Add(sp2, 1.5f, 0.02f); yield return null; ms += SnowSoot.LastMs; top = Mathf.Max(top, SnowSoot.LastMs); } Say($"  one fire writing every frame: {ms / 200f:0.000} ms a frame on average, {top:0.00} the most (the main thread; the graphics card not measured)");
            SnowSoot.Cover(9f); yield return Bare(t, one, spot, Path.GetFullPath(Arg("-soStill") ?? dir)); SnowSoot.Cover(9f);
            if (Arg("-soStill") != null) yield return Stills(t, one, spot, Path.GetFullPath(Arg("-soStill")));
        }

        // SOOT-2, 3: full soot on bare ground is near-black char with no brown in it, and no pale line runs where the snow ends; a ground colour with alpha 0 (the crash's torn earth) takes none; the row at 0 = none
        static IEnumerator Bare(TerrainOne t, OneRig one, Vector3 spot, string dir)
        {
            Directory.CreateDirectory(dir); var g = t.Ground; var S = SnowSoot.S; float c0 = S.fadeCalmDay, z0 = S.fadeBlizzardDay, r0 = S.onBare; S.fadeCalmDay = S.fadeBlizzardDay = 0f; one.Clock.Set(DayClock.DayS(one.Clock.S) * 0.5f); one.Snow.SetWeatherNow(WeatherKind.Clear); var cam = Camera.main;
            Check(r0 > 0f && r0 <= 1f, $"full soot hides {r0:0.00} of bare ground's own look"); var torn = typeof(LookSettings).GetField("tornEarth"); if (torn == null) Say("  no torn earth on this branch: its rule is checked on the plate with alpha 0 only"); else { var L = Object.FindAnyObjectByType<GroundChunks>().Look; Check(L != null && ((Color)torn.GetValue(L)).a == 0f, "the crash's torn earth has alpha 0, the mark that keeps soot off it"); }
            one.Move.Place(new Vector3(spot.x + 7f, t.Gen.Height(spot.x + 7f, spot.z) + 1f, spot.z), 0f); yield return Secs(6f);
            float Lit(Vector3 p, string f) { f = Path.Combine(dir, f + ".png"); Still(cam, p + new Vector3(0.05f, 2.6f, 0.05f), p, f); var tx = new Texture2D(2, 2); tx.LoadImage(File.ReadAllBytes(f)); float q = tx.GetPixels(660, 310, 280, 280).Average(c => c.grayscale); Object.DestroyImmediate(tx); return q; }
            // three plates in the ground's own material, 0.6 m over the snow: snow, bare earth, bare earth with alpha 0
            Material mat = null; foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.sharedMaterial && r.sharedMaterial.shader.name == "GE/Survival/GroundVertexLit") { mat = r.sharedMaterial; break; } if (!mat) { Check(false, "no ground material found"); yield break; }
            var made = new List<GameObject>(); var at = new Vector3[3]; string[] nm = { "snow", "bare", "torn" }; var look = Object.FindAnyObjectByType<GroundChunks>().Look; var soil = GroundChunks.ToLinear(look != null ? look.frozenSoil : new Color(0.66f, 0.6f, 0.53f));
            for (int k = 0; k < 3; k++)
            {
                at[k] = spot + new Vector3((k - 1) * 1.7f, 0f, 0f); at[k].y = g.SurfaceHeight(spot.x, spot.z) + 0.6f; soil.a = k == 2 ? 0f : 1f; var u = new Vector2(k == 0 ? 2f : -1f, 1f); var m = new Mesh { vertices = new[] { new Vector3(-0.8f, 0f, -0.8f), new Vector3(-0.8f, 0f, 0.8f), new Vector3(0.8f, 0f, 0.8f), new Vector3(0.8f, 0f, -0.8f) }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, colors = new[] { soil, soil, soil, soil }, uv = new[] { u, u, u, u }, uv2 = new Vector2[4], triangles = new[] { 0, 1, 2, 0, 2, 3 } };
                var o = new GameObject("soot plate " + nm[k], typeof(MeshFilter), typeof(MeshRenderer)); o.transform.position = at[k]; o.GetComponent<MeshFilter>().sharedMesh = m; o.GetComponent<MeshRenderer>().sharedMaterial = mat; made.Add(o);
            }
            yield return Secs(1f); var a = new float[3]; var b = new float[3]; for (int k = 0; k < 3; k++) a[k] = Lit(at[k], $"plate_{nm[k]}_1_clean"); SnowSoot.Add(spot, 8f, 1f); yield return Secs(1f); for (int k = 0; k < 3; k++) b[k] = Lit(at[k], $"plate_{nm[k]}_2_soot"); S.onBare = 0f; yield return Secs(0.5f); float none = Lit(at[1], "plate_bare_3_row_0"); S.onBare = r0;
            float hue; { var tx = new Texture2D(2, 2); tx.LoadImage(File.ReadAllBytes(Path.Combine(dir, "plate_bare_2_soot.png"))); hue = tx.GetPixels(660, 310, 280, 280).Average(c => c.r - c.b); Object.DestroyImmediate(tx); }
            {   // the bare plate again, snow growing over it from left to right: the soot over the meeting line is never paler than both sides
                made[1].GetComponent<MeshFilter>().sharedMesh.uv = new[] { new Vector2(-0.6f, 1f), new Vector2(-0.6f, 1f), new Vector2(1.6f, 1f), new Vector2(1.6f, 1f) }; yield return Secs(0.5f); string f = Path.Combine(dir, "plate_edge_soot.png"); Still(cam, at[1] + new Vector3(0f, 2.6f, -0.05f), at[1], f); var tx = new Texture2D(2, 2); tx.LoadImage(File.ReadAllBytes(f));
                var q = new float[8]; for (int k = 0; k < 8; k++) q[k] = tx.GetPixels(560 + k * 60, 260, 60, 380).Average(c => c.grayscale); Object.DestroyImmediate(tx); float ends = Mathf.Max(q[0], q[1], Mathf.Max(q[6], q[7])), mid = Mathf.Max(q[2], q[3], Mathf.Max(q[4], q[5])); Check(mid < ends + 0.03f, $"no pale line where the snow ends: {string.Join(" ", q.Select(v => v.ToString("0.00")))} from bare to snow");
            }
            Say($"  brightness clean, with soot: snow {a[0]:0.000} {b[0]:0.000}; bare earth {a[1]:0.000} {b[1]:0.000}, with the row at 0 {none:0.000}; alpha 0 {a[2]:0.000} {b[2]:0.000}");
            Check(a[1] - b[1] > 0.05f, "bare ground goes darker under soot"); Check(b[1] < b[0], "and ends darker than sooted snow: char"); Check(hue < 0.02f, $"no brown in it: red less blue {hue:0.000} (brown is red over blue)"); Check(Mathf.Abs(a[2] - b[2]) < 0.015f, "ground with alpha 0 (torn earth) takes none"); Check(Mathf.Abs(a[1] - none) < 0.015f, "the row at 0: bare ground as before"); foreach (var o in made) { Object.DestroyImmediate(o.GetComponent<MeshFilter>().sharedMesh); Object.DestroyImmediate(o); }
            // the real thing: a hole down to the ground, 1.3 m across the middle as a fire melts it, and the soot in it
            SnowSoot.Cover(9f); var kept = new List<(int i, int j, float l, float p)>(); int R = Mathf.CeilToInt(1.3f / g.Cell); g.Nearest(spot.x, spot.z, out int ci, out int cj); for (int j = -R; j <= R; j++) for (int i = -R; i <= R; i++) if (g.InRange(ci + i, cj + j) && new Vector2(i, j).magnitude * g.Cell <= 1.3f) { kept.Add((ci + i, cj + j, g.LooseAt(ci + i, cj + j), g.PackedAt(ci + i, cj + j))); g.SetSnow(ci + i, cj + j, 0f, 0f); }
            yield return Secs(3f); var pit = new Vector3(g.Origin.x + ci * g.Cell, 0f, g.Origin.y + cj * g.Cell); pit.y = g.SurfaceHeight(pit.x, pit.z); var eye = pit + new Vector3(-2.4f, 2.6f, -1.8f); float h0 = Lit(pit, "hole_1_clean"); Still(cam, eye, pit, Path.Combine(dir, "hole_side_1_clean.png")); SnowSoot.Add(pit, 2.6f, 0.86f); yield return Secs(1f); float h1 = Lit(pit, "hole_2_soot"); Still(cam, eye, pit, Path.Combine(dir, "hole_side_2_soot.png"));
            Say($"  a hole in the snow down to the ground, {kept.Count} points, {g.KindAt(ci, cj)}: brightness {h0:0.000} clean, {h1:0.000} with soot 0.86"); Check(h0 - h1 > 0.04f, "the soot shows on the floor of the hole"); foreach (var q in kept) g.SetSnow(q.i, q.j, q.l, q.p); S.fadeCalmDay = c0; S.fadeBlizzardDay = z0; yield return Secs(1f);
        }

        static IEnumerator Stills(TerrainOne t, OneRig one, Vector3 spot, string dir)
        {
            Directory.CreateDirectory(dir); var g = t.Ground; var S = SnowSoot.S; float c0 = S.fadeCalmDay; S.fadeCalmDay = 0f; one.Clock.Set(DayClock.DayS(one.Clock.S) * 0.5f); one.Snow.SetWeatherNow(WeatherKind.Clear); var cam = Camera.main;
            IEnumerator Stand(Vector3 eye, Vector3 at) { var b = eye - new Vector3(at.x - eye.x, 0f, at.z - eye.z).normalized * 4f; one.Move.Place(new Vector3(b.x, t.Gen.Height(b.x, b.z) + 1f, b.z), 0f); yield return Secs(6f); } // he stands behind the eye, so the ground round it is the near ground
            Vector3 Up(Vector3 p, float h) => new Vector3(p.x, g.SurfaceHeight(p.x, p.z) + h, p.z);
            // a camp fire's ring: a stand-in for Coder 6's call (radius 1.5 x a 0.8 m fire), then the days by the rows
            var e4 = Up(spot + new Vector3(-3.2f, 0f, -2.4f), 1.7f); yield return Stand(e4, spot); e4 = Up(e4, 1.7f); Still(cam, e4, spot, Path.Combine(dir, "fire_0_before.png")); SnowSoot.Add(spot, 1.2f, 1f); yield return Secs(1f); Still(cam, e4, spot, Path.Combine(dir, "fire_1_fresh.png")); SnowSoot.Cover(c0); yield return Secs(1f); Still(cam, e4, spot, Path.Combine(dir, "fire_2_after_1_day.png")); SnowSoot.Cover(2f * c0); yield return Secs(1f); Still(cam, e4, spot, Path.Combine(dir, "fire_3_after_3_days.png"));
            SnowSoot.Cover(9f); var e2 = Up(spot + new Vector3(-1.2f, 0f, -0.9f), 1.6f); SnowSoot.Add(spot, 0.35f, 0.6f); yield return Secs(1f); Still(cam, e2, spot, Path.Combine(dir, "torch_2m.png")); SnowSoot.Cover(9f);
            // the crash: soot where its own scorch sheets lie (a stand-in for Coder 3's call), against the sheets, from the same eyes
            var sheets = Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).Where(m => m.name.StartsWith("SCORCH_") && m.sharedMesh && m.sharedMesh.isReadable && m.GetComponent<MeshRenderer>() && m.GetComponent<MeshRenderer>().enabled).ToList(); if (sheets.Count == 0) { Check(false, "no scorch sheet found"); S.fadeCalmDay = c0; yield break; }
            var b0 = sheets[0].GetComponent<MeshRenderer>().bounds; foreach (var m in sheets) b0.Encapsulate(m.GetComponent<MeshRenderer>().bounds); var mid = b0.center; Say($"  {sheets.Count} scorch sheets over {b0.size.x:0} by {b0.size.z:0} m round ({mid.x:0}, {mid.z:0})"); var eyes = new List<(string n, Vector3 eye)>();
            var pts = new List<Vector3>(); foreach (var m in sheets) { var v = m.sharedMesh.vertices; for (int k = 0; k < v.Length; k += Mathf.Max(1, v.Length / 60)) { var w = m.transform.TransformPoint(v[k]); if (g.Contains(w.x, w.z) && g.SnowDepth(w.x, w.z) > 0.05f) pts.Add(new Vector3(w.x, g.SurfaceHeight(w.x, w.z) + 0.15f, w.z)); } }
            foreach (float d in new[] { 60f, 200f }) foreach (float up in new[] { 1.8f, 14f }) { int most = -1; Vector3 bestE = mid; for (int k = 0; k < 72; k++) { var q = mid + Quaternion.Euler(0f, k * 5f, 0f) * Vector3.forward * d; q.y = t.Gen.Height(q.x, q.z) + up; int see = 0; foreach (var w in pts) { bool ok = true; for (float m = 0.04f; ok && m < 0.97f; m += 0.03f) { var a = Vector3.Lerp(q, w, m); ok = a.y > t.Gen.Height(a.x, a.z); } if (ok && Physics.Linecast(q, w, out var hit, ~0, QueryTriggerInteraction.Ignore) && (hit.point - w).magnitude > 1.5f) ok = false; if (ok) see++; } if (see > most) { most = see; bestE = q; } } eyes.Add(($"crash_{d:0}m{(up > 2f ? "_from_14m_up" : "")}", bestE)); Say($"  the eye at {d:0} m, {up:0.0} m up: ({bestE.x:0}, {bestE.z:0}), sees {most} of {pts.Count} points of the scorched snow"); }
            foreach (var (n, eye) in eyes) { yield return Stand(eye, mid); Still(cam, eye, mid, Path.Combine(dir, n + "_1_sheets_as_today.png")); }
            int calls = 0; double tc = EditorApplication.timeSinceStartup; foreach (var m in sheets) { var v = m.sharedMesh.vertices; var tr = m.sharedMesh.triangles; var done = new HashSet<(int, int)>(); for (int k = 0; k < tr.Length; k += 3) { Vector3 p = m.transform.TransformPoint(v[tr[k]]), q = m.transform.TransformPoint(v[tr[k + 1]]), r = m.transform.TransformPoint(v[tr[k + 2]]); int steps = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((q - p).magnitude, Mathf.Max((r - q).magnitude, (p - r).magnitude)) / 0.75f), 1, 60); for (int a = 0; a <= steps; a++) for (int b = 0; a + b <= steps; b++) { var w = p + (q - p) * a / steps + (r - p) * b / steps; if (done.Add((Mathf.RoundToInt(w.x), Mathf.RoundToInt(w.z)))) { SnowSoot.Add(new Vector3(Mathf.Round(w.x), 0f, Mathf.Round(w.z)), 1.8f, 4f); calls++; } } } m.GetComponent<MeshRenderer>().enabled = false; }
            Say($"  {calls} calls of 1.8 m wrote it in {(EditorApplication.timeSinceStartup - tc) * 1000:0} ms, {SnowSoot.Tiles} tiles"); { float w = 0f, all = 0f; for (int k = 0; k < 30; k++) { yield return null; w = Mathf.Max(w, SnowSoot.LastMs); all += SnowSoot.LastMs; } Say($"  sending those tiles to the pictures: {all:0.0} ms over 30 frames, {w:0.0} ms in the worst one (main thread)"); }
            foreach (var (n, eye) in eyes) { yield return Stand(eye, mid); Still(cam, eye, mid, Path.Combine(dir, n + "_2_soot.png")); }
            {
                // for scale: a camp fire's ring and a torch mark on the snow just outside the crash's own soot, seen from above and behind him
                var side = Vector3.zero; bool found = false; foreach (var w in pts.OrderBy(w => (w - mid).sqrMagnitude)) { for (int a = 0; a < 16 && !found; a++) { var q = w + Quaternion.Euler(0f, a * 22.5f, 0f) * Vector3.forward * 5f; if (!g.Contains(q.x, q.z) || g.SnowDepth(q.x, q.z) < 0.1f) continue; bool clean = true; for (float x = -2f; clean && x <= 2f; x += 0.5f) for (float z = -2f; clean && z <= 2f; z += 0.5f) clean = SnowSoot.Read(q.x + x, q.z + z) <= 0f && !Physics.CheckSphere(new Vector3(q.x + x, g.SurfaceHeight(q.x + x, q.z + z) + 1f, q.z + z), 0.4f, ~0, QueryTriggerInteraction.Ignore); if (clean && SnowSoot.Read(w.x, w.z) >= 1f) { side = q; found = true; var to = Vector3.Scale(w - q, new Vector3(1f, 0f, 1f)).normalized; var fire1 = q; var torch = q + Quaternion.Euler(0f, 90f, 0f) * to * 2f; SnowSoot.Add(fire1, 1.2f, 1f); SnowSoot.Add(torch, 0.35f, 0.6f); var look = Up(q + to * 1.5f, 0f); var eye = q - to * 6f; eye = Up(eye, 4.5f); yield return Stand(eye, look); Still(cam, eye, look, Path.Combine(dir, "scale_crash_fire_torch.png")); Say($"  for scale: a fire ring 1.2 m round and a torch mark 0.35 m, 5 m from the crash's soot at ({w.x:0}, {w.z:0})"); } } if (found) break; }
                if (!found) Say("  no clean snow beside the crash's soot for the scale still");
            }
            // the wreck's drift banks (BERM_) are meshes of their own in the ground's material: soot must show on them as on the ground (Coder 3's question)
            SnowSoot.Cover(9f); int bn = 0, bok = 0; /* the four highest banks that can be SEEN from above: on seed 3 a wreck piece lay over one, and the still was of the metal */ foreach (var m in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).Where(m => m.name.StartsWith("BERM_") && m.sharedMesh && m.sharedMesh.isReadable && m.GetComponent<MeshRenderer>() && m.GetComponent<MeshRenderer>().enabled).OrderByDescending(m => m.GetComponent<MeshRenderer>().bounds.size.y).Take(12))
            {
                var v = m.sharedMesh.vertices; var nn = m.sharedMesh.normals; var uv = m.sharedMesh.uv; if (bn >= 4) break; int best = -1; for (int k = 0; k < v.Length; k++) if (k < nn.Length && m.transform.TransformDirection(nn[k]).y > 0.6f && (best < 0 || m.transform.TransformPoint(v[k]).y > m.transform.TransformPoint(v[best]).y)) best = k; if (best < 0) continue;
                var top = m.transform.TransformPoint(v[best]); float over = top.y - g.SurfaceHeight(top.x, top.z); var eye = top + new Vector3(0.6f, 5f, 0.6f); yield return Stand(top + new Vector3(12f, 0f, 0f), top); string f0 = Path.Combine(dir, $"bank_{bn}_1_clean.png"), f1 = Path.Combine(dir, $"bank_{bn}_2_soot.png"); Still(cam, eye, top, f0); SnowSoot.Add(top, 1.5f, 1f); yield return Secs(1f); Still(cam, eye, top, f1);
                float Mid(string f) { var tx = new Texture2D(2, 2); tx.LoadImage(File.ReadAllBytes(f)); float q = tx.GetPixels(760, 410, 80, 80).Average(c => c.grayscale); Object.DestroyImmediate(tx); return q; } float d0 = Mid(f0), d1 = Mid(f1); if (d0 < 0.3f) { Say($"  {m.name}: a wreck piece lies over its top (brightness {d0:0.00} clean, no snow in view), not counted"); SnowSoot.Cover(9f); continue; } bn++; if (d1 < d0 * 0.8f) bok++; /* 0.8: full soot is grey, not black (the Lead 12-30) */
                Say($"  {m.name}, {over:0.00} m over the ground's snow: {m.GetComponent<MeshRenderer>().sharedMaterial.shader.name}, its cover {(uv.Length > 0 ? uv[best].ToString("0.00") : "none")}; brightness {d0:0.00} clean, {d1:0.00} with soot"); SnowSoot.Cover(9f);
            }
            Check(bn >= 3 && bok == bn, $"soot shows on {bok} of {bn} drift banks");
            foreach (var m in sheets) if (m) m.GetComponent<MeshRenderer>().enabled = true; S.fadeCalmDay = c0;
        }
    }
}
