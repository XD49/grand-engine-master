using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    public class GroundDataTests
    {
        static GroundData Plane(float slopeX = 0f, float snow = 0.3f)
        {
            var d = new GroundData(new Vector2(10f, -5f), 9, 9, 0.5f);
            for (int j = 0; j < 9; j++) for (int i = 0; i < 9; i++) d.SetGenerated(i, j, 2f + i * 0.5f * slopeX, snow, i < 4 ? GroundKind.Rock : GroundKind.FrozenSoil);
            return d;
        }

        [Test] public void HeightsAreRealWorldYAndBilinear()
        {
            var d = Plane(slopeX: 1f); // rises 1 m per m in x
            Assert.AreEqual(2f, d.GroundHeight(10f, -5f), 1e-4f);
            Assert.AreEqual(3.25f, d.GroundHeight(11.25f, -4f), 1e-4f);
            Assert.AreEqual(3.55f, d.SurfaceHeight(11.25f, -4f), 1e-4f, "surface = ground + snow");
            Assert.AreEqual(0.3f, d.SnowDepth(11.25f, -4f), 1e-4f);
        }

        [Test] public void SlopeOfAPlane()
        {
            Assert.AreEqual(45f, Plane(slopeX: 1f).Slope(12f, -3f), 0.5f);
            Assert.AreEqual(0f, Plane().Slope(12f, -3f), 0.01f);
        }

        [Test] public void KindIsTheNearestPoint()
        {
            var d = Plane();
            Assert.AreEqual(GroundKind.Rock, d.Kind(10f + 3 * 0.5f, -3f));
            Assert.AreEqual(GroundKind.FrozenSoil, d.Kind(10f + 4 * 0.5f, -3f));
        }

        [Test] public void EditsAreASeparateLayer()
        {
            var d = Plane(); int changed = 0; d.CellChanged += (i, j) => changed++;
            // S0-SNOW-MERGE: the snow is one layer, so taking more than is there leaves no "debt": put back what was taken
            d.ChangeGround(3, 3, -1f); float took = -d.AddSnow(3, 3, -1f);
            Assert.AreEqual(1f, d.GroundAt(3, 3), 1e-5f);
            Assert.AreEqual(2f, d.BaseGroundAt(3, 3), 1e-5f, "the generated layer is untouched");
            Assert.AreEqual(0.3f, d.BaseSnowAt(3, 3), 1e-5f, "the generated snow is untouched");
            Assert.AreEqual(0f, d.SnowAt(3, 3), 1e-5f, "snow never goes below zero");
            Assert.AreEqual(0.3f, took, 1e-5f, "only what was there is taken");
            Assert.AreEqual(1, d.Edits.Count); Assert.AreEqual(2, changed);
            d.ChangeGround(3, 3, 1f); d.ChangeSnow(3, 3, took);
            Assert.AreEqual(0, d.Edits.Count, "an edit that returns to zero is dropped");
            d.ChangeIce(1, 1, 0.2f); d.ClearEdits();
            Assert.AreEqual(0, d.Edits.Count); Assert.AreEqual(0f, d.IceAt(1, 1), 1e-5f);
        }

        [Test] public void EditsOutsideTheGridAreIgnored()
        {
            var d = Plane(); d.ChangeGround(-1, 0, 1f); d.ChangeGround(9, 9, 1f);
            Assert.AreEqual(0, d.Edits.Count);
        }
    }

    public class ValleyGenTests
    {
        static readonly SnowSettings Snow = new SnowSettings();

        static int Hash(GroundData g)
        {
            unchecked { int h = 17; for (int j = 0; j < g.Nz; j += 3) for (int i = 0; i < g.Nx; i += 3) h = h * 31 + Mathf.RoundToInt(g.SurfaceAt(i, j) * 1000f) * 7 + (int)g.KindAt(i, j); return h; }
        }

        [Test] public void SameSeedSameValley_OtherSeedOther()
        {
            var a = new ValleyGen(1, 1f).Build(Snow); var b = new ValleyGen(1, 1f).Build(Snow); var c = new ValleyGen(2, 1f).Build(Snow);
            Assert.AreEqual(Hash(a), Hash(b)); Assert.AreNotEqual(Hash(a), Hash(c));
        }

        [Test] public void NeighbouringSeedsPutTheGentleSideOnOppositeSides()
        {
            Assert.AreNotEqual(new ValleyGen(1, 1f).GentleSide, new ValleyGen(2, 1f).GentleSide);
            Assert.AreNotEqual(new ValleyGen(5, 1f).GentleSide, new ValleyGen(6, 1f).GentleSide);
        }

        [Test] public void TheGullyIsWalkable([Values(1, 2, 3)] int seed)
        {
            var gen = new ValleyGen(seed, 0.5f); var g = gen.Build(Snow); float worst = 0f;
            for (float ds = 0f; ds < gen.SteepWidth(gen.GullyZ) - 2f; ds += 1f)
            {
                var p = gen.AtSteep(ds, gen.GullyZAt(ds));
                worst = Mathf.Max(worst, g.Slope(p.x, p.y));
            }
            Assert.Less(worst, 40f, "the gully floor stays under 40 deg");
        }

        [Test] public void SnowIsThinOnRockAndDeeperInHollowsThanOnTheFloor([Values(1, 2)] int seed)
        {
            var gen = new ValleyGen(seed, 0.5f); var g = gen.Build(Snow);
            float rock = 0f, soil = 0f, max = 0f; int nr = 0, ns = 0;
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++)
            {
                float s = g.SnowAt(i, j); max = Mathf.Max(max, s);
                if (g.KindAt(i, j) == GroundKind.Rock) { rock += s; nr++; } else if (g.KindAt(i, j) == GroundKind.FrozenSoil) { soil += s; ns++; }
            }
            Assert.Greater(nr, 100, "there is rock"); Assert.Less(rock / nr, 0.1f, "rock carries little snow");
            Assert.Greater(soil / ns, 0.25f, "frozen soil is snow-covered");
            Assert.Greater(max, Snow.flatDepth + 0.3f, "hollows and drifts hold deeper snow than the flat");
        }

        [Test] public void CellSizeOneMetreGivesTheSameValleyShape()
        {
            var fine = new ValleyGen(3, 0.5f).Build(Snow); var coarse = new ValleyGen(3, 1f).Build(Snow);
            Assert.AreEqual(fine.SizeX, coarse.SizeX, 1e-3f); Assert.AreEqual(fine.SizeZ, coarse.SizeZ, 1e-3f);
            float sum = 0f; int n = 0;
            for (float z = 10f; z < 190f; z += 7f) for (float x = -70f; x < 70f; x += 7f) { sum += Mathf.Abs(fine.SurfaceHeight(x, z) - coarse.SurfaceHeight(x, z)); n++; }
            Assert.Less(sum / n, 0.6f, "mean surface difference under 0.6 m");
        }
    }

    public class WalkerAndMeshTests
    {
        [Test] public void SnowSlowsOnlyPastTheKnee()
        {
            Assert.AreEqual(1f, Walker.SnowSlow(0.3f, 0.5f, 1f, 0.4f));
            Assert.AreEqual(1f, Walker.SnowSlow(0.5f, 0.5f, 1f, 0.4f));
            float mid = Walker.SnowSlow(0.75f, 0.5f, 1f, 0.4f); Assert.Less(mid, 1f); Assert.Greater(mid, 0.4f);
            Assert.AreEqual(0.4f, Walker.SnowSlow(1.5f, 0.5f, 1f, 0.4f), 1e-5f);
        }

        [Test] public void ChunkMeshesMeetWithoutASeam()
        {
            var g = new ValleyGen(1, 1f).Build(new SnowSettings()); var look = new LookSettings();
            var a = new Mesh(); var b = new Mesh(); const int n = 32;
            GroundChunks.BuildChunkMesh(g, look, 0, 40, n, a); GroundChunks.BuildChunkMesh(g, look, n, 40, n, b);
            var va = a.vertices; var vb = b.vertices; var na = a.normals; var nb = b.normals; int w = n + 1;
            for (int j = 0; j <= n; j++)
            {
                Assert.AreEqual(va[j * w + n], vb[j * w + 0], "shared edge point " + j);
                Assert.Less(Vector3.Angle(na[j * w + n], nb[j * w + 0]), 0.01f, "shared edge normal " + j);
            }
            Assert.AreEqual(g.SurfaceAt(5, 45), va[5 * w + 5].y, 1e-5f, "the mesh is the walked surface");
            Object.DestroyImmediate(a); Object.DestroyImmediate(b);
        }

        [Test] public void LastChunkIsClampedToTheData()
        {
            var g = new GroundData(Vector2.zero, 10, 10, 1f); var m = new Mesh();
            GroundChunks.BuildChunkMesh(g, null, 8, 8, 4, m);
            Assert.AreEqual(4, m.vertexCount, "points 8..9 in each direction");
            Object.DestroyImmediate(m);
        }
    }
}
