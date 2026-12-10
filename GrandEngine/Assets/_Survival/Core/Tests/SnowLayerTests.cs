using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // S0-SNOW-MERGE step 1: the one snow layer (loose on packed, dense per point) behind GroundData.
    public class SnowLayerTests
    {
        static GroundData Flat(float snow, int n = 9)
        {
            var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 1f, snow, GroundKind.FrozenSoil);
            return d;
        }

        [Test]
        public void NewSnowIsLooseAndTakingTakesLooseFirst()
        {
            var d = Flat(0.4f);
            Assert.AreEqual(0.2f, d.PackSnow(4, 4, 0.2f, 0.5f), 1e-6f, "0.2 m of loose pressed");
            Assert.AreEqual(0.1f, d.PackedAt(4, 4), 1e-6f); Assert.AreEqual(0.2f, d.LooseAt(4, 4), 1e-6f);
            d.AddSnow(4, 4, 0.05f);
            Assert.AreEqual(0.25f, d.LooseAt(4, 4), 1e-6f, "new snow lands loose"); Assert.AreEqual(0.1f, d.PackedAt(4, 4), 1e-6f);
            Assert.AreEqual(-0.3f, d.AddSnow(4, 4, -0.3f), 1e-6f);
            Assert.AreEqual(0f, d.LooseAt(4, 4), 1e-6f, "loose goes first"); Assert.AreEqual(0.05f, d.PackedAt(4, 4), 1e-6f, "then packed");
            Assert.AreEqual(-0.05f, d.AddSnow(4, 4, -1f), 1e-6f, "never below zero; only what was there");
            Assert.AreEqual(0f, d.SnowAt(4, 4));
        }

        [Test]
        public void MovesKeepTheSnow()
        {
            var d = Flat(0.3f); double before = 0;
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) before += d.SnowAt(i, j);
            float took = -d.AddSnow(2, 2, -0.25f); d.AddSnow(6, 6, took);
            d.ChangePacked(6, 6, 0.2f);
            double after = 0; for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) after += d.SnowAt(i, j);
            Assert.AreEqual(before, after, 1e-5, "moved, not made or lost; ChangePacked keeps the depth");
            Assert.AreEqual(0.2f, d.PackedAt(6, 6), 1e-6f); Assert.AreEqual(0.35f, d.LooseAt(6, 6), 1e-6f);
        }

        [Test]
        public void TheEditViewReportsSnowAgainstTheGenerated()
        {
            var d = Flat(0.5f);
            Assert.AreEqual(0, d.Edits.Count, "fresh: nothing changed");
            d.SetEdit(3, 3, new CellEdit { Ground = -0.2f, Snow = -0.1f, Packed = 0.15f });
            var e = d.EditAt(3, 3);
            Assert.AreEqual(-0.2f, e.Ground, 1e-6f); Assert.AreEqual(-0.1f, e.Snow, 1e-5f); Assert.AreEqual(0.15f, e.Packed, 1e-6f);
            Assert.AreEqual(0.4f, d.SnowAt(3, 3), 1e-6f); Assert.AreEqual(0.25f, d.LooseAt(3, 3), 1e-6f);
            d.AddSnow(5, 5, 0.1f);
            Assert.AreEqual(2, d.Edits.Count); Assert.IsTrue(d.Edits.ContainsKey(d.Index(5, 5)));
            Assert.AreEqual(0.1f, d.Edits[d.Index(5, 5)].Snow, 1e-5f);
            d.ClearEdits();
            Assert.AreEqual(0, d.Edits.Count); Assert.AreEqual(0.5f, d.LooseAt(3, 3), 1e-6f); Assert.AreEqual(0f, d.PackedAt(3, 3));
        }

        [Test]
        public void RawLayerWritesAreSeenAndMarked()
        {
            var d = Flat(0.2f); int changed = 0; d.CellChanged += (i, j) => changed++;
            d.LooseLayer[d.Index(1, 1)] += 0.3f; d.MarkSnowChanged(0, 0, 2, 2);
            Assert.AreEqual(0.5f, d.SnowAt(1, 1), 1e-6f); Assert.AreEqual(9, changed);
            d.MarkSnowChanged(-5, -5, 0, 0); Assert.AreEqual(10, changed, "clamped to the grid");
        }
    }
}
