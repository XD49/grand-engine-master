using NUnit.Framework;
using GE.Survival.Core;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.Tests
{
    // LAND-KEEP-1: a window filled from the kept copy is the window the seed makes, stands at the same place, and shares nothing with the copy
    public sealed class LandKeepTests
    {
        const string SettingsPath = "Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset";
        [Test] public void AWindowFromTheCopyIsTheSameAndDiggingNeverReachesTheCopy()
        {
            var s = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); int page = Mathf.RoundToInt(s.chunkSize / s.cellSize), pages = Mathf.Max(8, s.windowChunks);
            var gen = new TerrainGen(1, s.shape) { BornSnowM = s.bornSnowM, BornPackedM = s.bornPackedM };
            using var a = new GroundWindow(gen, page, pages, s.cellSize); a.Shift(-4 * page, 3 * page); var copy = a.CopyBase();
            var gen2 = new TerrainGen(1, s.shape, gen.Valley) { BornSnowM = s.bornSnowM, BornPackedM = s.bornPackedM }; Assert.AreSame(gen.Valley, gen2.Valley); Assert.AreEqual(gen.Axis, gen2.Axis);
            for (int round = 0; round < 2; round++)
            {
                using var b = new GroundWindow(gen2, page, pages, s.cellSize, copy); Assert.AreEqual(a.Offset, b.Offset); Assert.AreEqual(a.Shifts, b.Shifts); Same(a.Data, b.Data);
                b.Data.AddSnow(100, 100, -1f); b.Data.PackSnow(140, 90, 0.1f, 0.4f); // his hole and his foot: the next window must not have them
                // the page that comes in next is the seed's too (the window goes on from the right place)
                if (round == 1) { a.Shift(page, 0); using var c = new GroundWindow(gen2, page, pages, s.cellSize, copy); c.Shift(page, 0); Same(a.Data, c.Data); }
            }
        }
        // FOREST-GEO-1: a window made at a far start at once is the one made at the middle and moved there, and the page that comes in next is the same too
        [Test] public void AWindowMadeAtTheStartIsTheOneMovedThere()
        {
            var s = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); int page = Mathf.RoundToInt(s.chunkSize / s.cellSize), pages = Mathf.Max(8, s.windowChunks);
            var gen = new TerrainGen(1, s.shape) { BornSnowM = s.bornSnowM, BornPackedM = s.bornPackedM };
            foreach (var (di, dj) in new[] { (-4, 3), (-pages - 2, -pages - 5) })
            {
                using var a = new GroundWindow(gen, page, pages, s.cellSize); a.Shift(di * page, dj * page); using var b = new GroundWindow(gen, page, pages, s.cellSize, null, di * page, dj * page);
                Assert.AreEqual(a.Offset, b.Offset); Assert.AreEqual(a.Shifts, b.Shifts); Same(a.Data, b.Data); a.Shift(page, -page); b.Shift(page, -page); Same(a.Data, b.Data);
            }
        }
        // the game's own land today: one patch (streamWindow off)
        [Test] public void APatchFromTheCopyIsTheSame()
        {
            var s = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); Assert.IsFalse(s.streamWindow); /* the switch itself is the Lead's to turn (OFF in the trunk for now): not asserted here */
            var gen = new TerrainGen(1, s.shape) { BornSnowM = s.bornSnowM, BornPackedM = s.bornPackedM }; var a = gen.Fill(Vector2.zero, s.patchSize, s.cellSize); var c = LandKeep.GroundCopy.Of(a);
            for (int round = 0; round < 2; round++) { var b = c.Into(new GroundData(c.Origin, c.N, c.N, c.Cell)); Same(a, b); b.AddSnow(100, 100, -1f); b.PackSnow(140, 90, 0.1f, 0.4f); }
        }
        [Test] public void AnotherKeyOrAMissingPartIsMadeAgain()
        {
            LandKeep.Clear(); Assert.IsFalse(LandKeep.Open("a")); Assert.IsFalse(LandKeep.Open("a"), "nothing was put in: made again");
            LandKeep.Ground = new LandKeep.GroundCopy(); Assert.IsFalse(LandKeep.Open("a"), "a part is missing"); Assert.IsNull(LandKeep.Ground); Assert.IsFalse(LandKeep.Open("b")); LandKeep.Clear();
        }
        static void Same(GroundData a, GroundData b)
        {
            Assert.AreEqual(a.Origin, b.Origin); int bad = 0;
            for (int j = 0; j < a.Nz; j++) for (int i = 0; i < a.Nx; i++)
                if (a.BaseGroundAt(i, j) != b.BaseGroundAt(i, j) || a.BaseSnowAt(i, j) != b.BaseSnowAt(i, j) || a.BasePackedAt(i, j) != b.BasePackedAt(i, j) || a.BaseIceAt(i, j) != b.BaseIceAt(i, j) || a.WaterAt(i, j) != b.WaterAt(i, j) || a.KindAt(i, j) != b.KindAt(i, j) || a.LooseAt(i, j) != b.LooseAt(i, j) || a.PackedAt(i, j) != b.PackedAt(i, j)) bad++;
            Assert.AreEqual(0, bad, "points that differ");
        }
    }
}
