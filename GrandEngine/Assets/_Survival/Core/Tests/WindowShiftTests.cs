using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // TERRAIN-1b: the sliding window. Shift moves the data so each point stays over the same land; pages carry the
    // player's changes out of the window and back in.
    public class WindowShiftTests
    {
        const int N = 12;
        static float H(int gi, int gj) => gi * 0.25f + gj * 1.5f;   // land by its world point index
        static GroundData Window(int oi, int oj)
        {
            var d = new GroundData(Vector2.zero, N, N, 0.5f);
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) d.SetGenerated(i, j, H(oi + i, oj + j), 0.4f, GroundKind.FrozenSoil);
            return d;
        }

        [TestCase(3, 0)] [TestCase(-3, 0)] [TestCase(0, 4)] [TestCase(0, -4)] [TestCase(5, -2)] [TestCase(-2, 7)]
        public void ShiftKeepsEachPointOverItsLand(int di, int dj)
        {
            var d = Window(0, 0);
            d.ChangeGround(6, 6, -0.7f); d.AddSnow(5, 6, 0.2f);
            int si = 0, sj = 0; d.Shifted += (a, b) => { si = a; sj = b; };
            d.Shift(di, dj);
            Assert.AreEqual((di, dj), (si, sj), "Shifted tells the step");
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
            {
                int oi = i + di, oj = j + dj; bool had = oi >= 0 && oj >= 0 && oi < N && oj < N;
                if (!had) { Assert.AreEqual(0f, d.BaseGroundAt(i, j), $"blank at {i},{j}"); Assert.AreEqual(0f, d.SnowAt(i, j)); Assert.IsFalse(d.HasWater(i, j)); continue; }
                float dug = oi == 6 && oj == 6 ? -0.7f : 0f, more = oi == 5 && oj == 6 ? 0.2f : 0f;
                Assert.AreEqual(H(oi, oj) + dug, d.GroundAt(i, j), 1e-5f, $"ground at {i},{j}");
                Assert.AreEqual(0.4f + more, d.SnowAt(i, j), 1e-5f, $"snow at {i},{j}");
            }
        }

        [Test] public void PageCarriesChangesOutAndBack()
        {
            var d = Window(0, 0);
            d.ChangeGround(2, 3, -0.5f); d.PackSnow(3, 3, 0.2f, 0.5f); d.ChangeIce(1, 1, 0.3f); d.SetWater(2, 2, 5f);
            var page = d.ExportPage(0, 0, 4, 4);
            // walk away (the page leaves), then come back: the land is generated again, the page put back over it
            d.Shift(8, 0); d.Shift(-8, 0);
            for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++) d.SetGenerated(i, j, H(i, j), 0.4f, GroundKind.FrozenSoil);
            d.ImportPage(page, 0, 0);
            Assert.AreEqual(H(2, 3) - 0.5f, d.GroundAt(2, 3), 1e-5f, "the hole is back");
            Assert.AreEqual(0.2f, d.LooseAt(3, 3), 1e-5f, "loose left after packing");
            Assert.AreEqual(0.1f, d.PackedAt(3, 3), 1e-5f, "the print is back");
            Assert.AreEqual(0.3f, d.IceAt(1, 1), 1e-5f, "ice edit back");
            Assert.AreEqual(5f, d.WaterAt(2, 2), 1e-5f, "water back");
            Assert.AreEqual(0.4f, d.SnowAt(0, 0), 1e-5f, "untouched point as generated");
        }

        [Test] public void NoShiftIsTheOldGrid()
        {
            var d = Window(0, 0); bool told = false; d.Shifted += (a, b) => told = true;
            d.Shift(0, 0);
            Assert.IsFalse(told); Assert.AreEqual(H(4, 5), d.GroundAt(4, 5), 1e-6f);
        }
    }
}
