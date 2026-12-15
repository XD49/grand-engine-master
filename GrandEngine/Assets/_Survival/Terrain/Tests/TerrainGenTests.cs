using System.Collections.Generic;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Terrain.Tests
{
    // TERRAIN-1 step 1 + 1c: the generator is pointwise and seeded; the start is the lowest point; the shape climbs outward; the ring
    // draws only around the focus.
    public sealed class TerrainGenTests
    {
        // these test the wedge land (BIOME-1 made the valley the default form)
        static TerrainGen Gen(int seed) => new TerrainGen(seed, new TerrainShape { form = LandShape.Wedges });

        [Test]
        public void TheSameSeedMakesTheSameLand()
        {
            var a = Gen(7).Fill(Vector2.zero, 300f, 1f); var b = Gen(7).Fill(Vector2.zero, 300f, 1f);
            Assert.AreEqual(TerrainGen.HashOf(a), TerrainGen.HashOf(b));
            var c = Gen(8).Fill(Vector2.zero, 300f, 1f);
            Assert.AreNotEqual(TerrainGen.HashOf(a), TerrainGen.HashOf(c), "another seed, another land");
        }

        [Test]
        public void PiecesMeetBecauseEveryPointIsItsOwn()
        {
            var g = Gen(3);
            var a = g.Fill(new Vector2(0f, 0f), 200f, 1f); var b = g.Fill(new Vector2(150f, 40f), 200f, 1f); // overlapping grids
            int shared = 0;
            for (int j = 0; j < b.Nz; j += 5) for (int i = 0; i < b.Nx; i += 5)
            {
                float x = b.Origin.x + i * b.Cell, z = b.Origin.y + j * b.Cell;
                int ai = Mathf.RoundToInt((x - a.Origin.x) / a.Cell), aj = Mathf.RoundToInt((z - a.Origin.y) / a.Cell);
                if (!a.InRange(ai, aj)) continue;
                Assert.AreEqual(a.GroundAt(ai, aj), b.GroundAt(i, j), 1e-4f, $"at {x}, {z}"); shared++;
            }
            Assert.Greater(shared, 100);
            Assert.AreEqual(g.Height(123.5f, -47f), g.Fill(new Vector2(123.5f, -47f), 2f, 1f).GroundAt(1, 1), 1e-4f, "the grid holds the height function's own value");
        }

        [Test]
        public void TheStartIsTheLowestPointForManySeeds()
        {
            foreach (int seed in new[] { 1, 2, 3, 11, 99, 12345 })
            {
                var g = Gen(seed); var d = g.Fill(Vector2.zero, 600f, 2f);
                float lo = float.MaxValue; Vector2 at = default;
                for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) { float h = d.GroundAt(i, j); if (h < lo) { lo = h; at = new Vector2(d.Origin.x + i * d.Cell, d.Origin.y + j * d.Cell); } }
                Assert.AreEqual(0f, g.Height(0f, 0f), 1e-5f, $"seed {seed}: the start is height 0");
                Assert.LessOrEqual(at.magnitude, 0.01f, $"seed {seed}: the lowest point {lo} is at {at}, not the start");
            }
        }

        [Test]
        public void TheFloorIsGentleAndTheLandClimbsOutward()
        {
            foreach (int seed in new[] { 1, 2, 5 })
            {
                var g = Gen(seed); var s = g.Shape; float floor = 0f; int fn = 0; var outer = new List<float>();
                for (float z = -500f; z <= 500f; z += 10f) for (float x = -500f; x <= 500f; x += 10f)
                {
                    if (g.BeyondRim(x, z) <= 0f) { floor += g.SlopeDeg(x, z); fn++; }
                    if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) > 480f) outer.Add(g.Height(x, z));
                }
                outer.Sort();
                Assert.Less(floor / fn, 10f, $"seed {seed}: floor mean slope");
                Assert.Greater(outer[outer.Count / 2], 60f, $"seed {seed}: the patch's edge stands above the floor");
                Assert.Greater(outer[outer.Count / 10], 15f, $"seed {seed}: even the low tenth of the edge has climbed");
            }
        }

        [Test]
        public void EverySeedHasAFootACliffAndAValleyInUnevenWedges()
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var g = Gen(seed); bool foot = false, cliff = false, valley = false; int cliffs = 0; float lo = 999f, hi = 0f, sum = 0f;
                for (int k = 0; k < g.Wedges; k++)
                {
                    var f = g.WedgeForm(k); foot |= f == Landform.MountainFoot; cliff |= f == Landform.Cliff; if (f == Landform.Cliff) cliffs++;
                    valley |= f == Landform.WideValley || f == Landform.NarrowPass;
                    float w = g.WedgeWidthDeg(k); lo = Mathf.Min(lo, w); hi = Mathf.Max(hi, w); sum += w;
                }
                Assert.IsTrue(foot && cliff && valley, $"seed {seed}: a mountain foot, a cliff and a valley");
                Assert.AreEqual(1, cliffs, $"seed {seed}: one cliff (the rest lead out on foot)");
                Assert.AreEqual(360f, sum, 0.1f, $"seed {seed}: the wedges go all round");
                Assert.GreaterOrEqual(hi, 1.5f * lo, $"seed {seed}: uneven wedges ({lo:0} .. {hi:0} deg)");
            }
        }

        [Test]
        public void EachPointCarriesItsLandformAndWeights()
        {
            var g = Gen(3);
            for (float z = -600f; z <= 600f; z += 37f) for (float x = -600f; x <= 600f; x += 37f)
            {
                var p = g.Sample(x, z);
                Assert.AreEqual(1f, p.Basin + p.Foot + p.Cliff + p.Wide + p.Pass, 1e-3f, $"weights at {x}, {z}");
                Assert.AreEqual(g.Height(x, z), p.Height, 1e-5f);
                Assert.GreaterOrEqual(p.Weight(p.Id) + 1e-5f, Mathf.Max(p.Basin, p.Foot, p.Cliff, p.Wide, p.Pass), $"the id is the strongest at {x}, {z}");
            }
        }

        [Test]
        public void TheRingDrawsOnlyAroundTheFocus()
        {
            var d = Gen(2).Fill(Vector2.zero, 512f, 1f);
            var go = new GameObject("ring test");
            try
            {
                var ch = go.AddComponent<GroundChunks>(); ch.RingNear = 64f; ch.RingFar = 96f; ch.Focus = Vector3.zero;
                ch.Build(d, 32f, null, null);
                int total = ch.ChunksX * ch.ChunksZ, first = ch.Shown;
                Assert.Greater(first, 0); Assert.Less(first, total / 4, "only the ring");
                Assert.IsTrue(ch.Drawn(ch.ChunksX / 2, ch.ChunksZ / 2), "the chunk at the focus is drawn");
                ch.Focus = new Vector3(200f, 0f, 200f);
                for (int k = 0; k < 40; k++) ch.UpdateRing();
                Assert.IsFalse(ch.Drawn(ch.ChunksX / 2, ch.ChunksZ / 2), "the old middle was dropped");
                int fx = Mathf.FloorToInt((200f - d.Origin.x) / 32f), fz = Mathf.FloorToInt((200f - d.Origin.y) / 32f);
                Assert.IsTrue(ch.Drawn(fx, fz), "the new focus is drawn");
                Assert.Less(ch.Shown, total / 3);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
