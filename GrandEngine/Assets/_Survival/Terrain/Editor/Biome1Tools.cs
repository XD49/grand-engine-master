using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // BIOME-1: the valley's map pictures without Play (batch): seeds 1-4 with the asset's shape, 2 km across, the sub-biomes tinted
    // and the open water blue. Each seed's valley is described in the log (BIOME lines): its build time and sub-biome shares.
    public static class Biome1Tools
    {
        const string SettingsPath = "Assets/_Survival/Settings/TerrainSettings.asset";

        // ICE-CHECK (Lead 12-15, N picked once from seeds 1-4, never tuned): within IceCheckM of the spawn, the walkable ice
        // (>= GE.Survival.Core.GroundData.MinWalkIce under water) on a 2 m grid: its bare patches (snow share under IceBareShare, 4-connected, at
        // least IceBareMinCells points = 16 m2) and its thin edge (the ice on points next to land vs the thickest)
        const float IceCheckM = 150f, IceStep = 2f, IceBareShare = 0.05f; const int IceBareMinCells = 4;
        public static string IceCheck(ValleyMap v) => IceCheck(v, out _);
        public static string IceCheck(ValleyMap v, out int patches)
        {
            int n = Mathf.CeilToInt(IceCheckM / IceStep), w = 2 * n + 1; var ice = new float[w * w]; var bare = new bool[w * w]; var land = new bool[w * w];
            float thick = 0f; int icePts = 0;
            for (int j = 0; j < w; j++) for (int i = 0; i < w; i++)
            {
                float x = (i - n) * IceStep, z = (j - n) * IceStep; int k = j * w + i;
                if (x * x + z * z > IceCheckM * IceCheckM) { land[k] = true; continue; }
                float wl = v.WaterLevel(x, z, out float im, out float sh);
                if (!(wl > v.Height(x, z))) { land[k] = true; continue; }
                if (im < GE.Survival.Core.GroundData.MinWalkIce) continue;
                ice[k] = im; bare[k] = sh < IceBareShare; thick = Mathf.Max(thick, im); icePts++;
            }
            patches = 0; int biggest = 0; var list = new System.Text.StringBuilder(); var seen = new bool[w * w]; var stack = new System.Collections.Generic.Stack<int>();
            for (int k0 = 0; k0 < w * w; k0++)
            {
                if (!bare[k0] || seen[k0]) continue; int size = 0; float sx = 0f, sz = 0f; stack.Push(k0); seen[k0] = true;
                while (stack.Count > 0)
                {
                    int k = stack.Pop(); size++; int i = k % w, j = k / w; sx += (i - n) * IceStep; sz += (j - n) * IceStep;
                    foreach (var (a, b) in new[] { (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1) })
                    { if (a < 0 || b < 0 || a >= w || b >= w) continue; int q = b * w + a; if (bare[q] && !seen[q]) { seen[q] = true; stack.Push(q); } }
                }
                if (size >= IceBareMinCells) { patches++; list.Append($"{(list.Length > 0 ? ", " : "")}{size * IceStep * IceStep:0} m2 {(new Vector2(sx / size, sz / size) - v.PondCentre).magnitude:0} m from the pond's centre"); }
                biggest = Mathf.Max(biggest, size);
            }
            float edgeSum = 0f; int edgeN = 0;
            for (int j = 1; j < w - 1; j++) for (int i = 1; i < w - 1; i++)
            {
                int k = j * w + i; if (ice[k] <= 0f) continue;
                if (land[k - 1] || land[k + 1] || land[k - w] || land[k + w]) { edgeSum += ice[k]; edgeN++; }
            }
            float edge = edgeN > 0 ? edgeSum / edgeN : 0f;
            return $"ice check within {IceCheckM:0} m: walkable ice {icePts * IceStep * IceStep:0} m2, bare patches {patches} (>= {IceBareMinCells * IceStep * IceStep:0} m2; biggest {biggest * IceStep * IceStep:0} m2: {list}), " +
                   $"edge ice {edge:0.00} m on {edgeN} shore points vs thickest {thick:0.00} m ({(thick > 0f ? edge / thick : 0f):0.00})";
        }

        [MenuItem("Survival/BIOME-1/Valley maps (seeds 1-4)")]
        public static void Maps()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath);
            var shape = t != null ? t.shape : new TerrainShape();
            bool fromNet = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-valleyNet") >= 0; shape.valley.fromNet = fromNet; // in memory only
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-widthClasses") >= 0) shape.valley.netWidthFromArea = false; // WIDTH-1's before (in memory only)
            ValleyMap.NoCrossCut = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-crossOld") >= 0; // CROSS-1's before
            foreach (int seed in new[] { 1, 2, 3, 4 })
            {
                var g = new TerrainGen(seed, shape);
                if (g.Valley == null) { Debug.LogError("BIOME the asset's land is not the valley"); return; }
                Debug.Log("BIOME " + g.Valley.Describe()); Debug.Log("BIOME " + g.Valley.NetDescribe());
                { var vv = g.Valley; var sw = System.Diagnostics.Stopwatch.StartNew(); float acc = 0f; for (int q = 0; q < 100000; q++) acc += vv.Height((q % 316) * 1.3f - 200f, (q / 316) * 1.3f - 200f); long th = sw.ElapsedMilliseconds; sw.Restart();
                  for (int q = 0; q < 100000; q++) acc += vv.WaterLevel((q % 316) * 1.3f - 200f, (q / 316) * 1.3f - 200f, out _, out _); Debug.Log($"BIOME cost: 100k Height {th} ms, 100k WaterLevel {sw.ElapsedMilliseconds} ms ({acc:0})"); }
                Debug.Log("BIOME " + Seams(g.Valley));
                Debug.Log($"BIOME seed {seed}: " + IceCheck(g.Valley));
                {   // CAP-A report: the start's air and the warmest land vs the start, before (floor 0 m) and after (floor = start ground);
                    // the snow settings' coolPerM 0.25 C/m, windPer10m 0.25 (OneSnowSettings)
                    const float cool = 0.25f, wind10 = 0.25f; float hs = g.Height(0f, 0f), low = float.MaxValue;
                    float high = float.MinValue;
                    for (int q = 0; q < 160000; q++) { float x = (q % 400) * 5f - 1000f, z = (q / 400) * 5f - 1000f; if (x * x + z * z <= 1e6f) { float hh = g.Height(x, z); low = Mathf.Min(low, hh); high = Mathf.Max(high, hh); } }
                    // the change at a height y: after - before (floor hs vs 0); it is monotone in y, so the ends give the range
                    float Change(float y) => -cool * (Mathf.Max(0f, y - hs) - Mathf.Max(0f, y));
                    float cLow = Change(low), cHigh = Change(high), cMin = Mathf.Min(cLow, cHigh), cMax = Mathf.Max(cLow, cHigh);
                    float startBefore = -cool * Mathf.Max(0f, hs), warmBefore = -cool * Mathf.Max(0f, low);
                    Debug.Log($"BIOME seed {seed}: CAP-A start ground {hs:0.0} m, lowest ground within 1 km {low:0.0} m; air vs the weather's floor air: " +
                              $"before start {startBefore:+0.0;-0.0;0.0} C, warmest {warmBefore:+0.0;-0.0;0.0} C ({warmBefore - startBefore:+0.0;-0.0;0.0} C warmer than the start), wind x{1f + wind10 * Mathf.Max(0f, hs) / 10f:0.00} at the start; " +
                              (fromNet ? $"after start 0.0 C, warmest 0.0 C (never warmer), wind x1.00 at the start; the land within 1 km ({low:0} to {high:0} m) changes {cMin:+0.0;-0.0;0.0} to {cMax:+0.0;-0.0;0.0} C"
                                       : "after: unchanged (the hand-built valley keeps floorY 0)"));
                }
                float sp = g.Valley.WaterLevel(0f, 0f), h0 = g.Height(0f, 0f);
                Debug.Log($"BIOME seed {seed}: spawn ground {h0:0.0} m, pond centre {g.Valley.PondCentre.magnitude:0} m away, water at the spawn {(sp > h0 ? "YES (bad)" : "no")}, " +
                          $"first island {g.Valley.FirstIsland.magnitude:0} m, sub at spawn {g.Valley.Sub(0f, 0f)}");
                string mp = TerrainMap.ValleyPath(seed).Replace(".png", fromNet ? "_net.png" : ".png");
                TerrainMap.Save(g, 2048f, 1024, 0f, mp);
                TerrainMap.Save(g, 512f, 1024, 0f, mp.Replace(".png", "_near.png"));
                if (fromNet) { Near(g, seed); Debug.Log($"BIOME seed {seed}: WIDTH {g.Valley.WidthProof}"); WidthPictures(g, seed, mp); }
            }
        }
        // WIDTH-1 proof pictures: every net line coloured by its drained area (blue 0.1 km2 .. yellow 1 .. red 10 .. white 100 km2 and
        // more), drawn at its flat half width to scale (at least a pixel) on the land's grey heights: the whole 5 km net, and the
        // 1 km round the spawn at 1 m a pixel (the spawn a black cross)
        static void WidthPictures(TerrainGen g, int seed, string mp)
        {
            var v = g.Valley; if (v.ProofP == null) return; var spawn = v.SpawnM;
            Draw(v, g, Vector2.zero, 5000f, 1250, mp.Replace(".png", "_width_all.png"), spawn);
            Draw(v, g, spawn - new Vector2(500f, 500f), 1000f, 1000, mp.Replace(".png", "_width_near.png"), spawn);
        }
        static Color AreaColour(float a)
        {
            float t = Mathf.Clamp01((Mathf.Log10(Mathf.Max(a, 1f)) - 5f) / 3f) * 3f; // 1e5..1e8 m2 -> 0..3
            var c0 = new Color(0.15f, 0.35f, 1f); var c1 = new Color(1f, 0.9f, 0.1f); var c2 = new Color(0.95f, 0.15f, 0.1f); var c3 = Color.white;
            return t < 1f ? Color.Lerp(c0, c1, t) : t < 2f ? Color.Lerp(c1, c2, t - 1f) : Color.Lerp(c2, c3, t - 2f);
        }
        static void Draw(ValleyMap v, TerrainGen g, Vector2 o, float size, int px, string path, Vector2 spawn)
        {
            float mpp = size / px; var cols = new Color32[px * px]; float lo = float.MaxValue, hi = float.MinValue; var hs = new float[px * px];
            for (int j = 0; j < px; j++) for (int i = 0; i < px; i++) { var m = o + new Vector2((i + 0.5f) * mpp, (j + 0.5f) * mpp) - spawn; float h = g.Height(m.x, m.y); hs[j * px + i] = h; lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
            for (int k = 0; k < hs.Length; k++) { float t = 0.25f + 0.45f * (hs[k] - lo) / Mathf.Max(1f, hi - lo); cols[k] = new Color(t, t, t); }
            for (int li = 0; li < v.ProofP.Length; li++)
            {
                var P = v.ProofP[li]; if (P == null) continue; var H = v.ProofHalf[li]; var A = v.ProofArea[li];
                for (int q = 0; q < P.Length; q++)
                {
                    float r = Mathf.Max(0.5f, H[q] / mpp); var c = (Color32)AreaColour(A[Mathf.Min(q, A.Length - 1)]);
                    float cx = (P[q].x - o.x) / mpp, cy = (P[q].y - o.y) / mpp; int ri = Mathf.CeilToInt(r);
                    for (int dj = -ri; dj <= ri; dj++) for (int di = -ri; di <= ri; di++)
                    {
                        int x = Mathf.FloorToInt(cx) + di, y = Mathf.FloorToInt(cy) + dj; if (x < 0 || y < 0 || x >= px || y >= px) continue;
                        float dx = x + 0.5f - cx, dy = y + 0.5f - cy; if (dx * dx + dy * dy <= r * r || (di == 0 && dj == 0)) cols[y * px + x] = c;
                    }
                }
            }
            int sx = Mathf.FloorToInt((spawn.x - o.x) / mpp), sy = Mathf.FloorToInt((spawn.y - o.y) / mpp);
            for (int d = -8; d <= 8; d++) foreach (var (x, y) in new[] { (sx + d, sy), (sx, sy + d) }) if (x >= 0 && y >= 0 && x < px && y < px) cols[y * px + x] = new Color32(0, 0, 0, 255);
            var tex = new Texture2D(px, px, TextureFormat.RGB24, false); tex.SetPixels32(cols); tex.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            Debug.Log($"BIOME width picture {path}");
        }
        // VALLEY-NET-1 stage B: the 1 km round the spawn at 1 m (heights, water levels) for tools/level/valley_net_near.py
        static void Near(TerrainGen g, int seed)
        {
            const int n = 1000; var path = $"../reports/playtest/valleynet/near_s{seed}.bin"; Directory.CreateDirectory(Path.GetDirectoryName(path));
            var h = new float[n * n]; var w = new float[n * n]; var v = g.Valley;
            System.Threading.Tasks.Parallel.For(0, n, j => { for (int i = 0; i < n; i++) { float x = i - n / 2 + 0.5f, z = j - n / 2 + 0.5f; h[j * n + i] = v.Height(x, z); w[j * n + i] = v.WaterLevel(x, z); } });
            using (var bw = new BinaryWriter(File.Create(path)))
            {
                bw.Write(n); var pc = v.PondCentre; bw.Write(pc.x); bw.Write(pc.y);
                foreach (var f in h) bw.Write(f); foreach (var f in w) bw.Write(f);
                int rp = 0; for (int k = 0; k < v.RiverPoints; k++) { var p = v.RiverWorld(k); if (Mathf.Abs(p.x) < 500f && Mathf.Abs(p.y) < 500f) rp++; }
                bw.Write(rp); for (int k = 0; k < v.RiverPoints; k++) { var p = v.RiverWorld(k); if (Mathf.Abs(p.x) < 500f && Mathf.Abs(p.y) < 500f) { bw.Write(p.x); bw.Write(p.y); bw.Write(v.RiverBreak(k) ? 1 : 0); } }
            }
            Debug.Log($"BIOME near dump {path}");
        }
        // B2 walk: steps in the ground at 1 m across the 1 km round the spawn: a rise over 0.4 m between two points whose neighbours
        // both rise under 0.35 of it (a seam, not a slope); within 150 m and in all, and how many of them on walkable ground (under 26 deg)
        static string Seams(ValleyMap v)
        {
            const int n = 1000; var h = new float[n * n];
            System.Threading.Tasks.Parallel.For(0, n, j => { for (int i = 0; i < n; i++) h[j * n + i] = v.Height(i - n / 2 + 0.5f, j - n / 2 + 0.5f); });
            int near = 0, all = 0, walk = 0; string eg = "";
            for (int ax = 0; ax < 2; ax++)
                for (int a = 0; a < n; a++)
                    for (int b = 2; b < n - 2; b++)
                    {
                        float H(int t) => ax == 0 ? h[a * n + t] : h[t * n + a];
                        float m = Mathf.Abs(H(b + 1) - H(b)), s = Mathf.Max(Mathf.Abs(H(b) - H(b - 1)), Mathf.Abs(H(b + 2) - H(b + 1)));
                        if (m <= 0.4f || s >= 0.35f * m) continue;
                        all++; int x = ax == 0 ? b : a, z = ax == 0 ? a : b; if (Mathf.Abs(x - n / 2) <= 150 && Mathf.Abs(z - n / 2) <= 150) near++;
                        if (m > 1f) { walk++; if (walk <= 3) eg += $" ({x - n / 2},{z - n / 2}) {m:0.0} m;"; }
                    }
            return $"seams (steps over 0.4 m at 1 m): {near} within 150 m, {all} in the 1 km, {walk} of them over 1 m, e.g.{eg}";
        }
        // HANG-1 proof, counts only (light: no pictures): water-edge cells (1 m) whose level stands over 0.3 m above the dry land
        // beside them, and the wet ground, within 500 m of the spawn. -hangOld: before the cut; -widthClasses: the old width.
        // STEEP-1 count (read-only): the dry stretches on the net lines per seed, why each is dry, how long, how far it drops, whether it
        // cuts a wet line in two (and between which kinds), and the steep ones split rapids / falls. -batchmode -executeMethod ...StretchesAndQuit
        public static void StretchesAndQuit()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); var shape = t.shape; shape.valley.fromNet = true;
                foreach (int seed in new[] { 1, 2, 3, 4 })
                {
                    var g = new TerrainGen(seed, shape); var v = g.Valley; int n = v.RiverPoints; const float Near = 500f;
                    int[] cnt = new int[4]; float[] len = new float[4]; int cuts = 0, cutRC = 0, rapids = 0, falls = 0; float nearRapid = 1e9f, nearFall = 1e9f;
                    var lines = new System.Text.StringBuilder(); var lens = new System.Collections.Generic.List<string>();
                    int k = 0;
                    while (k < n)
                    {
                        int why = v.RiverDryWhy(k); if (why == 0) { k++; continue; }
                        int a = k; float L = 0f, maxS = 0f, dNear = 1e9f; bool mixed = false;
                        while (k < n && v.RiverDryWhy(k) != 0) { if (v.RiverDryWhy(k) != why) mixed = true; maxS = Mathf.Max(maxS, v.RiverSlopeAt(k)); dNear = Mathf.Min(dNear, v.RiverWorld(k).magnitude); if (v.RiverBreak(k)) { k++; break; } if (k + 1 < n) L += (v.RiverWorld(k + 1) - v.RiverWorld(k)).magnitude; k++; }
                        int b = k - 1; if (dNear > Near) continue;
                        cnt[why]++; len[why] += L;
                        bool wetBefore = a > 0 && !v.RiverBreak(a - 1) && v.RiverDryWhy(a - 1) == 0, wetAfter = k < n && !v.RiverBreak(b) && v.RiverDryWhy(k) == 0;
                        float drop = v.RiverLevelAt(a) - v.RiverLevelAt(b);
                        if (wetBefore && wetAfter) { cuts++; if (v.RiverKindAt(a - 1) != v.RiverKindAt(k)) cutRC++; }
                        if (why == 3)
                        {
                            // a fall: 3 m or more down over 10 m of line somewhere in the stretch; else rapids
                            bool fall = false;
                            for (int p = a; p <= b && !fall; p++) { float s = 0f; int q = p; while (q < b && s < 10f) { s += (v.RiverWorld(q + 1) - v.RiverWorld(q)).magnitude; q++; } if (v.RiverLevelAt(p) - v.RiverLevelAt(q) >= 3f) fall = true; }
                            if (fall) { falls++; nearFall = Mathf.Min(nearFall, dNear); } else { rapids++; nearRapid = Mathf.Min(nearRapid, dNear); }
                            lens.Add($"{(fall ? "FALL" : "rapid")} {L:0} m drop {drop:0.0} m max slope {maxS:0.00} kind {v.RiverKindAt(a)}{(wetBefore && wetAfter ? " CUTS" : "")} {dNear:0} m from spawn{(mixed ? " (mixed)" : "")}");
                        }
                    }
                    Debug.Log($"BIOME seed {seed}: STEEP within {Near} m: dry stretches no-water {cnt[1]} ({len[1]:0} m), ravine {cnt[2]} ({len[2]:0} m), too steep {cnt[3]} ({len[3]:0} m); {cuts} cut a wet line in two, {cutRC} of them between river and creek; steep ones: {rapids} rapids (nearest {nearRapid:0} m), {falls} falls (nearest {nearFall:0} m)");
                    foreach (var s in lens) Debug.Log($"BIOME seed {seed}: STEEP {s}");
                    // RAPIDS-1: the wet rapid stretches (steep, not a fall) within Near, the nearest one's middle for the stills
                    int rn = 0; float rl = 0f, rBest = 1e9f; Vector2 rAt = default; int j = 0;
                    while (j < n)
                    {
                        if (!v.RiverRapidAt(j)) { j++; continue; }
                        int a = j; float L = 0f, dN = 1e9f, dr = 0f; int mid = j;
                        while (j < n && v.RiverRapidAt(j)) { float d = v.RiverWorld(j).magnitude; if (d < dN) { dN = d; mid = j; } if (j + 1 < n && !v.RiverBreak(j)) L += (v.RiverWorld(j + 1) - v.RiverWorld(j)).magnitude; bool brk = v.RiverBreak(j); j++; if (brk) break; }
                        dr = v.RiverLevelAt(a) - v.RiverLevelAt(j - 1);
                        if (dN > Near) continue;
                        rn++; rl += L; Debug.Log($"BIOME seed {seed}: RAPID {L:0} m drop {dr:0.0} m kind {v.RiverKindAt(a)} {dN:0} m from spawn, nearest point ({v.RiverWorld(mid).x:0.0}, {v.RiverWorld(mid).y:0.0})");
                        if (dN < rBest) { rBest = dN; rAt = v.RiverWorld(mid); }
                    }
                    Debug.Log($"BIOME seed {seed}: RAPIDS within {Near} m: {rn} stretches, {rl:0} m; nearest {rBest:0} m at ({rAt.x:0.0}, {rAt.y:0.0})");
                }
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }

        public static void HangAndQuit()
        {
            int code = 0;
            try
            {
                var a = System.Environment.GetCommandLineArgs(); var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); var shape = t.shape;
                shape.valley.fromNet = true; if (System.Array.IndexOf(a, "-widthClasses") >= 0) shape.valley.netWidthFromArea = false;
                ValleyMap.NoHangCut = System.Array.IndexOf(a, "-hangOld") >= 0;
                foreach (int seed in new[] { 1, 2, 3, 4 })
                {
                    var g = new TerrainGen(seed, shape); const int R = 500; int n = 2 * R + 1; var wl = new float[n * n]; var h = new float[n * n];
                    System.Threading.Tasks.Parallel.For(0, n, j => { for (int i = 0; i < n; i++) { float x = i - R, z = j - R; h[j * n + i] = g.Height(x, z); wl[j * n + i] = g.WaterLevel(x, z); } });
                    int hang = 0, wet = 0; float worst = 0f; Vector2 wp = default; var byKind = new System.Collections.Generic.Dictionary<string, int>(); var probes = new System.Collections.Generic.List<string>(); int deep = 0; var deepKind = new System.Collections.Generic.Dictionary<string, int>();
                    for (int j = 1; j < n - 1; j++) for (int i = 1; i < n - 1; i++)
                    {
                        int c = j * n + i; if (!(wl[c] > h[c])) continue; wet++; float over = 0f;
                        foreach (int d in new[] { c + 1, c - 1, c + n, c - n }) if (!(wl[d] > h[d])) over = Mathf.Max(over, wl[c] - h[d]);
                        if (over > 0.3f && wl[c] - h[c] > 0.3f) { deep++; var pk = g.Info(i - R, j - R, 8f).Water.ToString(); deepKind.TryGetValue(pk, out int dc); deepKind[pk] = dc + 1; }
                        if (over > 0.3f)
                        {
                            hang++; if (over > worst) { worst = over; wp = new Vector2(i - R, j - R); }
                            var pi = g.Info(i - R, j - R, 8f); string kk = pi.Water.ToString(); byKind.TryGetValue(kk, out int cnt); byKind[kk] = cnt + 1;
                            if (hang % 40 == 1) probes.Add($"{g.Valley.WaterProbe(i - R, j - R)} over {over:0.00}");
                        }
                    }
                    foreach (var kv in byKind) Debug.Log($"BIOME seed {seed}: HANG by kind {kv.Key}: {kv.Value}");
                    string dk = ""; foreach (var kv in deepKind) dk += $" {kv.Key} {kv.Value}";
                    Debug.Log($"BIOME seed {seed}: HANG walls (also over 0.3 m deep at the edge cell): {deep} ({dk.Trim()})");
                    // the wet line length: line pieces within R of the spawn with water on the line at both ends
                    var v = g.Valley; float wetLen = 0f, allLen = 0f;
                    for (int k = 0; k + 1 < v.RiverPoints; k++)
                    {
                        if (v.RiverBreak(k)) continue; var p0 = v.RiverWorld(k); var p1 = v.RiverWorld(k + 1); if (Mathf.Abs(p0.x) > R || Mathf.Abs(p0.y) > R) continue;
                        float len = (p1 - p0).magnitude; allLen += len;
                        if (g.WaterLevel(p0.x, p0.y) > g.Height(p0.x, p0.y) && g.WaterLevel(p1.x, p1.y) > g.Height(p1.x, p1.y)) wetLen += len;
                    }
                    Debug.Log($"BIOME seed {seed}: HANG wet line {wetLen:0} m of {allLen:0} m of lines within {R} m");
                    if (!ValleyMap.NoHangCut)
                    {   // what the cut took off the lines: the old water's depth there, and whether a dry stretch is next to it
                        int[] bins = new int[5]; int nearDry = 0, lost = 0; bool Wt(int k) { var q = v.RiverWorld(k); return g.WaterLevel(q.x, q.y) > g.Height(q.x, q.y); }
                        for (int k = 0; k < v.RiverPoints; k++)
                        {
                            var q = v.RiverWorld(k); if (Mathf.Abs(q.x) > R || Mathf.Abs(q.y) > R || Wt(k)) continue;
                            ValleyMap.NoHangCut = true; float e = g.WaterLevel(q.x, q.y) - g.Height(q.x, q.y); bool dryNear = false;
                            if (e > 0f) for (int d = -6; d <= 6; d++) { int kk = k + d; if (kk >= 0 && kk < v.RiverPoints && !Wt(kk)) { dryNear = true; break; } }
                            ValleyMap.NoHangCut = false; if (e <= 0f) continue;
                            lost++; if (dryNear) nearDry++; bins[e < 0.5f ? 0 : e < 1f ? 1 : e < 2f ? 2 : e < 5f ? 3 : 4]++;
                        }
                        Debug.Log($"BIOME seed {seed}: HANG line points that lost water: {lost} (old water depth <0.5 m {bins[0]}, 0.5-1 {bins[1]}, 1-2 {bins[2]}, 2-5 {bins[3]}, >5 {bins[4]}; {nearDry} within 6 points of a line point dry before the cut too)");
                    }
                    foreach (var pr in probes) Debug.Log($"BIOME seed {seed}: HANG at {pr}");
                    Debug.Log($"BIOME seed {seed}: HANG {(ValleyMap.NoHangCut ? "before" : "after")}{(shape.valley.netWidthFromArea ? "" : " (old width)")}: {hang} edge cells over 0.3 m above the dry land beside (worst {worst:0.00} m at {wp}); wet ground {wet} m2 within {R} m");
                }
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
        public static void RapidProbeAndQuit()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); var shape = t.shape; shape.valley.fromNet = true;
                foreach (int sd in new[] { 1, 2, 3, 4 })
                {
                    var gg = new TerrainGen(sd, shape); var vv = gg.Valley; int all = 0, yes = 0, inW = 0; var sw = new System.Diagnostics.Stopwatch(); string bad = "";
                    for (int k = 0; k < vv.RiverPoints; k++)
                    {
                        if (!vv.RiverRapidAt(k)) continue; var w = vv.RiverWorld(k); if (w.magnitude > 500f) continue;
                        sw.Start(); var pi = gg.Info(w.x, w.y); sw.Stop(); all++; if (pi.Rapids) yes++; if (pi.WaterDist < 0f) inW++;
                        else if (bad.Length < 400) bad += $" k{k}({w.x:0},{w.y:0}) {pi.Water} {pi.WaterDist:0.0} m;";
                    }
                    Debug.Log($"BIOME RFLAG seed {sd}: {all} rapid line points within 500 m at scale 1: Rapids {yes}, in the water {inW}; {sw.Elapsed.TotalMilliseconds / Mathf.Max(1, all):0.00} ms a call; dry ones:{bad}");
                }
                var v = new TerrainGen(4, shape).Valley; int best = -1; float bd = 1e9f;
                for (int k = 0; k < v.RiverPoints; k++) if (v.RiverRapidAt(k)) { float d = v.RiverWorld(k).magnitude; if (d < bd) { bd = d; best = k; } }
                for (int k = Mathf.Max(0, best - 14); k < Mathf.Min(v.RiverPoints, best + 26); k++) Debug.Log("BIOME RPROBE " + v.RapidProbe(k));
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
        // SHORE-2: a top map round a junction: water blue (tinted by its line), dry within 10 m past the reach grey, the edges where
        // the nearest line switches black, line points red. Seed 1 is centred on the director's still (its nearest rapid's steepest
        // point); every seed also on its junction nearest the spawn. reports/playtest/biome1/junction_seed{s}_{still,near}.png
        public static void JunctionMapAndQuit()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); var shape = t.shape; shape.valley.fromNet = true;
                foreach (int sd in new[] { 1, 2, 3, 4 })
                {
                    var v = new TerrainGen(sd, shape).Valley; var js = v.Junctions(); Vector2 near = Vector2.zero; float nd = 1e9f;
                    foreach (var j in js) if (j.At.magnitude < nd) { nd = j.At.magnitude; near = j.At; }
                    Debug.Log($"BIOME JUNC seed {sd}: {js.Count} line ends join another line; within 500 m {js.FindAll(j => j.At.magnitude < 500f).Count}; nearest at ({near.x:0},{near.y:0}) {nd:0} m");
                    JunctionMap(v, near, $"junction_seed{sd}_near");
                    if (sd == 1)
                    {
                        int best = -1; float bd = 1e9f;
                        for (int k = 0; k < v.RiverPoints; k++) if (v.RiverRapidAt(k)) { float d = v.RiverWorld(k).magnitude; if (d < bd) { bd = d; best = k; } }
                        int a0 = best, b0 = best; while (a0 > 0 && v.RiverRapidAt(a0 - 1) && !v.RiverBreak(a0 - 1)) a0--; while (b0 + 1 < v.RiverPoints && v.RiverRapidAt(b0 + 1) && !v.RiverBreak(b0)) b0++;
                        for (int q = a0; q <= b0; q++) if (v.RiverSlopeAt(q) > v.RiverSlopeAt(best)) best = q;
                        JunctionMap(v, v.RiverWorld(best), "junction_seed1_still");
                    }
                }
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
        static void JunctionMap(ValleyMap v, Vector2 c, string name)
        {
            const int W = 320; const float px = 0.5f; var tex = new Texture2D(W, W, TextureFormat.RGB24, false); var lines = new int[W * W];
            int wetN = 0, wedgeN = 0;
            for (int y = 0; y < W; y++) for (int x = 0; x < W; x++)
            {
                var w = c + new Vector2((x - W / 2) * px, (y - W / 2) * px);
                v.JunctionDebug(w, out int line, out bool wet, out float dr, out float reach, out float lvl, out float gr); lines[y * W + x] = line;
                bool water = lvl > gr + 0.01f; Color col;
                if (water) { wetN++; float hue = (line * 0.137f) % 1f; col = Color.Lerp(new Color(0.15f, 0.3f, 0.45f), Color.HSVToRGB(hue, 0.6f, 0.8f), 0.35f); }
                else if (line >= 0 && dr < reach + 10f) { wedgeN++; col = new Color(0.62f, 0.6f, 0.56f); }
                else col = new Color(0.93f, 0.93f, 0.95f);
                tex.SetPixel(x, y, col);
            }
            for (int y = 1; y < W; y++) for (int x = 1; x < W; x++) { int l = lines[y * W + x]; if (l != lines[y * W + x - 1] || l != lines[(y - 1) * W + x]) tex.SetPixel(x, y, Color.black); }
            for (int k = 0; k < v.RiverPoints; k++)
            {
                var p = (v.RiverWorld(k) - c) / px + new Vector2(W / 2, W / 2); int x = Mathf.RoundToInt(p.x), y = Mathf.RoundToInt(p.y);
                if (x >= 1 && y >= 1 && x < W - 1 && y < W - 1) for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) tex.SetPixel(x + dx, y + dy, v.RiverRapidAt(k) ? new Color(1f, 0.5f, 0f) : Color.red);
            }
            tex.Apply(); Directory.CreateDirectory("../reports/playtest/biome1");
            File.WriteAllBytes($"../reports/playtest/biome1/{name}.png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            Debug.Log($"BIOME JMAP {name}: centre ({c.x:0},{c.y:0}), 160 m square: water {wetN * px * px:0} m2, dry within 10 m past the reach {wedgeN * px * px:0} m2");
        }
        // SPRUCE-ISL: the LD map of seeds 1-2 with the spruce as today (off) and as islands (on), and per map: the islands (4-joined
        // spruce cells) within the 1 km round the spawn, how many and how big, and the sub-biome shares there
        public static void IslandsAndQuit()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); var shape = t.shape; shape.valley.fromNet = true;
                foreach (int seed in new[] { 1, 2 }) foreach (bool on in new[] { false, true })
                {
                    ValleyMap.SpruceIslands = on; var g = new TerrainGen(seed, shape); var v = g.Valley; int N = v.N; float c2 = v.Cell * v.Cell;
                    var inMap = new bool[N * N]; var share = new int[16]; int cells = 0;
                    for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { var w = v.CellWorld(i, j); if (Mathf.Abs(w.x) <= 500f && Mathf.Abs(w.y) <= 500f) { inMap[j * N + i] = true; cells++; share[(int)v.SubCell(i, j)]++; } }
                    var seen = new bool[N * N]; var sizes = new System.Collections.Generic.List<float>(); var st = new System.Collections.Generic.Stack<int>(); int bankCells = 0, spruceCells = 0;
                    for (int s0 = 0; s0 < N * N; s0++)
                    {
                        if (!inMap[s0] || seen[s0] || v.SubCell(s0 % N, s0 / N) != SubBiome.Spruce) continue;
                        int n = 0; st.Push(s0); seen[s0] = true;
                        while (st.Count > 0)
                        {
                            int c = st.Pop(); n++; int ci = c % N, cj = c / N;
                            foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                            {
                                int ii = ci + di, jj = cj + dj; if (ii < 0 || jj < 0 || ii >= N || jj >= N) continue; int q = jj * N + ii;
                                if (inMap[q] && !seen[q] && v.SubCell(ii, jj) == SubBiome.Spruce) { seen[q] = true; st.Push(q); }
                            }
                        }
                        sizes.Add(n * c2);
                    }
                    for (int j = 1; j < N - 1; j++) for (int i = 1; i < N - 1; i++)
                    {
                        int k = j * N + i; if (!inMap[k] || v.SubCell(i, j) != SubBiome.Spruce) continue; spruceCells++;
                        bool bank = false; for (int dj = -3; dj <= 3 && !bank; dj++) for (int di = -3; di <= 3 && !bank; di++) { int ii = i + di, jj = j + dj; if (ii >= 0 && jj >= 0 && ii < N && jj < N) { var sb = v.SubCell(ii, jj); if (sb == SubBiome.Water || sb == SubBiome.River) bank = true; } }
                        if (bank) bankCells++;
                    }
                    sizes.Sort(); sizes.Reverse(); var big = sizes.FindAll(a => a >= 400f);
                    string sh = ""; foreach (SubBiome sb in System.Enum.GetValues(typeof(SubBiome))) if ((int)sb < 16 && share[(int)sb] > 0) sh += $" {sb} {100f * share[(int)sb] / cells:0.0}%";
                    float Dia(float a) => 2f * Mathf.Sqrt(a / Mathf.PI);
                    Debug.Log($"BIOME ISL seed {seed} islands {(on ? "ON" : "off")}: {sizes.Count} spruce patches in the 1 km2 ({big.Count} of 400 m2 or more), " +
                              $"largest {(sizes.Count > 0 ? Dia(sizes[0]) : 0f):0} m across, median of the 400+ ones {(big.Count > 0 ? Dia(big[big.Count / 2]) : 0f):0} m; spruce cells within ~{3 * v.Cell:0} m of water or river {100f * bankCells / Mathf.Max(1, spruceCells):0}%; shares:{sh}");
                    string mp = TerrainMap.ValleyPath(seed).Replace(".png", on ? "_net_spruce_islands.png" : "_net_spruce_today.png");
                    TerrainMap.Save(g, 1024f, 1024, 0f, mp);
                }
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            ValleyMap.SpruceIslands = true; // back to the default
            EditorApplication.Exit(code);
        }
        public static void MapsAndQuit()
        {
            int code = 0; try { Maps(); } catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
    }
}
