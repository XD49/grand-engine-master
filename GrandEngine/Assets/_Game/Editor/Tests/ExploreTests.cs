using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using GrandEngine.Explore;
using static GrandEngine.Explore.ExploreWorld;

namespace GrandEngine.Tests
{
    // EXP-1: the seeded exploration world, its ridge pass, the levelling tool and the radar.
    public class ExploreTests
    {
        static ExploreWorld one;
        static ExploreWorld One => one ??= Make(1);
        [SetUp] public void Up() => Knobs.Reload();
        [TearDown] public void Down() => Knobs.Reload();

        [Test]
        public void SameSeed_SameWorld_OtherSeed_Differs()
        {
            ExploreWorld b = Make(1), c = Make(2); int diff = 0;
            for (int z = 0; z < b.N; z += 7) for (int x = 0; x < b.N; x += 7) { Assert.AreEqual(One.H[z, x], b.H[z, x]); if (b.H[z, x] != c.H[z, x]) diff++; }
            Assert.Greater(diff, 1000, "another seed makes other ground");
            Assert.AreEqual(One.Trees.Count, b.Trees.Count); Assert.AreEqual(One.Spots.Count, b.Spots.Count);
            for (int i = 0; i < b.Trees.Count; i++) Assert.AreEqual(One.Trees[i].p, b.Trees[i].p);
            for (int i = 0; i < b.Spots.Count; i++) Assert.AreEqual(One.Spots[i].p, b.Spots[i].p);
            Assert.AreNotEqual(b.Trees[0].p, c.Trees[0].p); Assert.AreNotEqual(b.Spots[0].p, c.Spots[0].p);
            Assert.AreEqual((int)K("tree_count"), b.Trees.Count, "all the giant trees found room");
            foreach (var t in b.Trees) { Assert.That(t.h, Is.InRange(K("tree_h_min"), K("tree_h_max"))); Assert.That(t.w, Is.InRange(K("trunk_min_m"), K("trunk_max_m"))); }
            Assert.AreEqual(2 + (int)K("metal_count") + (int)K("warm_count"), b.Spots.Count, "every thing to find found room");
            foreach (var s in b.Spots) foreach (var u in b.Spots)
                    if (!s.Equals(u)) Assert.GreaterOrEqual(Vector2.Distance(new Vector2(s.p.x, s.p.z), new Vector2(u.p.x, u.p.z)), K("find_gap_m"));
        }

        [Test]
        public void Lake_IsDeadFlat_AndLow()
        {
            var w = One; int n = 0;
            for (int z = 0; z < w.N; z++) for (int x = 0; x < w.N; x++)
                    if ((new Vector2(x, z) * w.Cell - w.Lake).magnitude < w.LakeR) { Assert.AreEqual(w.LakeY, w.H[z, x]); n++; }
            Assert.Greater(n * w.Cell * w.Cell, 0.9f * Mathf.PI * w.LakeR * w.LakeR, "the lake is wide");
        }

        [Test]
        public void Ridge_HasAWalkablePass_ButIsAWallWithoutOne()
        {
            var w = One; float x = w.Size * 0.5f;
            Vector2 s = new(x, Mathf.Max(2f, w.RidgeZ(x) - w.Half - 60f)), n = new(x, Mathf.Min(w.Size - 2f, w.RidgeZ(x) + w.Half + 60f));
            Assert.IsTrue(w.Walkable(s, n), "a pass crosses the ridge");
            var st = w.Spots.Find(p => p.kind == ExploreWorld.Start).p;
            foreach (var p in w.Spots) Assert.IsTrue(w.Walkable(new Vector2(st.x, st.z), new Vector2(p.p.x, p.p.z)), "every thing can be walked to from the start");
            Knobs.Set("explore_pass_max", 0f);
            var closed = Make(1);
            Assert.AreEqual(0, closed.PassX.Count);
            Assert.IsFalse(closed.Walkable(s, n), "without a pass the ridge is too steep to walk over");
        }

