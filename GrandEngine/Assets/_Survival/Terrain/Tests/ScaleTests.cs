using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Terrain.Tests
{
    // SCALE-1 (director 12-14): the world scale shrinks the land sideways only (heights kept), so slopes steepen by 1 / scale.
    // Logs per scale: the walkable share (under 20 and under 30 deg) of the start basin and of the first 500 m, and whether the
    // flat start (200 m across at x1, its radius x scale) is still flat.
    public sealed class ScaleTests
    {
        static TerrainShape Shape()
        {
#if UNITY_EDITOR
            var t = UnityEditor.AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/Settings/TerrainSettings.asset");
            // the width scale is the wedge land's (BIOME-1: the valley ignores it); a copy, so the asset is not changed
            if (t) { var c = JsonUtility.FromJson<TerrainShape>(JsonUtility.ToJson(t.shape)); c.form = LandShape.Wedges; return c; }
#endif
            return new TerrainShape { form = LandShape.Wedges };
        }

        [Test]
        public void ScaleShrinksSidewaysAndKeepsHeights()
        {
            var a = new TerrainGen(3, Shape()); var b = new TerrainGen(3, Shape()) { Scale = 0.5f };
            foreach (var p in new[] { new Vector2(40f, 10f), new Vector2(-120f, 260f), new Vector2(300f, -500f) })
                Assert.AreEqual(a.Height(p.x, p.y), b.Height(p.x * 0.5f, p.y * 0.5f), 1e-3f, "x0.5: the same land at half the distance, the same height");
            Assert.AreEqual(a.Height(0f, 0f), b.Height(0f, 0f), 1e-4f, "the start stays where it is");
        }

        [Test]
        public void WalkableShareAtEachScale()
        {
            var shape = Shape();
            foreach (var (s, keep) in new[] { (1f, 0f), (0.75f, 0f), (0.5f, 0f), (0.5f, 100f) })
            {
                float flatShown = keep > 0f ? keep : 100f * s; int bN = 0, b20 = 0, b30 = 0, dN = 0, d20 = 0, d30 = 0, fN = 0, f5 = 0; float fMax = 0f;
                for (int seed = 1; seed <= 5; seed++)
                {
                    var g = new TerrainGen(seed, shape) { Scale = s, KeepFloorM = keep }; float flatR = keep > 0f ? keep : 100f * s;
                    float basinR = keep > 0f ? keep + (shape.homeBasin.meanRadius - keep) * s : shape.homeBasin.meanRadius * s;
                    for (float z = -500f; z <= 500f; z += 6f) for (float x = -500f; x <= 500f; x += 6f)
                    {
                        float r = Mathf.Sqrt(x * x + z * z); if (r > 500f) continue;
                        float sl = g.SlopeDeg(x, z);
                        dN++; if (sl < 20f) d20++; if (sl < 30f) d30++;
                        if (g.Distance(x, z) < basinR) { bN++; if (sl < 20f) b20++; if (sl < 30f) b30++; }
                        if (r <= flatR) { fN++; if (sl < 5f) f5++; fMax = Mathf.Max(fMax, sl); }
                    }
                }
                Debug.Log($"SCALE1 x{s:0.00}{(keep > 0f ? $" home floor kept {keep:0} m" : "")} (seeds 1-5): start basin {100f * b20 / Mathf.Max(1, bN):0}% under 20 deg, {100f * b30 / Mathf.Max(1, bN):0}% under 30 deg; " +
                          $"first 500 m {100f * d20 / Mathf.Max(1, dN):0}% under 20, {100f * d30 / Mathf.Max(1, dN):0}% under 30; " +
                          $"flat start ({flatShown:0} m radius) {100f * f5 / Mathf.Max(1, fN):0}% under 5 deg, steepest {fMax:0.0} deg");
            }
        }
    }
}
