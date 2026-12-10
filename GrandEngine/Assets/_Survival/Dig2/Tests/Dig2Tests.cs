using GE.Survival.Core;
using GE.Survival.Dig2;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Dig2.Tests
{
    public class Dig2Tests
    {
        // a 10 m square of frozen soil, optionally sloped along x and snowed; cell 0.5 (A, C) or 0.25 (B)
        static GroundData Land(float cell, float snow = 0f, float slope = 0f, GroundKind kind = GroundKind.FrozenSoil)
        {
            int n = Mathf.RoundToInt(10f / cell) + 1; var d = new GroundData(Vector2.zero, n, n, cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, i * cell * slope, snow, kind);
            return d;
        }
        static FineGround Make(GroundOption o, float snow = 0f, float slope = 0f, GroundKind kind = GroundKind.FrozenSoil)
        {
            var s = ScriptableObject.CreateInstance<Dig2Settings>();
            var f = new FineGround(Land(s.CellFor(o), snow, slope, kind), s.DivFor(o), o == GroundOption.C);
            Object.DestroyImmediate(s); return f;
        }
        static readonly Vector2 C = new Vector2(5f, 5f);

        [Test]
        public void PickTakesTheSameVolumeOnEveryGrid()
        {
            var ps = new PickSettings(); float expect = ps.depth * Dig2Rules.BowlVolume(ps.radius, ps.bowl);
            foreach (var o in new[] { GroundOption.A, GroundOption.B, GroundOption.C })
            {
                var f = Make(o); var p = Dig2Rules.Pick(f.GroundField, f.SnowField, C, Vector2.right, ps); p.Apply();
                float dug = Dig2Rules.DugVolume(f.GroundField, C, 1.5f);
                Assert.AreEqual(p.SoilGained, dug, 1e-3f, $"{o}: the plan's volume is what was dug");
                Assert.AreEqual(expect, dug, expect * 0.12f, $"{o}: a bite is ~{expect:0.000} m3 on any grid");
                // A spreads the same volume over a wider, shallower bowl (a 0.5 m grid cannot hold a 1 m round bite): ~0.12 m at the centre
                Assert.Greater(p.CentreCut, o == GroundOption.A ? 0.1f : 0.2f, o.ToString());
            }
        }

        [Test]
        public void ThinSnowIsThrownAsideAndKept()
        {
            var f = Make(GroundOption.C, snow: 0.2f); var ps = new PickSettings();
            float before = Dig2Rules.SnowVolume(f.SnowField, C, 4f);
            var p = Dig2Rules.Pick(f.GroundField, f.SnowField, C, Vector2.right, ps); p.Apply();
            Assert.Greater(p.SnowTaken, 0f); Assert.False(p.SnowOnly);
            Assert.Greater(p.SoilGained, 0f, "thin snow: the pick still bites the ground");
            Assert.Less(p.GroundShare, 1f);
            Assert.AreEqual(before, Dig2Rules.SnowVolume(f.SnowField, C, 4f), 2e-3f, "snow is moved, not lost");
            Assert.Less(f.SnowF(40, 40), 0.01f, "the aim is cleared");
        }

        [Test]
        public void DeepSnowEatsTheWholeSwing()
        {
            var f = Make(GroundOption.A, snow: 0.8f);
            var p = Dig2Rules.Pick(f.GroundField, f.SnowField, C, Vector2.right, new PickSettings());
            Assert.True(p.SnowOnly); Assert.AreEqual(0f, p.SoilGained);
        }

        [Test]
        public void ShovelKeepsTheSnow()
        {
            foreach (var o in new[] { GroundOption.A, GroundOption.B, GroundOption.C })
            {
                var f = Make(o, snow: 0.4f); float before = Dig2Rules.SnowVolume(f.SnowField, C, 4f);
                for (int k = 0; k < 5; k++) Dig2Rules.Shovel(f.SnowField, C, Vector2.right, new ShovelSettings()).Apply();
                Assert.AreEqual(before, Dig2Rules.SnowVolume(f.SnowField, C, 4f), before * 0.002f, o.ToString());
                Assert.Less(f.SnowDepth(C.x, C.y), 0.4f - 0.2f, $"{o}: a cut");
                Assert.Greater(f.SnowDepth(C.x + 1.15f, C.y), 0.45f, $"{o}: a heap on the right");
            }
        }

        [Test]
        public void SlumpKeepsVolumeAndTheSlopeLimit()
        {
            var f = Make(GroundOption.C); var ps = new PickSettings();
            for (int k = 0; k < 6; k++) Dig2Rules.Pick(f.GroundField, f.SnowField, C, Vector2.right, ps).Apply();
            float dug = Dig2Rules.DugVolume(f.GroundField, C, 3f);
            Dig2Rules.SlumpUntilStable(f.GroundField, C, 3f, ps);
            Assert.AreEqual(dug, Dig2Rules.DugVolume(f.GroundField, C, 3f), 1e-3f, "slump moves ground, never makes or loses it");
            Assert.LessOrEqual(Dig2Rules.SteepestDeg(f.GroundField, C, 2.5f), ps.slumpDeg + 1f);
        }

        [Test]
        public void LevelMakesAFlatFloorOnASlope()
        {
            var f = Make(GroundOption.C, slope: 0.2f); var sh = new ShapeSettings(); var ps = new PickSettings();
            float target = 1.0f, soil = 2f;
            for (int k = 0; k < 30; k++)
            {
                var p = Dig2Rules.Level(f.GroundField, f.SnowField, C, 1f, target, Vector2.up, sh, ps, soil); p.Apply(); soil += p.NetSoil;
            }
            for (float dx = -0.6f; dx <= 0.6f; dx += 0.1f) Assert.AreEqual(target, f.GroundHeight(C.x + dx, C.y), 0.03f, $"dx {dx:0.0}");
        }

        [Test]
        public void RaiseNeedsSoil()
        {
            var f = Make(GroundOption.A);
            var none = Dig2Rules.Raise(f.GroundField, C, 0.8f, new ShapeSettings(), new PickSettings(), 0f);
            Assert.True(none.Empty); Assert.True(none.NoSoil);
            var some = Dig2Rules.Raise(f.GroundField, C, 0.8f, new ShapeSettings(), new PickSettings(), 0.05f); some.Apply();
            Assert.AreEqual(0.05f, some.SoilSpent, 1e-3f, "only what is carried goes down");
            Assert.AreEqual(-0.05f, Dig2Rules.DugVolume(f.GroundField, C, 2f), 2e-3f);
        }

        [Test]
        public void RockIsNotDug()
        {
            var f = Make(GroundOption.B, kind: GroundKind.Rock);
            var p = Dig2Rules.Pick(f.GroundField, f.SnowField, C, Vector2.right, new PickSettings());
            Assert.True(p.Empty); Assert.True(p.HitRock || p.Blocked > 0);
        }

        [Test]
        public void InCTheLandGridStaysUnderTheFineGround()
        {
            var f = Make(GroundOption.C); var ps = new PickSettings();
            for (int k = 0; k < 4; k++) { Dig2Rules.Pick(f.GroundField, f.SnowField, C + new Vector2(k * 0.3f, 0.1f * k), Vector2.right, ps).Apply(); Dig2Rules.SlumpUntilStable(f.GroundField, C, 3f, ps); }
            f.Commit();
            var d = f.Data; int changed = 0;
            for (int j = 0; j < d.Nz - 1; j++) for (int i = 0; i < d.Nx - 1; i++)
            {
                if (!f.CellDrawn(i, j)) continue; changed++;
                for (int b = 0; b <= f.Div; b++) for (int a = 0; a <= f.Div; a++)
                {
                    float x = d.Origin.x + (i + a / (float)f.Div) * d.Cell, z = d.Origin.y + (j + b / (float)f.Div) * d.Cell;
                    Assert.LessOrEqual(d.GroundHeight(x, z), f.GroundF(i * f.Div + a, j * f.Div + b) + 1e-4f, $"cell {i},{j}");
                }
            }
            Assert.Greater(changed, 4);
            Assert.Less(f.GroundHeight(C.x, C.y), -0.2f, "the world query reads the fine hole");
        }

        [Test]
        public void AandBWriteTheLandGridDirectly()
        {
            var f = Make(GroundOption.B); Dig2Rules.Pick(f.GroundField, f.SnowField, C, Vector2.right, new PickSettings()).Apply(); f.Commit();
            Assert.Greater(f.Data.Edits.Count, 0); Assert.AreEqual(0, f.Points, "no fine points without snow edits");
            Assert.AreEqual(f.Data.GroundHeight(C.x, C.y), f.GroundHeight(C.x, C.y), 1e-4f);
        }
    }
}
