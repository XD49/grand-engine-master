using NUnit.Framework;
using UnityEngine;
using GE.Survival.Core;

namespace GE.Survival.WatchBeam.Tests
{
    // LOAD-1 fix 2. Belongs beside the other print tests, in Core/Tests/WindowShiftTests.cs: move it there when that file is free.
    public class SnowEdgeSaveTests
    {
        // LOAD-1: a footprint's soft edge is still a soft edge after a save and a load (written and read as a save does), and when its
        // land leaves and comes back; a save from before the mark still loads
        [TestCase(true, 1)] [TestCase(false, 1)] [TestCase(true, 4)] [TestCase(false, 4)]
        public void SoftEdgesComeBackWithTheirPage(bool throughAFile, int passes)
        {
            const int n = 129; var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, 0.5f, GroundKind.FrozenSoil);
            var go = new GameObject("prints"); var pr = go.AddComponent<SnowPrints>();
            try
            {
                pr.Bind(d, null, null, null);
                // a path walked four times: the later passes turn some soft edges into trail and lay new ones beside
                for (int pass = 0; pass < passes; pass++) for (float m = 0f; m <= 2f; m += 0.4f) pr.PressDisc(19f + m, 19.7f + pass * 0.13f, 0.16f, 0.25f - pass * 0.03f);
                int pts = pr.PressedPoints, rims = pr.SoftEdgePoints; Assert.Greater(rims, 0, "it has soft edges"); Assert.Less(rims, pts);
                var before = new float[31 * 31]; for (int k = 0; k < before.Length; k++) before[k] = pr.PressDepth(18.5f + k % 31 * 0.1f, 18.5f + k / 31 * 0.1f);
                var page = d.ExportPage(0, 0, 64, 64);
                if (throughAFile) { var ms = new System.IO.MemoryStream(); page.Write(new System.IO.BinaryWriter(ms)); ms.Position = 0; page = GroundData.Page.Read(new System.IO.BinaryReader(ms)); }
                d.Shift(128, 0); Assert.AreEqual(0, pr.PressedPoints, "gone with its page"); Assert.AreEqual(0, pr.SoftEdgePoints);
                d.Shift(-128, 0); d.ImportPage(page, 0, 0);
                Assert.AreEqual(pts, pr.PressedPoints); Assert.AreEqual(rims, pr.SoftEdgePoints, "every soft edge is marked again");
                for (int k = 0; k < before.Length; k++) Assert.AreEqual(before[k], pr.PressDepth(18.5f + k % 31 * 0.1f, 18.5f + k / 31 * 0.1f), 1e-6f, $"trodden depth at sample {k}");
                // a save from before the mark: the prints come back, as trail, as they always did
                Assert.IsTrue(page.Extra.Remove("prints.rim")); d.Shift(128, 0); d.Shift(-128, 0); d.ImportPage(page, 0, 0);
                Assert.AreEqual(pts, pr.PressedPoints, "an older save still loads"); Assert.AreEqual(0, pr.SoftEdgePoints);
            }
            finally { pr.Clear(); Object.DestroyImmediate(go); }
        }
    }
}
