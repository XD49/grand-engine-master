using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Terrain.Tests
{
    // POINT-1: Gen.Info on both valleys: the pond centre is in the pond (negative, still), the spawn is dry, the distance agrees
    // with a fine brute search on the way to the pond, river points are running with a bend and a slope, and many threads read
    // the same answers as one
    public sealed class PointInfoTests
    {
        static TerrainGen Gen(bool net) => new TerrainGen(1, new TerrainShape { form = LandShape.Valley, valley = new ValleyShape { fromNet = net } });
        static float Brute(TerrainGen g, float x, float z, float max)
        {
            for (float r = 0f; r <= max; r += 0.5f)
                for (int s = 0; s < 96; s++) { float a = s * 6.283f / 96f, px = x + Mathf.Cos(a) * r, pz = z + Mathf.Sin(a) * r; if (g.WaterLevel(px, pz) > g.Height(px, pz)) return r; }
            return max;
        }

        [Test]
        public void BothValleys([Values(false, true)] bool net)
        {
            var g = Gen(net); var v = g.Valley; Assert.IsNotNull(v);
            var pc = v.PondCentre; var a = g.Info(pc.x, pc.y);
            Assert.Less(a.WaterDist, 0f, $"net {net}: the pond centre is in the water"); Assert.AreEqual(PointWater.Pond, a.Water); Assert.IsFalse(a.Running);
            Assert.AreEqual(g.WaterLevel(pc.x, pc.y), a.WaterSurface, 1e-3f, "the pond's surface");
            var s = g.Info(0f, 0f); Assert.Greater(s.WaterDist, 0f, "the spawn is dry"); Assert.AreEqual(g.Height(0f, 0f), s.Height);
            Assert.AreEqual(v.Sub(0f, 0f), s.Sub); Assert.GreaterOrEqual(s.SlopeDeg, 0f); Assert.Greater(s.WindExposure, 0f);
            for (int k = 0; k < 12; k++)
            {
                var p = pc * (k / 12f); var i = g.Info(p.x, p.y); if (i.WaterDist <= 0f) continue;
                float b = Brute(g, p.x, p.y, 64f); Assert.AreEqual(b, i.WaterDist, 2f + 0.13f * b, $"net {net}: point {p} ({k}/12)");
            }
            // a river point: running, its bend read, a slope >= 0
            int found = 0;
            for (int k = 0; k < v.RiverPoints && found < 20; k += 37)
            {
                var r = v.RiverWorld(k); var i = g.Info(r.x + 1f, r.y); if (!i.Running) continue; found++;
                Assert.AreNotEqual(BendSide.None, i.Bend, $"river point {k}"); Assert.GreaterOrEqual(i.StreamSlope, 0f); Assert.IsFalse(float.IsNaN(i.WaterSurface));
            }
            Assert.Greater(found, 0, $"net {net}: some river point reads running water");
        }

        // POINT-2 (Coder 2 found it, 12-15): beside running water the call measured from the line's flat, not the real wet edge, so
        // 1.5 m off the water it said 5-7 m. BothValleys missed it: its points lie on the way to the pond (none just off a river) and
        // its 2 m + 13% band let a few metres through. Here: points 0.5, 1.5 and 3 m past the marched edge of rivers and creeks of
        // each width, on net seeds 1-4 and the hand-built valley, against a fine search (0.1 m), within 0.5 m.
        static float Fine(TerrainGen g, float x, float z, float max)
        {
            for (float r = 0f; r <= max; r += 0.1f)
                for (int s = 0; s < 240; s++) { float a = s * 6.283f / 240f, px = x + Mathf.Cos(a) * r, pz = z + Mathf.Sin(a) * r; if (g.WaterLevel(px, pz) > g.Height(px, pz)) return r; }
            return max;
        }
        [Test]
        public void BesideRunningWater([Values(0, 1, 2, 3, 4)] int seed)
        {
            bool net = seed > 0; var g = new TerrainGen(Mathf.Max(1, seed), new TerrainShape { form = LandShape.Valley, valley = new ValleyShape { fromNet = net } });
            var v = g.Valley; var per = new int[3]; float minHw = 1e9f; int n = 0; var worst = 0f; string worstAt = "";
            for (int k = 3; k + 3 < v.RiverPoints && (per[0] < 3 || per[1] < 3 || per[2] < 3); k += 7)
            {
                var c = v.RiverWorld(k); if (c.magnitude > 1500f || !v.RiverWetAt(k) || !(g.WaterLevel(c.x, c.y) > g.Height(c.x, c.y))) continue;
                if (v.RiverBreak(k - 1) || v.RiverBreak(k)) continue;
                float hw = v.RiverHalfWidthAt(k); int cls = hw < 5f ? 0 : hw < 9f ? 1 : 2; minHw = Mathf.Min(minHw, hw); if (per[cls] >= 3) continue;
                var tg = (v.RiverWorld(k + 1) - v.RiverWorld(k - 1)).normalized; var nrm = new Vector2(-tg.y, tg.x);
                // the marched edge: 5 cm steps out to the first dry ground
                float e = 0f; while (e < 60f && g.WaterLevel(c.x + nrm.x * e, c.y + nrm.y * e) > g.Height(c.x + nrm.x * e, c.y + nrm.y * e)) e += 0.05f;
                if (e >= 60f) continue; per[cls]++;
                foreach (float off in new[] { 0.5f, 1.5f, 3f })
                {
                    var q = c + nrm * (e + off); var i = g.Info(q.x, q.y);
                    if (!(g.WaterLevel(q.x, q.y) > g.Height(q.x, q.y)))
                    {
                        float b = Fine(g, q.x, q.y, off + 1f); float err = Mathf.Abs(i.WaterDist - b); n++;
                        if (err > worst) { worst = err; worstAt = $"line point {k} (half {hw:0.0} m) +{off} m: call {i.WaterDist:0.00} vs {b:0.00}"; }
                        Assert.AreEqual(b, i.WaterDist, 0.5f, $"seed {seed} net {net}: line point {k} (half width {hw:0.0} m), {off} m past the edge");
                        Assert.Greater(i.WaterDist, 0f, "dry land reads a positive distance");
                    }
                }
            }
            Debug.Log($"POINT-2 seed {seed} net {net}: {n} points beside running water (width classes <5 / 5-9 / 9+ m half: {per[0]}/{per[1]}/{per[2]}; narrowest wet line within 1.5 km {minHw:0.0} m), worst {worst:0.00} m {worstAt}");
            Assert.Greater(n, 3, "some points beside running water");
        }

        [Test]
        public void SameOnManyThreads()
        {
            var g = Gen(true); var pts = new Vector2[400]; for (int k = 0; k < pts.Length; k++) pts[k] = new Vector2((k % 20) * 13f - 130f, (k / 20) * 13f - 130f);
            var one = new PointInfo[pts.Length]; var many = new PointInfo[pts.Length];
            System.Threading.Tasks.Parallel.For(0, pts.Length, k => many[k] = g.Info(pts[k].x, pts[k].y));
            for (int k = 0; k < pts.Length; k++) one[k] = g.Info(pts[k].x, pts[k].y);
            for (int k = 0; k < pts.Length; k++) { Assert.AreEqual(one[k].WaterDist, many[k].WaterDist, $"point {k}"); Assert.AreEqual(one[k].Water, many[k].Water); Assert.AreEqual(one[k].Bend, many[k].Bend); }
            var sw = System.Diagnostics.Stopwatch.StartNew(); for (int k = 0; k < pts.Length; k++) g.Info(pts[k].x, pts[k].y);
            Debug.Log($"POINT-1: {pts.Length} Info calls in {sw.Elapsed.TotalMilliseconds:0.0} ms on one thread");
            // the split: what one call costs by what it found, against the plain reads it is built from
            var by = new System.Collections.Generic.Dictionary<string, (int n, double ms)>(); var w1 = new System.Diagnostics.Stopwatch();
            foreach (var q in pts)
            {
                w1.Restart(); var i = g.Info(q.x, q.y); double ms = w1.Elapsed.TotalMilliseconds;
                string key = i.Water == PointWater.None ? "no water in 64 m" : i.WaterDist < 0f ? $"in {i.Water}" : $"dry, {i.Water} {(i.WaterDist < 16f ? "<16 m" : "16-64 m")}";
                by.TryGetValue(key, out var e); by[key] = (e.n + 1, e.ms + ms);
            }
            w1.Restart(); foreach (var q in pts) g.Height(q.x, q.y); double h = w1.Elapsed.TotalMilliseconds;
            w1.Restart(); foreach (var q in pts) g.WaterLevel(q.x, q.y); double wl = w1.Elapsed.TotalMilliseconds;
            var sb = new System.Text.StringBuilder($"POINT-1 split: Height {h * 1000 / pts.Length:0} us, WaterLevel {wl * 1000 / pts.Length:0} us a call");
            foreach (var kv in by) sb.Append($"; {kv.Key}: {kv.Value.n} at {kv.Value.ms * 1000 / kv.Value.n:0} us");
            Debug.Log(sb.ToString());
        }

        [Test]
        public void TreesAreThePureScatter([Values(false, true)] bool net)
        {
            var g = Gen(net); var a = TerrainTrees.TreesNear(g, 0f, 0f, 300f); var b = TerrainTrees.TreesNear(g, 0f, 0f, 300f);
            Assert.Greater(a.Count, 5, "some scatter trees within 300 m"); Assert.AreEqual(a.Count, b.Count);
            for (int i = 0; i < a.Count; i++) { Assert.AreEqual(a[i].Pos, b[i].Pos); Assert.Greater(a[i].Pos.magnitude, 60f); Assert.LessOrEqual(g.SlopeDeg(a[i].Pos.x, a[i].Pos.y), 30f); }
            var other = TerrainTrees.TreesNear(new TerrainGen(2, new TerrainShape { form = LandShape.Valley, valley = new ValleyShape { fromNet = net } }), 0f, 0f, 300f);
            Assert.IsFalse(other.Count == a.Count && other.Count > 0 && other[0].Pos == a[0].Pos, "another seed lays other trees");
            Debug.Log($"TREES-Q net {net}: {a.Count} trees within 300 m");
        }
    }
}