        [Test]
        public void Hills_ThirtyFiveMetresOfRelief_AndAPathFromTheStartToTheHillTopAndTheBowl()
        {
            foreach (int seed in new[] { 1, 2, 3 })
            {
                var w = seed == 1 ? One : Make(seed); var st = w.Spots.Find(p => p.kind == ExploreWorld.Start).p; var s = new Vector2(st.x, st.z);
                float top = w.Sample(w.HillTop.x, w.HillTop.y), view = w.Sample(w.View.x, w.View.y), low = w.Sample(w.Valley.x, w.Valley.y), lo = float.MaxValue, hi = float.MinValue;
                for (int z = 0; z < w.N; z += 3) for (int x = 0; x < w.N; x += 3) { if (w.RidgeDist(x * w.Cell, z * w.Cell) < w.Half + 5f) continue; lo = Mathf.Min(lo, w.H[z, x]); hi = Mathf.Max(hi, w.H[z, x]); }
                Assert.GreaterOrEqual(hi - lo, 30f, $"seed {seed}: about 35 m of relief off the ridge");
                Assert.GreaterOrEqual(top - w.LakeY, 0.8f * K("hill_m"), $"seed {seed}: the hill top stands over the lake");
                Assert.GreaterOrEqual(view - w.LakeY, 0.5f * K("hill_m"), $"seed {seed}: the view point is well up the hill");
                Assert.LessOrEqual((w.View - w.Lake).magnitude - w.LakeR, 70f, $"seed {seed}: the ice edge is inside the fog from the view point");
                Assert.IsTrue(w.Walkable(s, w.HillTop), $"seed {seed}: a path from the start to the hill top");
                Assert.IsTrue(w.Walkable(s, w.View), $"seed {seed}: a path to the view point");
                Assert.IsTrue(w.Walkable(s, w.Valley), $"seed {seed}: a path into the bowl");
                Assert.LessOrEqual(low, w.Sample(w.Valley.x + 60f, w.Valley.y) - 0.6f * K("valley_m"), $"seed {seed}: the bowl is deep");
                float max = Mathf.Tan(30f * Mathf.Deg2Rad); int steep = 0, all = 0; // the hill itself is climbable: almost none of it is over 30 degrees
                for (int z = 0; z < w.N; z++) for (int x = 0; x < w.N; x++) { if ((new Vector2(x, z) * w.Cell - w.HillTop).magnitude > w.Bumps[0].r) continue; all++; if (w.Grade(x, z) > max) steep++; }
                Assert.Less(steep, all * 0.05f, $"seed {seed}: the hill's slopes stay under 30 degrees");
            }
        }

