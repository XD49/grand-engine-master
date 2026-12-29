using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // LAND-12K-1's first gate: with the switch off the land is the trunk's, bit for bit, seeds 1 to 8. This one file also compiles in the trunk (it finds
    // the switch by name), so the trunk's own code writes the reference and this branch's code is held against it.
    //   -executeMethod GE.Survival.Terrain.EditorTools.Land12kGate.WriteAndQuit   -landOut <file>                    (in the trunk: the reference)
    //   -executeMethod GE.Survival.Terrain.EditorTools.Land12kGate.CheckAndQuit   -landRef <file> -landOut <file>    (off: every hash equal; on: every seed different)
    public static class Land12kGate
    {
        const string Path0 = "Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset"; const int Seeds = 8;
        internal static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        internal static ulong Mix(ulong h, float v) { h ^= (uint)System.BitConverter.SingleToInt32Bits(v); return h * 1099511628211UL; }
        const ulong H0 = 1469598103934665603UL;

        internal static bool SetSwitch(TerrainShape s, bool on) { var f = typeof(ValleyShape).GetField("land12k"); if (f == null) return false; f.SetValue(s.valley, on); return true; }
        static Vector2 Start(TerrainSettings t, int seed) { var m = typeof(TerrainSettings).GetMethod("StartPlaceM"); return m != null ? (Vector2)m.Invoke(t, new object[] { seed }) : t.startSiteOn ? t.startSiteM : Vector2.zero; }
        internal static TerrainGen Land(TerrainSettings t, int seed)
        {
            var m = typeof(TerrainSettings).GetMethod("GameLand"); var g = m != null ? (TerrainGen)m.Invoke(t, new object[] { seed }) : new TerrainGen(seed, t.shape) { Scale = TerrainOne.Scales[0], KeepFloorM = TerrainOne.ScaleKeepFloorM[0] };
            g.BornSnowM = t.bornSnowM; g.BornPackedM = t.bornPackedM; return g;
        }
        // name -> hash, for one seed
        static float startUneven, startWet, startFlat; // the last land's start circle: height range m, share of water, share under 10 deg
        internal static List<string> Facts(TerrainSettings t, int seed, out string note)
        {
            var r = new List<string>(); var sw = System.Diagnostics.Stopwatch.StartNew(); var g = Land(t, seed); double made = sw.Elapsed.TotalSeconds; var at = Start(t, seed);
            r.Add($"start place {at.x:R},{at.y:R}"); r.Add($"net {g.Valley.Net.Fingerprint()}");
            // the window he starts in, all its points
            int page = Mathf.RoundToInt(t.chunkSize / t.cellSize), pages = Mathf.Max(8, t.windowChunks); sw.Restart();
            using (var w = new GroundWindow(g, page, pages, t.cellSize))
            {
                float pm = page * t.cellSize; int si = Mathf.RoundToInt(at.x / pm), sj = Mathf.RoundToInt(at.y / pm); if (si != 0 || sj != 0) w.Shift(si * page, sj * page);
                var d = w.Data; ulong a = H0, b = H0, c = H0, e = H0, f = H0, k = H0;
                for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) { a = Mix(a, d.BaseGroundAt(i, j)); b = Mix(b, d.BaseSnowAt(i, j)); c = Mix(c, d.BasePackedAt(i, j)); e = Mix(e, d.BaseIceAt(i, j)); f = Mix(f, d.WaterAt(i, j)); k = Mix(k, (float)(int)d.KindAt(i, j)); }
                r.Add($"window {d.Nx}x{d.Nz} at {d.Origin.x:R},{d.Origin.y:R}"); r.Add("ground " + a); r.Add("snow " + b); r.Add("crust " + c); r.Add("ice " + e); r.Add("water " + f); r.Add("kind " + k);
            }
            double win = sw.Elapsed.TotalSeconds; ulong far = H0, wet = H0; int wetN = 0;
            for (float z = -5000f; z <= 5000f; z += 40f) for (float x = -5000f; x <= 5000f; x += 40f) { far = Mix(far, g.Height(x, z)); float l = g.WaterLevel(x, z, out _, out _); wet = Mix(wet, l); if (l > g.Height(x, z)) wetN++; }
            r.Add("far heights " + far); r.Add("far water " + wet);
            var root = new GameObject("sheets").transform; int n = WaterSurfaces.Build(g.Valley, root); ulong sh = H0; foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true).OrderBy(q => q.name)) foreach (var v in mf.sharedMesh.vertices) sh = Mix(Mix(Mix(sh, v.x), v.y), v.z); Object.DestroyImmediate(root.gameObject);
            r.Add($"water sheets {n} {sh}");
            float lo = 1e9f, hi = -1e9f; int all = 0, water = 0, flat = 0; for (float z = -60f; z <= 60f; z += 2f) for (float x = -60f; x <= 60f; x += 2f) { if (x * x + z * z > 3600f) continue; float px = at.x + x, pz = at.y + z, h = g.Height(px, pz); all++; lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); if (g.WaterLevel(px, pz, out _, out _) > h) water++;
                float gx = (g.Height(px + 1f, pz) - g.Height(px - 1f, pz)) * 0.5f, gz = (g.Height(px, pz + 1f) - g.Height(px, pz - 1f)) * 0.5f; if (gx * gx + gz * gz < 0.0311f) flat++; }
            startUneven = hi - lo; startWet = (float)water / all; startFlat = (float)flat / all;
            note = $"made in {made:0.0} s, window {win:0.0} s; within 60 m of the start: {hi - lo:0.0} m of height, {100f * flat / all:0} % under 10 deg, {100f * water / all:0.0} % water; {wetN} far points wet; tries {g.Valley.Net.Tries}, start {(g.Valley.Net.HasStart ? "found" : "NOT FOUND")}";
            return r;
        }

        internal static TerrainSettings Copy() => Object.Instantiate(AssetDatabase.LoadAssetAtPath<TerrainSettings>(Path0));
        public static void WriteAndQuit()
        {
            int code = 0; var o = new List<string>();
            try { var t = Copy(); SetSwitch(t.shape, false); for (int s = 1; s <= Seeds; s++) { var fs = Facts(t, s, out var note); foreach (var f in fs) o.Add($"seed {s} | {f}"); Debug.Log($"L12K reference seed {s}: {note}"); } }
            catch (System.Exception e) { Debug.LogError("L12K " + e); code = 3; }
            File.WriteAllLines(Arg("-landOut"), o); EditorApplication.Exit(code);
        }
        public static void CheckAndQuit()
        {
            int bad = 0; var o = new List<string>(); void Say(string s) { o.Add(s); Debug.Log("L12K " + s); }
            try
            {
                var want = File.ReadAllLines(Arg("-landRef")).ToLookup(l => l.Substring(0, l.IndexOf(" | ")), l => l.Substring(l.IndexOf(" | ") + 3)); var t = Copy();
                bool own = (bool)(typeof(ValleyShape).GetField("land12k")?.GetValue(t.shape.valley) ?? false); Say($"the asset's own switch is {(own ? "ON (FAIL: it must land off)" : "off")}"); if (own) bad++;
                if (!SetSwitch(t.shape, false)) { Say("FAIL no switch land12k"); bad++; }
                for (int s = 1; s <= Seeds; s++)
                {
                    var w = want["seed " + s].ToList(); var f = Facts(t, s, out var note); var d = f.Where((x, i) => i >= w.Count || w[i] != x).ToList(); bool ok = w.Count == f.Count && f.Count > 0 && d.Count == 0; if (!ok) bad++;
                    Say($"{(ok ? "PASS" : "FAIL")} OFF seed {s}: {f.Count - d.Count} of {w.Count} facts the trunk's{(d.Count > 0 ? "; different: " + string.Join(", ", d) : "")}; {note}");
                }
                SetSwitch(t.shape, true);
                for (int s = 1; s <= Seeds; s++)
                {
                    var w = want["seed " + s].ToList(); var f = Facts(t, s, out var note); int same = f.Where((x, i) => i < w.Count && w[i] == x).Count(); bool ok = f[1] != w[1] && !f.Contains(w.First(x => x.StartsWith("ground"))) && !f.Contains(w.First(x => x.StartsWith("far heights"))); if (!ok) bad++;
                    bool circle = startWet <= 0f && startUneven <= 6f && startFlat >= 0.9f; if (!circle) bad++; Say($"{(circle ? "PASS" : "FAIL")} ON seed {s}: the start circle is dry, 6 m of height at most, nine tenths under 10 deg: {100f * startWet:0.0} % water, {startUneven:0.0} m, {100f * startFlat:0} %");
                    Say($"{(ok ? "PASS" : "FAIL")} ON seed {s}: another land ({same} facts alike); {f[0]}; {f[1]}; {f[9]}; {f[10]}; {note}");
                }
                // the compiled jobs against ValleyNet's own C#: one land (the C# is what runs outside Unity and off the main thread)
                var sw = typeof(ValleyShape).Assembly.GetType("GE.Survival.Terrain.NetJobs")?.GetField("On");
                if (sw == null) { Say("FAIL no NetJobs.On"); bad++; }
                else for (int s = 1; s <= 3; s++) foreach (bool big in new[] { false, true })
                {
                    SetSwitch(t.shape, big); var clock = System.Diagnostics.Stopwatch.StartNew(); ulong jobs = Land(t, s).Valley.Net.Fingerprint(); double tj = clock.Elapsed.TotalSeconds;
                    sw.SetValue(null, false); ulong own2; double tc; try { clock.Restart(); own2 = Land(t, s).Valley.Net.Fingerprint(); tc = clock.Elapsed.TotalSeconds; } finally { sw.SetValue(null, true); }
                    bool ok = jobs == own2; if (!ok) bad++; Say($"{(ok ? "PASS" : "FAIL")} {(big ? "ON" : "OFF")} seed {s}: compiled jobs {jobs} in {tj:F1} s, plain C# {own2} in {tc:F1} s");
                }
            }
            catch (System.Exception e) { Say("FAIL exception " + e); bad++; }
            Say(bad == 0 ? "GATE PASS" : $"GATE FAIL, {bad} red"); File.WriteAllLines(Arg("-landOut"), o); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
    }
}
