using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.World.Tests
{
    public class WorldGenTests
    {
        static WorldGen Gen(int seed = 1) => new WorldGen(seed, new WorldGenSettings { seed = seed }, new ShapeSettings(), new SnowSettings(), new ThingSettings(), new LakeSettings());

        static void SamePiece(PieceData a, PieceData b)
        {
            var x = a.Ground; var y = b.Ground;
            Assert.AreEqual(x.Nx, y.Nx); Assert.AreEqual(x.Origin, y.Origin);
            for (int j = 0; j < x.Nz; j++) for (int i = 0; i < x.Nx; i++)
            {
                Assert.AreEqual(x.GroundAt(i, j), y.GroundAt(i, j), $"ground {i},{j}");
                Assert.AreEqual(x.SnowAt(i, j), y.SnowAt(i, j), $"snow {i},{j}");
                Assert.AreEqual(x.KindAt(i, j), y.KindAt(i, j), $"kind {i},{j}");
                Assert.AreEqual(x.IceAt(i, j), y.IceAt(i, j), $"ice {i},{j}");
            }
            Assert.AreEqual(a.Things.Count, b.Things.Count);
            for (int t = 0; t < a.Things.Count; t++) { Assert.AreEqual(a.Things[t].Id, b.Things[t].Id); Assert.AreEqual(a.Things[t].Pos, b.Things[t].Pos); }
        }

        [Test] public void NoiseIsSeededAndBounded()
        {
            for (int n = 0; n < 500; n++)
            {
                float x = n * 3.7f - 900f, z = n * -2.3f + 400f;
                float a = Noise.Fbm(5, x, z, 0.01f, 4);
                Assert.AreEqual(a, Noise.Fbm(5, x, z, 0.01f, 4));
                Assert.LessOrEqual(Mathf.Abs(a), 1.01f);
            }
            Assert.AreNotEqual(Noise.Fbm(5, 10.3f, 7.1f, 0.05f, 3), Noise.Fbm(6, 10.3f, 7.1f, 0.05f, 3));
        }

        [Test] public void APieceIsTheSameEveryTimeAndAlone()
        {
            var g = Gen(); int c = g.Pieces / 2;
            var first = g.MakePiece(c, c - 6);
            g.MakePiece(c + 3, c + 2); g.MakePiece(1, 1); // others in between change nothing
            SamePiece(first, g.MakePiece(c, c - 6));
            SamePiece(first, Gen().MakePiece(c, c - 6)); // a fresh generator from the same seed
        }

        [Test] public void AnotherSeedMakesAnotherPiece()
        {
            int c = Gen().Pieces / 2;
            var a = Gen(1).MakePiece(c, c).Ground; var b = Gen(2).MakePiece(c, c).Ground; int diff = 0;
            for (int j = 0; j < a.Nz; j += 4) for (int i = 0; i < a.Nx; i += 4) if (Mathf.Abs(a.GroundAt(i, j) - b.GroundAt(i, j)) > 0.5f) diff++;
            Assert.Greater(diff, 50);
        }

        [Test] public void NeighbourPiecesMeetWithoutASeam()
        {
            var g = Gen(); int c = g.Pieces / 2, cpp = g.CellsPerPiece;
            var a = g.MakePiece(c, c - 8).Ground; var b = g.MakePiece(c + 1, c - 8).Ground; var n = g.MakePiece(c, c - 7).Ground;
            for (int j = 0; j < a.Nz; j++)
                for (int k = 0; k <= 2; k++) // the shared edge and the aprons on both sides of it
                {
                    Assert.AreEqual(a.SurfaceAt(cpp + k, j), b.SurfaceAt(k, j), 1e-4f, $"east seam {k},{j}");
                    Assert.AreEqual(a.KindAt(cpp + k, j), b.KindAt(k, j), $"east seam kind {k},{j}");
                }
            for (int i = 0; i < a.Nx; i++)
                for (int k = 0; k <= 2; k++)
                    Assert.AreEqual(a.SurfaceAt(i, cpp + k), n.SurfaceAt(i, k), 1e-4f, $"north seam {i},{k}");
        }

        [Test] public void TreesAndRocksKeepTheRules()
        {
            var g = Gen(); int trees = 0, rocks = 0;
            int sx = Mathf.FloorToInt((g.Start.x - g.Min) / g.PieceSize), sz = Mathf.FloorToInt((g.Start.y - g.Min) / g.PieceSize);
            for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
            {
                var p = g.MakePiece(sx + dx, sz + dz); var o = g.PieceOrigin(p.Px, p.Pz);
                foreach (var t in p.Things)
                {
                    var k = p.Ground.Kind(t.Pos.x, t.Pos.z);
                    Assert.AreNotEqual(GroundKind.Rock, k, "a thing on rock"); Assert.AreNotEqual(GroundKind.Ice, k, "a thing on ice");
                    Assert.IsTrue(t.Pos.x >= o.x && t.Pos.x < o.x + g.PieceSize && t.Pos.z >= o.y && t.Pos.z < o.y + g.PieceSize, "a thing outside its piece");
                    if (t.Type == ThingType.Tree) trees++; else rocks++;
                }
            }
            Assert.Greater(trees, 30, "the start valley floor should have trees");
            TestContext.WriteLine($"start area 3x3 pieces: {trees} trees, {rocks} rocks");
        }

        [Test] public void RegionsAndBigShape()
        {
            var g = Gen();
            Assert.AreEqual(Region.Floor, g.RegionAt(g.Start.x, g.Start.y));
            Assert.AreEqual(Region.Mountains, g.RegionAt(g.Min + 20f, 0f));
            Assert.AreEqual(Region.Lake, g.RegionAt(g.Row(g.LakeZ).C[g.LakeValley], g.LakeZ));
            Assert.Greater(g.Raw(g.Min + 30f, g.Start.y) - g.Raw(g.Start.x, g.Start.y), 80f, "a mountain wall at the edge");
            // a ridge between the start valley and the next one
            var r = g.Row(0f); float mid = (r.C[0] + r.C[1]) * 0.5f;
            Assert.Greater(g.Raw(mid, 0f) - g.Raw(r.C[1], 0f), 40f, "a ridge between valleys");
        }

        [Test] public void TheLakeIsFrozenAndBreaks()
        {
            var g = Gen(); float x = g.Row(g.LakeZ).C[g.LakeValley], z = g.LakeZ;
            var p = g.MakePiece(Mathf.FloorToInt((x - g.Min) / g.PieceSize), Mathf.FloorToInt((z - g.Min) / g.PieceSize));
            Assert.IsTrue(p.HasWater);
            var d = p.Ground; d.Nearest(x, z, out int i, out int j);
            Assert.IsTrue(d.HasWater(i, j));
            Assert.GreaterOrEqual(d.IceAt(i, j), new LakeSettings().iceMin - 1e-4f);
            Assert.AreEqual(g.LakeLevel + d.SnowAt(i, j), d.SurfaceAt(i, j), 1e-4f, "the ice top is the water level");
            Assert.Less(d.GroundAt(i, j), g.LakeLevel - 2f, "a lake bed under the water");
            d.ChangeIce(i, j, -d.IceAt(i, j)); d.ChangeSnow(i, j, -d.SnowAt(i, j));
            Assert.AreEqual(d.GroundAt(i, j), d.SurfaceAt(i, j), 1e-4f, "an open hole drops to the bed");
            d.ChangeIce(i, j, GroundData.MinWalkIce);
            Assert.AreEqual(g.LakeLevel, d.SurfaceAt(i, j), 1e-4f, "5 cm of new ice holds again");
        }
    }

    public class WorldSaveTests
    {
        [Test] public void ASaveRoundTrips()
        {
            var s = new WorldSave.Data { Seed = 7, Cell = 0.5f, PieceSize = 64f, Player = new Vector3(1.5f, 20.25f, -300f), Yaw = 33f };
            s.Edits.Add(new WorldSave.Edit { Gx = 2000, Gz = 1500, Value = new CellEdit { Ground = -0.3f, Snow = -0.4f } });
            s.Edits.Add(new WorldSave.Edit { Gx = 2001, Gz = 1500, Value = new CellEdit { Ice = -0.25f } });
            s.Removed.Add(Thing.MakeId(ThingType.Tree, 100, 200)); s.Removed.Add(Thing.MakeId(ThingType.Rock, 3, 4));
            var bytes = WorldSave.ToBytes(s); var r = WorldSave.FromBytes(bytes);
            Assert.AreEqual(s.Seed, r.Seed); Assert.AreEqual(s.Player, r.Player); Assert.AreEqual(s.Yaw, r.Yaw);
            Assert.AreEqual(2, r.Edits.Count); Assert.AreEqual(-0.3f, r.Edits[0].Value.Ground); Assert.AreEqual(-0.25f, r.Edits[1].Value.Ice);
            CollectionAssert.AreEqual(s.Removed, r.Removed);
            TestContext.WriteLine($"2 cells + 2 things = {bytes.Length} bytes");
        }

        [Test] public void PackedSnowIsSavedAndVersion1StillLoads()
        {
            var s = new WorldSave.Data { Seed = 3, Cell = 0.5f, PieceSize = 64f };
            s.Edits.Add(new WorldSave.Edit { Gx = 10, Gz = 11, Value = new CellEdit { Snow = -0.2f, Packed = 0.15f } });
            var r = WorldSave.FromBytes(WorldSave.ToBytes(s));
            Assert.AreEqual(0.15f, r.Edits[0].Value.Packed); Assert.AreEqual(-0.2f, r.Edits[0].Value.Snow);
            uint magic;
            using (var hm = new System.IO.MemoryStream(WorldSave.ToBytes(new WorldSave.Data())))
            using (var hz = new System.IO.Compression.GZipStream(hm, System.IO.Compression.CompressionMode.Decompress))
            using (var hr = new System.IO.BinaryReader(hz)) magic = hr.ReadUInt32();
            byte[] v1; // a version 1 save (no packed field), as the S0-WORLD build wrote it
            using (var mem = new System.IO.MemoryStream())
            {
                using (var z = new System.IO.Compression.GZipStream(mem, System.IO.Compression.CompressionLevel.Optimal, true))
                using (var w = new System.IO.BinaryWriter(z))
                {
                    w.Write(magic); w.Write(1); w.Write(5); w.Write(0.5f); w.Write(64f); w.Write(1f); w.Write(2f); w.Write(3f); w.Write(90f);
                    w.Write(1); w.Write(7); w.Write(8); w.Write(-0.1f); w.Write(-0.3f); w.Write(0f);
                    w.Write(0);
                }
                v1 = mem.ToArray();
            }
            var o = WorldSave.FromBytes(v1);
            Assert.AreEqual(5, o.Seed); Assert.AreEqual(1, o.Edits.Count); Assert.AreEqual(-0.3f, o.Edits[0].Value.Snow); Assert.AreEqual(0f, o.Edits[0].Value.Packed);
        }

        [Test] public void ThingIdsAreDistinct()
        {
            Assert.AreNotEqual(Thing.MakeId(ThingType.Tree, 1, 2), Thing.MakeId(ThingType.Tree, 2, 1));
            Assert.AreNotEqual(Thing.MakeId(ThingType.Tree, 1, 2), Thing.MakeId(ThingType.Rock, 1, 2));
        }
    }
}
