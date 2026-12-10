using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // S0-MOVE-2: firm support (ground + packed snow) and loose snow; the sinking walker and the firm collider are opt-in.
    public class FirmGroundTests
    {
        static GroundData Flat(float snow, int n = 9)
        {
            var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 1f, snow, GroundKind.FrozenSoil);
            return d;
        }

        [Test]
        public void FreshSnowIsAllLooseAndTheFirmTopIsTheGround()
        {
            var d = Flat(0.75f);
            Assert.AreEqual(0f, d.PackedAt(4, 4)); Assert.AreEqual(0.75f, d.LooseAt(4, 4), 1e-6f);
            Assert.AreEqual(1f, d.FirmAt(4, 4), 1e-6f); Assert.AreEqual(1.75f, d.SurfaceAt(4, 4), 1e-6f);
            Assert.AreEqual(1f, d.FirmHeight(2f, 2f), 1e-5f); Assert.AreEqual(0.75f, d.LooseDepth(2f, 2f), 1e-5f);
        }

        [Test]
        public void PackedSnowIsFirmAndNeverMoreThanTheSnow()
        {
            var d = Flat(0.75f); int changed = 0; d.CellChanged += (i, j) => changed++;
            d.SetEdit(4, 4, new CellEdit { Snow = -0.25f, Packed = 0.2f });
            Assert.AreEqual(1, changed);
            Assert.AreEqual(0.5f, d.SnowAt(4, 4), 1e-6f); Assert.AreEqual(0.2f, d.PackedAt(4, 4), 1e-6f); Assert.AreEqual(0.3f, d.LooseAt(4, 4), 1e-6f);
            Assert.AreEqual(1.2f, d.FirmAt(4, 4), 1e-6f, "firm = ground + packed");
            Assert.AreEqual(d.SurfaceAt(4, 4) - d.LooseAt(4, 4), d.FirmAt(4, 4), 1e-6f);
            // a shovel takes the snow away: packed is capped by what is left
            d.ChangeSnow(4, 4, -0.45f);
            Assert.AreEqual(0.05f, d.PackedAt(4, 4), 1e-5f); Assert.AreEqual(0f, d.LooseAt(4, 4), 1e-6f);
            Assert.AreEqual(d.SurfaceAt(4, 4), d.FirmAt(4, 4), 1e-6f);
            // a packed-only edit is not empty; ChangePacked never goes below zero
            d.ChangePacked(1, 1, 0.1f); Assert.IsTrue(d.Edits.ContainsKey(d.Index(1, 1)));
            d.ChangePacked(1, 1, -0.5f); Assert.IsFalse(d.Edits.ContainsKey(d.Index(1, 1)), "back to nothing: the edit goes away");
            Assert.AreEqual(default(CellEdit), d.EditAt(-1, 0));
        }

        [Test]
        public void LakeIceIsFirmOpenWaterIsTheBed()
        {
            var d = Flat(0.1f);
            d.SetWater(3, 3, 2f); d.SetGenerated(3, 3, 1f, 0.1f, GroundKind.Ice, 0.3f);
            Assert.AreEqual(2f, d.FirmAt(3, 3), 1e-6f, "ice that holds: firm at the ice top, the snow on it loose");
            d.ChangeIce(3, 3, -0.3f);
            Assert.AreEqual(1f, d.FirmAt(3, 3), 1e-6f, "open water: the bed, as the surface");
        }

        [Test]
        public void WalkersAndChunksStayAsBeforeUnlessTheyOptIn()
        {
            var go = new GameObject("w"); go.AddComponent<CharacterController>(); var w = go.AddComponent<Walker>();
            try
            {
                var d = Flat(0.75f); w.Ground = d;
                Assert.IsFalse(w.SinkInLooseSnow);
                Assert.AreEqual(d.SurfaceHeight(2f, 2f), w.SupportHeight(2f, 2f), 1e-6f);
                w.SinkInLooseSnow = true;
                Assert.AreEqual(1f, w.SupportHeight(2f, 2f), 1e-5f);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void TheFirmMeshFollowsTheFirmHeights()
        {
            var d = Flat(0.75f); d.SetEdit(2, 2, new CellEdit { Snow = -0.3f, Packed = 0.18f });
            var firm = new Mesh(); var drawn = new Mesh();
            try
            {
                GroundChunks.BuildFirmMesh(d, 0, 0, 8, firm); GroundChunks.BuildChunkMesh(d, null, 0, 0, 8, drawn);
                Assert.AreEqual(drawn.vertexCount, firm.vertexCount); CollectionAssert.AreEqual(drawn.triangles, firm.triangles);
                var fv = firm.vertices; var dv = drawn.vertices;
                Assert.AreEqual(1.18f, fv[2 * 9 + 2].y, 1e-5f); Assert.AreEqual(1.45f, dv[2 * 9 + 2].y, 1e-5f);
                Assert.AreEqual(1f, fv[0].y, 1e-5f); Assert.AreEqual(1.75f, dv[0].y, 1e-5f);
            }
            finally { Object.DestroyImmediate(firm); Object.DestroyImmediate(drawn); }
        }
    }
}
