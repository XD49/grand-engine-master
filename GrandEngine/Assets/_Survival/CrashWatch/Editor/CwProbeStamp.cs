using System.Diagnostics;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-REBUILD-1 step 2: the proof for the stamp rule, with no Play. The land of one seed made bare, made with an empty stamp list,
    // made with test stamps, and made a second time with the same stamps.
    public static class CwProbeStamp
    {
        static float H(int seed, int k, int salt) { uint h = (uint)(seed * 73856093) ^ (uint)(k * 19349663) ^ (uint)(salt * 83492791); h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15; return (h & 0xFFFFFF) / 16777216f; }
        static void Say(string s) => Debug.Log("CW stamp proof: " + s);
        public static void Run()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(CwScan.TerrainPath);
                foreach (int seed in new[] { 1, 2, 3 }) if (!One(t, seed)) code = 1;
                Say(code == 0 ? "RESULT: PASS" : "RESULT: FAIL");
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
        static TerrainGen Gen(TerrainSettings t, int seed) => new TerrainGen(seed, t.shape) { Scale = TerrainOne.Scales[0] };
        static void Stamp(TerrainGen g, Vector2 c, Vector2 dir)
        {
            var n = new Vector2(dir.y, -dir.x); g.Stamps = new LandStamps();
            g.Stamps.Add(new LandStamp { Name = "test bed", Mode = LandStampMode.Level, A = c + dir * 40f, B = c + dir * 52f, HalfWidth = 4f, Rim = 4f, LevelA = g.BareHeight(c.x + dir.x * 46f, c.y + dir.y * 46f), LevelB = g.BareHeight(c.x + dir.x * 46f, c.y + dir.y * 46f) });
            g.Stamps.Add(new LandStamp { Name = "test gouge", Mode = LandStampMode.Add, A = c, B = c + dir * 30f, HalfWidth = 3f, Rim = 3f, Depth = -0.2f, DepthB = -0.8f, Tint = 1f });
            g.Stamps.Add(new LandStamp { Name = "test bank", Mode = LandStampMode.Add, A = c + n * 8f, B = c + n * 8f + dir * 30f, HalfWidth = 0f, Rim = 3f, Depth = 0.4f, DepthB = 1.2f });
        }
        static bool One(TerrainSettings t, int seed)
        {
            var site = t.startSiteOn ? t.startSiteM : Vector2.zero; bool ok = true;
            var bare = Gen(t, seed); var empty = Gen(t, seed); empty.Stamps = new LandStamps(); var a = Gen(t, seed); var b = Gen(t, seed);
            var c = site + new Vector2(40f, -60f); var dir = new Vector2(0.6f, 0.8f); Stamp(a, c, dir); Stamp(b, c, dir);
            // 1. an empty stamp list changes nothing; 2. outside the stamps nothing changes; 3. the same stamps give the same land
            const int N = 40000; int emptyDiff = 0, outDiff = 0, outN = 0, inN = 0, twiceDiff = 0; float maxIn = 0f;
            for (int k = 0; k < N; k++)
            {
                float r = k < N / 2 ? 120f : 900f, x = site.x + (H(seed, k, 91) * 2f - 1f) * r, z = site.y + (H(seed, k, 92) * 2f - 1f) * r;
                float h0 = bare.Height(x, z); if (empty.Height(x, z) != h0) emptyDiff++;
                float ha = a.Height(x, z); if (b.Height(x, z) != ha) twiceDiff++;
                bool inside = false; foreach (var s in a.Stamps.List) if (s.Weight(x, z, out _) > 0f) inside = true;
                if (inside) { inN++; maxIn = Mathf.Max(maxIn, Mathf.Abs(ha - h0)); } else { outN++; if (ha != h0) outDiff++; }
            }
            ok &= emptyDiff == 0 && outDiff == 0 && twiceDiff == 0 && inN > 50;
            Say($"seed {seed}: {N} points round the start. An empty stamp list: {emptyDiff} heights differ from the bare land. With three test stamps: {outDiff} of {outN} points outside them differ, {inN} points lie inside (changed by up to {maxIn:0.00} m). The same stamps on a land made again: {twiceDiff} heights differ.");
            // 4. the shapes: the gouge's middle, the bed, and no step at any rim
            var mid = c + dir * 15f; float gm = a.Height(mid.x, mid.y) - bare.Height(mid.x, mid.y);
            var bed = c + dir * 46f; float lv = a.Stamps.List[0].LevelA, bedErr = 0f; for (int k = -8; k <= 8; k++) { var p = bed + dir * (k * 0.5f) + new Vector2(dir.y, -dir.x) * (k * 0.4f); bedErr = Mathf.Max(bedErr, Mathf.Abs(a.Height(p.x, p.y) - lv)); }
            float step = 0f; var nn = new Vector2(dir.y, -dir.x); float prev = 0f;
            for (int k = 0; k <= 400; k++) { var p = mid + nn * (-20f + k * 0.1f); float d = a.Height(p.x, p.y) - bare.Height(p.x, p.y); if (k > 0) step = Mathf.Max(step, Mathf.Abs(d - prev)); prev = d; }
            ok &= Mathf.Abs(gm + 0.5f) < 0.01f && bedErr < 0.01f && step < 0.08f;
            Say($"seed {seed}: the test gouge's middle is {gm:0.000} m against the bare land (asked -0.500); the test bed is level within {bedErr * 100f:0.0} cm over 8 x 6 m; across the gouge and its bank the change never jumps more than {step * 100f:0.0} cm in 10 cm (a rim, not a step); burnt tint at the gouge's middle {a.Stamps.TintAt(mid.x, mid.y):0.00}, 20 m off {a.Stamps.TintAt(mid.x + nn.x * 20f, mid.y + nn.y * 20f):0.00}");
            // 5. the cost of one height read
            const int M = 400000; var sw = Stopwatch.StartNew(); float sum = 0f;
            for (int k = 0; k < M; k++) sum += bare.Height(site.x + (k % 1000) * 0.5f - 250f, site.y + (k / 1000) * 0.5f - 100f); double t0 = sw.Elapsed.TotalMilliseconds; sw.Restart();
            for (int k = 0; k < M; k++) sum += a.Height(site.x + (k % 1000) * 0.5f - 250f, site.y + (k / 1000) * 0.5f - 100f); double t1 = sw.Elapsed.TotalMilliseconds;
            Say($"seed {seed}: {M} height reads over a 500 x 200 m box round the start, one thread: bare {t0:0} ms, with three stamps {t1:0} ms ({(t1 - t0) / t0 * 100.0:+0.0;-0.0} %) [{sum:0}]");
            return ok;
        }
    }
}
