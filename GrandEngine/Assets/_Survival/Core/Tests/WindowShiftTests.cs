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
            Assert.AreEqual(di * 0.5f, d.Origin.x, 1e-6f, "ONE-WORLD-1 1b: the origin moves with the window (world positions stay)");
            Assert.AreEqual(dj * 0.5f, d.Origin.y, 1e-6f);
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
            {
                int oi = i + di, oj = j + dj; bool had = oi >= 0 && oj >= 0 && oi < N && oj < N;
                if (!had) { Assert.AreEqual(0f, d.BaseGroundAt(i, j), $"blank at {i},{j}"); Assert.AreEqual(0f, d.SnowAt(i, j)); Assert.IsFalse(d.HasWater(i, j)); continue; }
                float dug = oi == 6 && oj == 6 ? -0.7f : 0f, more = oi == 5 && oj == 6 ? 0.2f : 0f;
                Assert.AreEqual(H(oi, oj) + dug, d.GroundAt(i, j), 1e-5f, $"ground at {i},{j}");
                Assert.AreEqual(0.4f + more, d.SnowAt(i, j), 1e-5f, $"snow at {i},{j}");
            }
        }

        // WATER-1: the open water's level is read from the open points alone: dry land and ice that carries have no say
        [Test] public void WaterLevelIsTheOpenWaters()
        {
            var d = new GroundData(Vector2.zero, N, N, 0.5f);
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { d.SetGenerated(i, j, i < 4 ? 6f : 1f, 0f, GroundKind.FrozenSoil); if (i >= 4) d.SetWater(i, j, 4f); }
            for (int j = 0; j < N; j++) for (int i = 8; i < N; i++) d.ChangeIce(i, j, 0.3f);
            Assert.IsFalse(d.WaterLevel(0.5f, 2.5f, out _), "dry land"); Assert.IsFalse(d.WaterLevel(5f, 2.5f, out _), "ice that carries");
            Assert.IsTrue(d.WaterLevel(3f, 2.5f, out float open)); Assert.AreEqual(4f, open, 1e-4f, "in the middle");
            Assert.IsTrue(d.WaterLevel(1.8f, 2.5f, out float bank)); Assert.AreEqual(4f, bank, 1e-4f, "at the bank: the water's level, not eased toward the land");
            Assert.IsTrue(d.WaterLevel(3.7f, 2.5f, out float edge)); Assert.AreEqual(4f, edge, 1e-4f, "at the ice edge");
        }

        // ICE-CRACK-1: a hole in the ice goes with the window, out with its page and back, and whoever draws the holes is told
        [Test] public void AHoleInTheIceComesBack()
        {
            var d = new GroundData(Vector2.zero, N, N, 0.5f); var open = new System.Collections.Generic.List<Vector2Int>();
            void Make() { for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { d.SetGenerated(i, j, 1f, 0.05f, GroundKind.Ice, 0.06f); d.SetWater(i, j, 4f); } }
            Make(); int v = d.IceVersion; d.IceTaken(open); Assert.AreEqual(0, open.Count); d.ChangeGround(1, 1, 0.1f); Assert.AreEqual(v, d.IceVersion, "digging is not the ice's");
            Assert.AreEqual(0f, d.WaterDepthAt(2, 2)); d.ChangeIce(2, 2, -d.IceAt(2, 2)); Assert.AreEqual(3f, d.WaterDepthAt(2, 2), 1e-5f, "open water"); Assert.Greater(d.IceVersion, v);
            d.IceTaken(open); Assert.AreEqual(1, open.Count); Assert.AreEqual(new Vector2Int(2, 2), open[0]);
            var page = d.ExportPage(0, 0, 4, 4); d.Shift(8, 0); d.IceTaken(open); Assert.AreEqual(0, open.Count, "gone with its page"); d.Shift(-8, 0); Make(); v = d.IceVersion; d.ImportPage(page, 0, 0);
            Assert.Greater(d.IceVersion, v); d.IceTaken(open); Assert.AreEqual(1, open.Count, "back"); Assert.AreEqual(3f, d.WaterDepthAt(2, 2), 1e-5f);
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

        // the chunks follow: after a whole-chunk shift each drawn chunk (mesh + its object's offset) lies on the land of its new slot
        [TestCase(10, 0)] [TestCase(0, -10)] [TestCase(-20, 10)]
        public void ChunksFollowAWholeChunkShift(int di, int dj)
        {
            var d = new GroundData(Vector2.zero, 41, 41, 0.5f);
            for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) d.SetGenerated(i, j, H(i, j), 0.2f, GroundKind.FrozenSoil);
            var go = new GameObject("chunks"); var ch = go.AddComponent<GroundChunks>();
            try
            {
                ch.Build(d, 5f, new LookSettings(), new Material(Shader.Find("Hidden/InternalErrorShader")));
                Assert.AreEqual(10, ch.CellsPerChunk);
                // fixed world coordinates (1b): the window moves on, the land stays; refill the points that came in
                d.Shift(di, dj);
                for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) if (d.BaseGroundAt(i, j) == 0f && d.SnowAt(i, j) == 0f) d.SetGenerated(i, j, H(i + di, j + dj), 0.2f, GroundKind.FrozenSoil);
                Assert.AreEqual(1, ch.ShiftsTaken);
                int checkedChunks = 0;
                for (int k = 0; k < go.transform.childCount; k++)
                {
                    var t = go.transform.GetChild(k); var mf = t.GetComponent<MeshFilter>(); if (!mf || !mf.sharedMesh) continue;
                    foreach (var v in mf.sharedMesh.vertices)
                    {
                        var w = t.TransformPoint(v); int i = Mathf.RoundToInt((w.x - d.Origin.x) / 0.5f), j = Mathf.RoundToInt((w.z - d.Origin.y) / 0.5f);
                        Assert.IsTrue(d.InRange(i, j), $"{t.name}: vertex {w} off the window");
                        Assert.AreEqual(d.SurfaceAt(i, j), w.y, 1e-4f, $"{t.name}: vertex at {i},{j}");
                    }
                    checkedChunks++;
                }
                Assert.Greater(checkedChunks, 0);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test] public void NoShiftIsTheOldGrid()
        {
            var d = Window(0, 0); bool told = false; d.Shifted += (a, b) => told = true;
            d.Shift(0, 0);
            Assert.IsFalse(told); Assert.AreEqual(H(4, 5), d.GroundAt(4, 5), 1e-6f);
        }
    
        // the fine prints (SnowPrints) move with their land at a shift, leave with their page and come back with it
        [Test]
        public void PrintsFollowAShiftAndComeBackWithTheirPage()
        {
            const int n = 129; var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, 0.5f, GroundKind.FrozenSoil);
            var go = new GameObject("prints"); var pr = go.AddComponent<SnowPrints>();
            try
            {
                pr.Bind(d, null, null, null);
                Assert.Greater(pr.PressDisc(20f, 20f, 0.4f, 0.25f), 0, "pressed");
                float at = pr.PressDepth(20f, 20f); Assert.Greater(at, 0.1f); int pts = pr.PressedPoints, hid = pr.HiddenPoints;
                pr.Flush(); int tiles = pr.Tiles; Assert.Greater(tiles, 0);
                d.Shift(32, 0);
                Assert.AreEqual(1, pr.ShiftsTaken);
                Assert.AreEqual(at, pr.PressDepth(20f, 20f), 1e-6f, "the print stays on its land (fixed coordinates)");
                Assert.AreEqual(pts, pr.PressedPoints); Assert.AreEqual(hid, pr.HiddenPoints); Assert.AreEqual(tiles, pr.Tiles, "its tiles moved, not lost");
                Assert.AreEqual(0f, pr.PressDepth(36f, 20f), 0f, "nothing pressed where nothing was");
                // its page leaves (the window would export it first) and comes back
                var page = d.ExportPage(0, 0, 64, 64); Assert.IsTrue(page.Changed, "a page with prints is kept");
                d.Shift(64, 0); Assert.AreEqual(0, pr.PressedPoints, "gone with its page");
                d.Shift(-64, 0); d.ImportPage(page, 0, 0);
                Assert.AreEqual(at, pr.PressDepth(20f, 20f), 1e-6f, "back with its page");
                Assert.AreEqual(pts, pr.PressedPoints); Assert.AreEqual(hid, pr.HiddenPoints);
            }
            finally { pr.Clear(); Object.DestroyImmediate(go); }
        }

        // ONE-WORLD-1 1b fix 1: a box mark (the drift's MarkSnowChanged) that left the trodden snow as it was drawn rebuilds no tile;
        // one that moved it more than RedrawEps does
        [Test]
        public void ABoxMarkRebuildsOnlyPrintsWhoseSnowChanged()
        {
            const int n = 65; var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, 0.5f, GroundKind.FrozenSoil);
            var go = new GameObject("prints"); var pr = go.AddComponent<SnowPrints>();
            try
            {
                pr.Bind(d, null, null, null);
                Assert.Greater(pr.PressDisc(10f, 10f, 0.4f, 0.25f), 0, "pressed");
                pr.Flush(); Assert.AreEqual(0, pr.Waiting);
                d.MarkSnowChanged(0, 0, n - 1, n - 1);
                Assert.AreEqual(0, pr.Waiting, "nothing changed: no tile to rebuild"); Assert.Greater(pr.SkippedMarks, 0);
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.AddSnowQuiet(i, j, 0.02f);
                d.MarkSnowChanged(0, 0, n - 1, n - 1);
                Assert.Greater(pr.Waiting, 0, "2 cm of new snow: the trodden tiles are rebuilt");
            }
            finally { pr.Clear(); Object.DestroyImmediate(go); }
        }
    }
}
