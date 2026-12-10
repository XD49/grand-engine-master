using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // PACKED-BASE: the generator's packed base (born snow's wind-packed crust) lives in GroundData beside the generated snow. It is
    // firm snow like a trodden path, but it is what the generator made, so it is not a player edit (saves stay small).
    public class GeneratedPackedTests
    {
        static GroundData Crusted(float snow, float packed, int n = 9)
        {
            var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { d.SetGenerated(i, j, 1f, snow, GroundKind.FrozenSoil); d.SetGeneratedPacked(i, j, packed); }
            return d;
        }

        [Test]
        public void TheGeneratedPackedBaseIsFirmSnowButNotAnEdit()
        {
            var d = Crusted(0.4f, 0.15f);
            Assert.AreEqual(0.4f, d.SnowAt(4, 4), 1e-6f, "the snow depth is unchanged");
            Assert.AreEqual(0.15f, d.PackedAt(4, 4), 1e-6f);
            Assert.AreEqual(0.25f, d.LooseAt(4, 4), 1e-6f);
            Assert.AreEqual(1.15f, d.FirmAt(4, 4), 1e-6f, "a walker stands on ground + the packed base");
            Assert.AreEqual(0.15f, d.BasePackedAt(4, 4), 1e-6f);
            Assert.AreEqual(0, d.Edits.Count, "the generated crust is not a player edit");
            Assert.IsTrue(d.EditAt(4, 4).IsEmpty);
            var thin = Crusted(0.1f, 0.15f);
            Assert.AreEqual(0.1f, thin.PackedAt(4, 4), 1e-6f, "never more packed than the snow");
            Assert.AreEqual(0f, thin.LooseAt(4, 4), 1e-6f);
        }

        [Test]
        public void EditsRoundTripAndClearGoesBackToTheCrust()
        {
            var d = Crusted(0.4f, 0.15f);
            d.ChangeSnow(2, 2, 0.1f);      // new loose snow on top
            d.ChangeSnow(5, 5, -0.3f);     // dug: the loose snow first, then into the crust
            Assert.AreEqual(0.1f, d.PackedAt(5, 5), 1e-6f);
            Assert.AreEqual(2, d.Edits.Count);

            var e = Crusted(0.4f, 0.15f);
            foreach (var kv in d.Edits) e.SetEdit(kv.Key % d.Nx, kv.Key / d.Nx, kv.Value);
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++)
            {
                Assert.AreEqual(d.LooseAt(i, j), e.LooseAt(i, j), 1e-6f, $"loose at {i},{j}");
                Assert.AreEqual(d.PackedAt(i, j), e.PackedAt(i, j), 1e-6f, $"packed at {i},{j}");
            }
            e.SetEdit(2, 2, default); // an empty edit: back to what the generator made
            Assert.AreEqual(0.15f, e.PackedAt(2, 2), 1e-6f); Assert.AreEqual(0.25f, e.LooseAt(2, 2), 1e-6f);

            d.ClearEdits();
            Assert.AreEqual(0, d.Edits.Count);
            Assert.AreEqual(0.15f, d.PackedAt(5, 5), 1e-6f); Assert.AreEqual(0.25f, d.LooseAt(5, 5), 1e-6f);
        }

        [Test]
        public void BornValleyStartsOnAPackedBase()
        {
            var s = new SnowSettings { born = true };
            s.bornDrift.packedBase.depth = 0.15f;
            var gen = new ValleyGen(7, 0.5f); var d = gen.Build(s);
            double pk = 0; int bare = 0, all = 0;
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) { pk += d.PackedAt(i, j); all++; if (d.SnowAt(i, j) < 0.02f) bare++; }
            Debug.Log($"PACKED-BASE valley: {gen.BornReport}");
            Assert.Greater(pk, 0.0, "the valley has a packed base");
            Assert.AreEqual(0, d.Edits.Count, "and none of it is an edit");
            Assert.AreEqual(gen.BornReport.SnowIn, gen.BornReport.SnowOut, gen.BornReport.SnowIn * 1e-4);
            Assert.Less(bare / (float)all, 0.15f, "most of the valley is under snow or crust");
        }
    }
}
