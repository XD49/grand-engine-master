using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Items.EditorTools
{
    // ITEMS-1 diagnostics: what the land facts say along the river (batch, log lines ITEMS diag)
    public static class ItemsDiag
    {
        // ITEMS-1 item 7: cobble and edge rock per river width class (RiverHalfWidthAt at the nearest line point), the step-2 water
        // rule read through the point call (gen.Info), 1 km round the spawn, net seeds 1-4. Log lines "ITEMS widths".
        static readonly float[] ClassTop = { 8f, 12f, 20f, 1e9f }; // RiverHalfWidthAt bands, m: < 8 is rHalf < 4 (the narrow arms)
        static readonly string[] ClassName = { "hw<8", "hw 8-12", "hw 12-20", "hw>=20" };
        static int ClassOf(float hw) { int c = 0; while (hw >= ClassTop[c]) c++; return c; }
        public static void Widths()
        {
            var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/Settings/TerrainSettings.asset");
            var table = ItemTable.CreateDefault(); int rCob = table.rows.FindIndex(r => r.id == "cobble"), rRock = table.rows.FindIndex(r => r.id == "edge_rock");
            const float H = 500f; var area = new Rect(-H, -H, 2f * H, 2f * H);
            bool onlyValley = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-widthsValley") >= 0;
            for (int seed = onlyValley ? 0 : 1; seed <= (onlyValley ? 0 : 4); seed++)
            {
                var shape = JsonUtility.FromJson<TerrainShape>(JsonUtility.ToJson(ts.shape)); shape.valley.fromNet = seed > 0; if (seed == 0) seed = 1;
                var gen = new TerrainGen(seed, shape); var v = gen.Valley; var land = new ValleyLandFacts(gen);
                int C = ClassTop.Length; var metres = new float[C]; var reach = new List<float>[C]; for (int c = 0; c < C; c++) reach[c] = new List<float>();
                // water reach from the line, both sides, and the probes 1.5 m onto land past the edge
                var probes = new List<(Vector2 p, int c)>(); var slopes = new List<float>(); int fitRock = 0; var probeFit = new ItemPlacer(table, land, seed);
                for (int k = 0; k + 1 < v.RiverPoints; k++)
                {
                    if (v.RiverBreak(k) || !v.RiverWetAt(k) || v.RiverKindAt(k) == 2) continue;
                    var a = v.RiverWorld(k); var b = v.RiverWorld(k + 1); if (!area.Contains(a)) continue;
                    int c = ClassOf(v.RiverHalfWidthAt(k)); metres[c] += Vector2.Distance(a, b);
                    if (k % 4 != 0) continue;
                    var tan = (b - a).normalized; var nrm = new Vector2(-tan.y, tan.x);
                    foreach (float sd in new[] { -1f, 1f })
                    {
                        float s = 0f; if (!land.IsWater(a.x, a.y)) continue;
                        while (s < 60f && land.IsWater(a.x + nrm.x * sd * (s + 0.5f), a.y + nrm.y * sd * (s + 0.5f))) s += 0.5f;
                        reach[c].Add(s / v.RiverHalfWidthAt(k)); probes.Add((a + nrm * sd * (s + 1.5f), c));
                        slopes.Add(land.SlopeDeg(a.x + nrm.x * sd * (s + 0.25f), a.y + nrm.y * sd * (s + 0.25f)));
                        var pe = a + nrm * sd * (s + 0.25f); if (probeFit.Fits(table.rows[rRock], pe)) fitRock++;
                    }
                }
                slopes.Sort(); Debug.Log($"ITEMS widths {(shape.valley.fromNet ? "net" : "valley")} seed {seed}: slope at the water's edge median {(slopes.Count > 0 ? slopes[slopes.Count / 2] : 0):0} deg, p10 {(slopes.Count > 0 ? slopes[slopes.Count / 10] : 0):0}, p90 {(slopes.Count > 0 ? slopes[slopes.Count * 9 / 10] : 0):0}; edge rock rule fits at 0.25 m past the edge {fitRock} of {slopes.Count}");
                {
                    // the point call at each probe (1.5 m onto land past the marched edge): running or still, and its edge distance
                    var run = new int[C]; var still = new int[C]; var none = new int[C]; var ins = new int[C]; var outs = new int[C]; var n = new int[C]; var inBand = new int[C];
                    var err = new List<float>[C]; for (int c = 0; c < C; c++) err[c] = new List<float>();
                    foreach (var (p, c) in probes)
                    {
                        var f = land.Water(p.x, p.y, 8f); n[c]++;
                        if (f.Kind == WaterKind.Running) run[c]++; else if (f.Kind == WaterKind.Still) still[c]++; else none[c]++;
                        if (f.Bend < 0) ins[c]++; else if (f.Bend > 0) outs[c]++;
                        if (f.Kind != WaterKind.None) err[c].Add(f.Edge - 1.5f);
                        if (f.Kind == WaterKind.Running && f.Edge >= 0f && f.Edge <= 3f) inBand[c]++;
                    }
                    var placer = new ItemPlacer(table, land, seed); var items = placer.Area(area);
                    var cob = new int[C]; var rock = new int[C]; int cobFar = 0, rockFar = 0;
                    foreach (var it in items)
                    {
                        if (it.Row != rCob && it.Row != rRock) continue;
                        int k = land.NearestRiverPoint(new Vector2(it.At.x, it.At.z), 30f, out _);
                        if (k < 0) { if (it.Row == rCob) cobFar++; else rockFar++; continue; }
                        int c = ClassOf(v.RiverHalfWidthAt(k)); if (it.Row == rCob) cob[c]++; else rock[c]++;
                    }
                    var line = new System.Text.StringBuilder($"ITEMS widths {(shape.valley.fromNet ? "net" : "valley")} seed {seed} POINT CALL: ");
                    for (int c = 0; c < C; c++)
                    {
                        reach[c].Sort(); float med = reach[c].Count > 0 ? reach[c][reach[c].Count / 2] : 0f, hi = reach[c].Count > 0 ? reach[c][reach[c].Count * 9 / 10] : 0f;
                        err[c].Sort(); float em = err[c].Count > 0 ? err[c][err[c].Count / 2] : 0f, e10 = err[c].Count > 0 ? err[c][err[c].Count / 10] : 0f, e90 = err[c].Count > 0 ? err[c][err[c].Count * 9 / 10] : 0f;
                        float km = metres[c] / 1000f;
                        line.Append($"| {ClassName[c]}: {metres[c]:0} m of river, water reach/hw median {med:0.00} p90 {hi:0.00}; bank probes 1.5 m past the edge {n[c]}: running {run[c]} still {still[c]} none {none[c]}, " +
                                    $"inside {ins[c]} outside {outs[c]}; WaterDist minus 1.5 m median {em:0.0} p10 {e10:0.0} p90 {e90:0.0}; in the cobble band (running, 0-3 m) {inBand[c]}; " +
                                    $"cobble {cob[c]} ({(km > 0 ? cob[c] / km : 0):0.0}/km), edge rock {rock[c]} ({(km > 0 ? rock[c] / km : 0):0.0}/km) ");
                    }
                    var segs = new List<RiverSeg>(); land.RiverIn(area, segs);
                    line.Append($"| not within 30 m of a line: cobble {cobFar}, edge rock {rockFar}; bank samples {placer.LastBankSamples}, line pieces in the square {segs.Count}; point calls {land.InfoCalls}");
                    Debug.Log(line.ToString());
                }
            }
        }

        public static void Run()
        {
            var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/Settings/TerrainSettings.asset");
            foreach (bool net in new[] { true, false })
            {
                var shape = JsonUtility.FromJson<TerrainShape>(JsonUtility.ToJson(ts.shape)); shape.valley.fromNet = net;
                var gen = new TerrainGen(1, shape); var v = gen.Valley; var land = new ValleyLandFacts(gen);
                int n = 0, run = 0, still = 0, none = 0, inside = 0, outside = 0, wet = 0; var subs = new int[8]; float minE = 99f, maxE = -99f;
                var rng = new System.Random(5);
                for (int k = 0; k < v.RiverPoints && n < 3000; k += 3)
                {
                    var p = v.RiverWorld(k); if (p.magnitude > 500f) continue;
                    var q = p + new Vector2((float)rng.NextDouble() * 2f - 1f, (float)rng.NextDouble() * 2f - 1f).normalized * (float)(rng.NextDouble() * 20.0);
                    var f = land.Water(q.x, q.y, 6f); n++; subs[(int)land.Sub(q.x, q.y)]++;
                    if (f.Kind == WaterKind.Running) run++; else if (f.Kind == WaterKind.Still) still++; else none++;
                    if (f.Bend < 0) inside++; if (f.Bend > 0) outside++; if (f.Edge < 0f) wet++;
                    if (f.Kind != WaterKind.None) { minE = Mathf.Min(minE, f.Edge); maxE = Mathf.Max(maxE, f.Edge); }
                }
                Debug.Log($"ITEMS diag net={net}: {n} points 0-20 m from the river line: running {run}, still {still}, none {none}; inside {inside}, outside {outside}; in water {wet}; edge {minE:0.0}..{maxE:0.0}; " +
                          $"subs B{subs[0]} R{subs[1]} W{subs[2]} S{subs[3]} O{subs[4]} V{subs[5]} G{subs[6]} water{subs[7]}; river half width at 0: {v.RiverHalfWidthAt(0):0.0}, kind {v.RiverKindAt(0)}, wet {v.RiverWetAt(0)}");
                // open ground: wind share and the knoll
                int open = 0, w120 = 0, w125 = 0, k05 = 0, k15 = 0;
                for (int i = 0; i < 40000; i++)
                {
                    float x = (float)rng.NextDouble() * 1000f - 500f, z = (float)rng.NextDouble() * 1000f - 500f; if (land.Sub(x, z) != SubBiome.Open) continue; open++;
                    float s = land.WindShare(x, z); if (s >= 1.2f) w120++; if (s >= 1.25f) w125++;
                    float h = land.Height(x, z), ring = 0f; for (int a = 0; a < 6; a++) { float t = a * Mathf.PI / 3f; ring += land.Height(x + 6f * Mathf.Cos(t), z + 6f * Mathf.Sin(t)); }
                    float kn = h - ring / 6f; if (kn >= 0.05f) k05++; if (kn >= 0.15f) k15++;
                }
                Debug.Log($"ITEMS diag net={net}: open points {open}: wind>=1.2 {w120}, >=1.25 {w125}; knoll >=0.05 m {k05}, >=0.15 m {k15}");
            }
        }
    }
}