        [Test]
        public void Level_NeverMovesGroundMoreThanTheMax()
        {
            const int N = 40; float cell = 1f, max = K("level_max_m"); var h0 = new float[N, N];
            for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) h0[z, x] = x * 0.8f; // a 39 deg slope
            var h = (float[,])h0.Clone(); var c = new Vector2(20f, 20f);
            for (int i = 0; i < 10; i++) Level(h, h0, cell, c, K("level_r_m"), -100f, 1f, max);
            for (int i = 0; i < 10; i++) Level(h, h0, cell, c, K("level_r_m"), 100f, 0.5f, max);
            for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) Assert.LessOrEqual(Mathf.Abs(h[z, x] - h0[z, x]), max + 1e-4f);
            Assert.AreEqual(h0[20, 20] + max, h[20, 20], 1e-4f, "pulled as far as allowed");
            Assert.AreEqual(h0[20, 0], h[20, 0], "outside the circle the ground is untouched");
            h = (float[,])h0.Clone(); float target = Snap(h0[20, 20] + 0.2f, K("level_step_m"));
            Level(h, h0, cell, c, K("level_r_m"), target, 1f, max);
            Assert.AreEqual(16f, target); Assert.AreEqual(target, h[20, 24], 1e-4f, "within reach the pad comes out flat at the snapped height");
        }

        [Test]
        public void Radar_ListsWhatIsInRange_AndStillThingsAreNotMoving()
        {
            var things = new List<RadarThing>
            {
                new() { pos = new Vector3(10f, 0f, 0f), kind = Metal }, new() { pos = new Vector3(0f, 0f, 79f), kind = Warm },
                new() { pos = new Vector3(-81f, 0f, 0f), kind = Metal }, new() { pos = new Vector3(0f, 0f, -30f), kind = Metal },
            };
            var blips = new List<Blip>(); float range = K("radar_range_m");
            Radar.Sweep(Vector3.zero, range, K("radar_move_m"), things, blips);
            Assert.AreEqual(3, blips.Count, "the three in range, not the one at 81 m");
            Assert.AreEqual(new[] { Metal, Warm, Metal }, blips.ConvertAll(b => b.kind).ToArray(), "nothing moves on the first sweep");
            things[3].pos += new Vector3(2f, 0f, 0f); things[2].pos += new Vector3(-5f, 0f, 0f); things[0].pos += new Vector3(0f, 3f, 0f); // up is not moving
            Radar.Sweep(Vector3.zero, range, K("radar_move_m"), things, blips);
            Assert.AreEqual(new[] { Metal, Warm, Moving }, blips.ConvertAll(b => b.kind).ToArray());
            Radar.Sweep(Vector3.zero, range, K("radar_move_m"), things, blips);
            Assert.AreEqual(new[] { Metal, Warm, Metal }, blips.ConvertAll(b => b.kind).ToArray(), "it stopped, so it is not moving any more");
        }

        // EXP-1b: the hop. The walker is glued to the height map, so on a 200 m run that starts straight down the seed's steepest
        // walkable slope its feet are never more than 2 cm from the ground, and it never ends a step on ground over the walk limit.
        [Test]
        public void Walker_200mDownhill_StaysOnTheGround_AndSteepGroundRefusesTheStep()
        {
            var w = One; float deg = K("walk_slope_deg"), max = Mathf.Tan(deg * Mathf.Deg2Rad), r = K("walker_r_m"), dt = 1f / 30f, run = 0f, off = 0f;
            var p = ExploreBenchTools.Steepest(w); var dir = ExploreBenchTools.Down(w, p).normalized;
            Assert.Greater(w.Slope(p.x, p.z), Mathf.Tan(15f * Mathf.Deg2Rad), "the start is a real slope");
            for (int i = 0; i < 6000 && run < 200f; i++)
            {
                var q = w.Walk(p, dir * K("run_v") * dt, deg, r); run += (q - p).magnitude; p = q;
                off = Mathf.Max(off, Mathf.Abs(p.y - w.Sample(p.x, p.z)));
                Assert.LessOrEqual(w.Slope(p.x, p.z), max + 1e-4f, "never standing on ground over the walk limit");
            }
            Assert.GreaterOrEqual(run, 200f, "the run covered 200 m"); Assert.LessOrEqual(off, 0.02f, "feet within 2 cm of the ground");
            // straight at the ridge's face (far from a pass): the walker stops at the foot instead of climbing or sliding up
            float x = 0f; for (float c = 60f; c < w.Size - 60f; c += 20f) { bool far = true; foreach (float px in w.PassX) far &= Mathf.Abs(c - px) > 120f; if (far) { x = c; break; } }
            p = new Vector3(x, 0f, w.RidgeZ(x) - w.Half - 30f); float crest = w.Sample(x, w.RidgeZ(x));
            for (int i = 0; i < 900; i++) p = w.Walk(p, Vector3.forward * K("run_v") * dt, deg, r);
            Assert.Less(p.y, crest - 0.5f * K("height_m"), "the steep face was not climbed");
            Assert.AreEqual(w.Sample(p.x, p.z), p.y, 0.02f);
        }

        // EXP-4: the hill pays off: the fog thins with the camera's height
        [Test]
        public void Fog_ThinsWithHeight()
        {
            Assert.AreEqual(1f, FogMult(-5f)); Assert.AreEqual(1f, FogMult(1.8f), "ground level sees as far as before");
            var w = One; float top = w.Sample(w.HillTop.x, w.HillTop.y) + 1.8f;
            Assert.AreEqual(K("fog_high_mult"), FogMult(top), 0.001f, "on the big hill the fog is at its thinnest");
            float last = 1f; for (float y = 0f; y < 40f; y += 0.5f) { float m = FogMult(y); Assert.GreaterOrEqual(m, last); last = m; }
            Assert.Greater(K("fog_high_mult"), 2f);
        }

        // EXP-4: far things worth walking to, placed by the world's dice
        [Test]
        public void FarThings_SameSeedSamePlaces_TwoInViewOfTheHill()
        {
            ExploreWorld a = One, b = Make(1), c = Make(2);
            Assert.AreEqual((int)K("land_count"), a.Lands.Count); Assert.GreaterOrEqual(a.Lands.Count, 3);
            for (int i = 0; i < a.Lands.Count; i++) { Assert.AreEqual(a.Lands[i].p, b.Lands[i].p); Assert.AreEqual(a.Lands[i].kind, b.Lands[i].kind); }
            Assert.AreNotEqual(a.Lands[0].p, c.Lands[0].p);
            var kinds = new HashSet<int>(); int seen = 0; float reach = K("fog_end_m") * K("fog_high_mult") * (1f + K("lmast_h_m") / K("fog_tall_m"));
            foreach (var l in a.Lands)
            {
                kinds.Add(l.kind); var q = new Vector2(l.p.x, l.p.z);
                Assert.IsTrue(a.Open(q, 0f), "not in the lake, not on the ridge");
                if ((q - a.HillTop).magnitude <= K("land_view_max_m")) seen++;
                foreach (var m in a.Lands) if (!l.Equals(m)) Assert.GreaterOrEqual((q - new Vector2(m.p.x, m.p.z)).magnitude, K("land_gap_m"));
            }
            Assert.AreEqual(3, kinds.Count, "a mast, a ring and a wreck");
            Assert.GreaterOrEqual(seen, 2, "two of them are near enough to see from the hill top");
            Assert.Less(K("land_view_max_m"), K("fog_end_m") * K("fog_high_mult") * 1.2f, "and inside the thin fog up there");
            Assert.Greater(reach, K("land_view_max_m"));
        }

        // EXP-4: the far fog opens now and then, and is shut most of the time
        [Test]
        public void FarFog_ThinsNowAndThen()
        {
            float every = K("colossus_every_s"), show = K("colossus_show_s"); int open = 0, n = 0;
            Assert.AreEqual(1f, Thin(show * 0.5f), 0.001f); Assert.AreEqual(0f, Thin(show + 0.1f)); Assert.AreEqual(1f, Thin(every + show * 0.5f), 0.001f);
            for (float t = 0f; t < every; t += 0.25f) { n++; if (Thin(t) > 0.05f) open++; }
            Assert.Less(open, n / 2, "shut more than it is open");
        }

        // EXP-4: the colossus is huge, far, and never comes close, however hard you run at it
        [Test]
        public void Colossus_IsHuge_AndNeverComesClose()
        {
            var root = new GameObject("t"); var mat = new Material(Shader.Find("GrandEngine/ExploreTall") ?? Shader.Find("Hidden/InternalErrorShader"));
            try
            {
                var w = One; var p = new Vector3(w.HillTop.x, 0f, w.HillTop.y);
                var c = ExploreColossus.Make(root.transform, w, mat, p + Vector3.forward * K("colossus_far_m"), 90f);
                Assert.GreaterOrEqual(c.H, 60f); Assert.GreaterOrEqual(K("colossus_far_m"), 300f); Assert.GreaterOrEqual(K("colossus_min_m"), 300f);
                float min = float.MaxValue, moved = 0f; var start = c.Pos;
                for (int i = 0; i < 2400; i++)
                {
                    var d = c.Pos - p; d.y = 0f; p += d.normalized * 7f * 0.05f; // a walker running straight at it for two minutes
                    c.Tick(0.05f, p); d = c.Pos - p; d.y = 0f; min = Mathf.Min(min, d.magnitude);
                }
                moved = (c.Pos - start).magnitude;
                Assert.GreaterOrEqual(min, K("colossus_min_m"), "it keeps its distance");
                Assert.Greater(moved, 50f, "and it walks");
            }
            finally { Object.DestroyImmediate(root); Object.DestroyImmediate(mat); }
        }
    }
}
