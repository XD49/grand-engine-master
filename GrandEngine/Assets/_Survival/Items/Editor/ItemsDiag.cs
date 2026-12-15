using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Items.EditorTools
{
    // ITEMS-1 diagnostics: what the land facts say along the river (batch, log lines ITEMS diag)
    public static class ItemsDiag
    {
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
