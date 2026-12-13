using System.Collections.Generic;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Terrain.Tests
{
    // TERRAIN-1 step 1: the generator is pointwise and seeded; the start is the lowest point; the shape climbs outward; the ring
    // draws only around the focus.
    public sealed class TerrainGenTests
    {
        static TerrainGen Gen(int seed) => new TerrainGen(seed, new TerrainShape());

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
                    float d = g.Distance(x, z);
                    if (d < s.floorRadius * 0.8f) { floor += g.SlopeDeg(x, z); fn++; }
                    if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) > 480f) outer.Add(g.Height(x, z));
                }
                outer.Sort();
                Assert.Less(floor / fn, 10f, $"seed {seed}: floor mean slope");
                Assert.Greater(outer[outer.Count / 2], 60f, $"seed {seed}: the patch's edge stands above the floor");
                Assert.Greater(outer[outer.Count / 10], 15f, $"seed {seed}: even the low tenth of the edge has climbed");
            }
        }

        [Test]
        public void CurvesShapeTheLand()
        {
            var flat = new TerrainShape { climbCurve = AnimationCurve.Constant(0f, 1f, 0f), ridgeAmount = 0f, detailHeight = 0f, cliffAmount = 0f, pocketFrequency = 0f };
            var g = new TerrainGen(4, flat);
            Assert.Less(g.Height(450f, 0f), flat.bowlDepth + flat.rollHeight + 0.01f, "no climb curve, no climb");
            Assert.Greater(Gen(4).Height(450f, 0f), 30f, "the default curve climbs");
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
